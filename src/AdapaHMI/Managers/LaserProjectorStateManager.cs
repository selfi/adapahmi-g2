using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using Projectors;

namespace AdapaHMI.Managers
{

    public class LaserProjectorStateManager : ISystemState, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public string CalibrationAccuracy = "";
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
        private SystemState state;

        public SystemState PowerState
        {
            get
            {
                return powerState;
            }
            private set
            {
                if (value != powerState)
                {
                    powerState = value;
                    OnPropertyChanged("PowerState");
                    UpdateState();
                }
            }
        }
        private SystemState powerState;

        public SystemState RespondingState
        {
            get
            {
                return respondingState;
            }
            private set
            {
                if (value != respondingState)
                {
                    respondingState = value;
                    OnPropertyChanged("RespondingState");
                    UpdateState();
                }
            }
        }
        private SystemState respondingState = SystemState.Unknown;

        private ZClient ZClient;
        private ZLaserProjector ZProjector;

        private List<string> AvailableProjectors;

        public LaserProjectorStateManager(MovementControllerStateManager movementControllerStateManager,
                                            string zlpServiceIp, 
                                            int zlpServicePort, 
                                            string Service, 
                                            string configFile,
                                            string LicenseFile,
                                            string CoordinateSystemName,
                                            string ProjectorId)
        {
            ZClient = new ZClient()
            {
                ConfigFile = configFile,
                zlpServicePort = zlpServicePort,
                zlpServiceIp = zlpServiceIp,
                Service = Service
            };
            try
            {
                ZClient.Launch();
                Connect();
                AvailableProjectors = new List<string>();
                ZProjector = new ZLaserProjector()
                {
                    LicenseFile = LicenseFile,
                    projector = ProjectorId,
                    CoordinateSystemName = CoordinateSystemName,
                    client = ZClient.client,
                    CrossSize = Properties.Settings.Default.LaserCrossSize,
                    zioPath = Properties.Settings.Default.LaserProjectorZLaserZIOPath
                };
                ZProjector.LoadLicenseFile(LicenseFile);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            this.CalibrationAccuracy = "Please calibrate";

            UpdatePowerState(movementControllerStateManager);

            movementControllerStateManager.PropertyChanged += MovementControllerStateManager_PropertyChanged;
        }

        public void Connect()
        {
            try
            {
                ZClient.Connect();
            }
            catch (Exception ex)
            {
                RespondingState = SystemState.Warning;
                throw ex;
            }

        }

        public void LoadConfig()
        {
            try
            {
                ZClient.LoadConfig();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ScanProjectors()
        {
            AvailableProjectors = ZClient.ScanProjector();
        }
        private void MovementControllerStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "RespondingState":
                case "EmergencyStopState":
                case "MotorLogicPowerState":
                    UpdatePowerState(sender as MovementControllerStateManager);
                    break;
            }
        }

        private void UpdatePowerState(MovementControllerStateManager movementControllerStateManager)
        {
            SystemState logicPowerState = movementControllerStateManager.MotorLogicPowerState;
            SystemState emergencyStopState = movementControllerStateManager.EmergencyStopState;
            if (logicPowerState == SystemState.Unknown || emergencyStopState == SystemState.Unknown)
            {
                PowerState = SystemState.Unknown;
            }
            else if (logicPowerState == SystemState.Warning || emergencyStopState == SystemState.Warning)
            {
                PowerState = SystemState.Warning;
            }
            else
            {
                PowerState = SystemState.OK;
            }
            if (PowerState == SystemState.Warning)
            {
                RespondingState = SystemState.Unknown;
            }
        }

        private void UpdateState()
        {
            if (PowerState != SystemState.OK)
            {
                State = PowerState;
            }
            else
            {
                State = RespondingState;
            }
        }

        public void EnableProjection()
        {
            if (PowerState != SystemState.OK) throw new InvalidOperationException();

            try
            {
                ZProjector.StartProjection();
                RespondingState = SystemState.OK;
            }
            catch (FileNotFoundException Ex)
            {
                RespondingState = SystemState.Warning;
                throw Ex;
            }
            catch (TimeoutException Ex)
            {
                RespondingState = SystemState.Warning;
                throw Ex;
            }
            catch (Exception Ex)
            {
                RespondingState = SystemState.Error;
                throw Ex;
            }
        }

        public void DisableProjection()
        {
            if (PowerState != SystemState.OK) throw new InvalidOperationException();

            try
            {
                ZProjector.StopProjection();
                RespondingState = SystemState.OK;
            }
            catch (FileNotFoundException)
            {
                RespondingState = SystemState.Warning;
                throw new FileNotFoundException();
            }
            catch (TimeoutException Ex)
            {

                RespondingState = SystemState.Warning;
                throw Ex;
            }
            catch (Exception Ex)
            {


                if (Ex.Message == "No file to open")
                {
                    RespondingState = SystemState.Warning;
                    throw new FileNotFoundException();
                }
                else
                {
                    RespondingState = SystemState.Error;
                    throw Ex;
                }

            }

        }

        public float Calibrate()
        {
            if (PowerState != SystemState.OK) throw new InvalidOperationException();
            float accuracy = 0;
            try
            {
                accuracy = ZProjector.AutoCalibration();
                RespondingState = SystemState.OK;
                return accuracy;

            }
            catch (TimeoutException Ex)
            {
                RespondingState = SystemState.Warning;
                throw Ex;
            }
            catch (Exception Ex)
            {
                if (Ex.Message == "No file to open")
                {
                    RespondingState = SystemState.Warning;
                    throw new FileNotFoundException();
                }
                else
                {
                    RespondingState = SystemState.Error;
                    throw Ex;
                }
            }
        }

        public async Task SendProjectionFileAsync(string projectionFilePath)
        {
            if (PowerState != SystemState.OK) throw new InvalidOperationException();

            try
            {
                ZProjector.LoadProjection(projectionFilePath);
                RespondingState = SystemState.OK;
            }
            catch (TimeoutException Ex)
            {
                RespondingState = SystemState.Warning;
                throw Ex;
            }
            catch (Exception Ex)
            {
                RespondingState = SystemState.Error;
                throw Ex;
            }
        }

    }
}
