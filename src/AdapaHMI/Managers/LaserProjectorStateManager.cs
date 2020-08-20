using Adapa.Mould;
using Adapa.Projectors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdapaHMI.Pages;
using System.Windows.Forms;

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

        private ILaserProjectors laserProjector;

        public LaserProjectorStateManager(ILaserProjectors laserProjector, MovementControllerStateManager movementControllerStateManager)
        {
            this.laserProjector = laserProjector;
            this.CalibrationAccuracy = laserProjector.CalibrateProjector().ToString() + " mm";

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
                laserProjector.DisableProjection();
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
                accuracy = laserProjector.CalibrateProjector();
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
                await laserProjector.SendProjectionFileAsync(projectionFilePath);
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
