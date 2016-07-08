using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;

namespace AdapaHMI
{
    public class mouldMonitor: INotifyPropertyChanged
    {
        MainForm mainForm;

        public mouldMonitor(MainForm mainForm)
        {
            this.mainForm = mainForm;
        }
        // INotifyPropertyChanged interface
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string propertyName)
        {
            if(PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }


        #region Properties

        private volatile bool hasErrors = false;
        private volatile bool movementControllerResponding = false;
        private volatile bool motorDrivePowerOn = false;
        private volatile bool emergencyStopEngaged = false;
        private volatile bool homeCalibrationNeeded = false;
        private volatile bool stalled = false;

        public bool HasErrors
        {
            get
            {
                return hasErrors;
            }
            private set
            {
                if (hasErrors != value)
                {
                    hasErrors = value;
                }
            }
        }

        public bool MotorDrivePowerOn
        {
            get
            {
                return motorDrivePowerOn;
            }
            private set
            {
                if (motorDrivePowerOn != value)
                {
                    motorDrivePowerOn = value;
                }
            }
        }

        public bool EmergencyStopEngaged
        {
            get
            {
                return emergencyStopEngaged;
            }
            private set
            {
                if (emergencyStopEngaged != value)
                {
                    emergencyStopEngaged = value;
                }
            }
        }

        public bool HomeCalibrationNeeded
        {
            get
            {
                return homeCalibrationNeeded;
            }
            private set
            {
                if (homeCalibrationNeeded != value)
                {
                    homeCalibrationNeeded = value;
                }
            }
        }

        public bool Stalled
        {
            get
            {
                return stalled;
            }
            set
            {
                if (stalled != value)
                {
                    stalled = value;
                }
            }
        }

        #endregion
    }
}