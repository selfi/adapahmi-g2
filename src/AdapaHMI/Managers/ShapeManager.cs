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
        public bool IsAtShape
        {
            get
            {
                return isAtShape;
            }
            private set
            {
                if (value != isAtShape)
                {
                    isAtShape = value;
                    OnPropertyChanged("IsAtShape");
                }
            }
        }
        private bool isAtShape = false;

        public bool IsAtHome
        {
            get
            {
                return isAtHome;
            }
            private set
            {
                if (value != isAtHome)
                {
                    isAtHome = value;
                    OnPropertyChanged("IsAtHome");
                }
            }
        }
        private bool isAtHome = false;

        public bool CanShape
        {
            get
            {
                return canShape;
            }
            private set
            {
                if (value != canShape)
                {
                    canShape = value;
                    OnPropertyChanged("CanShape");
                }
            }
        }
        private bool canShape = false;

        public bool IsValid
        {
            get
            {
                return isValid;
            }
            private set
            {
                if (value != isValid)
                {
                    isValid = value;
                    OnPropertyChanged("IsValid");
                }
            }
        }
        private bool isValid = false;

        private double maxScalingFactor;

        #region Shaping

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
        private ushort shapingVelocity = 1;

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

        public double ShapeDistance
        {
            get
            {
                return shapeDistance;
            }
            private set
            {
                if (value != shapeDistance)
                {
                    shapeDistance = value;
                    OnPropertyChanged("ShapeDistance");
                }
            }
        }
        private double shapeDistance = 0.0;

        private int shapeTravel;
        private ushort minShapingVelocity;

        #endregion

        #region Homing

        public TimeSpan HomingTime
        {
            get
            {
                return homingTime;
            }
            private set
            {
                if (value != homingTime)
                {
                    homingTime = value;
                    OnPropertyChanged("HomingTime");
                }
            }
        }
        private TimeSpan homingTime = TimeSpan.Zero;

        public ushort HomingVelocity
        {
            get
            {
                return homingVelocity;
            }
            private set
            {
                if (value != homingVelocity)
                {
                    homingVelocity = value;
                    OnPropertyChanged("HomingVelocity");
                }
            }
        }
        private ushort homingVelocity = 1;

        public TimeSpan MinimumHomingTime
        {
            get
            {
                return minimumHomingTime;
            }
            private set
            {
                if (value != minimumHomingTime)
                {
                    minimumHomingTime = value;
                    OnPropertyChanged("MinimumHomingTime");
                }
            }
        }
        private TimeSpan minimumHomingTime = TimeSpan.Zero;

        public TimeSpan MaximumHomingTime
        {
            get
            {
                return maximumHomingTime;
            }
            private set
            {
                if (value != maximumHomingTime)
                {
                    maximumHomingTime = value;
                    OnPropertyChanged("MaximumHomingTime");
                }
            }
        }
        private TimeSpan maximumHomingTime = TimeSpan.Zero;

        public double HomeDistance
        {
            get
            {
                return homeDistance;
            }
            private set
            {
                if (value != homeDistance)
                {
                    homeDistance = value;
                    OnPropertyChanged("HomeDistance");
                }
            }
        }
        private double homeDistance = 0.0;

        private int homeTravel;
        private ushort minHomingVelocity;

        #endregion

        public double[] FileShapePositionsMM
        {
            get
            {
                lock (positionsLock)
                {
                    if (fileShapePositions == null)
                    {
                        return null;
                    }
                    return fileShapePositions.Clone() as double[];
                }
            }
        }
        public int[] FileShapePositions
        {
            get
            {
                return TravelFromDistance(fileShapePositions);
            }
        }
        private double[] fileShapePositions = null;
        public double[] ShapePositionsMM
        {
            get
            {
                lock (positionsLock)
                {
                    if (shapePositions == null)
                    {
                        return null;
                    }
                    return DistanceFromTravel(shapePositions);
                }
            }
        }

        public int[] ShapePositions
        {
            get
            {
                lock (positionsLock)
                {
                    if (shapePositions == null)
                    {
                        return null;
                    }
                    return shapePositions.Clone() as int[];
                }
            }
        }
        public int[] HomePositions
        {
            //to protect it from reading this value without returning null
            get
            {
                lock (positionsLock)
                {
                    return homePositions.Clone() as int[];
                }
            }
        }
        public int[] EndStopPositions
        {
            get
            {
                lock (positionsLock)
                {
                    if (endStopPositions == null)
                    {
                        return null;
                    }
                    return endStopPositions.Clone() as int[];
                }
            }
        }
        public int[] ToMovePositions
        {
            get
            {
                lock (positionsLock)
                {
                    if (shapePositions == null)
                    {
                        return null;
                    }
                    return toMovePositions.Clone() as int[];
                }
            }
        }

        private int[] toMovePositions = null;
        private int[] shapePositions = null;
        private int[] mouldPositions = null;
        private int[] homePositions;
        private int[] endStopPositions = null;

        private double[] pitchCorrectionRatios = null;

        private object positionsLock = new object();
        private bool hasNewHomePosition = false; //used when the HomePositions vector has to be changed

        private PositionsManager positionsManager;
        private MovementControllerStateManager movementControllerStateManager;

        private ushort motorsCount;
        private double actuatorTravel; // mm
        private double actuatorLead; // mm
        private int motorStepsPerRevolution; // microsteps / rev
        public ushort MaxVelocity
        {
            get
            {
                return maxVelocity;
            }
        }
        private ushort maxVelocity; // microsteps / s
        private double minVelocityResolution; // (microsteps / s) / mm
        private uint acceleration; // microsteps / s^2

        private void shapemanager(
            MovementControllerStateManager movementControllerStateManager, //needed to know the "home" position
            PositionsManager positionsManager,
            ushort motorsCount,
            double actuatorTravel,
            double actuatorLead,
            int motorStepsPerRevolution,
            ushort maxVelocity,
            double minVelocityResolution,
            uint acceleration)
        {
            if (positionsManager == null) throw new ArgumentNullException();
            if (!positionsManager.Synchronized) throw new ArgumentException();

            this.positionsManager = positionsManager;
            this.movementControllerStateManager = movementControllerStateManager;

            this.motorsCount = motorsCount;
            this.actuatorTravel = actuatorTravel;
            this.actuatorLead = actuatorLead;
            this.motorStepsPerRevolution = motorStepsPerRevolution;
            this.maxVelocity = maxVelocity;
            this.minVelocityResolution = minVelocityResolution;
            this.acceleration = acceleration;

            this.homePositions = movementControllerStateManager.HomePosition; //Enumerable.Repeat(0, motorsCount).ToArray();

            this.pitchCorrectionRatios = Enumerable.Repeat(1.0, this.motorsCount).ToArray(); //initialize array to 1.0 before the actual correction is loaded

            UpdateMouldPositions();
            positionsManager.PropertyChanged += PositionsManager_PropertyChanged;
            movementControllerStateManager.PropertyChanged += MovementControllerStateManager_PropertyChanged;
        }

        public ShapeManager(
                MovementControllerStateManager movementControllerStateManager, //needed to know the "home" position
                PositionsManager positionsManager,
                ushort motorsCount,
                double actuatorTravel,
                double actuatorLead,
                int motorStepsPerRevolution,
                ushort maxVelocity,
                double minVelocityResolution,
                uint acceleration)
        {
            shapemanager(movementControllerStateManager, positionsManager, motorsCount, actuatorTravel, actuatorLead, motorStepsPerRevolution, maxVelocity, minVelocityResolution, acceleration);
        }


        public ShapeManager(ShapeManager shapeManager)
        {
            shapemanager(shapeManager.movementControllerStateManager, shapeManager.positionsManager, shapeManager.motorsCount, shapeManager.actuatorTravel, shapeManager.actuatorLead, shapeManager.motorStepsPerRevolution, shapeManager.maxVelocity, shapeManager.minVelocityResolution, shapeManager.acceleration);
        }
        private void MovementControllerStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "ChangingHomeIsAllowed":
                    break;
                case "ChangingHomeIsNotAllowed":
                    break;
                case "NewHomePosition":
                    if (!homePositions.SequenceEqual(movementControllerStateManager.HomePosition) && !hasNewHomePosition)
                    {
                        hasNewHomePosition = true;         //lock?               
                        UpdateMouldPositions();
                    }
                    break;
            }
        }

        private void PositionsManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Positions":
                case "Synchronized":
                    UpdateMouldPositions();
                    break;
            }
        }

        private void UpdateMouldPositions()
        {
            lock (positionsLock)
            {
                homePositions = movementControllerStateManager.HomePosition;
                if (positionsManager.Synchronized)
                {
                    int[] positions = positionsManager.Positions; //current position
                    //compare the current position with the last stored value
                    if (mouldPositions == null || !Enumerable.SequenceEqual(mouldPositions, positions) || hasNewHomePosition)
                    {
                        mouldPositions = positions;

                        IsAtHome = Enumerable.SequenceEqual(mouldPositions, homePositions);
                        if (IsAtHome)
                        {
                            IsAtShape = false;
                            if (shapePositions != null)
                            {
                                CanShape = true;
                            }
                        }
                        //if not home
                        else
                        {
                            //because one actuator is in an invalid position
                            if (mouldPositions.Any((pos) => pos < 0))
                            {
                                CanShape = false;
                                IsAtShape = false;
                            }
                            //because is in a shape
                            //shape position is assigned when a panel is clicked,
                            //and the alternate home position can be selected only when in the "PanelPage" view,
                            //this means that the alternateHome flag can be selected only inside here,
                            //after the shapePosition has been set
                            else if (shapePositions != null)
                            {
                                //could have not reached the target shape position
                                IsAtShape = Enumerable.SequenceEqual(mouldPositions, shapePositions);
                                //because I have a NEW home
                                if (hasNewHomePosition)
                                {
                                    //essentially I'm neither AtHome nor AtShape right how
                                    //I need to go Home (the new one) first
                                    CanShape = false;
                                    IsAtShape = false;
                                }
                            }
                        }
                        hasNewHomePosition = false;
                        UpdateProperties();

                    }
                    IsValid = true;
                }
                else
                {
                    IsValid = false;
                }
            }
        }

        private void UpdateProperties()
        {
            UpdateShapingProperties();
            UpdateHomingProperties();
            OnPropertyChanged("UpdateProperties"); //notify the view
        }
        private void UpdateShapingProperties()
        {
            if (shapePositions != null)
            {
                int index;
                shapeTravel = GetMaximumTravel(mouldPositions, toMovePositions, out index);
                ShapeDistance = DistanceFromTravel(shapeTravel, pitchCorrectionRatios[index]);
                MinimumShapingTime = GetMovementTime(shapeTravel, maxVelocity);
                minShapingVelocity = GetMinimumVelocity(ShapeDistance);
                MaximumShapingTime = GetMovementTime(shapeTravel, minShapingVelocity);

                TimeSpan shapingTime = ShapingTime;
                SetShapingTime(shapingTime);
            }
        }
        private void UpdateHomingProperties()
        {
            int index;
            homeTravel = GetMaximumTravel(mouldPositions, homePositions, out index);
            HomeDistance = DistanceFromTravel(homeTravel, pitchCorrectionRatios[index]);
            MinimumHomingTime = GetMovementTime(homeTravel, maxVelocity);
            minHomingVelocity = GetMinimumVelocity(HomeDistance);
            MaximumHomingTime = GetMovementTime(homeTravel, minHomingVelocity);

            TimeSpan homingTime = HomingTime;
            SetHomingTime(homingTime);
        }

        public void SetShapePositions(double[] positions, bool original = false, double maxScaling = 1)
        {
            if (original)
            {
                fileShapePositions = (double[])positions.Clone();
            }
            this.maxScalingFactor = maxScaling;
            SetShapePositions(positions);
        }

        public void ValidateShapePositions(double[] positions)
        {
            if (positions == null) throw new ArgumentNullException("The positions are invalid");
            if (positions.Length != motorsCount) throw new ArgumentException("The positions don't match the motors number");
            if (positions.Any((position) => position < 0.0 || position > actuatorTravel)) throw new ArgumentException("One or more positions are negative or exceed the max travel");
        }

        public void ValidateShapeToShapePositions(double[] positions)
        {
            var distShapePositions = DistanceFromTravel(shapePositions);
            for (int i = 0; i < positions.Length; i++)
            {
                if (Math.Abs(positions[i] - distShapePositions[i]) >= Properties.Settings.Default.ShapeToShapeThreshold)
                {
                    throw new ArgumentException("The selected panel and current panel are too different");
                }
            }
        }
        public void SetShapePositions(double[] positions) 
        {
            try
            {
                ValidateShapePositions(positions);
                if (IsAtShape)
                {
                    ValidateShapeToShapePositions(positions);
                }
            }
            catch
            {
                throw; //Just elevate the error
            }

            int[] newShapePositions = TravelFromDistance(positions);

            lock (positionsLock)
            {
                if (shapePositions == null || !Enumerable.SequenceEqual(shapePositions, newShapePositions))
                {
                    shapePositions = newShapePositions;
                    toMovePositions = shapePositions.Clone() as int[];
                    OnPropertyChanged("ShapePositions");
#if SHAPE2SHAPE
                    //Shape to shape block
                    IsAtShape = Enumerable.SequenceEqual(mouldPositions, shapePositions);
                    CanShape = !IsAtShape;
#else
                    if (!IsAtHome)
                    {
                        //Don't change IsAtShape status
                        IsAtShape = Enumerable.SequenceEqual(mouldPositions, shapePositions);
                        if (!IsAtShape)
                        {
                            CanShape = false;
                        }
                    }
                    else
                    {
                        CanShape = true;
                    }
#endif
                    UpdateShapingProperties();
                }
            }
        }

        public bool IsShapeSelectedShape()
        {
            return Enumerable.SequenceEqual(mouldPositions, shapePositions);
        }
        public void SetPositionToMove(double completionRate)
        {
            if (completionRate > this.MaxScalingFactor()) throw new ArgumentException("The completion factor chosen exceeds the maximum allowed.");
            lock (positionsLock)
            {
                for (int i = 0; i < motorsCount; i++)
                {
                    toMovePositions[i] = TravelFromDistance(FileShapePositionsMM[i] * completionRate, pitchCorrectionRatios[i]);
                }
            }
            UpdateShapingProperties();
        }
        public void SetEndStopPositions(double[] positions)
        {
            if (positions == null) throw new ArgumentNullException();
            if (positions.Length != motorsCount) throw new ArgumentException();
            if (positions.Any((position) => position > 0.0 || position < -actuatorTravel)) throw new ArgumentException();

            int[] newEndStopPositions = new int[motorsCount];
            for (int i = 0; i < motorsCount; i++)
            {
                newEndStopPositions[i] = TravelFromDistance(positions[i], pitchCorrectionRatios[i]);
            }

            lock (positionsLock)
            {
                if (endStopPositions == null || !Enumerable.SequenceEqual(endStopPositions, newEndStopPositions))
                {
                    endStopPositions = newEndStopPositions;
                    OnPropertyChanged("EndStopPositions");
                }
            }
        }

        public void SetPitchCorrectionRatios(double[] ratios)
        {
            if (ratios == null) throw new ArgumentNullException();
            if (ratios.Length != motorsCount) throw new ArgumentException();
            if (ratios.Any((ratio) => ratio < 0.0)) throw new ArgumentException();

            this.pitchCorrectionRatios = ratios;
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
            ushort shapingVelocity = GetMovementVelocity(shapeTravel, shapingTime);
            // Limit the velocity
            if (shapingVelocity < minShapingVelocity)
            {
                shapingVelocity = minShapingVelocity;
            }
            else if (shapingVelocity > maxVelocity)
            {
                shapingVelocity = maxVelocity;
            }
            shapingTime = GetMovementTime(shapeTravel, shapingVelocity);

            ShapingVelocity = shapingVelocity;
            ShapingTime = shapingTime;
        }

        public void SetHomingTime(TimeSpan homingTime)
        {
            // Limit the time
            if (homingTime < MinimumHomingTime)
            {
                homingTime = MinimumHomingTime;
            }
            else if (homingTime > MaximumHomingTime)
            {
                homingTime = MaximumHomingTime;
            }
            // Get velocity
            ushort homingVelocity = GetMovementVelocity(homeTravel, homingTime);
            // Limit the velocity
            if (homingVelocity < minHomingVelocity)
            {
                homingVelocity = minHomingVelocity;
            }
            else if (homingVelocity > maxVelocity)
            {
                homingVelocity = maxVelocity;
            }
            homingTime = GetMovementTime(homeTravel, homingVelocity);

            HomingVelocity = homingVelocity;
            HomingTime = homingTime;
        }

        public double MaxScalingFactor()
        {
            lock (positionsLock)
            {
#if XML
                return maxScalingFactor;
#else
                return this.actuatorTravel/fileShapePositions.Max(); 
#endif
            }
        }

