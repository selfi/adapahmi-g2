using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Threading;

using Adapa.Mould;
using Adapa.Mould.Serial;
using System.Diagnostics;

namespace AdapaHMI.Managers
{    
    public enum MotorsPosition
    {
        AtHome = 0,
        AtPosition,
        AtAlternateHome
    }

    /// <summary>
    /// gets/sets the motors state
    /// handles errors in the individual drivers
    /// </summary>
    public class MotorsStateManager : ISystemState, INotifyPropertyChanged
    {
        private static readonly TraceSource traceSource = new TraceSource("MotorsStateManagerTraceSource");
        public static TraceSource TraceSource
        {
            get
            {
                return traceSource;
            }
        }

        public SystemState State
        {
            get
            {
                return state;
            }
            private set
            {
                if (value != state)
                {
                    state = value;
                    OnPropertyChanged("State");
                }
            }
        }
        private SystemState state = SystemState.OK;

        #region Logic power state

        public SystemState LogicPowerState
        {
            get
            {
                return logicPowerState;
            }
            private set
            {
                if (value != logicPowerState)
                {
                    logicPowerState = value;
                    OnPropertyChanged("LogicPowerState");
                    UpdateRespondingState();
                    UpdateState();
                }
            }
        }
        private SystemState logicPowerState = SystemState.OK;

        #endregion

        #region Drive power state

        public SystemState DrivePowerState
        {
            get
            {
                return drivePowerState;
            }
            private set
            {
                if (value != drivePowerState)
                {
                    drivePowerState = value;
                    OnPropertyChanged("DrivePowerState");
                    UpdateDriveVoltageState();
                    UpdateState();
                }
            }
        }
        private SystemState drivePowerState = SystemState.OK;

        #endregion

        #region Responding state

        public SystemState MotorsRespondingState
        {
            get
            {
                return motorsRespondingState;
            }
            private set
            {
                if (value != motorsRespondingState)
                {
                    motorsRespondingState = value;
                    OnPropertyChanged("MotorsRespondingState");
                    UpdateErrorAndWarningStates();
                    UpdateState();
                }
            }
        }
        private SystemState motorsRespondingState = SystemState.OK;

        public ReadOnlyCollection<ushort> MotorsNotResponding
        {
            get
            {
                lock (motorsNotRespondingLock)
                {
                    return Array.AsReadOnly(motorsNotResponding.ToArray());
                }
            }
        }
        private SortedSet<ushort> motorsNotResponding = new SortedSet<ushort>();
        private object motorsNotRespondingLock = new object();

        #endregion

        #region Positions

        public MotorsPosition MotorsPosition
        {
            get
            {
                return motorsPosition;
            }
            private set
            {
                if (value != motorsPosition)
                {
                    motorsPosition = value;
                    OnPropertyChanged("MotorsPosition");
                }
            }
        }
        private MotorsPosition motorsPosition;

        public ReadOnlyCollection<int> MotorsPositions
        {
            get
            {
                lock (motorsPositionsLock)
                {
                    return Array.AsReadOnly(motorsPositions.ToArray());
                }
            }
        }
        private List<int> motorsPositions = new List<int>();
        private object motorsPositionsLock = new object();

        #endregion

        #region Positions calibration state

        public SystemState MotorsPositionCalibrationState
        {
            get
            {
                return motorsPositionCalibrationState;
            }
            private set
            {
                if (value != motorsPositionCalibrationState)
                {
                    motorsPositionCalibrationState = value;
                    OnPropertyChanged("MotorsPositionCalibrationState");
                    UpdateState();
                }
            }
        }
        private SystemState motorsPositionCalibrationState = SystemState.OK;

        public ReadOnlyCollection<ushort> MotorsPositionCalibrationNeeded
        {
            get
            {
                lock (motorsPositionCalibrationNeededLock)
                {
                    return Array.AsReadOnly(motorsPositionCalibrationNeeded.ToArray());
                }
            }
        }
        private SortedSet<ushort> motorsPositionCalibrationNeeded = new SortedSet<ushort>();
        private object motorsPositionCalibrationNeededLock = new object();

        #endregion

        #region Encoder alignment state

        public SystemState MotorsEncoderAlignmentState
        {
            get
            {
                return motorsEncoderAlignmentState;
            }
            private set
            {
                if (value != motorsEncoderAlignmentState)
                {
                    motorsEncoderAlignmentState = value;
                    OnPropertyChanged("MotorsEncoderAlignmentState");
                    UpdateState();
                }
            }
        }
        private SystemState motorsEncoderAlignmentState = SystemState.OK;

        public ReadOnlyCollection<ushort> MotorsEncoderAccuracyReduced
        {
            get
            {
                lock (motorsEncoderAccuracyReducedLock)
                {
                    return Array.AsReadOnly(motorsEncoderAccuracyReduced.ToArray());
                }
            }
        }
        private SortedSet<ushort> motorsEncoderAccuracyReduced = new SortedSet<ushort>();
        private object motorsEncoderAccuracyReducedLock = new object();

