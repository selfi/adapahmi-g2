using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapaHMI.Managers
{
    public class ShapeManager : INotifyPropertyChanged
    {
        public TimeSpan ShapingTime
        {
            get
            {
                return shapingTime;
            }
            private set
            {
                if (value != shapingTime)
                {
                    shapingTime = value;
                    OnPropertyChanged("ShapingTime");
                }
            }
        }
        private TimeSpan shapingTime = TimeSpan.Zero;

        public ushort ShapingVelocity
        {
            get
            {
                return shapingVelocity;
            }
            private set
            {
                if (value != shapingVelocity)
                {
                    shapingVelocity = value;
                    OnPropertyChanged("ShapingVelocity");
                }
            }
        }
        private ushort shapingVelocity = 0;

        public TimeSpan MinimumShapingTime
        {
            get
            {
                return minimumShapingTime;
            }
            private set
            {
                if (value != minimumShapingTime)
                {
                    minimumShapingTime = value;
                    OnPropertyChanged("MinimumShapingTime");
                }
            }
        }
        private TimeSpan minimumShapingTime = TimeSpan.Zero;

        public TimeSpan MaximumShapingTime
        {
            get
            {
                return maximumShapingTime;
            }
            private set
            {
                if (value != maximumShapingTime)
                {
                    maximumShapingTime = value;
                    OnPropertyChanged("MaximumShapingTime");
                }
            }
        }
        private TimeSpan maximumShapingTime = TimeSpan.Zero;

        public ReadOnlyCollection<int> ShapePositions
        {
            get
            {
                return Array.AsReadOnly(shapePositions);
            }
        }
        private int[] shapePositions;

        public double ShapePositionsMaxTravel
        {
            get
            {
                return shapePositionsMaxTravel;
            }
            private set
            {
                if (value != shapePositionsMaxTravel)
                {
                    shapePositionsMaxTravel = value;
                    OnPropertyChanged("ShapePositionsMaxTravel");
                }
            }
        }
        private double shapePositionsMaxTravel = 0;
        private int shapePositionsMaxTravelSteps = 0;

        private ushort motorsCount;
        private double actuatorTravel; // mm
        private double actuatorLead; // mm
        private int motorStepsPerRevolution; // microsteps / rev
        private ushort maxShapingVelocity; // microsteps / s
        private double shapingVelocityResolution; // (microsteps / s) / mm
        private uint shapingAcceleration; // microsteps / s^2

        public ShapeManager(ushort motorsCount, 
            double actuatorTravel, 
            double actuatorLead, 
            int motorStepsPerRevolution, 
            ushort maxShapingVelocity, 
            double shapingVelocityResolution,
            uint shapingAcceleration)
        {
            this.motorsCount = motorsCount;
            this.actuatorTravel = actuatorTravel;
            this.actuatorLead = actuatorLead;
            this.motorStepsPerRevolution = motorStepsPerRevolution;
            this.maxShapingVelocity = maxShapingVelocity;
            this.shapingVelocityResolution = shapingVelocityResolution;
            this.shapingAcceleration = shapingAcceleration;

            shapePositions = Enumerable.Repeat(0, motorsCount).ToArray();
        }

        public void SetShapePositions(double[] positions)
        {
            if (positions == null) throw new ArgumentNullException();
            if (positions.Length != motorsCount) throw new ArgumentException();
            if (positions.Any((position) => position > actuatorTravel)) throw new ArgumentException();

            int[] newShapePositions = new int[motorsCount];
            double newShapePositionsMaxTravel = 0.0;
            int newShapePositionsMaxTravelSteps = 0;
            for (int i = 0; i < motorsCount; i++)
            {
                newShapePositions[i] = (int)Math.Round((positions[i] / actuatorLead) * motorStepsPerRevolution);
                if (newShapePositions[i] > newShapePositionsMaxTravelSteps)
                {
                    newShapePositionsMaxTravel = positions[i];
                    newShapePositionsMaxTravelSteps = newShapePositions[i];
                }
            }
            shapePositions = newShapePositions;
            OnPropertyChanged("ShapePositions");
            shapePositionsMaxTravelSteps = newShapePositionsMaxTravelSteps;
            ShapePositionsMaxTravel = newShapePositionsMaxTravel;

            UpdateMinMaxShapingTime();
            SetShapingTime(ShapingTime);
        }

        public void SetShapingTime(TimeSpan shapingTime)
        {
            // Limit the time
            if (shapingTime < MinimumShapingTime)
            {
                shapingTime = MinimumShapingTime;
            }
            else if (shapingTime > MaximumShapingTime)
            {
                shapingTime = MaximumShapingTime;
            }
            // Get velocity
            ushort shapingVelocity = GetShapingVelocity(shapingTime);
            // Limit the velocity
            ushort minShapingVelocity = GetMinimumVelocity();
            if (shapingVelocity < minShapingVelocity)
            {
                shapingVelocity = minShapingVelocity;
            }
            else if (shapingVelocity > maxShapingVelocity)
            {
                shapingVelocity = maxShapingVelocity;
            }
            shapingTime = GetShapingTime(shapingVelocity);

            ShapingVelocity = shapingVelocity;
            ShapingTime = shapingTime;
        }

        private void UpdateMinMaxShapingTime()
        {
            MinimumShapingTime = GetShapingTime(maxShapingVelocity);
            MaximumShapingTime = GetShapingTime(GetMinimumVelocity());
        }

        private ushort GetMinimumVelocity()
        {
            return (ushort)Math.Round(shapingVelocityResolution * (((double)shapePositionsMaxTravelSteps / motorStepsPerRevolution) * actuatorLead));
        }

        private TimeSpan GetShapingTime(ushort shapingVelocity)
        {
            double accelerationTime = (double)shapingVelocity / shapingAcceleration;
            double accelerationSteps = 0.5 * shapingAcceleration * accelerationTime * accelerationTime;
            if (2 * accelerationSteps > shapePositionsMaxTravelSteps)
            {
                return TimeSpan.FromSeconds((int)Math.Round(2 * Math.Sqrt(shapePositionsMaxTravelSteps / shapingAcceleration)));
            }
            else
            {
                return TimeSpan.FromSeconds((int)Math.Round(2 * accelerationTime + (shapePositionsMaxTravelSteps - 2 * accelerationSteps) / shapingVelocity));
            }
        }

        private ushort GetShapingVelocity(TimeSpan shapingTime)
        {
            double shapingTimeSeconds = shapingTime.TotalSeconds;
            double discriminant = shapingTimeSeconds * shapingTimeSeconds - (4 * (double)shapePositionsMaxTravelSteps) / shapingAcceleration;
            if (discriminant < 0)
            {
                return ushort.MaxValue;
            }
            return (ushort)Math.Round(-0.5 * shapingAcceleration * (Math.Sqrt(discriminant) - shapingTimeSeconds));
        }

        // INotifyPropertyChanged interface
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