#region Math functions
        
        private int TravelFromDistance(double distance, double pitchCorrectionRatio)
        {
            return (int)Math.Round(distance * motorStepsPerRevolution / (actuatorLead * pitchCorrectionRatio));
        }
        private int[] TravelFromDistance(double[] distance)
        {
            int[] positions = new int[distance.Length];
            for (int i = 0; i < distance.Length; i++)
            {
                positions[i] = TravelFromDistance(distance[i], pitchCorrectionRatios[i]);
            }
            return positions;
        }
        private double DistanceFromTravel(int travel, double pitchCorrectionRatio)
        {
            return ((double)travel / motorStepsPerRevolution) * actuatorLead * pitchCorrectionRatio;
        }
        private double[] DistanceFromTravel(int[] travel)
        {
            double[] positions = new double[travel.Length];
            for (int i = 0; i < travel.Length; i++)
            {
                positions[i] = DistanceFromTravel(travel[i], pitchCorrectionRatios[i]);
            }
            return positions;
        }
        private int GetMaximumTravel(int[] positions, int[] otherPositions, out int index)
        {
            int maxTravel = 0;
            index = 0;
            for (int i = 0; i < positions.Length; i++)
            {
                int travel = Math.Abs(positions[i] - otherPositions[i]);
                if (travel > maxTravel)
                {
                    maxTravel = travel;
                    index = i;
                }
            }
            return maxTravel;
        }
        private ushort GetMinimumVelocity(double distance)
        {
            return Math.Max((ushort)1, (ushort)Math.Round(minVelocityResolution * distance));
        }
        private TimeSpan GetMovementTime(int travel, ushort velocity)
        {
            double accelerationTime = (double)velocity / acceleration;
            double accelerationSteps = 0.5 * acceleration * accelerationTime * accelerationTime;
            if (2 * accelerationSteps > travel)
            {
                return TimeSpanFromFractionalSeconds(2 * Math.Sqrt(travel / acceleration));
            }
            else
            {
                return TimeSpanFromFractionalSeconds(2 * accelerationTime + (travel - 2 * accelerationSteps) / velocity);
            }
        }
        private ushort GetMovementVelocity(int travel, TimeSpan movementTime)
        {
            double movementTimeSeconds = movementTime.TotalSeconds;
            double discriminant = movementTimeSeconds * movementTimeSeconds - (4 * (double)travel) / acceleration;
            if (discriminant < 0)
            {
                return ushort.MaxValue;
            }
            return (ushort)Math.Round(-0.5 * acceleration * (Math.Sqrt(discriminant) - movementTimeSeconds));
        }
        private TimeSpan TimeSpanFromFractionalSeconds(double seconds)
        {
            return TimeSpan.FromTicks((long)Math.Round(TimeSpan.TicksPerSecond * seconds));
        }

#endregion

#region INotifyPropertyChanged interface

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }

#endregion
    }
}
