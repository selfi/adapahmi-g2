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
    public class MotorsStateManager : ISystemState, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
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

        // TODO: public MouldPosition PositionState

        public SystemState MotorPositionsCalibratedState
        {
            get
            {
                return motorPositionsCalibratedState;
            }
            private set
            {
                if (value != motorPositionsCalibratedState)
                {
                    motorPositionsCalibratedState = value;
                    OnPropertyChanged("MotorsCalibratedState");
                    UpdateState();
                }
            }
        }
        private SystemState motorPositionsCalibratedState;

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
                    // TODO: Update state of everything else
                    UpdateState();
                }
            }
        }
        private SystemState motorsRespondingState;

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
        private List<ushort> motorsNotResponding = new List<ushort>();
        private object motorsNotRespondingLock = new object();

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
        private SystemState motorsEncoderAlignmentState;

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
        private List<ushort> motorsEncoderAccuracyReduced = new List<ushort>();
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
        private List<ushort> motorsEncoderMisaligned = new List<ushort>();
        private object motorsEncoderMisalignedLock = new object();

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
        private SystemState motorsDriveVoltageState;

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
        private SystemState motorsDriverTemperatureState;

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
        private SystemState motorsDriverCurrentState;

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
        private SystemState motorsPreDriverState;

        public MotorsStateManager(Motor[] motors)
        {
            // TODO: Update all state

            foreach (Motor motor in motors)
            {
                motor.PropertyChanged += Motor_PropertyChanged;
            }
        }

        private void Motor_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "IsResponding":
                    UpdateRespondingState(sender as Motor);
                    break;
                /*case "Position": // TODO: Do anything with these?
                    break;
                case "EncoderPosition":
                    break;
                case "TargetPosition":
                    break;
                case "Mode":
                    break;
                case "Status":
                    break;*/
                case "Errors":
                    UpdateErrorState(sender as Motor);
                    break;
                case "Warnings":
                    UpdateErrorState(sender as Motor);
                    break;
            }
        }

        private void UpdateState()
        {
            // TODO:
        }

        private void UpdateErrorState(Motor motor)
        {
            UpdateEncoderAlignmentState(motor);
            UpdateDriveVoltageState(motor);
            UpdateDriverTemperatureState(motor);
            UpdateDriverCurrentState(motor);
            UpdatePreDriverState(motor);
        }

        private void UpdateRespondingState(Motor motor)
        {
            if (motor.IsResponding)
            {
                bool removed;
                lock (motorsNotRespondingLock)
                {
                    removed = motorsNotResponding.Remove(motor.Address);
                }
                if (removed)
                {
                    OnPropertyChanged("NotRespondingMotors");
                }
            }
            else
            {
                bool added = false;
                lock (motorsNotRespondingLock)
                {
                    if (!motorsNotResponding.Contains(motor.Address))
                    {
                        motorsNotResponding.Add(motor.Address);
                        added = true;
                    }
                }
                if (added)
                {
                    OnPropertyChanged("NotRespondingMotors");
                }
            }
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
        private void UpdateEncoderAlignmentState(Motor motor)
        {
            // TODO

            // Add or remove accuracy reduced
            if (motor.Warnings.HasFlag(MotorWarnings.EncoderAccuracyReducedHasOccurred))
            {
                /*
                bool added = false;
                lock (motorsNotRespondingLock)
                {
                    if (!motorsNotResponding.Contains(motor.Address))
                    {
                        motorsNotResponding.Add(motor.Address);
                        added = true;
                    }
                }
                if (added)
                {
                    OnPropertyChanged("NotRespondingMotors");
                }
                */
            }
            else
            {
                /*
                bool removed;
                lock (motorsNotRespondingLock)
                {
                    removed = motorsNotResponding.Remove(motor.Address);
                }
                if (removed)
                {
                    OnPropertyChanged("NotRespondingMotors");
                }
                */
            }

            // Add or remove misalignment

        }
        private void UpdateDriveVoltageState(Motor motor)
        {
            // TODO
        }
        private void UpdateDriverTemperatureState(Motor motor)
        {
            // TODO
        }
        private void UpdateDriverCurrentState(Motor motor)
        {
            // TODO
        }
        private void UpdatePreDriverState(Motor motor)
        {
            // TODO
        }
    }
}
