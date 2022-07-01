using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace AdapaHMI.Managers
{
    public class SequenceManager : INotifyPropertyChanged
    {
        private ShapeManager shapeManager;
        private SequenceStruct panelSequence;
        private ProjectsManager projectsManager;


        //#region Expose ShapeManager members
        //public double[] ShapePositionsMM { get { return shapeManager.ShapePositionsMM; } }
        //public double[] FileShapePositionsMM { get { return shapeManager.FileShapePositionsMM; } }
        //public bool IsValid { get { return shapeManager.IsValid; } }
        //public TimeSpan ShapingTime { get { return shapeManager.ShapingTime; } }
        //public TimeSpan MinimumShapingTime { get { return shapeManager.MinimumShapingTime; } }
        //public TimeSpan MaximumShapingTime { get { return shapeManager.MaximumShapingTime; } }
        //public double ShapeDistance { get { return shapeManager.ShapeDistance; } }
        //public TimeSpan HomingTime {  get { return shapeManager.HomingTime; } }
        //public TimeSpan MinimumHomingTime {  get { return shapeManager.MinimumHomingTime; } }
        //public TimeSpan MaximumHomingTime {  get { return shapeManager.MaximumHomingTime; } }
        //public double HomeDistance { get { return shapeManager.HomeDistance; } }
        //public bool IsAtHome { get { return shapeManager.IsAtHome; } }
        //public bool CanShape { get { return shapeManager.CanShape; } }
        //public int[] ToMovePositions { get { return shapeManager.ToMovePositions; } }
        //public int ShapingVelocity { get { return shapeManager.ShapingVelocity; } }
        //public int[] HomePositions { get { return shapeManager.HomePositions; } }
        //public int HomingVelocity { get { return shapeManager.HomingVelocity; } }
        //public int[] ShapePositions { get { return shapeManager.ShapePositions; } }

        //#endregion

        private int sequenceIndex;
        public int SequenceIndex 
        {
            get
            {
                return sequenceIndex;
            }
            
            private set
            {
                if (value > panelSequence.PanelNames.Length -1)
                {
                    sequenceIndex = panelSequence.PanelNames.Length -1;
                }
                else
                {
                    sequenceIndex = value;
                }
            }
        } //Points at target panel
        public string CurrentPanelName 
        {
            get
            {
                //If SequenceIndex is 0, previous panel is Home
                return panelSequence.PanelNames[SequenceIndex - 1];
            }
        }
        public string TargetPanelName
        {
            get
            {
                return panelSequence.PanelNames[SequenceIndex];
            }
        }

        public bool BetweenShapes { get; private set; }
        private bool towardsNext;
        private bool towardsPrevious;

        public SequenceManager(ShapeManager shapeManager, ProjectsManager projectsManager)
        {
            this.shapeManager = shapeManager;
            this.projectsManager = projectsManager;

            projectsManager.PropertyChanged += ProjectsManager_PropertyChanged;
        }
        
        private void ProjectsManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "SelectedSequence":
                    panelSequence = projectsManager.SequencePanels;
                    SequenceIndex = 0; //Reset the index
                    shapeManager.SetShapePositions(getTargetPanelPositions(), true); //Load the firstr panel to shape
                    break;
            }
        }
        public string GetCurrentPanelName()
        {
            if (SequenceIndex == 0)
            {
                return "Home";
            }
            else
            {
                return panelSequence.PanelNames[SequenceIndex - 1];
            }
        }

        public string GetTargetPanelName()
        {
            return panelSequence.PanelNames[SequenceIndex];
        }

        private double[] getTargetPanelPositions()
        {
            string projectName = projectsManager.SelectedProject;
            string sequenceName = projectsManager.SelectedSequence;
            string panelName = panelSequence.PanelNames[SequenceIndex];
            return projectsManager.GetPanelSequencePositions(projectName, sequenceName, panelName);
        }

        internal void SetPosForNextPanel()
        {
            shapeManager.SetShapePositions(getTargetPanelPositions(), true);
            BetweenShapes = true;
            towardsNext = true;
        }

        internal void SetPosForPrevPanel()
        {
            SequenceIndex--;
            shapeManager.SetShapePositions(getTargetPanelPositions(), true);
            BetweenShapes = true;
            towardsNext = false;
        }

        internal void UpdateSequenceIndex()
        {
            BetweenShapes = false;
            if (towardsNext)
            {
                SequenceIndex++;
            }
        }

        internal void LoadNextPanel()
        {
            SequenceIndex++;
            BetweenShapes = false;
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
