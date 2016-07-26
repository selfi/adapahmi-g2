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

using System.ComponentModel;

namespace AdapaHMI
{
    /*/// <summary>
    /// This clase serves a base clase for temperature sensors.
    /// The readTemperatures() must be implemented in the derived class.
    /// The class implements a timer that executes readTemperatures after a given measurement interval.
    /// The class also implements the INotifyPropertyChanged interface. 
    /// Events can be raised using OnPropertyChanged(string propertyName) method.
    /// </summary>
    public abstract class TemperatureSensorDevice: INotifyPropertyChanged
    {
        private ThermocoupleModule temperatureSensorModule;
        System.Timers.Timer readTemperatureTimer;
        protected double measurementInterval = 500;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName = "")
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }

        public TemperatureSensorDevice()
        {
        }

        protected void initializeTimer()
        {
            readTemperatureTimer = new System.Timers.Timer(measurementInterval);
            readTemperatureTimer.SynchronizingObject = null;
            readTemperatureTimer.Elapsed += OnTimedEvent;
            readTemperatureTimer.Enabled = true;
        }

        void OnTimedEvent(object source, System.Timers.ElapsedEventArgs e)
        {
            readTemperatureTimer.Stop(); // Stop the timer to avoid the even from triggering before the measurements are taken. 
                                         // This might happen specially if one of the channels is faulty, due to timeouts.
            readTemperatures();
            readTemperatureTimer.Start(); // Restart the timer
        }

        protected abstract void readTemperatures();
    }*/
}
