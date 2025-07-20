using Adapa.Mould;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapaHMI.Managers
{
    public class LaserProjectorStateManager : ISystemState, INotifyPropertyChanged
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

        private LaserProjector laserProjector;
        private string lpmPath;

        public LaserProjectorStateManager(LaserProjector laserProjector, string lpmPath, MovementControllerStateManager movementControllerStateManager)
        {
            this.laserProjector = laserProjector;
            this.lpmPath = lpmPath;

            UpdatePowerState(movementControllerStateManager);

            movementControllerStateManager.PropertyChanged += MovementControllerStateManager_PropertyChanged;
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
                laserProjector.EnableProjection();
                RespondingState = SystemState.OK;
            }
            catch (TimeoutException)
            {
                RespondingState = SystemState.Error;
                throw;
            }
        }

        public void DisableProjection()
        {
            if (PowerState != SystemState.OK) throw new InvalidOperationException();

            try
            {
                laserProjector.DisableProjection();
                RespondingState = SystemState.OK;
            }
            catch (TimeoutException)
            {
                RespondingState = SystemState.Error;
                throw;
            }
        }

        public void Calibrate()
        {
            if (PowerState != SystemState.OK) throw new InvalidOperationException();

            try
            {
                laserProjector.CalibrateProjector();
                RespondingState = SystemState.OK;
            }
            catch (TimeoutException)
            {
                RespondingState = SystemState.Error;
                throw;
            }
        }

        public async Task SendProjectionFileAsync(string projectionFilePath)
        {
            if (PowerState != SystemState.OK) throw new InvalidOperationException();

            try
            {
                await laserProjector.SendProjectionFileAsync(projectionFilePath);
                RespondingState = SystemState.OK;
            }
            catch (TimeoutException)
            {
                RespondingState = SystemState.Error;
                throw;
            }
        }

        public void OpenLPM()
        {
            Process lpmProcess;
            string lpmFileName = Path.GetFileNameWithoutExtension(lpmPath);
            if (Windows.FindProcess(lpmFileName, out lpmProcess))
            {
                try
                {
                    Windows.ShowWindow(lpmProcess.MainWindowHandle, Windows.ShowWindowCommands.Restore);
                    Windows.ShowWindow(lpmProcess.MainWindowHandle, Windows.ShowWindowCommands.ShowMaximized);
                }
                catch { }
            }
            else
            {
                lpmProcess = Process.Start(lpmPath);
                try
                {
                    Windows.ShowWindow(lpmProcess.MainWindowHandle, Windows.ShowWindowCommands.ShowMaximized);
                }
                catch { }
            }
        }
    }
}
