using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Adapa;
using Adapa.Serial;

namespace AdapaHMI
{
    public class MotorMonitor: NotifyPropertyChangedBase
    {
        MainForm mainForm;

        public MotorMonitor(MainForm mainForm)
        {
            this.mainForm = mainForm;

            motorErrorsList = new List<MotorErrorListItem>();
        }

        private volatile List<MotorErrorListItem> motorErrorsList;

        public enum MotorError
        {
            NotResponding,
            PowerFailure,
            OverTemperature,
            DriverFault,
            DriverOverCurrent,
            EncoderMisalignment
        }


        private bool AddMotorError(Motor motor, MotorError error)
        {
            MotorErrorListItem item = new MotorErrorListItem(motor.Address, error);
            bool newError = false;
            if (!motorErrorsList.Contains(item))
            {
                motorErrorsList.Add(item);
                newError = true;
            }
            if (newError)
            {
                OnPropertyChanged("MotorErrorsList");
                HasErrors = true;
                return true;
            }
            return false;
        }

        private bool RemoveMotorError(Motor motor, MotorError error)
        {
            MotorErrorListItem item = new MotorErrorListItem(motor.Address, error);
            int listIndex;
            listIndex = motorErrorsList.IndexOf(item);
            if (listIndex != -1)
            {
                motorErrorsList.RemoveAt(listIndex);
            }
            if (listIndex != -1)
            {
                OnPropertyChanged("MotorErrorsList");
                UpdateHasErrors();
                return true;
            }
            return false;
        }

        public bool MotorHasError(Motor motor, MotorError error)
        {
            MotorErrorListItem item = new MotorErrorListItem(motor.Address, error);
            return motorErrorsList.Contains(item);
        }

        public bool MotorsHaveError(MotorError error)
        {
            MotorErrorListItem[] errorItems;
            errorItems = motorErrorsList.ToArray();
            foreach (MotorErrorListItem errorItem in errorItems)
            {
                if (errorItem.Error == error)
                {
                    return true;
                }
            }
            return false;
        }

