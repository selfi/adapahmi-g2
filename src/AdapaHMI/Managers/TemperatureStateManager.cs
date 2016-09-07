using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Adapa.Mould;
using System.Diagnostics;
using System.Globalization;

namespace AdapaHMI.Managers
{
    public class TemperatureStateManager : ISystemState, INotifyPropertyChanged
    {
        private static readonly TraceSource traceSource = new TraceSource("TemperatureStateManagerTraceSource");
        public static TraceSource TraceSource
        {
            get
            {
                return traceSource;
            }
        }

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
                    if (temperatureSensorModule.IsResponding)
                    {
                        TraceSource.TraceEvent(TraceEventType.Information, 0, "Temperature sensor module started responding.");
                    }
                    else
                    {
                        TraceSource.TraceEvent(TraceEventType.Error, 0, "Temperature sensor module stopped responding.");
                    }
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
                State = SystemState.Error;
                return;
            }

            ReadOnlyCollection<double> temperatures = temperatureSensorModule.Temperatures;

            SystemState worstState = SystemState.OK;
            for (int i = 0; i < temperatureStates.Length; i++)
            {
                if (temperatures[i] == double.NaN)
                {
                    if (temperatureStates[i] != SystemState.Unknown)
                    {
                        TraceSource.TraceEvent(TraceEventType.Error, 0, "Temperature read from channel " + temperatureSensorModuleConfiguration.TemperatureChannels[i] + " (" + temperatureSensorModuleConfiguration.TemperatureSensorNames[i] + ") failed.");
                        temperatureStates[i] = SystemState.Unknown;
                    }
                    if (worstState < SystemState.Error) worstState = SystemState.Error;
                    continue;
                }

                SystemState temperatureState = temperatureStates[i];
                if (temperatureState == SystemState.Unknown)
                {
                    temperatureState = SystemState.Error; // Assume the worst if it was previously not responding
                }

                if (temperatureState == SystemState.OK)
                {
                    if (temperatures[i] >= temperatureSensorModuleConfiguration.TemperatureErrorOnLevels[i])
                    {
                        temperatureState = SystemState.Error;
                    }
                    else if (temperatures[i] >= temperatureSensorModuleConfiguration.TemperatureWarningOnLevels[i])
                    {
                        temperatureState = SystemState.Warning;
                    }
                }
                else if (temperatureState == SystemState.Warning)
                {
                    if (temperatures[i] <= temperatureSensorModuleConfiguration.TemperatureWarningOffLevels[i])
                    {
                        temperatureState = SystemState.OK;
                    }
                    else if (temperatures[i] >= temperatureSensorModuleConfiguration.TemperatureErrorOnLevels[i])
                    {
                        temperatureState = SystemState.Error;
                    }
                }
                else if (temperatureState == SystemState.Error)
                {
                    if (temperatures[i] <= temperatureSensorModuleConfiguration.TemperatureWarningOffLevels[i])
                    {
                        temperatureState = SystemState.OK;
                    }
                    else if (temperatures[i] <= temperatureSensorModuleConfiguration.TemperatureErrorOffLevels[i])
                    {
                        temperatureState = SystemState.Warning;
                    }
                }

                if (temperatureStates[i] != temperatureState)
                {
                    TraceEventType eventType = TraceEventType.Information;
                    if (temperatureState == SystemState.Warning)
                    {
                        eventType = TraceEventType.Warning;
                    }
                    else if (temperatureState == SystemState.Error)
                    {
                        eventType = TraceEventType.Error;
                    }
                    NumberFormatInfo nfi = new NumberFormatInfo();
                    nfi.NumberDecimalSeparator = ".";
                    nfi.NumberGroupSeparator = "";
                    nfi.NumberDecimalDigits = 1;
                    TraceSource.TraceEvent(eventType, 0, "Temperature level on channel " + temperatureSensorModuleConfiguration.TemperatureChannels[i] + " (" + temperatureSensorModuleConfiguration.TemperatureSensorNames[i] + ") changed to " + temperatureState + " with a temperature of " + temperatures[i].ToString("F1", nfi) + " °C.");
                    temperatureStates[i] = temperatureState;
                }
                if (worstState < temperatureStates[i]) worstState = temperatureStates[i];
            }
            OnPropertyChanged("TemperatureStates");
            State = worstState;
        }
    }
}
