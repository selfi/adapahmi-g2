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

using AdapaHMI;

namespace AdapaHMI.Managers
{
    /*public class MouldStateManager: INotifyPropertyChanged
    {
        public MouldStateManager(MovementController movementController, List<Motor> motors, ThermocoupleModule thermocoupleModuke)
        {
            motorsStateList = new List<MotorStateListItem>();

            // Subscribe to motor event
            foreach (Motor motor in motors)
            {
                motor.PropertyChanged += OnMotorPropertyChanged;
            }
            movementController.PropertyChanged += OnMovementControllerPropertyChanged;
            if (thermocoupleModuke != null)
            {
                thermocoupleModuke.PropertyChanged += OnTemperaturePropertyChanged;
            }
            

            mvCtrl = movementController; //Remove when done testing
        }

        // INotifyPropertyChanged interface
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }

        public class MotorStateListItem
        {
            public Motor motor;
            public MotorErrors motorErrors;
            public bool isNotResponding;
            public bool hasStalled;
            public bool calibrationNeeded;

            public MotorStateListItem(Motor motor, MotorErrors motorErrors, bool isNotResponding = false, bool hasStalled = false, bool calibrationNeeded = false)
            {
                this.motor = motor;
                this.motorErrors = motorErrors;
                this.isNotResponding = isNotResponding;
                this.hasStalled = hasStalled;
                this.calibrationNeeded = calibrationNeeded;

            }
        }

        #region Properties

        private bool membraneOverTemperature = false;
        public bool MembraneOVerTemperature
        {
            get
            {
                return membraneOverTemperature;
            }
            private set
            {
                if(value != membraneOverTemperature)
                {
                    membraneOverTemperature = value;
                }
            }
        }

        private List<MotorStateListItem> motorsStateList;
        public List<MotorStateListItem> MotorStateList
        {
            get
            {
                return motorsStateList;
            }
        }

        private volatile bool hasErrors = false;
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

        private volatile bool motorsResponding = true;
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
                    OnPropertyChanged();
                }
            }
        }

        private volatile bool movementControllerResponding = true;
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
                    OnPropertyChanged();
                }
            }
        }

        private volatile bool emergencyStopEngaged = false;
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
                    OnPropertyChanged();
                }
            }
        }

        private volatile bool drivePowerOn = true;
        public bool DrivePowerOn
        {
            get
            {
                return drivePowerOn;
            }
            private set
            {
                if (drivePowerOn != value)
                {
                    drivePowerOn = value;
                    OnPropertyChanged();
                }
            }
        }

        private volatile bool homeCalibrationNeeded = false;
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
                    OnPropertyChanged();
                }
            }
        }

        private volatile bool atHome = false;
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
                    OnPropertyChanged();
                }
            }
        }

        private volatile bool atTargetPosition = false;
        public bool AtTargetPosition
        {
            get
            {
                return atTargetPosition;
            }
            private set
            {
                if (atTargetPosition != value)
                {
                    atTargetPosition = value;
                    OnPropertyChanged();
                }
            }
        }

        private volatile bool encoderMisalignment = false;
        public bool EncoderMisalignment
        {
            get
            {
                return encoderMisalignment;
            }
            private set
            {
                if(encoderMisalignment != value)
                {
                    encoderMisalignment = value;
                }
            }
        }

        private volatile bool drivePowerLoss = false;
        public bool DrivePowerLoss
        {
            get
            {
                return drivePowerLoss;
            }
            private set
            {
                if(drivePowerLoss != value)
                {
                    drivePowerLoss = value;
                }
            }
        }

        private volatile bool driverOverCurrent = false;
        public bool DriverOverCurrent
        {
            get
            {
                return driverOverCurrent;
            }
            private set
            {
                if (driverOverCurrent != value)
                {
                    driverOverCurrent = value;
                }
            }
        }

        private volatile bool driverOverTemperature = false;
        public bool DriverOverTemperature
        {
            get
            {
                return driverOverTemperature;
            }
            private set
            {
                if (driverOverTemperature != value)
                {
                    driverOverTemperature = value;
                }
            }
        }

        private volatile bool driverFault = false;
        public bool DriverFault
        {
            get
            {
                return driverFault;
            }
            private set
            {
                if (driverFault != value)
                {
                    driverFault = value;
                }
            }
        }

        private bool mouldTemperatureExceeded = false;
        public bool MouldTemperatureExceeded
        {
            get
            {
                return mouldTemperatureExceeded;
            }
            private set
            {
                if(mouldTemperatureExceeded != value)
                {
                    mouldTemperatureExceeded = value;
                    OnPropertyChanged();
                }
            }
        }

        private float[] temperatureArray;
        public float[] TemperatureArray
        {
            get
            {
                return temperatureArray;
            }
        }

        private bool temperatureModuleResponding = true;
        public bool TemperatureModuleResponding
        {
            get
            {
                return temperatureModuleResponding;
            }
            private set
            {
                if (TemperatureModuleResponding != value)
                {
                    temperatureModuleResponding = true;
                }
            }
        }



        #endregion

        public void OnMotorPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            Motor motor = (Motor)sender;
            switch (e.PropertyName)
            {
                case "IsResponding":
                    {
                        if (!motor.IsResponding)
                        {
                            if( motorsStateList.Exists(m => m.motor == motor))
                            {
                                motorsStateList.Find(i => i.motor == motor).isNotResponding = true;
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
                                if (!item.hasStalled && (item.motorErrors == MotorErrors.None))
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
                        if (motor.Errors != MotorErrors.None)
                        {
                            if (motorsStateList.Exists(m => m.motor == motor))
                            {
                                motorsStateList.Find(i => i.motor == motor).motorErrors = motor.Errors;
                            }
                            else
                            {
                                motorsStateList.Add(new MotorStateListItem(motor, motor.Errors, !motor.IsResponding));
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
                            if (!motorsStateList.Exists(m => m.motorErrors != MotorErrors.None))
                            {
                                HasErrors = false;
                            }
                        }
                        // Update existing errors
                        DrivePowerLoss = motorsStateList.Exists(m => m.motorErrors.HasFlag(MotorErrors.LowMotorVoltage));
                        EncoderMisalignment = motorsStateList.Exists(m => m.motorErrors.HasFlag(MotorErrors.EncoderMisalignment));
                        DriverOverCurrent = motorsStateList.Exists(m => m.motorErrors.HasFlag(MotorErrors.DriverOverCurrent));
                        DriverOverTemperature = motorsStateList.Exists(m => m.motorErrors.HasFlag(MotorErrors.DriverOverTemperature));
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
                                motorsStateList.Add(new MotorStateListItem(motor, MotorErrors.None, !motor.IsResponding, motor.Warnings.HasFlag(MotorWarnings.MaxFollowErrorExceededHasOccurred), motor.Warnings.HasFlag(MotorWarnings.MaxFollowErrorExceededHasOccurred)));
                            }
                            HomeCalibrationNeeded = motor.Warnings.HasFlag(MotorWarnings.PositionCalibrationNeeded);
                        }
                        else
                        {
                            if (isMotorInStateList(motor))
                            {
                                motorsStateList.Remove(MotorStateList.Find(i => i.motor == motor));
                            }
                            if (!motorsStateList.Exists(m => m.calibrationNeeded == true)) HomeCalibrationNeeded = false;
                        }
                    }
                    break;
            }
        }

        public void OnMovementControllerPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            MovementController movementController = (MovementController)sender;
            switch (e.PropertyName)
            {
                case "IsResponding":
                    {
                        MovementControllerResponding = movementController.IsResponding;
                    }
                    break;
                case "MotorDrivePowerOn":
                    {
                        DrivePowerOn = movementController.MotorDrivePowerOn;
                    }
                    break;
            }
        }

        private void OnTemperaturePropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            ThermocoupleModule temperatureSensorModule = (ThermocoupleModule)sender;

            switch (e.PropertyName)
            {
                case "MaxTemperatureExceeded":
                    {
                        MouldTemperatureExceeded = temperatureSensorModule.MaximumTemperatureExceeded;
                    }
                    break;
                case "TemperatureChanged":
                    {
                        temperatureArray = temperatureSensorModule.TemperatureList.ToArray();
                        OnPropertyChanged("NewTemperaturesAvailable");
                    }
                    break;
                case "ChannelsNotResponding":
                    {
                        TemperatureModuleResponding = temperatureSensorModule.ChannelsResponding;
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
            return motorsStateList.Find(m => m.motor == motor);
        }

        #region members for test purposes

        private MovementController mvCtrl;

        public async void TurnDrivePowerOn()
        {
            await mvCtrl.WriteRegisterAsync(MovementControllerRegister.MotorDrivePowerOn, 1);
        }

        public async void TurnDrivePowerOff()
        {
            await mvCtrl.WriteRegisterAsync(MovementControllerRegister.MotorDrivePowerOn, 0);
        }

        #endregion


    }*/


}