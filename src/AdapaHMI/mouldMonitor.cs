using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Adapa;
using Adapa.Mould;

namespace AdapaHMI
{
    public class MouldMonitor: INotifyPropertyChanged
    {

        public MouldMonitor(MovementController movementController, List<Motor> motors)
        {
            motorsStateList = new List<MotorStateListItem>();
            // Subscribe to motor event
            foreach (Motor motor in motors)
            {
                motor.PropertyChanged += OnMotorPropertyChanged;
            }
            
        }
        // INotifyPropertyChanged interface
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }

        private struct MotorStateListItem
        {
            public Motor motor;
            public MotorErrors motorErrors;
            public bool isNotResponding;
            public bool hasStalled;
            public bool calibrationNeeded;

            public MotorStateListItem(Motor m, MotorErrors mE, bool iNR = false, bool iS = false, bool cN = false)
            {
                motor = m;
                motorErrors = mE;
                isNotResponding = iNR;
                hasStalled = iS;
                calibrationNeeded = cN;

            }
        }

        private List<MotorStateListItem> motorsStateList;

        #region Properties

        private volatile bool hasErrors = false;
        private volatile bool motorsResponding = false;
        private volatile bool movementControllerResponding = false;
        // private volatile bool motorDrivePowerOn = false;
        private volatile bool emergencyStopEngaged = false;
        private volatile bool homeCalibrationNeeded = false;
        private volatile bool atHome = false;
        private volatile bool atTargetPosition = false;
        // private volatile bool moving = false;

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
                    OnPropertyChanged();
                }
            }
        }

        //public bool MotorDrivePowerOn
        //{
        //    get
        //    {
        //        return motorDrivePowerOn;
        //    }
        //    private set
        //    {
        //        if (motorDrivePowerOn != value)
        //        {
        //            motorDrivePowerOn = value;
        //        }
        //    }
        //}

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
                }
            }
        }

        public bool MotorsResponding
        {
            get
            {
                return motorsResponding;
            }
            private set
            {
                if (motorsResponding != value)
                {
                    motorsResponding = value;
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
                if( atHome != value)
                {
                    atHome = value;
                }
            }
        }

        public bool AtTargetPosition
        {
            get
            {
                return atTargetPosition;
            }
            private set
            {
                if( atTargetPosition != value)
                {
                    atTargetPosition = value;
                }
            }
        }

        //public bool Moving
        //{
        //    get
        //    {
        //        return moving;
        //    }
        //    private set
        //    {
        //        if( moving != value)
        //        {
        //            moving = value;
        //        }
        //    }
        //}

        #endregion

        public void OnMotorPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            Motor motor = (Motor)sender;
            switch (e.PropertyName)
            {
                case "IsReponding":
                    {
                        if (!motor.IsResponding)
                        {
                            if( motorsStateList.Exists(m => m.motor == motor))
                            {
                                MotorStateListItem item = retrieveMotorFromStateList(motor);
                                item.isNotResponding = true;
                            }
                            else
                            {
                                motorsStateList.Add(new MotorStateListItem(motor, MotorErrors.None, true));
                            }

                            MotorsResponding = false;
                        }
                        else
                        {
                            if (motorsStateList.Exists(m => m.motor == motor))
                            {
                                MotorStateListItem item = retrieveMotorFromStateList(motor);
                                item.isNotResponding = false;
                                if (!item.hasStalled && item.motorErrors.HasFlag(MotorErrors.None))
                                {
                                    motorsStateList.Remove(item);
                                }
                            }
                            if (!motorsStateList.Exists(m => m.isNotResponding == true))
                            {
                                MotorsResponding = true;
                            }
                        }
                        
                    }
                    break;
                case "Errors":
                    {
                        if (!motor.Errors.HasFlag(MotorErrors.None))
                        {
                            if (motorsStateList.Exists(m => m.motor == motor))
                            {
                                MotorStateListItem item = retrieveMotorFromStateList(motor);
                                item.motorErrors = motor.Errors;
                            }
                            else
                            {
                                motorsStateList.Add(new MotorStateListItem(motor, motor.Errors, true));
                            }
                            HasErrors = true;
                        }
                        else
                        {
                            if (motorsStateList.Exists(m => m.motor == motor))
                            {
                                MotorStateListItem item = retrieveMotorFromStateList(motor);
                                item.motorErrors = MotorErrors.None;
                                if (!item.hasStalled && !item.isNotResponding)
                                {
                                    motorsStateList.Remove(item);
                                }
                            }
                            // If there is no motor with at least one error
                            if (!motorsStateList.Exists(m => m.motorErrors.HasFlag(MotorErrors.None) == false))
                            {
                                HasErrors = false;
                            }
                        }
                    }
                    break;
                case "Warnings":
                    {
                        if (motor.Warnings.HasFlag(MotorWarnings.PositionCalibrationNeeded) ||
                            motor.Warnings.HasFlag(MotorWarnings.MaxFollowErrorExceededHasOccurred))
                        {
                            if(isMotorInStateList(motor))
                            {
                                MotorStateListItem item = retrieveMotorFromStateList(motor);
                                item.hasStalled = motor.Warnings.HasFlag(MotorWarnings.MaxFollowErrorExceededHasOccurred);
                                item.calibrationNeeded = motor.Warnings.HasFlag(MotorWarnings.PositionCalibrationNeeded);
                            }
                            else
                            {
                                motorsStateList.Add(new MotorStateListItem(motor, MotorErrors.None, false, motor.Warnings.HasFlag(MotorWarnings.MaxFollowErrorExceededHasOccurred), motor.Warnings.HasFlag(MotorWarnings.MaxFollowErrorExceededHasOccurred)));
                            }
                            HomeCalibrationNeeded = motor.Warnings.HasFlag(MotorWarnings.PositionCalibrationNeeded);
                        }
                        else
                        {
                            if (isMotorInStateList(motor))
                            {
                                MotorStateListItem item = retrieveMotorFromStateList(motor);
                                motorsStateList.Remove(item);
                            }
                            if (!motorsStateList.Exists(m => m.calibrationNeeded == true)) HomeCalibrationNeeded = false;
                        }
                    }
                    break;
            }
        }

        private bool isMotorInStateList(Motor motor)
        {
            return motorsStateList.Exists(m => m.motor == motor);
        }

        private MotorStateListItem retrieveMotorFromStateList(Motor motor)
        {
            return motorsStateList[motorsStateList.FindIndex(m => m.motor == motor)];
        }
    }


}