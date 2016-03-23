using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace AdapaHMI.Motors
{
    // TODO: Atomic property change
    // TODO: Update errors after movement has stopped prematurely
    // TODO: Handle MotorBus Disconnect
    // TODO: Handle FreeWheelModeOnError
    // TODO: Set motors in passive mode after stopping
    // TODO: Write baud rate to check for responding motors
    public sealed class MotorController : NotifyPropertyChangedBase, IDisposable
    {
        private MotorBus bus = new MotorBus();

        public const Int32 HomePosition = 1;

        private volatile MovementController movementController = new MovementController(0);
        private volatile List<Motor> motors;
        private volatile List<MotorErrorListItem> motorErrorsList;
        private Object motorErrorsListLock = new Object();

        private volatile bool stopMovement = false;

        private Thread idleMonitorThread = null;
        private ManualResetEvent idleMonitorThreadRunEvent = new ManualResetEvent(false);
        private volatile bool idleMonitorThreadRunning = false;

        private Thread movementMonitorThread = null;
        private ManualResetEvent movementMonitorThreadAbortEvent = new ManualResetEvent(false);
        private volatile bool movementMonitorThreadRunning = false;

        private Thread homeCalibrationMonitorThread = null;
        private ManualResetEvent homeCalibrationMonitorThreadAbortEvent = new ManualResetEvent(false);
        private volatile bool homeCalibrationMonitorThreadRunning = false;

        public enum MotorError
        {
            NotResponding,
            PowerFailure,
            OverTemperature,
            DriverFault,
            DriverOverCurrent,
            EncoderMisalignment
        }

        public struct MotorErrorListItem
        {
            public int Address;
            public MotorError Error;

            public MotorErrorListItem(int address, MotorError error)
            {
                Address = address;
                Error = error;
            }

            public override bool Equals(object obj)
            {
                if (!(obj is MotorErrorListItem))
                    return false;
                MotorErrorListItem item = (MotorErrorListItem)obj;

                if (this.Address == item.Address && this.Error == item.Error)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

            public override int GetHashCode()
            {
                return this.GetHashCode();
            }
        }

        #region Properties

        private bool isConnected = false;
        private bool isInitialized = false;
        private volatile bool hasErrors = false;
        private volatile bool movementControllerResponding = true;
        private volatile bool safetyStopEngaged = false;
        private volatile bool homeCalibrationNeeded = false;

        private volatile bool atPosition = false;
        private volatile bool atHome = false;
        private volatile bool moving = false;
        private volatile bool stalled = false;
        private volatile bool positionReached = false;

        public bool IsConnected
        {
            get
            {
                return isConnected;
            }
            private set
            {
                SetField(ref isConnected, value);
            }
        }
        public bool IsInitialized
        {
            get
            {
                return isInitialized;
            }
            private set
            {
                SetField(ref isInitialized, value);
            }
        }
        public bool IsIdle
        {
            get
            {
                return idleMonitorThreadRunning;
            }
        }
        public bool HasErrors
        {
            get
            {
                return hasErrors;
            }
            private set
            {
                if (hasErrors != value)
                {
                    hasErrors = value;
                    OnPropertyChanged("HasErrors");
                }
            }
        }
        public bool MovementControllerResponding
        {
            get
            {
                return movementControllerResponding;
            }
            private set
            {
                if (movementControllerResponding != value)
                {
                    movementControllerResponding = value;
                    OnPropertyChanged("MovementControllerResponding");
                    UpdateHasErrors();
                }
            }
        }
        public MotorErrorListItem[] MotorErrorsList
        {
            get
            {
                lock (motorErrorsListLock)
                {
                    return motorErrorsList.ToArray();
                }
            }
        }
        public bool SafetyStopEngaged
        {
            get
            {
                return safetyStopEngaged;
            }
            private set
            {
                if (safetyStopEngaged != value)
                {
                    safetyStopEngaged = value;
                    OnPropertyChanged("SafetyStopEngaged");
                }
            }
        }
        public bool HomeCalibrationNeeded
        {
            get
            {
                return homeCalibrationNeeded;
            }
            private set
            {
                if (homeCalibrationNeeded != value)
                {
                    homeCalibrationNeeded = value;
                    OnPropertyChanged("HomeCalibrationNeeded");
                }
            }
        }
        
        public bool AtPosition
        {
            get
            {
                return atPosition;
            }
            private set
            {
                if (atPosition != value)
                {
                    atPosition = value;
                    OnPropertyChanged("AtPosition");
                }
            }
        }
        public bool AtHome
        {
            get
            {
                return atHome;
            }
            private set
            {
                if (atHome != value)
                {
                    atHome = value;
                    OnPropertyChanged("AtHome");
                }
            }
        }
        public bool Moving
        {
            get
            {
                return moving;
            }
            private set
            {
                if (moving != value)
                {
                    moving = value;
                    OnPropertyChanged("Moving");
                }
            }
        }
        public bool Stalled
        {
            get
            {
                return stalled;
            }
            set
            {
                if (stalled != value)
                {
                    stalled = value;
                    OnPropertyChanged("Stalled");
                }
            }
        }
        public bool PositionReached
        {
            get
            {
                return positionReached;
            }
            set
            {
                if (positionReached != value)
                {
                    positionReached = value;
                    OnPropertyChanged("PositionReached");
                }
            }
        }

        #endregion

        public MotorController(UInt16 motorCount)
        {
            if (motorCount <= 0)
            {
                throw new ArgumentOutOfRangeException();
            }
            motors = new List<Motor>(motorCount);

            motorErrorsList = new List<MotorErrorListItem>();

            for (int i = 0; i < motorCount; i++)
            {
                motors.Add(new Motor((UInt16)(i + 1)));
            }
        }

        public bool Connect(string portName, int baudRate, int readTimeout, int writeTimeout)
        {
            if (IsConnected) return true;

            IsConnected = bus.Connect(portName, baudRate, readTimeout, writeTimeout);
            return IsConnected;
        }
        public void Disconnect()
        {
            if (movementMonitorThreadRunning || homeCalibrationMonitorThreadRunning) return;

            if (IsConnected)
            {
                // Close the idle monitor thread safely
                PauseIdleMonitorThread();
                idleMonitorThread.Abort();
                idleMonitorThread.Join();

                // Disconnect
                bus.Disconnect();
                IsConnected = false;

                // Reset positions
                for (int i = 0; i < motors.Count; i++)
                {
                    motors[i].Position = 0;
                    motors[i].EncoderPosition = 0;
                }
                IsInitialized = false;
                stopMovement = false;

                // Reset position/movement properties
                AtPosition = false;
                AtHome = false;
                moving = false;
                stalled = false;
                positionReached = false;
            }
        }

        public bool Initialize(bool overwriteCurrentPositions = false)
        {
            Int32[] positions = Enumerable.Repeat(HomePosition, motors.Count).ToArray();
            return Initialize(positions, positions, overwriteCurrentPositions);
        }
        public bool Initialize(IList<Int32> initialPositions, IList<Int32> initialEncoderPositions, bool overwriteCurrentPositions = false)
        {
            if (IsInitialized) return true;

            if (initialPositions.Count != motors.Count ||
                initialEncoderPositions.Count != motors.Count ||
                !IsConnected)
                return false;

            CommandResult result;
            int replyValue;

            try
            {
                // Initialize Movement Controller

                // SafetyStopEngaged
                result = movementController.ReadRegister(bus, MovementController.Register.SafetyStopEngaged, out replyValue);
                if (result != CommandResult.CommandSuccessful)
                {
                    return false;
                }

                if (replyValue != 0)
                {
                    result = movementController.WriteRegister(bus, MovementController.Register.SafetyStopEngaged, 0);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }
                    result = movementController.StoreRegister(bus, MovementController.Register.SafetyStopEngaged, 0);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }
                }
                SafetyStopEngaged = false;

                // AtPositionWindow
                result = movementController.ReadRegister(bus, MovementController.Register.AtPositionWindow, out replyValue);
                if (result != CommandResult.CommandSuccessful)
                {
                    return false;
                }

                if (replyValue != Properties.Settings.Default.AtPositionWindow)
                {
                    result = movementController.WriteRegister(bus, MovementController.Register.AtPositionWindow, Properties.Settings.Default.AtPositionWindow);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }
                    result = movementController.StoreRegister(bus, MovementController.Register.AtPositionWindow, Properties.Settings.Default.AtPositionWindow);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }
                }

                // PositioningAttempts
                result = movementController.ReadRegister(bus, MovementController.Register.PositioningAttempts, out replyValue);
                if (result != CommandResult.CommandSuccessful)
                {
                    return false;
                }

                if (replyValue != Properties.Settings.Default.PositioningAttempts)
                {
                    result = movementController.WriteRegister(bus, MovementController.Register.PositioningAttempts, Properties.Settings.Default.PositioningAttempts);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }
                    result = movementController.StoreRegister(bus, MovementController.Register.PositioningAttempts, Properties.Settings.Default.PositioningAttempts);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }
                }

                // StopOnStall
                result = movementController.ReadRegister(bus, MovementController.Register.StopOnStall, out replyValue);
                if (result != CommandResult.CommandSuccessful)
                {
                    return false;
                }

                if (replyValue != 1)
                {
                    result = movementController.WriteRegister(bus, MovementController.Register.StopOnStall, 1);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }
                    result = movementController.StoreRegister(bus, MovementController.Register.StopOnStall, 1);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }
                }

                // MotorCount
                result = movementController.ReadRegister(bus, MovementController.Register.MotorCount, out replyValue);
                if (result != CommandResult.CommandSuccessful)
                {
                    return false;
                }

                if (replyValue != motors.Count)
                {
                    result = movementController.WriteRegister(bus, MovementController.Register.MotorCount, motors.Count);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }
                    result = movementController.StoreRegister(bus, MovementController.Register.MotorCount, motors.Count);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }
                }

                // MotorCommunicationAttempts
                result = movementController.ReadRegister(bus, MovementController.Register.MotorCommunicationAttempts, out replyValue);
                if (result != CommandResult.CommandSuccessful)
                {
                    return false;
                }

                if (replyValue != Properties.Settings.Default.MotorBusCommunicationAttempts)
                {
                    result = movementController.WriteRegister(bus, MovementController.Register.MotorCommunicationAttempts, Properties.Settings.Default.MotorBusCommunicationAttempts);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }
                    result = movementController.StoreRegister(bus, MovementController.Register.MotorCommunicationAttempts, Properties.Settings.Default.MotorBusCommunicationAttempts);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }
                }


                // Initialize Motors

                for (int i = 0; i < motors.Count; i++)
                {
                    // CurrentScale
                    result = motors[i].ReadRegister(bus, Motor.Register.CurrentScale, out replyValue);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }

                    if (replyValue != Properties.Settings.Default.MotorCurrentScale)
                    {
                        result = motors[i].WriteRegister(bus, Motor.Register.CurrentScale, Properties.Settings.Default.MotorCurrentScale);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                        result = motors[i].StoreRegister(bus, Motor.Register.CurrentScale, Properties.Settings.Default.MotorCurrentScale);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                    }

                    // StandbyCurrent
                    result = motors[i].ReadRegister(bus, Motor.Register.StandbyCurrent, out replyValue);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }

                    if (replyValue != Properties.Settings.Default.MotorStandbyCurrent)
                    {
                        result = motors[i].WriteRegister(bus, Motor.Register.StandbyCurrent, Properties.Settings.Default.MotorStandbyCurrent);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                        result = motors[i].StoreRegister(bus, Motor.Register.StandbyCurrent, Properties.Settings.Default.MotorStandbyCurrent);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                    }

                    // RunCurrent
                    result = motors[i].ReadRegister(bus, Motor.Register.RunCurrent, out replyValue);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }

                    if (replyValue != Properties.Settings.Default.ShapingCurrent)
                    {
                        result = motors[i].WriteRegister(bus, Motor.Register.RunCurrent, Properties.Settings.Default.ShapingCurrent);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                        result = motors[i].StoreRegister(bus, Motor.Register.RunCurrent, Properties.Settings.Default.ShapingCurrent);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                    }

                    // Mode
                    result = motors[i].ReadRegister(bus, Motor.Register.Mode, out replyValue);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }

                    if (replyValue != (int)Motor.Mode.Freewheel)
                    {
                        result = motors[i].StoreRegister(bus, Motor.Register.Mode, (int)Motor.Mode.Freewheel);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                    }

                    result = motors[i].WriteRegister(bus, Motor.Register.Mode, (int)Motor.Mode.Passive);
                    if (result != CommandResult.CommandSuccessful && result != CommandResult.InvalidValue)
                    {
                        return false;
                    }
                    else if (result == CommandResult.CommandSuccessful)
                    {
                        result = motors[i].WriteRegister(bus, Motor.Register.Warnings, ~(int)Motor.Warnings.LowMotorVoltageOccured);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                    }

                    // MaxVelocity
                    result = motors[i].ReadRegister(bus, Motor.Register.MaxVelocity, out replyValue);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }

                    if (replyValue != Properties.Settings.Default.ShapingMaxSpeed)
                    {
                        result = motors[i].WriteRegister(bus, Motor.Register.MaxVelocity, Properties.Settings.Default.ShapingMaxSpeed);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                        result = motors[i].StoreRegister(bus, Motor.Register.MaxVelocity, Properties.Settings.Default.ShapingMaxSpeed);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                    }

                    // Acceleration
                    result = motors[i].ReadRegister(bus, Motor.Register.Acceleration, out replyValue);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }

                    if (replyValue != Properties.Settings.Default.ShapingAcceleration)
                    {
                        result = motors[i].WriteRegister(bus, Motor.Register.Acceleration, (int)Properties.Settings.Default.ShapingAcceleration);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                        result = motors[i].StoreRegister(bus, Motor.Register.Acceleration, (int)Properties.Settings.Default.ShapingAcceleration);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                    }

                    // StandbyDelay
                    result = motors[i].ReadRegister(bus, Motor.Register.StandbyDelay, out replyValue);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }

                    if (replyValue != Properties.Settings.Default.MotorStandbyDelay)
                    {
                        result = motors[i].WriteRegister(bus, Motor.Register.StandbyDelay, Properties.Settings.Default.MotorStandbyDelay);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                        result = motors[i].StoreRegister(bus, Motor.Register.StandbyDelay, Properties.Settings.Default.MotorStandbyDelay);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                    }

                    // MaxFollowError
                    result = motors[i].ReadRegister(bus, Motor.Register.MaxFollowError, out replyValue);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }

                    if (replyValue != Properties.Settings.Default.ShapingMaxFollowError)
                    {
                        result = motors[i].WriteRegister(bus, Motor.Register.MaxFollowError, Properties.Settings.Default.ShapingMaxFollowError);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                        result = motors[i].StoreRegister(bus, Motor.Register.MaxFollowError, Properties.Settings.Default.ShapingMaxFollowError);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                    }

                    // FreewheelModeOnError
                    result = motors[i].ReadRegister(bus, Motor.Register.FreewheelModeOnError, out replyValue);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        return false;
                    }

                    if ((replyValue == 1) != Properties.Settings.Default.MotorFreeWheelModeOnError)
                    {
                        result = motors[i].WriteRegister(bus, Motor.Register.FreewheelModeOnError, Properties.Settings.Default.MotorFreeWheelModeOnError ? 1 : 0);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                        result = motors[i].StoreRegister(bus, Motor.Register.FreewheelModeOnError, Properties.Settings.Default.MotorFreeWheelModeOnError ? 1 : 0);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                    }
                }

                for (int i = 0; i < motors.Count; i++)
                {
                    // Get encoder position and position from motors. The order is important.
                    if (!overwriteCurrentPositions)
                    {
                        result = motors[i].UpdateEncoderPosition(bus);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                        result = motors[i].UpdatePosition(bus);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            return false;
                        }
                    }

                    // Set position on motor if it is 0 or if we should overwrite a current position.
                    if (overwriteCurrentPositions || motors[i].Position == 0)
                    {
                        // Home calibration is needed when we manually write positions to the motors.
                        HomeCalibrationNeeded = true;

                        result = motors[i].SetEncoderPosition(bus, initialEncoderPositions[i]);
                        Debug.Assert(result == CommandResult.CommandSuccessful);
                        result = motors[i].SetPosition(bus, initialPositions[i]);
                        Debug.Assert(result == CommandResult.CommandSuccessful);
                    }
                }
            }
            catch
            {
                return false;
            }

            UpdatePositionProperties();

            // Start idle monitor thread
            idleMonitorThread = new Thread(() => IdleMonitor());
            idleMonitorThread.IsBackground = true;
            idleMonitorThread.Start();
            ResumeIdleMonitorThread();

            return (IsInitialized = true);
        }

        public bool StartMovement(int[] positions, UInt16 maxSpeed, UInt32 maxAcceleration, Byte current, int maxFollowError)
        {
            if (!IsConnected ||
                !IsInitialized ||
                positions == null ||
                positions.Length != motors.Count ||
                maxSpeed < Motor.MinMaxVelocity ||
                maxSpeed > Motor.MaxMaxVelocity ||
                maxAcceleration < Motor.MinAcceleration ||
                maxAcceleration > Motor.MaxAcceleration ||
                maxFollowError > Motor.MaxMaxFollowError ||
                SafetyStopEngaged ||
                HasErrors ||
                Moving ||
                homeCalibrationMonitorThreadRunning ||
                movementMonitorThreadRunning)
            {
                return false;
            }

            stopMovement = false;
            PauseIdleMonitorThread();
            StartMovementMonitorThread(positions, maxSpeed, maxAcceleration, current, maxFollowError);
            return true;
        }
        public bool StartHomeCalibration(int[] offsets, 
            UInt16 maxCalibrationSpeed, UInt16 maxReturnSpeed, 
            UInt32 maxCalibrationAcceleration, UInt32 maxReturnAcceleration, 
            Byte calibrationCurrent, Byte returnCurrent, 
            int maxCalibrationFollowError, int maxReturnFollowError)
        {
            if (!IsConnected ||
                !IsInitialized ||
                offsets == null ||
                offsets.Length != motors.Count ||
                maxCalibrationSpeed < Motor.MinMaxVelocity ||
                maxCalibrationSpeed > Motor.MaxMaxVelocity ||
                maxReturnSpeed < Motor.MinMaxVelocity ||
                maxReturnSpeed > Motor.MaxMaxVelocity ||
                maxCalibrationAcceleration < Motor.MinAcceleration ||
                maxCalibrationAcceleration > Motor.MaxAcceleration ||
                maxReturnAcceleration < Motor.MinAcceleration ||
                maxReturnAcceleration > Motor.MaxAcceleration ||
                maxCalibrationFollowError > Motor.MaxMaxFollowError ||
                maxReturnFollowError > Motor.MaxMaxFollowError ||
                SafetyStopEngaged ||
                HasErrors ||
                !AtHome ||
                movementMonitorThreadRunning ||
                homeCalibrationMonitorThreadRunning)
            {
                return false;
            }

            stopMovement = false;
            PauseIdleMonitorThread();
            StartHomeCalibrationThread(offsets, 
                maxCalibrationSpeed, maxReturnSpeed, 
                maxCalibrationAcceleration, maxReturnAcceleration, 
                calibrationCurrent, returnCurrent, 
                maxCalibrationFollowError, maxReturnFollowError);
            return true;
        }
        public bool StopMovement()
        {
            if (!Moving) return true;

            if (!IsConnected ||
                !IsInitialized ||
                !MovementControllerResponding) return false;

            stopMovement = true;
            return true;
        }
        public bool EngageSafetyStop(bool engage)
        {
            if (SafetyStopEngaged == engage) return true;

            if (!IsConnected ||
                !MovementControllerResponding ||
                Moving ||
                homeCalibrationMonitorThreadRunning ||
                movementMonitorThreadRunning)
            {
                return false;
            }

            PauseIdleMonitorThread();
            try
            {
                CommandResult result = movementController.WriteRegister(bus, MovementController.Register.SafetyStopEngaged, engage ? 1 : 0);
                if (result == CommandResult.CommandSuccessful)
                {
                    SafetyStopEngaged = engage;
                }
                else
                {
                    return false;
                }
            }
            catch (TimeoutException)
            {
                MovementControllerResponding = false;
                return false;
            }
            finally
            {
                ResumeIdleMonitorThread();
            }
            return true;
        }

        public bool GetMotorPositions(out int[] positions)
        {
            positions = new int[motors.Count];

            if (!IsConnected ||
                !IsInitialized ||
                Moving ||
                homeCalibrationMonitorThreadRunning ||
                movementMonitorThreadRunning)
            {
                positions = null;
                return false;
            }

            PauseIdleMonitorThread();
            try
            {
                for (int i = 0; i < motors.Count; i++)
                {
                    Debug.Assert(!idleMonitorThreadRunning);
                    positions[i] = motors[i].Position;
                }
            }
            finally
            {
                ResumeIdleMonitorThread();
            }
            return true;
        }
        public bool GetMotorEncoderPositions(out int[] encoderPositions)
        {
            encoderPositions = new int[motors.Count];

            if (!IsConnected ||
                !IsInitialized ||
                Moving ||
                homeCalibrationMonitorThreadRunning ||
                movementMonitorThreadRunning)
            {
                encoderPositions = null;
                return false;
            }

            PauseIdleMonitorThread();
            try
            {
                for (int i = 0; i < motors.Count; i++)
                {
                    Debug.Assert(!idleMonitorThreadRunning);
                    encoderPositions[i] = motors[i].EncoderPosition;
                }
            }
            finally
            {
                ResumeIdleMonitorThread();
            }
            return true;
        }

        public bool ReadMotorRegister(Motor.Register register, out int[] registerValues)
        {
            registerValues = new int[motors.Count];

            if (!IsConnected ||
                !IsInitialized ||
                !MovementControllerResponding ||
                Moving ||
                homeCalibrationMonitorThreadRunning ||
                movementMonitorThreadRunning)
            {
                registerValues = null;
                return false;
            }

            PauseIdleMonitorThread();
            try
            {
                for (int i = 0; i < motors.Count; i++)
                {
                    try
                    {
                        Debug.Assert(!idleMonitorThreadRunning);
                        CommandResult result = motors[i].ReadRegister(bus, register, out registerValues[i]);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            registerValues = null;
                            return false;
                        }
                    }
                    catch (TimeoutException)
                    {
                        AddMotorError(i, MotorError.NotResponding);
                        registerValues = null;
                        return false;
                    }
                }
            }
            finally
            {
                ResumeIdleMonitorThread();
            }
            return true;
        }

        public bool MotorHasError(int motorIndex, MotorError error)
        {
            MotorErrorListItem item = new MotorErrorListItem(motorIndex + 1, error);
            lock (motorErrorsListLock)
            {
                return motorErrorsList.Contains(item);
            }
        }
        public bool MotorsHaveError(MotorError error)
        {
            MotorErrorListItem[] errorItems;
            lock (motorErrorsListLock)
            {
                errorItems = motorErrorsList.ToArray();
            }
            foreach (MotorErrorListItem errorItem in errorItems)
            {
                if (errorItem.Error == error)
                {
                    return true;
                }
            }
            return false;
        }

        private void IdleMonitor()
        {
            int motorIterator = 0;
            while (true)
            {
                // Will stop here if the thread is paused
                if (!idleMonitorThreadRunEvent.WaitOne(0, false))
                {
                    idleMonitorThreadRunning = false;
                    idleMonitorThreadRunEvent.WaitOne();
                }
                idleMonitorThreadRunning = true;

                // Get response from movement controller
                int replyValue;
                try
                {
                    CommandResult result;
                    result = movementController.ReadRegister(bus, MovementController.Register.SafetyStopEngaged, out replyValue);
                    if (result != CommandResult.CommandSuccessful)
                    {
                        throw new TimeoutException();
                    }
                    SafetyStopEngaged = (replyValue == 1);

                    if (!MovementControllerResponding)
                    {
                        MovementControllerResponding = true;

                        // Get status of movement controller and stop if it is in movement
                        result = movementController.ReadRegister(bus, MovementController.Register.Status, out replyValue);
                        Debug.Assert(result == CommandResult.CommandSuccessful);
                        if (((MovementController.Status)replyValue).HasFlag(MovementController.Status.Moving))
                        {
                            result = movementController.Stop(bus, MovementController.StopType.InstantStop);
                            Debug.Assert(result == CommandResult.CommandSuccessful);
                            do
                            {
                                result = movementController.ReadRegister(bus, MovementController.Register.Status, out replyValue);
                                Debug.Assert(result == CommandResult.CommandSuccessful);
                            }
                            while (((MovementController.Status)replyValue).HasFlag(MovementController.Status.Moving));
                        }
                        Moving = false;
                        PositionReached = false;
                    }

                    try
                    {
                        // Get response from motor
                        result = motors[motorIterator].ReadRegister(bus, Motor.Register.Status, out replyValue);
                        if (result != CommandResult.CommandSuccessful)
                        {
                            throw new TimeoutException();
                        }

                        // Check if motor started responding again
                        if (MotorHasError(motorIterator, MotorError.NotResponding))
                        {
                            // Remove error
                            RemoveMotorError(motorIterator, MotorError.NotResponding);

                            // Make sure motor is in passive mode. If there is a low voltage error the motor will stay in freewheel mode
                            result = motors[motorIterator].WriteRegister(bus, Motor.Register.Mode, (int)Motor.Mode.Passive);
                            Debug.Assert(result == CommandResult.CommandSuccessful || result == CommandResult.InvalidValue);
                        }

                        if (IsInitialized)
                        {
                            // Update encoder position and position
                            Int32 oldPosition = motors[motorIterator].Position;
                            Int32 oldEncoderPosition = motors[motorIterator].EncoderPosition;
                            result = motors[motorIterator].UpdateEncoderPosition(bus);
                            Debug.Assert(result == CommandResult.CommandSuccessful);
                            result = motors[motorIterator].UpdatePosition(bus);
                            Debug.Assert(result == CommandResult.CommandSuccessful);

                            // Check for motor reset by checking if position is 0, when the position shouldn't be.
                            if (motors[motorIterator].Position == 0 && oldPosition != 0)
                            {
                                // Set encoder position and position
                                result = motors[motorIterator].SetEncoderPosition(bus, oldEncoderPosition);
                                Debug.Assert(result == CommandResult.CommandSuccessful);
                                result = motors[motorIterator].SetPosition(bus, oldPosition);
                                Debug.Assert(result == CommandResult.CommandSuccessful);
                                HomeCalibrationNeeded = true;
                            }

                            // Update position properties
                            UpdatePositionProperties();
                        }

                        // Check for errors and warnings on the motor
                        if (((Motor.Status)replyValue).HasFlag(Motor.Status.Errors) || ((Motor.Status)replyValue).HasFlag(Motor.Status.Warnings))
                        {
                            int errors = 0;
                            int warnings = 0;

                            result = motors[motorIterator].ReadRegister(bus, Motor.Register.Errors, out errors);
                            Debug.Assert(result == CommandResult.CommandSuccessful);
                            result = motors[motorIterator].ReadRegister(bus, Motor.Register.Warnings, out warnings);
                            Debug.Assert(result == CommandResult.CommandSuccessful);

                            // DriverOvercurrent error
                            if (((Motor.Errors)errors).HasFlag(Motor.Errors.DriverOverCurrent))
                            {
                                // Clear Overcurrent error if it was due to a safety/emergency stop
                                if (((Motor.Errors)errors).HasFlag(Motor.Errors.DriverOverCurrent) && (((Motor.Errors)errors).HasFlag(Motor.Errors.LowMotorVoltage) || ((Motor.Warnings)warnings).HasFlag(Motor.Warnings.LowMotorVoltageOccured)))
                                {
                                    result = motors[motorIterator].WriteRegister(bus, Motor.Register.Errors, ~(int)Motor.Errors.DriverOverCurrent);
                                    Debug.Assert(result == CommandResult.CommandSuccessful);
                                }
                                else
                                {
                                    AddMotorError(motorIterator, MotorError.DriverOverCurrent);
                                }
                            }
                            else
                            {
                                RemoveMotorError(motorIterator, MotorError.DriverOverCurrent);
                            }

                            // DriverFault error
                            if (((Motor.Errors)errors).HasFlag(Motor.Errors.DriverFault))
                            {
                                AddMotorError(motorIterator, MotorError.DriverFault);
                            }
                            else
                            {
                                RemoveMotorError(motorIterator, MotorError.DriverFault);
                            }

                            // EncoderMisalignment error
                            if (((Motor.Errors)errors).HasFlag(Motor.Errors.EncoderMisalignment))
                            {
                                AddMotorError(motorIterator, MotorError.EncoderMisalignment);
                            }
                            else
                            {
                                //If an Encoder Misalignment happened, a new home calibration is needed
                                if (((Motor.Warnings)warnings).HasFlag(Motor.Warnings.EncoderMisalignmentOccured))
                                {
                                    AddMotorError(motorIterator, MotorError.EncoderMisalignment);
                                    // Home calibration is needed when the encoder becomes misaligned and then comes back into alignment.
                                    HomeCalibrationNeeded = true;
                                    result = motors[motorIterator].WriteRegister(bus, Motor.Register.Warnings, ~(int)Motor.Warnings.EncoderMisalignmentOccured);
                                    Debug.Assert(result == CommandResult.CommandSuccessful);
                                }
                                RemoveMotorError(motorIterator, MotorError.EncoderMisalignment);
                            }

                            // PowerFailure error
                            if (((Motor.Errors)errors).HasFlag(Motor.Errors.LowMotorVoltage))
                            {
                                if (!SafetyStopEngaged)
                                {
                                    AddMotorError(motorIterator, MotorError.PowerFailure);
                                }
                            }
                            else
                            {
                                if (((Motor.Warnings)warnings).HasFlag(Motor.Warnings.LowMotorVoltageOccured))
                                {
                                    AddMotorError(motorIterator, MotorError.PowerFailure);
                                    result = motors[motorIterator].WriteRegister(bus, Motor.Register.Warnings, ~(int)Motor.Warnings.LowMotorVoltageOccured);
                                    Debug.Assert(result == CommandResult.CommandSuccessful);
                                }
                                if (RemoveMotorError(motorIterator, MotorError.PowerFailure))
                                {
                                    // Make sure motor is in passive mode.
                                    result = motors[motorIterator].WriteRegister(bus, Motor.Register.Mode, (int)Motor.Mode.Passive);
                                    Debug.Assert(result == CommandResult.CommandSuccessful || result == CommandResult.InvalidValue);
                                }
                            }
                            // OverTemperature error
                            if (((Motor.Errors)errors).HasFlag(Motor.Errors.DriverOverTemperature))
                            {
                                AddMotorError(motorIterator, MotorError.OverTemperature);
                            }
                            else
                            {
                                if (((Motor.Warnings)warnings).HasFlag(Motor.Warnings.DriverOverTemperatureOccured))
                                {
                                    AddMotorError(motorIterator, MotorError.OverTemperature);
                                    result = motors[motorIterator].WriteRegister(bus, Motor.Register.Warnings, ~(int)Motor.Warnings.DriverOverTemperatureOccured);
                                    Debug.Assert(result == CommandResult.CommandSuccessful);
                                }
                                RemoveMotorError(motorIterator, MotorError.OverTemperature);
                            }
                        }
                        else
                        {
                            RemoveAllErrors(motorIterator);
                        }
                    }
                    catch (TimeoutException)
                    {
                        AddMotorError(motorIterator, MotorError.NotResponding);
                    }

                    // Iterate to next motor
                    motorIterator = (motorIterator + 1) % motors.Count;
                }
                catch (TimeoutException)
                {
                    MovementControllerResponding = false;
                }
            }
        }
        private void PauseIdleMonitorThread()
        {
            idleMonitorThreadRunEvent.Reset();
            while (idleMonitorThreadRunning) ;
        }
        private void ResumeIdleMonitorThread()
        {
            idleMonitorThreadRunEvent.Set();
            while (!idleMonitorThreadRunning) ;
        }

        private void MovementMonitor(int[] positions, UInt16 maxSpeed, UInt32 maxAcceleration, Byte current, int maxFollowError,  bool stopOnStall = true, bool freewheelModeOnError = false)
        {
            movementMonitorThreadRunning = true;
            try
            {
                CommandResult result;

                // Set motors in passive mode
                for (int i = 0; i < motors.Count; i++)
                {
                    try
                    {
                        // If motors can not be set into passive mode it indicates that they have low voltage error or that they are in programming mode.
                        if (motors[i].WriteRegister(bus, Motor.Register.Mode, (int)Motor.Mode.Passive) != CommandResult.CommandSuccessful)
                        {
                            Moving = false;
                            UpdatePositionProperties();
                            return;
                        }
                    }
                    catch (TimeoutException)
                    {
                        AddMotorError(i, MotorError.NotResponding);
                        Moving = false;
                        UpdatePositionProperties();
                        return;
                    }
                }
                
                // Set misc. settings for movement
                for (int i = 0; i < motors.Count; i++)
                {
                    try
                    {
                        // Set RunCurrent
                        result = motors[i].WriteRegister(bus, Motor.Register.RunCurrent, current);
                        Debug.Assert(result == CommandResult.CommandSuccessful);

                        // Set MaxFollowError
                        result = motors[i].WriteRegister(bus, Motor.Register.MaxFollowError, maxFollowError);
                        Debug.Assert(result == CommandResult.CommandSuccessful);

                        // Set FreewheelModeOnError
                        result = motors[i].WriteRegister(bus, Motor.Register.FreewheelModeOnError, freewheelModeOnError ? 1 : 0);
                        Debug.Assert(result == CommandResult.CommandSuccessful);
                    }
                    catch (TimeoutException)
                    {
                        AddMotorError(i, MotorError.NotResponding);
                        Moving = false;
                        UpdatePositionProperties();
                        return;
                    }
                }

                // Set position to the encoder position, and set the target position.
                for (int i = 0; i < motors.Count; i++)
                {
                    try
                    {
                        // Update encoder position
                        result = motors[i].UpdateEncoderPosition(bus);
                        Debug.Assert(result == CommandResult.CommandSuccessful);

                        // Set new position on motors
                        result = motors[i].SetPosition(bus, motors[i].EncoderPosition);
                        Debug.Assert(result == CommandResult.CommandSuccessful);

                        // Set TargetPosition
                        result = motors[i].WriteRegister(bus, Motor.Register.TargetPosition, positions[i] + HomePosition);
                        Debug.Assert(result == CommandResult.CommandSuccessful);

                        // Clear any warnings
                        result = motors[i].WriteRegister(bus, Motor.Register.Warnings, 0);
                        Debug.Assert(result == CommandResult.CommandSuccessful);
                    }
                    catch (TimeoutException)
                    {
                        AddMotorError(i, MotorError.NotResponding);
                        Moving = false;
                        UpdatePositionProperties();
                        return;
                    }
                }

                // Calculate speed and acceleration for each motor
                UInt32 maxAbsMovement = 0;
                UInt32[] absMovements = new UInt32[motors.Count];
                for (int i = 0; i < motors.Count; i++)
                {
                    absMovements[i] = (UInt32)Math.Abs((long)positions[i] + (long)HomePosition - (long)motors[i].Position);
                    if (absMovements[i] > maxAbsMovement)
                    {
                        maxAbsMovement = absMovements[i];
                    }
                }

                UInt16[] speeds;
                UInt32[] accelerations;
                if (maxAbsMovement == 0)
                {
                    speeds = Enumerable.Repeat<UInt16>(maxSpeed, motors.Count).ToArray();
                    accelerations = Enumerable.Repeat<UInt32>(maxAcceleration, motors.Count).ToArray();
                }
                else
                {
                    speeds = new UInt16[motors.Count];
                    accelerations = new UInt32[motors.Count];
                    for (int i = 0; i < motors.Count; i++)
                    {
                        double movementRatio = (double)absMovements[i] / (double)maxAbsMovement;
                        speeds[i] = Math.Max(Motor.MinMaxVelocity, (UInt16)Math.Round((double)maxSpeed * movementRatio));
                        accelerations[i] = Math.Max(Motor.MinAcceleration, (UInt32)Math.Round((double)maxAcceleration * movementRatio));
                    }
                }

                // Set speeds and accelerations
                for (int i = 0; i < motors.Count; i++)
                {
                    try
                    {
                        // Set MaxVelocity
                        result = motors[i].WriteRegister(bus, Motor.Register.MaxVelocity, speeds[i]);
                        Debug.Assert(result == CommandResult.CommandSuccessful);

                        // Set Acceleration
                        result = motors[i].WriteRegister(bus, Motor.Register.Acceleration, (int)accelerations[i]);
                        Debug.Assert(result == CommandResult.CommandSuccessful);
                    }
                    catch (TimeoutException)
                    {
                        AddMotorError(i, MotorError.NotResponding);
                        Moving = false;
                        UpdatePositionProperties();
                        return;
                    }
                }

                try
                {
                    // Set StopOnStall on MovementController
                    result = movementController.WriteRegister(bus, MovementController.Register.StopOnStall, stopOnStall ? 1 : 0);
                    Debug.Assert(result == CommandResult.CommandSuccessful);
                }
                catch (TimeoutException)
                {
                    MovementControllerResponding = false;
                    Moving = false;
                    UpdatePositionProperties();
                    return;
                }

                bool prematureStop = false;
                try
                {
                    // Run Start command on MovementController
                    result = movementController.Start(bus);
                    Debug.Assert(result == CommandResult.CommandSuccessful || result == CommandResult.CommandCurrentlyNotAvailable);

                    // Wait for movement to complete by checking the movement controllers status register
                    int status = 0;
                    do
                    {
                        result = movementController.ReadRegister(bus, MovementController.Register.Status, out status);
                        Debug.Assert(result == CommandResult.CommandSuccessful);
                        if (stopMovement)
                        {
                            result = movementController.Stop(bus, MovementController.StopType.Normal);
                            Debug.Assert(result == CommandResult.CommandSuccessful);
                            stopMovement = false;
                        }
                    }
                    while (((MovementController.Status)status).HasFlag(MovementController.Status.Moving));

                    // Not moving anymore
                    Moving = false;

                    // Get any warnings
                    if (((MovementController.Status)status).HasFlag(MovementController.Status.Warnings))
                    {
                        int warnings = 0;
                        result = movementController.ReadRegister(bus, MovementController.Register.Warnings, out warnings);
                        Debug.Assert(result == CommandResult.CommandSuccessful);

                        if (((MovementController.Warnings)warnings).HasFlag(MovementController.Warnings.SafetyStopEngagedLastMovement))
                        {
                            SafetyStopEngaged = true;
                        }
                        if (((MovementController.Warnings)warnings).HasFlag(MovementController.Warnings.PrematureStopLastMovement))
                        {
                            prematureStop = true;
                        }
                    }
                    else
                    {
                        PositionReached = true;
                    }
                }
                catch (TimeoutException)
                {
                    // If the movement controller is not responding there is nothing we can do.
                    // It is then the responsibility of the owner of the MotorController to act on the property change notification
                    MovementControllerResponding = false;
                    return;
                }

                // Update positions
                    // If movement was finished, get positions from motors. 
                        // If any of them are not responding, use the positions array for both position and encoder position.
                    // If movement was not finished, get positions from motors. 
                        // If any of them are not responding, use the positions array for both position and encoder position 
                        // multiplied with the percentage of the movement that was completed.
                        // This is calculated from the responding motors. If no motors are responding there is nothing we can do

                if (prematureStop)
                {
                    UInt32 maxTravel = 0;
                    bool targetIsHome = true;
                    foreach (int position in positions)
                    {
                        if (position != 0)
                        {
                            targetIsHome = false;
                        }
                    }

                    double completionRatio = targetIsHome ? 0 : 1;

                    bool[] motorHasReset = Enumerable.Repeat(false, motors.Count).ToArray();
                    for (int i = 0; i < motors.Count; i++)
                    {
                        try
                        {
                            int replyValue;
                            result = motors[i].ReadRegister(bus, Motor.Register.TargetPosition, out replyValue);
                            Debug.Assert(result == CommandResult.CommandSuccessful);
                            if (replyValue == positions[i] + HomePosition) // If motor has not reset
                            {
                                result = motors[i].UpdateEncoderPosition(bus);
                                Debug.Assert(result == CommandResult.CommandSuccessful);
                                int oldPosition = motors[i].Position;
                                result = motors[i].UpdatePosition(bus);
                                Debug.Assert(result == CommandResult.CommandSuccessful);

                                UInt32 travel = (UInt32)Math.Abs((long)motors[i].Position - (long)oldPosition);
                                UInt32 targetTravel = (UInt32)Math.Abs((long)(positions[i] + HomePosition) - (long)oldPosition);
                                if (travel > maxTravel)
                                {
                                    maxTravel = travel;
                                    completionRatio = (double)(travel) / (double)(targetTravel);
                                }
                            }
                            else
                            {
                                motorHasReset[i] = true;
                            }
                        }
                        catch (TimeoutException)
                        {
                            AddMotorError(i, MotorError.NotResponding);
                        }
                    }

                    for (int i = 0; i < motors.Count; i++)
                    {
                        if (MotorHasError(i, MotorError.NotResponding) || motorHasReset[i])
                        {
                            motors[i].Position = (Int32)Math.Round(((long)(positions[i] + HomePosition) - (long)motors[i].Position) * completionRatio) + motors[i].Position;
                            motors[i].EncoderPosition = motors[i].Position;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < motors.Count; i++)
                    {
                        try
                        {
                            result = motors[i].UpdateEncoderPosition(bus);
                            Debug.Assert(result == CommandResult.CommandSuccessful);
                            result = motors[i].UpdatePosition(bus);
                            Debug.Assert(result == CommandResult.CommandSuccessful);
                        }
                        catch (TimeoutException)
                        {
                            AddMotorError(i, MotorError.NotResponding);
                            motors[i].Position = positions[i];
                            motors[i].EncoderPosition = positions[i];
                        }
                    }
                }

                // Update AtPosition/AtHome
                UpdatePositionProperties();

                // Check for stall if motors were stopped prematurely. Under home calibration this will not be the case even though the motors stalled.
                if (prematureStop)
                {
                    for (int i = 0; i < motors.Count; i++)
                    {
                        try
                        {
                            if (!MotorHasError(i, MotorError.NotResponding))
                            {
                                int motorWarnings = 0;
                                result = motors[i].ReadRegister(bus, Motor.Register.Warnings, out motorWarnings);
                                Debug.Assert(result == CommandResult.CommandSuccessful);
                                if (((Motor.Warnings)motorWarnings).HasFlag(Motor.Warnings.FollowErrorLimitOccured))
                                {
                                    Stalled = true;
                                    break;
                                }
                            }
                        }
                        catch (TimeoutException)
                        {
                            AddMotorError(i, MotorError.NotResponding);
                        }
                    }
                }
            }
            finally
            {
                movementMonitorThreadRunning = false;
                // Resume idle monitor thread if HomeCalibrationThread is not running
                if (!homeCalibrationMonitorThreadRunning)
                {
                    ResumeIdleMonitorThread();
                }
            }
        }
        private void StartMovementMonitorThread(int[] positions, UInt16 maxSpeed, UInt32 maxAcceleration, Byte current, int maxFollowError, bool stopOnStall = true , bool freewheelModeOnError = false)
        {
            AtPosition = false;
            AtHome = false;
            Moving = true;
            Stalled = false;
            PositionReached = false;

            movementMonitorThread = new Thread(() => MovementMonitor(positions, maxSpeed, maxAcceleration, current, maxFollowError, stopOnStall, freewheelModeOnError));
            movementMonitorThread.Start();
        }
        /*private void StopMovementMonitorThread()
        {
            movementMonitorThreadAbortEvent.Set();
            movementMonitorThread.Join();
            movementMonitorThreadAbortEvent.Reset();
        }*/

        private void HomeCalibrationMonitor(int[] offsets,
            UInt16 maxCalibrationSpeed, UInt16 maxReturnSpeed,
            UInt32 maxCalibrationAcceleration, UInt32 maxReturnAcceleration,
            Byte calibrationCurrent, Byte returnCurrent,
            int maxCalibrationFollowError, int maxReturnFollowError)
        {
            homeCalibrationMonitorThreadRunning = true;
            try
            {
                StartMovementMonitorThread(Enumerable.Repeat(-2000000000 - HomePosition, motors.Count).ToArray(), maxCalibrationSpeed, maxCalibrationAcceleration, calibrationCurrent, maxCalibrationFollowError, false);
                movementMonitorThread.Join();

                if (HasErrors || !PositionReached)
                {
                    return;
                }

                // Wait 500 ms to allow motors to settle
                Thread.Sleep(500);

                // Set negative offsets to the new positions
                CommandResult result;
                for (int i = 0; i < motors.Count; i++)
                {
                    try
                    {
                        result = motors[i].SetEncoderPosition(bus, -offsets[i] + HomePosition);
                        Debug.Assert(result == CommandResult.CommandSuccessful);
                        result = motors[i].SetPosition(bus, -offsets[i] + HomePosition);
                        Debug.Assert(result == CommandResult.CommandSuccessful);
                    }
                    catch (TimeoutException)
                    {
                        AddMotorError(i, MotorError.NotResponding);
                        return;
                    }
                }

                HomeCalibrationNeeded = false;

                // Check for stopMovement before going back to home
                if (stopMovement)
                {
                    stopMovement = false;
                    return;
                }

                StartMovementMonitorThread(Enumerable.Repeat(0, motors.Count).ToArray(), maxReturnSpeed, maxReturnAcceleration, returnCurrent, maxReturnFollowError);
                movementMonitorThread.Join();
            }
            finally
            {
                homeCalibrationMonitorThreadRunning = false;
                // Resume idle monitor thread
                ResumeIdleMonitorThread();
            }
        }
        private void StartHomeCalibrationThread(int[] offsets,
            UInt16 maxCalibrationSpeed, UInt16 maxReturnSpeed,
            UInt32 maxCalibrationAcceleration, UInt32 maxReturnAcceleration,
            Byte calibrationCurrent, Byte returnCurrent,
            int maxCalibrationFollowError, int maxReturnFollowError)
        {
            homeCalibrationMonitorThread = new Thread(() => HomeCalibrationMonitor(offsets,
                maxCalibrationSpeed, maxReturnSpeed,
                maxCalibrationAcceleration, maxReturnAcceleration,
                calibrationCurrent, returnCurrent,
                maxCalibrationFollowError, maxReturnFollowError));
            homeCalibrationMonitorThread.Start();
        }
        /*private void StopHomeCalibrationThread()
        {
            homeCalibrationMonitorThreadAbortEvent.Set();
            homeCalibrationMonitorThread.Join();
            homeCalibrationMonitorThreadAbortEvent.Reset();
        }*/

        private bool AddMotorError(int motorIndex, MotorError error)
        {
            MotorErrorListItem item = new MotorErrorListItem(motorIndex + 1, error);
            bool newError = false;
            lock (motorErrorsListLock)
            {
                if (!motorErrorsList.Contains(item))
                {
                    motorErrorsList.Add(item);
                    newError = true;
                }
            }
            if (newError)
            {
                OnPropertyChanged("MotorErrorsList");
                HasErrors = true;
                return true;
            }
            return false;
        }
        private bool RemoveMotorError(int motorIndex, MotorError error)
        {
            MotorErrorListItem item = new MotorErrorListItem(motorIndex + 1, error);
            int listIndex;
            lock (motorErrorsListLock)
            {
                listIndex = motorErrorsList.IndexOf(item);
                if (listIndex != -1)
                {
                    motorErrorsList.RemoveAt(listIndex);
                }
            }
            if (listIndex != -1)
            {
                OnPropertyChanged("MotorErrorsList");
                UpdateHasErrors();
                return true;
            }
            return false;
        }
        private void RemoveAllErrors(int motorIndex)
        {
            int address = motorIndex + 1;
            bool removedAnyErrors = false;
            lock (motorErrorsListLock)
            {
                for (int i = motorErrorsList.Count - 1; i >= 0; i--)
                {
                    if (motorErrorsList[i].Address == address)
                    {
                        motorErrorsList.RemoveAt(i);
                        removedAnyErrors = true;
                    }
                }
            }
            if (removedAnyErrors)
            {
                OnPropertyChanged("MotorErrorsList");
            }
            UpdateHasErrors();
        }
        private void UpdateHasErrors()
        {
            int errorCount = 0;
            lock (motorErrorsListLock)
            {
                errorCount = motorErrorsList.Count;
            }
            if (!MovementControllerResponding || errorCount != 0)
            {
                HasErrors = true;
            }
            else
            {
                HasErrors = false;
            }
        }
        private bool IsErrorPresent(MotorError error)
        {
            lock (motorErrorsListLock)
            {
                for (int i = 0; i < motorErrorsList.Count; i++)
                {
                    if (motorErrorsList[i].Error == error) return true;
                }
            }
            return false;
        }

        private void UpdatePositionProperties()
        {
            // Set either AtPosition or AtHome depending on the positions
            for (int i = 0; i < motors.Count; i++)
            {
                if (motors[i].Position != 1)
                {
                    AtPosition = true;
                    AtHome = false;
                    return;
                }
            }
            AtPosition = false;
            AtHome = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        private void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (bus != null)
                {
                    Disconnect();
                    bus.Dispose();
                }
            }
        }
    }
}