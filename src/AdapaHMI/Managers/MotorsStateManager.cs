using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Collections.ObjectModel;

using Adapa.Mould;

namespace AdapaHMI.Managers
{    
    // TEMP: Change?
    public enum MotorsPosition
    {
        AtZero = 0,
        AtPosition
    }

    public class MotorsStateManager : ISystemState, INotifyPropertyChanged
    {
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
        private MotorsPosition motorsPosition = MotorsPosition.AtZero;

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

        Motor[] motors;

        public MotorsStateManager(Motor[] motors, MovementControllerStateManager movementControllerStateManager)
        {
            this.motors = motors;

            foreach (Motor motor in motors)
            {
                motorsPositions.Add(motor.Position);
                UpdateNotRespondingList(motor);
                UpdatePositionCalibrationNeededList(motor);
                UpdateErrorLists(motor);
            }
            UpdatePowerStates(movementControllerStateManager);

            movementControllerStateManager.PropertyChanged += MovementControllerStateManager_PropertyChanged;
            foreach (Motor motor in motors)
            {
                motor.PropertyChanged += Motor_PropertyChanged;
            }
        }

        private void MovementControllerStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "RespondingState":
                case "MotorLogicPowerState":
                case "MotorDrivePowerState":
                case "EmergencyStopState":
                    UpdatePowerStates(sender as MovementControllerStateManager);
                    break;
            }   
        }
        private void Motor_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            Motor motor = sender as Motor;

            switch (e.PropertyName)
            {
                case "IsResponding":
                    UpdateNotRespondingList(motor);
                    break;
                case "Position":
                    UpdatePosition(motor);
                    break;
                case "Errors":
                    UpdateErrorLists(motor);
                    break;
                case "Warnings":
                    UpdatePositionCalibrationNeededList(motor);
                    UpdateErrorLists(motor);
                    break;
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

        private void UpdateErrorLists(Motor motor)
        {
            UpdateEncoderAlignmentLists(motor);
            UpdateLowDriveVoltageList(motor);
            UpdateDriverOverTemperatureList(motor);
            UpdateDriverOverCurrentList(motor);
            UpdatePreDriverFaultList(motor);
        }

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

                    if (MotorsPosition == MotorsPosition.AtZero)
                    {
                        if (motor.Position != 0)
                        {
                            MotorsPosition = MotorsPosition.AtPosition;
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
                                MotorsPosition = MotorsPosition.AtZero;
                            }
                        }
                    }
                }
            }
        }

        #region Lists updating

        private void UpdateNotRespondingList(Motor motor)
        {
            if (UpdateMotorAddressList(motorsNotResponding, motorsNotRespondingLock, !motor.IsResponding, motor.Address))
            {
                OnPropertyChanged("MotorsNotResponding");
            }
            UpdateRespondingState();
        }

        private void UpdatePositionCalibrationNeededList(Motor motor)
        {
            if (UpdateMotorAddressList(motorsPositionCalibrationNeeded,
                motorsPositionCalibrationNeededLock,
                motor.Warnings.HasFlag(MotorWarnings.PositionCalibrationNeeded),
                motor.Address))
            {
                OnPropertyChanged("MotorsPositionCalibrationNeeded");
            }
            UpdatePositionCalibrationState();
        }

        private void UpdateEncoderAlignmentLists(Motor motor)
        {
            if (UpdateMotorAddressList(motorsEncoderAccuracyReduced, 
                motorsEncoderAccuracyReducedLock, 
                motor.Warnings.HasFlag(MotorWarnings.EncoderAccuracyReducedHasOccurred), 
                motor.Address))
            {
                OnPropertyChanged("MotorsEncoderAccuracyReduced");
            }
            if (UpdateMotorAddressList(motorsEncoderMisaligned,
                 motorsEncoderMisalignedLock,
                 motor.Warnings.HasFlag(MotorWarnings.EncoderMisalignmentHasOccurred),
                 motor.Address))
            {
                OnPropertyChanged("MotorsEncoderMisaligned");
            }
            UpdateEncoderAlignmentState();
        }
        private void UpdateLowDriveVoltageList(Motor motor)
        {
            if (UpdateMotorAddressList(motorsLowDriveVoltage,
                motorsLowDriveVoltageLock,
                motor.Warnings.HasFlag(MotorWarnings.LowMotorVoltageHasOccurred),
                motor.Address))
            {
                OnPropertyChanged("MotorsLowDriveVoltage");
            }
            UpdateDriveVoltageState();
        }
        private void UpdateDriverOverTemperatureList(Motor motor)
        {
            if (UpdateMotorAddressList(motorsDriverOverTemperature,
                motorsDriverOverTemperatureLock,
                motor.Warnings.HasFlag(MotorWarnings.DriverOverTemperatureHasOccurred),
                motor.Address))
            {
                OnPropertyChanged("MotorsDriverOverTemperature");
            }
            UpdateDriverTemperatureState();
        }
        private void UpdateDriverOverCurrentList(Motor motor)
        {
            if (UpdateMotorAddressList(motorsDriverOverCurrent,
                motorsDriverOverCurrentLock,
                motor.Warnings.HasFlag(MotorErrors.DriverOverCurrent),
                motor.Address))
            {
                OnPropertyChanged("MotorsDriverOverCurrent");
            }
            UpdateDriverCurrentState();
        }
        private void UpdatePreDriverFaultList(Motor motor)
        {
            if (UpdateMotorAddressList(motorsPreDriverFault,
                motorsPreDriverFaultLock,
                motor.Errors.HasFlag(MotorErrors.DriverFault),
                motor.Address))
            {
                OnPropertyChanged("MotorsPreDriverFault");
            }
            UpdatePreDriverState();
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
            DrivePowerState = movementControllerStateManager.MotorDrivePowerState;
        }

        private void UpdateRespondingState()
        {
            if (LogicPowerState == SystemState.OK || LogicPowerState == SystemState.Unknown)
            {
                int notRespondingCount;
                lock (motorsNotRespondingLock)
                {
                    notRespondingCount = motorsNotResponding.Count;
                }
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

        private void UpdatePositionCalibrationState()
        {
            if (MotorsRespondingState != SystemState.OK)
            {
                MotorsPositionCalibrationState = SystemState.Unknown;
            }
            else
            {
                int calibrationNeededCount;
                lock (motorsPositionCalibrationNeededLock)
                {
                    calibrationNeededCount = motorsPositionCalibrationNeeded.Count;
                }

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
                int encoderAccuracyReducedCount;
                lock (motorsEncoderAccuracyReducedLock)
                {
                    encoderAccuracyReducedCount = motorsEncoderAccuracyReduced.Count;
                }
                int encoderMisalignedCount;
                lock (motorsEncoderMisalignedLock)
                {
                    encoderMisalignedCount = motorsEncoderMisaligned.Count;
                }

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
                int lowDriveVoltageCount;
                lock (motorsLowDriveVoltageLock)
                {
                    lowDriveVoltageCount = motorsLowDriveVoltage.Count;
                }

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
                int driverOverTemperatureCount;
                lock (motorsDriverOverTemperatureLock)
                {
                    driverOverTemperatureCount = motorsDriverOverTemperature.Count;
                }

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
                int driverOverCurrentCount;
                lock (motorsDriverOverCurrentLock)
                {
                    driverOverCurrentCount = motorsDriverOverCurrent.Count;
                }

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
                int preDriverFaultCount;
                lock (motorsPreDriverFaultLock)
                {
                    preDriverFaultCount = motorsPreDriverFault.Count;
                }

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

        private bool UpdateMotorAddressList(SortedSet<ushort> addressList, object listLock, bool add, ushort address)
        {
            if (add)
            {
                bool added = false;
                lock (listLock)
                {
                    added = addressList.Add(address);
                }
                return added;
            }
            else
            {
                bool removed;
                lock (listLock)
                {
                    removed = addressList.Remove(address);
                }
                return removed;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