        public ReadOnlyCollection<ushort> MotorsEncoderMisaligned
        {
            get
            {
                lock (motorsEncoderMisalignedLock)
                {
                    return Array.AsReadOnly(motorsEncoderMisaligned.ToArray());
                }
            }
        }
        private SortedSet<ushort> motorsEncoderMisaligned = new SortedSet<ushort>();
        private object motorsEncoderMisalignedLock = new object();

        #endregion

        #region Drive voltage state

        public SystemState MotorsDriveVoltageState
        {
            get
            {
                return motorsDriveVoltageState;
            }
            private set
            {
                if (value != motorsDriveVoltageState)
                {
                    motorsDriveVoltageState = value;
                    OnPropertyChanged("MotorsDriveVoltageState");
                    UpdateState();
                }
            }
        }
        private SystemState motorsDriveVoltageState = SystemState.OK;

        public ReadOnlyCollection<ushort> MotorsLowDriveVoltage
        {
            get
            {
                lock (motorsLowDriveVoltageLock)
                {
                    return Array.AsReadOnly(motorsLowDriveVoltage.ToArray());
                }
            }
        }
        private SortedSet<ushort> motorsLowDriveVoltage = new SortedSet<ushort>();
        private object motorsLowDriveVoltageLock = new object();

        #endregion

        #region Driver temperature state

        public SystemState MotorsDriverTemperatureState
        {
            get
            {
                return motorsDriverTemperatureState;
            }
            private set
            {
                if (value != motorsDriverTemperatureState)
                {
                    motorsDriverTemperatureState = value;
                    OnPropertyChanged("MotorsDriverTemperatureState");
                    UpdateState();
                }
            }
        }
        private SystemState motorsDriverTemperatureState = SystemState.OK;

        public ReadOnlyCollection<ushort> MotorsDriverOverTemperature
        {
            get
            {
                lock (motorsDriverOverTemperatureLock)
                {
                    return Array.AsReadOnly(motorsDriverOverTemperature.ToArray());
                }
            }
        }
        private SortedSet<ushort> motorsDriverOverTemperature = new SortedSet<ushort>();
        private object motorsDriverOverTemperatureLock = new object();

        #endregion

        #region Driver current state

        public SystemState MotorsDriverCurrentState
        {
            get
            {
                return motorsDriverCurrentState;
            }
            private set
            {
                if (value != motorsDriverCurrentState)
                {
                    motorsDriverCurrentState = value;
                    OnPropertyChanged("MotorsDriverCurrentState");
                    UpdateState();
                }
            }
        }
        private SystemState motorsDriverCurrentState = SystemState.OK;

        public ReadOnlyCollection<ushort> MotorsDriverOverCurrent
        {
            get
            {
                lock (motorsDriverOverCurrentLock)
                {
                    return Array.AsReadOnly(motorsDriverOverCurrent.ToArray());
                }
            }
        }
        private SortedSet<ushort> motorsDriverOverCurrent = new SortedSet<ushort>();
        private object motorsDriverOverCurrentLock = new object();

        #endregion

        #region Pre-driver state

        public SystemState MotorsPreDriverState
        {
            get
            {
                return motorsPreDriverState;
            }
            private set
            {
                if (value != motorsPreDriverState)
                {
                    motorsPreDriverState = value;
                    OnPropertyChanged("MotorsPreDriverState");
                    UpdateState();
                }
            }
        }
        private SystemState motorsPreDriverState = SystemState.OK;

        public ReadOnlyCollection<ushort> MotorsPreDriverFault
        {
            get
            {
                lock (motorsPreDriverFaultLock)
                {
                    return Array.AsReadOnly(motorsPreDriverFault.ToArray());
                }
            }
        }
        private SortedSet<ushort> motorsPreDriverFault = new SortedSet<ushort>();
        private object motorsPreDriverFaultLock = new object();

        #endregion

        private Motor[] motors;
        private MovementControllerStateManager movementControllerStateManager;
        private PositionsManager positionsManager;
        private byte motorsStandbyCurrent;
        private TimeSpan motorStandbyCurrentRampUpStepPeriod;
        private int motorStandbyCurrentRampUpSteps;
        private Bus motorBus;

        public async Task ClearPreDriverFaultErrorsAsync()
        {
            // Pause background update
            await Motor.PauseBackgroundUpdateAsync();
            try
            {
                // Clear error on all motors that have the error
                ReadOnlyCollection<ushort> motorAddresses = MotorsPreDriverFault;
                foreach (ushort motorAddress in motorAddresses)
                {
                    int motorIndex = Array.FindIndex(motors, (m) => m.Address == motorAddress);
                    Debug.Assert(motorIndex != -1);
                    if (motorIndex == -1) throw new InvalidOperationException();
                    if (!motors[motorIndex].IsResponding) throw new TimeoutException();
                    await motors[motorIndex].ClearErrors(MotorErrors.DriverFault);
                }
            }
            finally
            {
                // Resume background update
                Motor.StartBackgroundUpdate();
            }
        }

