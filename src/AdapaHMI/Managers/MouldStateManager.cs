using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapaHMI.Managers
{
    /// <summary>
    /// handles the state of the mould
    /// </summary>
    public class MouldStateManager : ISystemState, INotifyPropertyChanged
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

        private List<ISystemState> systemStates;

        MovementControllerStateManager movementControllerStateManager;

        public MouldStateManager(MovementControllerStateManager movementControllerStateManager,
            MotorsStateManager motorsStateManager,
            LaserProjectorStateManager laserProjectorStateManager,
            TemperatureStateManager temperatureStateManager)
        {
            this.movementControllerStateManager = movementControllerStateManager;

            systemStates = new List<ISystemState>();
            systemStates.Add(movementControllerStateManager);
            systemStates.Add(motorsStateManager);
            if (laserProjectorStateManager != null)
            {
                systemStates.Add(laserProjectorStateManager);
            }
            if (temperatureStateManager != null)
            {
                systemStates.Add(temperatureStateManager);
            }

            UpdateState();

            // Add event liseners
            movementControllerStateManager.PropertyChanged += StateChanged;
            motorsStateManager.PropertyChanged += StateChanged;
            if (laserProjectorStateManager != null)
            {
                laserProjectorStateManager.PropertyChanged += StateChanged;
            }
            if (temperatureStateManager != null)
            {
                temperatureStateManager.PropertyChanged += StateChanged;
                temperatureStateManager.PropertyChanged += TemperatureStateManagerStateChanged;
            }
        }

        private void StateChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "State":
                    UpdateState();
                    break;
            }
        }

        private void UpdateState()
        {
            if (systemStates.Any((system) => system.State == SystemState.Error))
            {
                State = SystemState.Error;
            }
            else if (systemStates.Any((system) => system.State == SystemState.Warning))
            {
                State = SystemState.Warning;
            }
            else
            {
                State = SystemState.OK;
            }
        }

        private void TemperatureStateManagerStateChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "TemperatureStates":
                    HandleTemperatureState(sender as TemperatureStateManager);
                    break;
            }
        }

        private async void HandleTemperatureState(TemperatureStateManager temperatureStateManager)
        {
            if (temperatureStateManager.State == SystemState.Error)
            {
                if (movementControllerStateManager.MovementState != MovementState.Idle && movementControllerStateManager.RespondingState == SystemState.OK)
                {
                    try
                    {
                        await movementControllerStateManager.StopMovementAsync();
                    }
                    catch (TimeoutException)
                    {
                    } 
                }
                else if (movementControllerStateManager.MotorDrivePowerState == SystemState.OK && movementControllerStateManager.RespondingState == SystemState.OK)
                {
                    try
                    {
                        await movementControllerStateManager.SetDrivePowerAsync(false);
                    }
                    catch (TimeoutException)
                    {
                    }
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
