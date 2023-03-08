using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Schema;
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

        private List<string> AvailableProjectors;
        public ReadOnlyCollection<string> Projectors
        {
            get
            {
                return Array.AsReadOnly(AvailableProjectors.ToArray());
            }
        }

        private string CoordinateSystemName;

        public LaserProjectorStateManager(MovementControllerStateManager movementControllerStateManager,
                                            string zlpServiceIp, 
                                            int zlpServicePort, 
                                            string Service, 
                                            string configFile,
                                            string CoordinateSystemName)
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
                ZClient.LaunchService();
                System.Threading.Thread.Sleep(7000); //Give time for ZLP Service to initialize
                ConnectToService();
                string[] projectorIds = new string[Properties.Settings.Default.LaserProjectorId.Count];
                Properties.Settings.Default.LaserProjectorId.CopyTo(projectorIds, 0); //Get projectors from properties
                AvailableProjectors = projectorIds.ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            this.CalibrationAccuracy = "Please calibrate";

            this.CoordinateSystemName = CoordinateSystemName;

            UpdatePowerState(movementControllerStateManager);

            movementControllerStateManager.PropertyChanged += MovementControllerStateManager_PropertyChanged;
        }


        public void ConnectToService()
        {
            try
            {
                ZClient.ConnectToService();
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
            foreach (var proj in AvailableProjectors)
            {
                try
                {
                    ZClient.ActivateProjector(proj);
                }
                catch(Exception ex)
                {
                    RespondingState = SystemState.Warning;
                }
            }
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
                ZClient.StartProjection();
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
                ZClient.StopProjection();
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

        public void Calibrate(string[] projectorIds)
        {
            if (PowerState != SystemState.OK) throw new InvalidOperationException();
            try
            {
                ZClient.AutoCalibration(projectorIds, CoordinateSystemName);
                RespondingState = SystemState.OK;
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

        public void SendProjectionFileAsync(string projectionFilePath)
        {
            if (PowerState != SystemState.OK) throw new InvalidOperationException();

            try
            {
                LoadProjection(projectionFilePath);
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

        public void LoadProjection(string DXFfile)
        {
            var path = " --import " + " \"" + DXFfile + "\"";
            var coordsystem = " --coordinate-system " + CoordinateSystemName;

            Process z_io_Exe = new Process();
            z_io_Exe.StartInfo.FileName = Properties.Settings.Default.LaserProjectorZLaserZIOPath;
            z_io_Exe.StartInfo.Arguments += path;
            z_io_Exe.StartInfo.Arguments += coordsystem;
            z_io_Exe.StartInfo.Arguments += " --clear";
            z_io_Exe.StartInfo.Arguments += " --project";
            z_io_Exe.StartInfo.Arguments += " --verbose";
            z_io_Exe.StartInfo.UseShellExecute = false;
            z_io_Exe.StartInfo.CreateNoWindow = true;
            z_io_Exe.Start();
        }

        public void ProjectMarkers()
        {
            ZClient.ProjectTargets();
        }

        public Dictionary<string, string> getCalResults()
        {
            var dict = new Dictionary<string,string>();
            foreach (var projector in Projectors)
            {
                dict.Add(projector, formatResults(ZClient.getCalibrationErrors(projector, CoordinateSystemName)));
            }
            return dict;
        }

        private string formatResults(Dictionary<string, double> results)
        {
            string resultString = "";
            foreach(var result in results)
            {
                string value =  Math.Round(result.Value, 2).ToString();
                if (double.IsNaN(result.Value))
                {
                    value = "Not found";
                }
                resultString += result.Key + ": " + value + "; ";
            }
            return resultString;
        }
    }
}