        public async Task ClearDriverOverCurrentErrorsAsync()
        {
            // Pause background update
            await Motor.PauseBackgroundUpdateAsync();
            try
            {
                // Clear error on all motors that have the error
                ReadOnlyCollection<ushort> motorAddresses = MotorsDriverOverCurrent;
                foreach (ushort motorAddress in motorAddresses)
                {
                    int motorIndex = Array.FindIndex(motors, (m) => m.Address == motorAddress);
                    Debug.Assert(motorIndex != -1);
                    if (motorIndex == -1) throw new InvalidOperationException();
                    if (!motors[motorIndex].IsResponding) throw new TimeoutException();
                    await motors[motorIndex].ClearErrors(MotorErrors.DriverOverCurrent);
                }
            }
            finally
            {
                // Resume background update
                Motor.StartBackgroundUpdate();
            }
        }

        public MotorsStateManager(Bus motorBus, Motor[] motors, MovementControllerStateManager movementControllerStateManager, PositionsManager positionsManager, byte motorsStandbyCurrent, TimeSpan motorStandbyCurrentRampUpStepPeriod, int motorStandbyCurrentRampUpSteps)
        {
            this.motorBus = motorBus;
            this.motors = motors;
            this.movementControllerStateManager = movementControllerStateManager;
            this.positionsManager = positionsManager;
            this.motorsStandbyCurrent = motorsStandbyCurrent;
            this.motorStandbyCurrentRampUpStepPeriod = motorStandbyCurrentRampUpStepPeriod;
            this.motorStandbyCurrentRampUpSteps = motorStandbyCurrentRampUpSteps;
            motorsPositions = movementControllerStateManager.HomePosition.ToList();//Enumerable.Repeat(0, motors.Count()).ToList();
            motorsPosition = MotorsPosition.AtHome;
        }

        public async Task Initialize()
        {
            foreach (Motor motor in motors)
            {
                await HandleNotResponding(motor);

                UpdatePosition(motor);

                await HandleEncoderAccuracyReduced(motor);
                await HandleEncoderMisalignment(motor);
                HandlePositionCalibrationNeeded(motor);

                await HandleDriverOverTemperature(motor);
                await HandlePreDriverFault(motor);
                //await HandleDriverOverCurrent(motor); // Don't do this as this will start communicating with the motor
                await HandleLowDriveVoltage(motor);
            }
            UpdatePowerStates(movementControllerStateManager);

            movementControllerStateManager.PropertyChanged += MovementControllerStateManager_PropertyChanged;
            foreach (Motor motor in motors)
            {
                motor.PropertyChanged += Motor_PropertyChanged;
                motor.Updated += Motor_Updated;
            }
        }

