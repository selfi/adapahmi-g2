using System;
using System.Windows;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Advantech.Common;
using Advantech.Adam;

using AdapaHMI.Resources;
using System.ComponentModel;

namespace AdapaHMI
{
    class TemperatureSensorManager: INotifyPropertyChanged
    {
        private TemperatureSensorModule temperatureSensorModule;
        System.Timers.Timer readTemperatureTimer;
        const double measurementInterval = 500;

        internal bool isRunning;

        private List<float> temperatureList;
        public List<float> TemperatureList
        {
            get
            {
                return temperatureList;
            }
        }
        const float changeThreshold = 0F;
        const float maximumTemperature = 220;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName = "")
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }

        public TemperatureSensorManager()
        {
            temperatureList = new List<float>();

            for (int i = 0; i < Properties.Settings.Default.TemperatureSensorCount; i++)
            {
                temperatureList.Add(float.NaN);
            }

            IninitalizeTemperatureSensorModule();

            readTemperatureTimer = new System.Timers.Timer(measurementInterval);
            readTemperatureTimer.Elapsed += OnTimedEvent;
            readTemperatureTimer.Enabled = true;
            readTemperatureTimer.Start();
        }



        public void IninitalizeTemperatureSensorModule()
        {
            if (Properties.Settings.Default.TemperatureSensorModuleAvailable)
            {
                temperatureSensorModule = new TemperatureSensorModule(Properties.Settings.Default.TemperatureSensorModuleComPortNumber, Properties.Settings.Default.TemperatureSensorCount, 1);
                temperatureSensorModule.Connect();
            }
        }

        void OnTimedEvent(object source, System.Timers.ElapsedEventArgs e)
        {
            readTemperatures();
        }

        public void readTemperatures ()
        {
            bool updateNeeded = false;

            for (int i = 0; i < (Properties.Settings.Default.TemperatureSensorCount); i++)
            {
                float temperature;
                if (temperatureSensorModule.GetTemperature(i, out temperature))
                {
                    //if ((temperature > (temperatureList[i] + changeThreshold)) || (temperature < (temperatureList[i] - changeThreshold)) || float.IsNaN(TemperatureList[i]))
                    //{
                    temperatureList[i] = temperature;
                    //updateNeeded = true;
                    //}
                }
                else
                {
                    temperatureList[i] = float.NaN;
                }
            }
            OnPropertyChanged("TemperatureChanged");
            if (updateNeeded)
            {
                OnPropertyChanged("TemperatureChanged");
            }
            if (temperatureList.Exists(t => t > maximumTemperature))
            {
                OnPropertyChanged("MaxTemperatureExceeded");
            }

            readTemperatureTimer.Start();
        }
    }
}
