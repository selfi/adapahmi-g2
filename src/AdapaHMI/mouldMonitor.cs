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
using Adapa.Mould.Motor;

namespace AdapaHMI
{
    public class MouldMonitor: INotifyPropertyChanged
    {
        MainForm mainForm;

        public MouldMonitor(MainForm mainForm)
        {
            this.mainForm = mainForm;

            // Subscribe to motor event
            foreach (Motor motor in Motor.motorList)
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

        public struct MotorErrorListItem
        {
            public ushort address;
            public string error;
        }

        #region Properties

        private volatile bool hasErrors = false;
        private volatile bool motorsResponding = false;
        private volatile bool movementControllerResponding = false;
        private volatile bool motorDrivePowerOn = false;
        private volatile bool emergencyStopEngaged = false;
        private volatile bool homeCalibrationNeeded = false;
        private volatile bool atHome = false;
        private volatile bool atTargetPosition = false;
        private volatile bool moving = false;
        private volatile List<MotorErrorListItem> motorErrorsList;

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

        public bool Moving
        {
            get
            {
                return moving;
            }
            private set
            {
                if( moving != value)
                {
                    moving = value;
                }
            }
        }

        public List<MotorErrorListItem> MotorErrorsList
        {
            get
            {
                return motorErrorsList;
            }
        }

        private void AddMotorError(MotorErrorListItem motorErrorItem)
        {
            if (!motorErrorsList.Contains(motorErrorItem))
            {
                motorErrorsList.Add(motorErrorItem);
                HasErrors = true;
            }
        }

        private void RemoveMotorError(MotorErrorListItem motorErrorItem)
        {
            if (motorErrorsList.Contains(motorErrorItem))
            {
                motorErrorsList.Remove(motorErrorItem);
            }
            if (motorErrorsList.Count == 0)
            {
                HasErrors = false;
            }
        }

        #endregion

        public void OnMotorPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            Motor motor = (Motor)sender;
            MotorErrorListItem motorError;
            motorError.address = motor.Address;

            switch (e.PropertyName)
            {
                case "MotorDriverPowerLoss":
                    {
                        // if motor property is true
                        //     addMotorError
                        // else
                        //     removeMotorError   
                    }
                    break;
                case "MotorNotResponding":
                    {
                        // if motor property is true
                        //     addMotorError
                        // else
                        //     removeMotorError   
                    }
                    break;
                case "MovementControllerNotResponding":
                    {
                        // if motor property is true
                        //     addMotorError
                        // else
                        //     removeMotorError   
                    }
                    break;
                case "MotorEncoderMisalignment":
                    {
                        // if motor property is true
                        //     addMotorError
                        // else
                        //     removeMotorError   
                    }
                    break;
                case "MotorDriverOverCurrent":
                    {
                        // if motor property is true
                        //     addMotorError
                        // else
                        //     removeMotorError   
                    }
                    break;
                case "MotorOverTemperature":
                    {
                        // if motor property is true
                        //     addMotorError
                        // else
                        //     removeMotorError   
                    }
                    break;
                case "MotorDriverFault":
                    {
                        // if motor property is true
                        //     addMotorError
                        // else
                        //     removeMotorError
                    }
                    break;
            }
        }
    }


}