        private void MovementControllerStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "MotorLogicPowerState":
                case "MotorDrivePowerState":
                case "EmergencyStopState":
                    UpdatePowerStates(sender as MovementControllerStateManager);
                    break;
            }   
        }
        private async Task Motor_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            Motor motor = sender as Motor;
            switch (e.PropertyName)
            {
                case "IsResponding":
                    await HandleNotResponding(motor);
                    break;
                case "Position":
                    UpdatePosition(motor);
                    break;
                case "Errors":
                    await HandlePreDriverFault(motor);
                    break;
                case "Warnings":
                    HandlePositionCalibrationNeeded(motor);
                    break;
            }
        }
        private async Task Motor_Updated(object sender, EventArgs e)
        {
            Motor motor = sender as Motor;

            await HandleInitializationNeeded(motor);
            await HandleEncoderAccuracyReduced(motor);
            await HandleEncoderMisalignment(motor);

            await HandleDriverOverTemperature(motor);
            await HandleDriverOverCurrent(motor); // Must come before low drive voltage handler
            await HandleLowDriveVoltage(motor);
        }

        #region Event handler functions

        // Not responding
        private async Task HandleNotResponding(Motor motor)
        {
            if (!motor.IsResponding)
            {
                if (AddAddressToList(motorsNotResponding, motorsNotRespondingLock, motor.Address))
                {
                    TraceSource.TraceEvent(TraceEventType.Error, 0, "Motor with address " + motor.Address + " stopped responding.");
                    OnPropertyChanged("MotorsNotResponding");
                    UpdateRespondingState();
                }
            }
            else
            {
                if (RemoveAddressFromList(motorsNotResponding, motorsNotRespondingLock, motor.Address))
                {
                    TraceSource.TraceEvent(TraceEventType.Information, 0, "Motor with address " + motor.Address + " started responding.");
                    OnPropertyChanged("MotorsNotResponding");
                    UpdateRespondingState();

                    if (!motor.IsResponding) return;
                    try
                    {
                        await motor.WriteRegisterAsync(MotorRegister.StandbyCurrent, motorsStandbyCurrent);
                        MotorErrors errors = (MotorErrors)await motor.ReadRegisterAsync(MotorRegister.Errors);
                        if (!errors.HasFlag(MotorErrors.DriverFault) &&
                            !errors.HasFlag(MotorErrors.DriverOverCurrent) &&
                            !errors.HasFlag(MotorErrors.DriverOverTemperature) &&
                            !errors.HasFlag(MotorErrors.LowMotorVoltage))
                        {
                            try
                            {
                                await motor.WriteRegisterAsync(MotorRegister.Mode, (int)MotorMode.Passive);
                            }
                            catch (CommandUnavailableException)
                            {
                            }
                        }
                    }
                    catch (TimeoutException)
                    {
                    }
                    if (ListCount(motorsNotResponding, motorsNotRespondingLock) == 0)
                    {
                        await positionsManager.SynchronizeAllPositions();
                    }
                    else
                    {
                        await positionsManager.SynchronizePosition(motor);
                    }
                }
            }
        }

        // Position
        private void UpdatePosition(Motor motor)
        {
            int index = Array.FindIndex(motors, (m) => m.Address == motor.Address);
            if (index != -1)
            {
                int motorPosition;
                lock (motorsPositionsLock)
                {
                    motorPosition = motorsPositions[index];
                }

                if (motorPosition != motor.Position)
                {
                    lock (motorsPositionsLock)
                    {
                        motorsPositions[index] = motor.Position;
                    }

                    OnPropertyChanged("MotorsPositions");

                    if (MotorsPosition == MotorsPosition.AtHome || MotorsPosition == MotorsPosition.AtAlternateHome)
                    {
                        //if the motors are not at zero, but not because the home position has been changed
                        if (motor.Position != 0 && movementControllerStateManager.IsDefaultHomePosition)
                        {
                            MotorsPosition = MotorsPosition.AtPosition;//then I'm at position
                        }
                        else
                        {
                            MotorsPosition = MotorsPosition.AtPosition;
                            //the default home position has changed
                            if ((motor.Position == movementControllerStateManager.HomePosition[index]))//if the current motor position corresponds to the house position
                            {
                                if (!movementControllerStateManager.IsDefaultHomePosition)//and the alternate home flag is set
                                {//in the rare case position==alternateHome in need to check which of the two is the correct state
                                    bool allAtAlternate;
                                    lock (motorsPositionsLock)
                                    {
                                        allAtAlternate = motorsPositions.All((position) => position == movementControllerStateManager.HomePosition[index]);//no matter the index, should be all the same
                                    }
                                    if (allAtAlternate)
                                    {
                                        MotorsPosition = MotorsPosition.AtAlternateHome;//then I'm at alternate home
                                    }
                                }                                
                            }                            
                        }
                    }
                    else
                    {
                        if (motor.Position == 0)
                        {
                            bool allAtZero;
                            lock (motorsPositionsLock)
                            {
                                allAtZero = motorsPositions.All((position) => position == 0);
                            }
                            if (allAtZero)
                            {
                                MotorsPosition = MotorsPosition.AtHome;
                            }
                        }
                        if ((motor.Position == movementControllerStateManager.HomePosition[index]))//if the current motor position corresponds to the house position
                        {
                            if (!movementControllerStateManager.IsDefaultHomePosition) //and the alternate home flag is set
                            {
                                bool allAtAlternate;
                                lock (motorsPositionsLock)
                                {
                                    allAtAlternate = motorsPositions.All((position) => position == movementControllerStateManager.HomePosition[index]);
                                }
                                if (allAtAlternate)
                                {
                                    MotorsPosition = MotorsPosition.AtAlternateHome;//then I'm at alternate home
                                }
                            }
                        }
                    }
                }
            }
        }

        // Initialization needed
        private async Task HandleInitializationNeeded(Motor motor)
        {
            if (motor.Warnings.HasFlag(MotorWarnings.InitializationNeeded))
            {
                TraceSource.TraceEvent(TraceEventType.Error, 0, "Motor with address " + motor.Address + " restarted.");
                await positionsManager.SynchronizePosition(motor);
            }
        }
        // Encoder accuracy reduced
        private async Task HandleEncoderAccuracyReduced(Motor motor)
        {
            // Adding to list
            if (motor.Warnings.HasFlag(MotorWarnings.EncoderAccuracyReduced) || motor.Warnings.HasFlag(MotorWarnings.EncoderAccuracyReducedHasOccurred))
            {
                if (AddAddressToList(motorsEncoderAccuracyReduced, motorsEncoderAccuracyReducedLock, motor.Address))
                {
                    TraceSource.TraceEvent(TraceEventType.Warning, 0, "Encoder accuracy of motor with address " + motor.Address + " has been reduced.");
                    OnPropertyChanged("MotorsEncoderAccuracyReduced");
                    UpdateEncoderAlignmentState();
                }
            }
            // Removing from list
            if (!motor.Warnings.HasFlag(MotorWarnings.EncoderAccuracyReduced))
            {
                // This is important since it makes sure we are not clearing the warning all the time. We should not check for the warning since it will go away if the motor restarts
                if (ListContainsAddress(motorsEncoderAccuracyReduced, motorsEncoderAccuracyReducedLock, motor.Address))
                {
                    if (!motor.IsResponding) return;
                    // Clear latched warning
                    try
                    {
                        await motor.ClearWarnings(MotorWarnings.EncoderAccuracyReducedHasOccurred);
                        // Only remove error if clearing of the warning succeeded
                        if (RemoveAddressFromList(motorsEncoderAccuracyReduced, motorsEncoderAccuracyReducedLock, motor.Address))
                        {
                            TraceSource.TraceEvent(TraceEventType.Information, 0, "Encoder accuracy of motor with address " + motor.Address + " is no longer reduced.");
                            OnPropertyChanged("MotorsEncoderAccuracyReduced");
                            UpdateEncoderAlignmentState();
                        }
                    }
                    catch (TimeoutException)
                    {
                    }
                }
            }
        }
        // Encoder misalignment
        private async Task HandleEncoderMisalignment(Motor motor)
        {
            // Adding to list
            if (motor.Errors.HasFlag(MotorErrors.EncoderMisalignment) || motor.Warnings.HasFlag(MotorWarnings.EncoderMisalignmentHasOccurred))
            {
                if (AddAddressToList(motorsEncoderMisaligned, motorsEncoderMisalignedLock, motor.Address))
                {
                    TraceSource.TraceEvent(TraceEventType.Error, 0, "Encoder of motor with address " + motor.Address + " has become misaligned.");
                    OnPropertyChanged("MotorsEncoderMisaligned");
                    UpdateEncoderAlignmentState();
                }
            }
            // Removing from list
            if (!motor.Errors.HasFlag(MotorErrors.EncoderMisalignment))
            {
                if (ListContainsAddress(motorsEncoderMisaligned, motorsEncoderMisalignedLock, motor.Address))
                {
                    if (await positionsManager.SynchronizePosition(motor))
                    {
                        try
                        {
                            await motor.ClearWarnings(MotorWarnings.EncoderMisalignmentHasOccurred);
                            // Only remove warning after synchronization and clearing of warning
                            if (RemoveAddressFromList(motorsEncoderMisaligned, motorsEncoderMisalignedLock, motor.Address))
                            {
                                TraceSource.TraceEvent(TraceEventType.Information, 0, "Encoder of motor with address " + motor.Address + " is no longer misaligned.");
                                OnPropertyChanged("MotorsEncoderMisaligned");
                                UpdateEncoderAlignmentState();
                            }
                        }
                        catch (TimeoutException)
                        {
                        }
                    }  
                }
            }
        }
        // Position calibration needed
        private void HandlePositionCalibrationNeeded(Motor motor)
        {
            if (motor.Warnings.HasFlag(MotorWarnings.PositionCalibrationNeeded))
            {
                if (AddAddressToList(motorsPositionCalibrationNeeded, motorsPositionCalibrationNeededLock, motor.Address))
                {
                    OnPropertyChanged("MotorsPositionCalibrationNeeded");
                    UpdatePositionCalibrationState();
                }
            }
            else
            {
                if (RemoveAddressFromList(motorsPositionCalibrationNeeded, motorsPositionCalibrationNeededLock, motor.Address))
                {
                    OnPropertyChanged("MotorsPositionCalibrationNeeded");
                    UpdatePositionCalibrationState();
                }
            }
        }

        // Driver over temperature
        private async Task HandleDriverOverTemperature(Motor motor)
        {
            // Adding to list
            if (motor.Errors.HasFlag(MotorErrors.DriverOverTemperature) || motor.Warnings.HasFlag(MotorWarnings.DriverOverTemperatureHasOccurred))
            {
                if (AddAddressToList(motorsDriverOverTemperature, motorsDriverOverTemperatureLock, motor.Address))
                {
                    TraceSource.TraceEvent(TraceEventType.Error, 0, "Motor with address " + motor.Address + " has experienced a driver over temperature error.");
                    OnPropertyChanged("MotorsDriverOverTemperature");
                    UpdateDriverTemperatureState();
                }
            }
            // Removing from list
            if (!motor.Errors.HasFlag(MotorErrors.DriverOverTemperature))
            {
                if (ListContainsAddress(motorsDriverOverTemperature, motorsDriverOverTemperatureLock, motor.Address))
                {
                    if (!motor.IsResponding) return;
                    try
                    {
                        await motor.ClearWarnings(MotorWarnings.DriverOverTemperatureHasOccurred);
                        // Only remove from list after clearing warning
                        if (RemoveAddressFromList(motorsDriverOverTemperature, motorsDriverOverTemperatureLock, motor.Address))
                        {
                            TraceSource.TraceEvent(TraceEventType.Information, 0, "Driver over temperature error has cleared from motor with address " + motor.Address + ".");
                            OnPropertyChanged("MotorsDriverOverTemperature");
                            UpdateDriverTemperatureState();

                            // Ramp up current if all driver errors from all motors have cleared and all motors are responding
                            if (ListCount(motorsNotResponding, motorsNotRespondingLock) == 0 &&
                                ListCount(motorsDriverOverTemperature, motorsDriverOverTemperatureLock) == 0 &&
                                ListCount(motorsPreDriverFault, motorsPreDriverFaultLock) == 0 &&
                                ListCount(motorsDriverOverCurrent, motorsDriverOverCurrentLock) == 0 &&
                                ListCount(motorsLowDriveVoltage, motorsLowDriveVoltageLock) == 0)
                            {
                                await RampUpStandbyCurrent();
                            }
                        }
                    }
                    catch (TimeoutException)
                    {
                    }
                }
            }
        }
        // Driver fault
        private async Task HandlePreDriverFault(Motor motor)
        {
            // Adding to list
            if (motor.Errors.HasFlag(MotorErrors.DriverFault))
            {
                if (AddAddressToList(motorsPreDriverFault, motorsPreDriverFaultLock, motor.Address))
                {
                    TraceSource.TraceEvent(TraceEventType.Error, 0, "Motor with address " + motor.Address + " has experienced a pre-driver fault.");
                    OnPropertyChanged("MotorsPreDriverFault");
                    UpdatePreDriverState();
                }
            }
            // Removing from list
            else
            {
                if (RemoveAddressFromList(motorsPreDriverFault, motorsPreDriverFaultLock, motor.Address))
                {
                    TraceSource.TraceEvent(TraceEventType.Information, 0, "Pre-driver fault has cleared from motor with address " + motor.Address + ".");
                    OnPropertyChanged("MotorsPreDriverFault");
                    UpdatePreDriverState();

                    // Ramp up current if all driver errors from all motors have cleared and all motors are responding
                    if (ListCount(motorsNotResponding, motorsNotRespondingLock) == 0 &&
                        ListCount(motorsDriverOverTemperature, motorsDriverOverTemperatureLock) == 0 &&
                        ListCount(motorsPreDriverFault, motorsPreDriverFaultLock) == 0 &&
                        ListCount(motorsDriverOverCurrent, motorsDriverOverCurrentLock) == 0 &&
                        ListCount(motorsLowDriveVoltage, motorsLowDriveVoltageLock) == 0)
                    {
                        await RampUpStandbyCurrent();
                    }
                }
            }
        }
        // Driver over current
        private async Task HandleDriverOverCurrent(Motor motor)
        {
            if (motor.Errors.HasFlag(MotorErrors.DriverOverCurrent))
            {
                // If list doesn't already contain the error
                if (!ListContainsAddress(motorsDriverOverCurrent, motorsDriverOverCurrentLock, motor.Address))
                {
                    if (motor.Errors.HasFlag(MotorErrors.LowMotorVoltage) || motor.Warnings.HasFlag(MotorWarnings.LowMotorVoltageHasOccurred))
                    {
                        if (!motor.IsResponding) return;
                        try
                        {
                            TraceSource.TraceEvent(TraceEventType.Information, 0, "A driver over current error due to drive power loss has been cleared from motor with address " + motor.Address + ".");
                            await motor.ClearErrors(MotorErrors.DriverOverCurrent);
                        }
                        catch (TimeoutException)
                        {
                        }
                    }
                    else
                    {
                        if (AddAddressToList(motorsDriverOverCurrent, motorsDriverOverCurrentLock, motor.Address))
                        {
                            TraceSource.TraceEvent(TraceEventType.Error, 0, "Motor with address " + motor.Address + " has experienced a driver over current error.");
                            OnPropertyChanged("MotorsDriverOverCurrent");
                            UpdateDriverCurrentState();
                        }
                    }
                }
            }
            else
            {
                if (RemoveAddressFromList(motorsDriverOverCurrent, motorsDriverOverCurrentLock, motor.Address))
                {
                    TraceSource.TraceEvent(TraceEventType.Information, 0, "Driver over current error has cleared from motor with address " + motor.Address + ".");
                    OnPropertyChanged("MotorsDriverOverCurrent");
                    UpdateDriverCurrentState();

                    // Ramp up current if all driver errors from all motors have cleared and all motors are responding
                    if (ListCount(motorsNotResponding, motorsNotRespondingLock) == 0 &&
                        ListCount(motorsDriverOverTemperature, motorsDriverOverTemperatureLock) == 0 &&
                        ListCount(motorsPreDriverFault, motorsPreDriverFaultLock) == 0 &&
                        ListCount(motorsDriverOverCurrent, motorsDriverOverCurrentLock) == 0 &&
                        ListCount(motorsLowDriveVoltage, motorsLowDriveVoltageLock) == 0)
                    {
                        await RampUpStandbyCurrent();
                    }
                }
            }
        }
        // Low drive voltage
        private async Task HandleLowDriveVoltage(Motor motor)
        {
            // Adding error
            if (motor.Errors.HasFlag(MotorErrors.LowMotorVoltage) || motor.Warnings.HasFlag(MotorWarnings.LowMotorVoltageHasOccurred))
            {
                if (AddAddressToList(motorsLowDriveVoltage, motorsLowDriveVoltageLock, motor.Address))
                {
                    OnPropertyChanged("MotorsLowDriveVoltage");
                    UpdateDriveVoltageState();
                }
            }
            // Removing error
            if (!motor.Errors.HasFlag(MotorErrors.LowMotorVoltage))
            {
                if (ListContainsAddress(motorsLowDriveVoltage, motorsLowDriveVoltageLock, motor.Address))
                {
                    if (!motor.IsResponding) return;
                    // Clear warning 
                    try
                    {
                        await motor.ClearWarnings(MotorWarnings.LowMotorVoltageHasOccurred);
                        // Only remove from list after clearing warning
                        if (RemoveAddressFromList(motorsLowDriveVoltage, motorsLowDriveVoltageLock, motor.Address))
                        {
                            OnPropertyChanged("MotorsLowDriveVoltage");
                            UpdateDriveVoltageState();

                            // Ramp up current if all driver errors from all motors have cleared and all motors are responding
                            if (ListCount(motorsNotResponding, motorsNotRespondingLock) == 0 &&
                                ListCount(motorsDriverOverTemperature, motorsDriverOverTemperatureLock) == 0 &&
                                ListCount(motorsPreDriverFault, motorsPreDriverFaultLock) == 0 &&
                                ListCount(motorsDriverOverCurrent, motorsDriverOverCurrentLock) == 0 &&
                                ListCount(motorsLowDriveVoltage, motorsLowDriveVoltageLock) == 0)
                            {
                                await RampUpStandbyCurrent();
                            }
                        }
                    }
                    catch (TimeoutException)
                    {
                    }
                }
            }
        }

        #endregion

        #region Standby current ramp up

        private async Task<bool> RampUpStandbyCurrent()
        {
            bool success = true;

            // Write smallest possible standby current to motor and put them into passive mode
            for (int i = 0; i < motors.Length; i++)
            {
                if (!motors[i].IsResponding)
                {
                    success = false;
                    continue;
                }
                try
                {
                    await motors[i].WriteRegisterAsync(MotorRegister.StandbyCurrent, 1);
                    await motors[i].WriteRegisterAsync(MotorRegister.Mode, (int)MotorMode.Passive);
                }
                catch (CommandUnavailableException)
                {
                    success = false;
                }
                catch (TimeoutException)
                {
                    success = false;
                }
            }

            // Ramp up current
            Stopwatch stepTimer = new Stopwatch();
            for (int stepIterator = 0; stepIterator < motorStandbyCurrentRampUpSteps; stepIterator++)
            {
                byte stepCurrent = (byte)Math.Round(((stepIterator + 1) * ((double)motorsStandbyCurrent - 1)) / motorStandbyCurrentRampUpSteps + 1);
                stepTimer.Restart();
                try
                {
                    await Motor.BroadcastWriteRegisterAsync(motorBus, Device.BroadcastAddress, MotorRegister.StandbyCurrent, stepCurrent);
                }
                catch (TransmissionTimeoutException)
                {
                }
                TimeSpan elapsed = stepTimer.Elapsed;
                if (elapsed < motorStandbyCurrentRampUpStepPeriod)
                {
                    await Task.Delay(motorStandbyCurrentRampUpStepPeriod - elapsed);
                }
            }

            // Make sure correct standby current is set on all motors
            for (int i = 0; i < motors.Length; i++)
            {
                if (!motors[i].IsResponding)
                {
                    success = false;
                    continue;
                }
                try
                {
                    await motors[i].WriteRegisterAsync(MotorRegister.StandbyCurrent, motorsStandbyCurrent);
                }
                catch (TimeoutException)
                {
                    success = false;
                }
            }

            return success;
        }

        #endregion

        #region State updating

        private void UpdateState()
        {
            if (LogicPowerState == SystemState.Warning)
            {
                State = SystemState.Warning;
                return;
            }

            if (MotorsRespondingState == SystemState.Error ||
                MotorsEncoderAlignmentState == SystemState.Error ||
                MotorsDriveVoltageState == SystemState.Error ||
                MotorsDriverTemperatureState == SystemState.Error ||
                MotorsDriverCurrentState == SystemState.Error ||
                MotorsPreDriverState == SystemState.Error)
            {
                State = SystemState.Error;
            }
            else if (MotorsPositionCalibrationState == SystemState.Warning || DrivePowerState == SystemState.Warning) // Reduced encoder accuracy is not affecting for the overall state
            {
                State = SystemState.Warning;
            }
            else
            {
                State = SystemState.OK;
            }
        }

        private void UpdatePowerStates(MovementControllerStateManager movementControllerStateManager)
        {
            LogicPowerState = movementControllerStateManager.MotorLogicPowerState;
            SystemState drivePowerState = movementControllerStateManager.MotorDrivePowerState;
            SystemState emergencyStopState = movementControllerStateManager.EmergencyStopState;
            if (drivePowerState == SystemState.Unknown || emergencyStopState == SystemState.Unknown)
            {
                DrivePowerState = SystemState.Unknown;
            }
            else if (drivePowerState == SystemState.Warning || emergencyStopState == SystemState.Warning)
            {
                DrivePowerState = SystemState.Warning;
            }
            else
            {
                DrivePowerState = SystemState.OK;
            }
        }

        private void UpdateRespondingState()
        {
            if (LogicPowerState == SystemState.OK || LogicPowerState == SystemState.Unknown)
            {
                int notRespondingCount = ListCount(motorsNotResponding, motorsNotRespondingLock);
                if (notRespondingCount > 0)
                {
                    MotorsRespondingState = SystemState.Error;
                }
                else
                {
                    MotorsRespondingState = SystemState.OK;
                }
            }
            else
            {
                MotorsRespondingState = SystemState.Unknown;
            }
        }

        private void UpdateErrorAndWarningStates()
        {
            UpdatePositionCalibrationState();
            UpdateEncoderAlignmentState();
            UpdateDriveVoltageState();
            UpdateDriverTemperatureState();
            UpdateDriverCurrentState();
            UpdatePreDriverState();
        }

        private void UpdatePositionCalibrationState()
        {
            if (MotorsRespondingState != SystemState.OK)
            {
                MotorsPositionCalibrationState = SystemState.Unknown;
            }
            else
            {
                int calibrationNeededCount = ListCount(motorsPositionCalibrationNeeded, motorsPositionCalibrationNeededLock);
                if (calibrationNeededCount > 0)
                {
                    MotorsPositionCalibrationState = SystemState.Warning;
                }
                else
                {
                    MotorsPositionCalibrationState = SystemState.OK;
                }
            }
        }

        private void UpdateEncoderAlignmentState()
        {
            if (MotorsRespondingState != SystemState.OK)
            {
                MotorsEncoderAlignmentState = SystemState.Unknown;
            }
            else
            {
                int encoderAccuracyReducedCount = ListCount(motorsEncoderAccuracyReduced, motorsEncoderAccuracyReducedLock);
                int encoderMisalignedCount = ListCount(motorsEncoderMisaligned, motorsEncoderMisalignedLock);
                if (encoderMisalignedCount > 0)
                {
                    MotorsEncoderAlignmentState = SystemState.Error;
                }
                else if (encoderAccuracyReducedCount > 0)
                {
                    MotorsEncoderAlignmentState = SystemState.Warning;
                }
                else
                {
                    MotorsEncoderAlignmentState = SystemState.OK;
                }
            }
        }
        private void UpdateDriveVoltageState()
        {
            if (MotorsRespondingState != SystemState.OK || DrivePowerState == SystemState.Warning)
            {
                MotorsDriveVoltageState = SystemState.Unknown;
            }
            else
            {
                int lowDriveVoltageCount = ListCount(motorsLowDriveVoltage, motorsLowDriveVoltageLock);
                if (lowDriveVoltageCount > 0)
                {
                    MotorsDriveVoltageState = SystemState.Error;
                }
                else
                {
                    MotorsDriveVoltageState = SystemState.OK;
                }
            }
        }
        private void UpdateDriverTemperatureState()
        {
            if (MotorsRespondingState != SystemState.OK)
            {
                MotorsDriverTemperatureState = SystemState.Unknown;
            }
            else
            {
                int driverOverTemperatureCount = ListCount(motorsDriverOverTemperature, motorsDriverOverTemperatureLock);
                if (driverOverTemperatureCount > 0)
                {
                    MotorsDriverTemperatureState = SystemState.Error;
                }
                else
                {
                    MotorsDriverTemperatureState = SystemState.OK;
                }
            }
        }
        private void UpdateDriverCurrentState()
        {
            if (MotorsRespondingState != SystemState.OK)
            {
                MotorsDriverCurrentState = SystemState.Unknown;
            }
            else
            {
                int driverOverCurrentCount = ListCount(motorsDriverOverCurrent, motorsDriverOverCurrentLock);
                if (driverOverCurrentCount > 0)
                {
                    MotorsDriverCurrentState = SystemState.Error;
                }
                else
                {
                    MotorsDriverCurrentState = SystemState.OK;
                }
            }
        }
        private void UpdatePreDriverState()
        {
            if (MotorsRespondingState != SystemState.OK)
            {
                MotorsPreDriverState = SystemState.Unknown;
            }
            else
            {
                int preDriverFaultCount = ListCount(motorsPreDriverFault, motorsPreDriverFaultLock);
                if (preDriverFaultCount > 0)
                {
                    MotorsPreDriverState = SystemState.Error;
                }
                else
                {
                    MotorsPreDriverState = SystemState.OK;
                }
            }
        }

        #endregion

        #region List helper functions

        private bool ListContainsAddress(SortedSet<ushort> addressList, object listLock, ushort address)
        {
            lock (listLock)
            {
                return addressList.Contains(address);
            }
        }
        private bool RemoveAddressFromList(SortedSet<ushort> addressList, object listLock, ushort address)
        {
            lock (listLock)
            {
                return addressList.Remove(address);
            }
        }
        private bool AddAddressToList(SortedSet<ushort> addressList, object listLock, ushort address)
        {
            lock (listLock)
            {
                return addressList.Add(address);
            }
        }
        private int ListCount(SortedSet<ushort> addressList, object listLock)
        {
            lock (listLock)
            {
                return addressList.Count;
            }
        }

        #endregion

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
