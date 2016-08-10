using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Adapa.Mould;

namespace AdapaHMI.Managers
{
    public class TemperatureStateManager : ISystemState, INotifyPropertyChanged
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

        public bool IsResponding
        {
            get
            {
                return temperatureSensorModule.IsResponding;
            }
        }

        public ReadOnlyCollection<SystemState> TemperatureStates
        {
            get
            {
                return Array.AsReadOnly(temperatureStates);
            }
        }
        private SystemState[] temperatureStates;

        public ReadOnlyCollection<double> Temperatures
        {
            get
            {
                return temperatureSensorModule.Temperatures;
            }
        }

        public string[] GetTemperatureSensorNames()
        {
            return temperatureSensorModuleConfiguration.TemperatureSensorNames;
        }

        private TemperatureSensorModule temperatureSensorModule;
        private TemperatureSensorModuleConfiguration temperatureSensorModuleConfiguration;

        public TemperatureStateManager(TemperatureSensorModule temperatureSensorModule, TemperatureSensorModuleConfiguration temperatureSensorModuleConfiguration)
        {
            this.temperatureSensorModule = temperatureSensorModule;
            this.temperatureSensorModuleConfiguration = temperatureSensorModuleConfiguration;

            temperatureStates = new SystemState[temperatureSensorModule.Temperatures.Count];

            UpdateState(temperatureSensorModule);

            temperatureSensorModule.PropertyChanged += TemperatureSensorModule_PropertyChanged;
        }

        private void TemperatureSensorModule_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Temperatures":
                    OnPropertyChanged("Temperatures");
                    UpdateState(sender as TemperatureSensorModule);
                    break;
                case "IsResponding":
                    OnPropertyChanged("IsResponding");
                    UpdateState(sender as TemperatureSensorModule);
                    break;
            }
        }

        private void UpdateState(TemperatureSensorModule temperatureSensorModule)
        {
            if (!temperatureSensorModule.IsResponding)
            {
                for (int i = 0; i < temperatureStates.Length; i++)
                {
                    temperatureStates[i] = SystemState.Unknown;
                }
                OnPropertyChanged("TemperatureStates");
                State = SystemState.Unknown;
                return;
            }

            SystemState worstState = SystemState.OK;
            for (int i = 0; i < temperatureStates.Length; i++)
            {
                if (temperatureSensorModule.Temperatures[i] == double.NaN)
                {
                    temperatureStates[i] = SystemState.Error;
                    if (worstState < SystemState.Error) worstState = SystemState.Error;
                }
                else if (temperatureSensorModule.Temperatures[i] >= temperatureSensorModuleConfiguration.TemperatureErrorLevels[i])
                {
                    temperatureStates[i] = SystemState.Error;
                    if (worstState < SystemState.Error) worstState = SystemState.Error;
                }
                else if (temperatureSensorModule.Temperatures[i] >= temperatureSensorModuleConfiguration.TemperatureWarningLevels[i])
                {
                    temperatureStates[i] = SystemState.Warning;
                    if (worstState < SystemState.Warning) worstState = SystemState.Warning;
                }
                else
                {
                    temperatureStates[i] = SystemState.OK;
                }
            }
            OnPropertyChanged("TemperatureStates");
            State = worstState;
        }
    }
}
