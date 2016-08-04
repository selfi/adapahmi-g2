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
        private SystemState state = SystemState.OK;

        public bool IsResponding
        {
            get
            {
                return isResponding;
            }
            private set
            {
                if (value != isResponding)
                {
                    isResponding = value;
                    OnPropertyChanged("IsResponding");
                    UpdateState();
                }
            }
        }
        private bool isResponding = true;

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
                    OnPropertyChanged("IsPowered");
                    UpdateState();
                }
            }
        }
        private SystemState powerState = SystemState.OK;

        private LaserProjector laserProjector;
        private string lpmPath;
        private MovementController movementController;

        public LaserProjectorStateManager(LaserProjector laserProjector, string lpmPath, MovementController movementController)
        {
            this.laserProjector = laserProjector;
            this.lpmPath = lpmPath;
            this.movementController = movementController;

            UpdatePowerState();

            movementController.PropertyChanged += MovementController_PropertyChanged;
        }

        private void MovementController_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "IsResponding":
                case "Warnings":
                case "MotorLogicPowerOn":
                    UpdatePowerState();
                    break;
            }
        }

        private void UpdatePowerState()
        {
            if (!movementController.IsResponding)
            {
                PowerState = SystemState.Unknown;
                return;
            }

            if (movementController.Warnings.HasFlag(MovementControllerWarnings.EmergencyStopActivated) || 
                !movementController.MotorLogicPowerOn)
            {
                PowerState = SystemState.Warning;
            }
            else
            {
                PowerState = SystemState.OK;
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
                if (IsResponding)
                {
                    State = SystemState.OK;
                }
                else
                {
                    State = SystemState.Error;
                }
            }
        }

        public void EnableProjection()
        {
            if (PowerState != SystemState.OK) throw new InvalidOperationException();

            try
            {
                laserProjector.EnableProjection();
                IsResponding = true;
            }
            catch (TimeoutException)
            {
                IsResponding = false;
                throw;
            }
        }

        public void DisableProjection()
        {
            if (PowerState != SystemState.OK) throw new InvalidOperationException();

            try
            {
                laserProjector.DisableProjection();
                IsResponding = true;
            }
            catch (TimeoutException)
            {
                IsResponding = false;
                throw;
            }
        }

        public void Calibrate()
        {
            if (PowerState != SystemState.OK) throw new InvalidOperationException();

            try
            {
                laserProjector.CalibrateProjector();
                IsResponding = true;
            }
            catch (TimeoutException)
            {
                IsResponding = false;
                throw;
            }
        }

        public async Task SendProjectionFileAsync(string projectionFilePath)
        {
            if (PowerState != SystemState.OK) throw new InvalidOperationException();

            try
            {
                await laserProjector.SendProjectionFileAsync(projectionFilePath);
                IsResponding = true;
            }
            catch (TimeoutException)
            {
                IsResponding = false;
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
