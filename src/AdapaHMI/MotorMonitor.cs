using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Adapa;
using Adapa.Serial;

namespace AdapaHMI
{
    public class MotorMonitor: NotifyPropertyChangedBase
    {
        MainForm mainForm;

        public MotorMonitor(MainForm mainForm)
        {
            this.mainForm = mainForm;

            motorErrorsList = new List<MotorErrorListItem>();
        }

        private volatile List<MotorErrorListItem> motorErrorsList;

        public enum MotorError
        {
            NotResponding,
            PowerFailure,
            OverTemperature,
            DriverFault,
            DriverOverCurrent,
            EncoderMisalignment
        }

        public bool MotorHasError(int motorIndex, MotorError error)
        {
            MotorErrorListItem item = new MotorErrorListItem(motorIndex + 1, error);
            return motorErrorsList.Contains(item);
        }

        public bool MotorsHaveError(MotorError error)
        {
            MotorErrorListItem[] errorItems;
            errorItems = motorErrorsList.ToArray();
            foreach (MotorErrorListItem errorItem in errorItems)
            {
                if (errorItem.Error == error)
                {
                    return true;
                }
            }
            return false;
        }

        private void UpdateHasErrors()
        {
            int errorCount = 0;
            errorCount = motorErrorsList.Count;
            if (!MovementControllerResponding || errorCount != 0)
            {
                HasErrors = true;
            }
            else
            {
                HasErrors = false;
            }
        }

        public struct MotorErrorListItem
        {
            public int Address;
            public MotorError Error;

            public MotorErrorListItem(int address, MotorError error)
            {
                Address = address;
                Error = error;
            }

            public override bool Equals(object obj)
            {
                if (!(obj is MotorErrorListItem))
                    return false;
                MotorErrorListItem item = (MotorErrorListItem)obj;

                if (this.Address == item.Address && this.Error == item.Error)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

            public override int GetHashCode()
            {
                return this.GetHashCode();
            }
        }

        #region Properties

        private bool isConnected = true;
        private bool isInitialized = false;
        private volatile bool hasErrors = false;
        private volatile bool movementControllerResponding = true;
        private volatile bool safetyStopEngaged = false;
        private volatile bool homeCalibrationNeeded = false;

        private volatile bool atPosition = false;
        private volatile bool atHome = false;
        private volatile bool moving = false;
        private volatile bool stalled = false;
        private volatile bool positionReached = false;

        public bool IsConnected
        {
            get
            {
                return isConnected;
            }
            private set
            {
                SetField(ref isConnected, value);
            }
        }
        public bool IsInitialized
        {
            get
            {
                return isInitialized;
            }
            private set
            {
                SetField(ref isInitialized, value);
            }
        }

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
                    OnPropertyChanged("HasErrors");
                }
            }
        }
        public bool MovementControllerResponding
        {
            get
            {
                return movementControllerResponding;
            }
            private set
            {
                if (movementControllerResponding != value)
                {
                    movementControllerResponding = value;
                    OnPropertyChanged("MovementControllerResponding");
                    UpdateHasErrors();
                }
            }
        }

        public bool SafetyStopEngaged
        {
            get
            {
                return safetyStopEngaged;
            }
            private set
            {
                if (safetyStopEngaged != value)
                {
                    safetyStopEngaged = value;
                    OnPropertyChanged("SafetyStopEngaged");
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
                    OnPropertyChanged("HomeCalibrationNeeded");
                }
            }
        }

        public bool AtPosition
        {
            get
            {
                return atPosition;
            }
            private set
            {
                if (atPosition != value)
                {
                    atPosition = value;
                    OnPropertyChanged("AtPosition");
                }
            }
        }
        public bool AtHome
        {
            get
            {
                return atHome;
            }
            private set
            {
                if (atHome != value)
                {
                    atHome = value;
                    OnPropertyChanged("AtHome");
                }
            }
        }
        public bool Moving
        {
            get
            {
                return moving;
            }
            private set
            {
                if (moving != value)
                {
                    moving = value;
                    OnPropertyChanged("Moving");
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
                    OnPropertyChanged("Stalled");
                }
            }
        }
        public bool PositionReached
        {
            get
            {
                return positionReached;
            }
            set
            {
                if (positionReached != value)
                {
                    positionReached = value;
                    OnPropertyChanged("PositionReached");
                }
            }
        }

        #endregion

        public async Task idleMonitor(CancellationToken ct)
        {
            while(true)
            {

                // Idle monitoring stuff
                // Start with movement controller:
                // Check if the safety stop is engaged
                // Check status:
                // - If errors check errors
                // - If warning check warnings
                // - etc
                // Check motors:
                // Check status
                // - If errors check errros
                // - If warnings, check warnings
                int result = 0;
                try
                {
                    result = await mainForm.movementController.ReadRegisterAsync(MovementController.Register.Status);
                    if (!MovementControllerResponding)
                    {
                        MovementControllerResponding = true;
                        if (((MovementController.Status)result).HasFlag(MovementController.Status.Warnings))
                        {
                            result = await mainForm.movementController.ReadRegisterAsync(MovementController.Register.Warnings);
                            if (((MovementController.Warnings)result).HasFlag(MovementController.Warnings.InitializationNeeded))
                            {
                                //Configure movement controller again
                                await InitializationPage.configureMovementControllerAsync(mainForm.movementController);
                            }
                        }
                        // The movement controller is responding again.
                            // Check if restarted
                                // If restarted setup again
                            // If communication lost check configuration
                    }
                    
                }
                catch(TimeoutException)
                {
                    // Switch off drive power
                    // Update event log (Lost connection with movementController
                    MovementControllerResponding = false;
                }

                await Task.Delay(100);
            }
        }
    }
}