        private void UpdateHasErrors()
        {
            int errorCount = 0;
            errorCount = motorErrorsList.Count;
            if (!MovementControllerResponding || errorCount != 0)
            {
                HasErrors = true;
            }
            else
            {
                HasErrors = false;
            }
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

        private bool isConnected = true;
        private bool isInitialized = false;
        private volatile bool hasErrors = false;
        private volatile bool movementControllerResponding = false;
        private volatile bool motorDrivePowerOn = false;
        private volatile bool emergencyStopEngaged = false;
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

        public bool MotorDrivePowerOn
        {
            get
            {
                return motorDrivePowerOn;
            }
            private set
            {
                if (motorDrivePowerOn != value)
                {
                    motorDrivePowerOn = value;
                    OnPropertyChanged("MotorDrivePowerOn");
                }
            }
        }

        public bool EmergencyStopEngaged
        {
            get
            {
                return emergencyStopEngaged;
            }
            private set
            {
                if (emergencyStopEngaged != value)
                {
                    emergencyStopEngaged = value;
                    OnPropertyChanged("EmergencyStopEngaged");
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



        async Task<bool> configureMovementControllerAsync(MovementController movementController)
        {
            try
            {
                // Set AtPositionWindow ??

                // Set PositioningAttemps
                await movementController.WriteRegisterAsync(MovementController.Register.PositioningAttempts, Properties.MovControllerSettings.Default.PositioningAttempts);

                // Set StopOnStall ??

                // Set MotorComAttempts.
                await movementController.WriteRegisterAsync(MovementController.Register.MotorCommunicationAttempts, Properties.MovControllerSettings.Default.MotorBusCommunicationAttempts);

                // Clear initialization needed bit.
                await movementController.WriteRegisterAsync(MovementController.Register.Warnings, ~(byte)MovementController.Warnings.InitializationNeeded);
            }
            catch (Exception ex) when (ex is TimeoutException || ex is UnauthorizedAccessException)
            {
                // Show movement controller could not be connected
                return false;
            }
            return true;
        }

        async Task<bool> configureMotorAsync(Motor motor)
        {
            try
            {
                // CurrentScale
                await motor.WriteRegisterAsync(Motor.Register.CurrentScale, Properties.MotorSettings.Default.MotorCurrentScale);
                await motor.StoreRegisterAsync(Motor.Register.CurrentScale, Properties.MotorSettings.Default.MotorCurrentScale);

                // StandbyCurrent
                await motor.WriteRegisterAsync(Motor.Register.StandbyCurrent, Properties.MotorSettings.Default.MotorStandbyCurrent);
                await motor.StoreRegisterAsync(Motor.Register.StandbyCurrent, Properties.MotorSettings.Default.MotorStandbyCurrent);

                // RunCurrent
                await motor.WriteRegisterAsync(Motor.Register.RunCurrent, Properties.MotorSettings.Default.ShapingCurrent);
                await motor.StoreRegisterAsync(Motor.Register.RunCurrent, Properties.MotorSettings.Default.ShapingCurrent);

                // Mode
                await motor.WriteRegisterAsync(Motor.Register.Mode, (int)Motor.Mode.Passive);
                await motor.StoreRegisterAsync(Motor.Register.Mode, (int)Motor.Mode.Positioning);

                // Velocity
                await motor.WriteRegisterAsync(Motor.Register.Velocity, Properties.MotorSettings.Default.ShapingMaxSpeed);
                await motor.StoreRegisterAsync(Motor.Register.Velocity, Properties.MotorSettings.Default.ShapingMaxSpeed);

                // Acceleration
                await motor.WriteRegisterAsync(Motor.Register.Acceleration, (int)Properties.MotorSettings.Default.ShapingAcceleration);
                await motor.StoreRegisterAsync(Motor.Register.Acceleration, (int)Properties.MotorSettings.Default.ShapingAcceleration);

                // StandbyDelay
                await motor.WriteRegisterAsync(Motor.Register.StandbyDelay, Properties.MotorSettings.Default.MotorStandbyDelay);
                await motor.StoreRegisterAsync(Motor.Register.StandbyDelay, Properties.MotorSettings.Default.MotorStandbyDelay);

                // MaxFollowError
                await motor.WriteRegisterAsync(Motor.Register.MaxFollowError, (int)Properties.MotorSettings.Default.ShapingMaxFollowError);
                await motor.StoreRegisterAsync(Motor.Register.MaxFollowError, (int)Properties.MotorSettings.Default.ShapingMaxFollowError);

                // FreeWheelOnError
                await motor.WriteRegisterAsync(Motor.Register.MaxFollowError, Properties.MotorSettings.Default.MotorFreeWheelModeOnError ? 1 : 0);
                await motor.StoreRegisterAsync(Motor.Register.MaxFollowError, Properties.MotorSettings.Default.MotorFreeWheelModeOnError ? 1 : 0);

                // Clear initialization needed bit
                await motor.WriteRegisterAsync(Motor.Register.Warnings, ~(byte)Motor.Warnings.InitializationNeeded);

            }
            catch (Exception ex) when (ex is TimeoutException || ex is UnauthorizedAccessException)
            {
                return false;
            }
            return true;
        }

        public async Task idleMonitor(CancellationToken ct)
        {
            while(true)
            {

                // Idle monitoring stuff
                // Start with movement controller:
                // Check if the safety stop is engaged
                // Check status:
                // - If errors check errors
                // - If warning check warnings
                // - etc
                // Check motors:
                // Check status
                // - If errors check errros
                // - If warnings, check warnings

                int result = 0;
                int resultStatus = 0;
                try
                {
                    resultStatus = await mainForm.movementController.ReadRegisterAsync(MovementController.Register.Status);
                    if (!MovementControllerResponding)
                    {
                        MovementControllerResponding = true;
                        // The movement controller is responding again.
                            // Check if restarted
                                // If restarted setup again
                            // If communication lost check configuration
                        // Check for idle: if not idle big problems...
                    }

                    if (((MovementController.Status)resultStatus).HasFlag(MovementController.Status.Warnings) || EmergencyStopEngaged)
                    {
                        result = await mainForm.movementController.ReadRegisterAsync(MovementController.Register.Warnings);
                        // Initialization needed
                        if (((MovementController.Warnings)result).HasFlag(MovementController.Warnings.InitializationNeeded))
                        {
                            //Configure movement controller again
                            await configureMovementControllerAsync(mainForm.movementController);
                        }
                        
                        // Emergency stop activated
                        if (((MovementController.Warnings)result).HasFlag(MovementController.Warnings.EmergencyStopActivated))
                        {
                            EmergencyStopEngaged = true;
                        }
                        else EmergencyStopEngaged = false;

                    }

                    // Poll motor drive power
                    if (await mainForm.movementController.ReadRegisterAsync(MovementController.Register.MotorDrivePowerOn) == 1)
                    {
                        MotorDrivePowerOn = true;
                    }
                    else
                    {
                        MotorDrivePowerOn = false;
                    }


                }
                catch(TimeoutException)
                {
                    // Switch off drive power
                    // Update event log (Lost connection with movementController
                    MovementControllerResponding = false;
                }

                bool allMotorsInitialized = true;
          
                foreach(Motor motor in mainForm.motors)
                {
                    try
                    {
                        resultStatus = await motor.ReadRegisterAsync(Motor.Register.Status);
                        if(MotorHasError(motor, MotorError.NotResponding))
                        {
                            RemoveMotorError(motor, MotorError.NotResponding);
                        }
                        // Check for errors
                        if (((Motor.Status)resultStatus).HasFlag(Motor.Status.Errors))
                        {
                            result = await motor.ReadRegisterAsync(Motor.Register.Errors);

                        }
                        // Check for warnings
                        if (((Motor.Status)resultStatus).HasFlag(Motor.Status.Warnings))
                        {
                            result = await motor.ReadRegisterAsync(Motor.Register.Warnings);

                            // Initialization needed
                            if (((Motor.Warnings)result).HasFlag(Motor.Warnings.InitializationNeeded))
                            {
                                allMotorsInitialized = false;                             
                                //await configureMotorAsync(motor);
                            }

                            // Calibration needed
                            if (((Motor.Warnings)result).HasFlag(Motor.Warnings.PositionCalibrationNeeded))
                            {
                                HomeCalibrationNeeded = true;
                            }

                            // Low accuracy
                            if (((Motor.Warnings)result).HasFlag(Motor.Warnings.EncoderAccuracyReduced))
                            {
                                // Notify that one or more needs works with low accuracy
                                // TODO:
                                    // Add property lowAccuracy
                                    // Add trace for eventlog
                            }

                            // Low Voltage
                            if (((Motor.Warnings)result).HasFlag(Motor.Warnings.LowMotorVoltageHasOccurred))
                            {
                                if (((Motor.Errors)(await motor.ReadRegisterAsync(Motor.Register.Errors))).HasFlag(Motor.Errors.LowMotorVoltage))
                                {
                                    if (!EmergencyStopEngaged && MotorDrivePowerOn)
                                    {
                                        AddMotorError(motor, MotorError.PowerFailure);
                                    }
                                }
                                else
                                {
                                    await motor.WriteRegisterAsync(Motor.Register.Warnings, ~(byte)Motor.Warnings.LowMotorVoltageHasOccurred);
                                    if (MotorHasError(motor, MotorError.PowerFailure))
                                    {
                                        RemoveMotorError(motor, MotorError.PowerFailure);
                                    }
                                }
                            }
                        }
                        
                    }
                    catch(TimeoutException)
                    {
                        AddMotorError(motor, MotorError.NotResponding);
                    }
                }

                if (allMotorsInitialized)
                {
                    IsInitialized = true;
                }
                else
                {
                    IsInitialized = false;
                }

                //await Task.Delay(100);
            }
        }
    }
}
