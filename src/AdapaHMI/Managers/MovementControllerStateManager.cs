using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

using Adapa.Mould;

namespace AdapaHMI.Managers
{
    public enum MovementState
    {
        Idle,
        StartingMovement,
        Moving,
        StoppingMovement,
        StartingCalibration,
        Calibrating,
        StoppingCalibration,
        Unknown
    }

    public class MovementControllerStateManager : ISystemState, INotifyPropertyChanged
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
                    UpdateAllStateExceptResponding();
                }
            }
        }
        private SystemState respondingState;

        public MovementState MovementState
        {
            get
            {
                return movementState;
            }
            private set
            {
                if (value != movementState)
                {
                    movementState = value;
                    OnPropertyChanged("MovementState");
                }
            }
        }
        private MovementState movementState;

        public SystemState MotorLogicPowerState
        {
            get
            {
                return motorLogicPowerState;
            }
            private set
            {
                if (value != motorLogicPowerState)
                {
                    motorLogicPowerState = value;
                    OnPropertyChanged("MotorLogicPowerState");
                }
            }
        }
        private SystemState motorLogicPowerState;

        public SystemState MotorDrivePowerState
        {
            get
            {
                return motorDrivePowerState;
            }
            private set
            {
                if (value != motorDrivePowerState)
                {
                    motorDrivePowerState = value;
                    OnPropertyChanged("MotorDrivePowerState");
                }
            }
        }
        private SystemState motorDrivePowerState;

        public SystemState EmergencyStopState
        {
            get
            {
                return emergencyStopState;
            }
            private set
            {
                if (value != emergencyStopState)
                {
                    emergencyStopState = value;
                    OnPropertyChanged("EmergencyStopState");
                }
            }
        }
        private SystemState emergencyStopState;

        public async Task SetDrivePower(bool on) // TODO: Catch any exceptions?
        {
            // Pause updating
            await MovementController.PauseBackgroundUpdateAsync();
            try
            {
                // Write drive power
                await movementController.WriteRegisterAsync(MovementControllerRegister.MotorDrivePowerOn, on ? 1 : 0);
            }
            finally
            {
                // Resume updating
                MovementController.StartBackgroundUpdate();
            }
        }

        private MovementController movementController;
        private PositionSynchronizationManager positionSynchronizationManager;

        public MovementControllerStateManager(MovementController movementController, PositionSynchronizationManager positionSynchronizationManager)
        {
            this.movementController = movementController;
            this.positionSynchronizationManager = positionSynchronizationManager;

            UpdateRespondingState();
            UpdateAllStateExceptResponding();

            movementController.PropertyChanged += MovementController_PropertyChanged;
            movementController.Updated += MovementController_Updated;
        }

        private async Task MovementController_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "IsResponding":
                    UpdateRespondingState();
                    await HandleIsResponding();
                    break;
                case "MotorLogicPowerOn":
                    UpdateMotorLogicPowerState();
                    break;
                case "MotorDrivePowerOn":
                    UpdateMotorDrivePowerState();
                    break;
                case "Status":
                    UpdateMovementState();
                    break;
                case "Warnings":
                    await HandleInitializationNeeded();
                    break;
            }
        }

        private async Task MovementController_Updated(object sender, EventArgs e)
        {
            await HandleEmergencyStop();
        }

        private async Task HandleIsResponding()
        {
            if (movementController.IsResponding)
            {
                await positionSynchronizationManager.SynchronizePositions();
            } 
        }
        private async Task HandleInitializationNeeded()
        {
            if (movementController.Warnings.HasFlag(MovementControllerWarnings.InitializationNeeded))
            {
                await positionSynchronizationManager.SynchronizePositions();
            }
        }
        private async Task HandleEmergencyStop()
        {
            if (!movementController.Warnings.HasFlag(MovementControllerWarnings.EmergencyStopActivated) && 
                movementController.Warnings.HasFlag(MovementControllerWarnings.EmergencyStopActivatedHasOccurred))
            {
                if (!movementController.IsResponding) return;
                try
                {
                    await movementController.ClearWarnings(MovementControllerWarnings.EmergencyStopActivatedHasOccurred);
                }
                catch (TimeoutException)
                {
                }
            }
        }

        #region State updating

        private void UpdateState()
        {
            State = RespondingState;
        }
        private void UpdateAllStateExceptResponding()
        {
            UpdateMovementState();
            UpdateMotorLogicPowerState();
            UpdateMotorDrivePowerState();
            UpdateEmergencyStopState();
            UpdateState();
        }

        private void UpdateRespondingState()
        {
            if (movementController.IsResponding)
            {
                RespondingState = SystemState.OK;
            }
            else
            {
                RespondingState = SystemState.Error;
            }
        }
        private void UpdateMovementState()
        {
            if (RespondingState != SystemState.OK)
            {
                MovementState = MovementState.Unknown;
            }
            else
            {
                if (movementController.Status.HasFlag(MovementControllerStatus.Idle))
                {
                    MovementState = MovementState.Idle;
                }
                else if (movementController.Status.HasFlag(MovementControllerStatus.StartingMovement))
                {
                    MovementState = MovementState.StartingMovement;
                }
                else if (movementController.Status.HasFlag(MovementControllerStatus.Moving))
                {
                    MovementState = MovementState.Moving;
                }
                else if (movementController.Status.HasFlag(MovementControllerStatus.StoppingMovement))
                {
                    MovementState = MovementState.StoppingMovement;
                }
                else if (movementController.Status.HasFlag(MovementControllerStatus.StartingCalibration))
                {
                    MovementState = MovementState.StartingCalibration;
                }
                else if (movementController.Status.HasFlag(MovementControllerStatus.Calibrating))
                {
                    MovementState = MovementState.Calibrating;
                }
                else if (movementController.Status.HasFlag(MovementControllerStatus.StoppingCalibration))
                {
                    MovementState = MovementState.StoppingCalibration;
                }
                else
                {
                    MovementState = MovementState.Unknown;
                }
            }
        }
        private void UpdateMotorLogicPowerState()
        {
            if (RespondingState != SystemState.OK)
            {
                MotorLogicPowerState = SystemState.Unknown;
            }
            else
            {
                if (movementController.MotorLogicPowerOn)
                {
                    MotorLogicPowerState = SystemState.OK;
                }
                else
                {
                    MotorLogicPowerState = SystemState.Warning;
                }
            }
        }
        private void UpdateMotorDrivePowerState()
        {
            if (RespondingState != SystemState.OK)
            {
                MotorDrivePowerState = SystemState.Unknown;
            }
            else
            {
                if (movementController.MotorDrivePowerOn &&
                    !movementController.Warnings.HasFlag(MovementControllerWarnings.EmergencyStopActivatedHasOccurred))
                {
                    MotorDrivePowerState = SystemState.OK;
                }
                else
                {
                    MotorDrivePowerState = SystemState.Warning;
                }
            }
        }
        private void UpdateEmergencyStopState()
        {
            if (RespondingState != SystemState.OK)
            {
                EmergencyStopState = SystemState.Unknown;
            }
            else
            {
                if (movementController.Warnings.HasFlag(MovementControllerWarnings.EmergencyStopActivatedHasOccurred))
                {
                    EmergencyStopState = SystemState.Warning;
                }
                else
                {
                    EmergencyStopState = SystemState.OK;
                }
            }
        }

        #endregion

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
