using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace AdapaHMI.Managers
{
    public struct SequenceStruct
    {
        public SequenceStruct(string[] panelPaths)
        {
            PanelPaths = panelPaths;
        }

        public string[] PanelPaths { get; }
    }
    public class SequenceManager : INotifyPropertyChanged
    {
        public ShapeManager shapeManager; //This should be private, but it'd require a reimplementation of MovementPopup that does not take shape manager as a parameter
        private SequenceStruct panelSequence;
        #region Expose ShapeManager members
        public double[] ShapePositionsMM { get { return shapeManager.ShapePositionsMM; } }
        public double[] FileShapePositionsMM { get { return shapeManager.FileShapePositionsMM; } }
        public bool IsValid { get { return shapeManager.IsValid; } }
        public TimeSpan ShapingTime { get { return shapeManager.ShapingTime; } }
        public TimeSpan MinimumShapingTime { get { return shapeManager.MinimumShapingTime; } }
        public TimeSpan MaximumShapingTime { get { return shapeManager.MaximumShapingTime; } }
        public double ShapeDistance { get { return shapeManager.ShapeDistance; } }
        public TimeSpan HomingTime {  get { return shapeManager.HomingTime; } }
        public TimeSpan MinimumHomingTime {  get { return shapeManager.MinimumHomingTime; } }
        public TimeSpan MaximumHomingTime {  get { return shapeManager.MaximumHomingTime; } }
        public double HomeDistance { get { return shapeManager.HomeDistance; } }
        public bool IsAtHome { get { return shapeManager.IsAtHome; } }
        public bool CanShape { get { return shapeManager.CanShape; } }
        public int[] ToMovePositions { get { return shapeManager.ToMovePositions; } }
        public int ShapingVelocity { get { return shapeManager.ShapingVelocity; } }
        public int[] HomePositions { get { return shapeManager.HomePositions; } }
        public int HomingVelocity { get { return shapeManager.HomingVelocity; } }
        public int[] ShapePositions { get { return shapeManager.ShapePositions; } }

        #endregion


        public SequenceManager(ShapeManager shapeManager)
        {
            this.shapeManager = shapeManager;
        }
        internal void SetSequence(SequenceStruct sequenceStruct)
        {
            panelSequence = sequenceStruct;
        }
        public void SetShapingTime(TimeSpan shapingTime)
        {
            shapeManager.SetShapingTime(shapingTime);
        }
        public void SetHomingTime(TimeSpan homingTime)
        {
            shapeManager.SetHomingTime(homingTime);
        }
        public double MaxScalingFactor()
        {
            return shapeManager.MaxScalingFactor();
        }
        public void SetShapePositions(double[] NewPositions)
        {
            shapeManager.SetShapePositions(NewPositions);
        }
        public void SetPositionToMove(double completionPercentage)
        {
            shapeManager.SetPositionToMove(completionPercentage);
        }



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
