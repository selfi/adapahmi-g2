using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Windows.Forms;

namespace AdapaHMI.Managers
{
    public class SequenceManager : INotifyPropertyChanged
    {
        private ShapeManager shapeManager;
        private SequenceStruct panelSequence;
        private ProjectsManager projectsManager;

        public bool BetweenShapes { private set; get; }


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

        public int PanelCount { get; private set; }

        private int currentShapeIndex;
        public int CurrentShapeIndex { get
            {
                return currentShapeIndex;
            }
            private set
            {
                currentShapeIndex = Math.Max(Math.Min(value, PanelCount-1), -1);
                OnPropertyChanged("CurrentShapeIndex");
            } 
        }

        private int nextShapeIndex;
        public int NextShapeIndex 
        {
            get 
            { 
                return nextShapeIndex;
            }
            private set 
            {
                nextShapeIndex = Math.Max(Math.Min(value, PanelCount), -1);
            }
        }

        public string[] PanelProjections { get; internal set; }

        public SequenceManager(ShapeManager shapeManager, ProjectsManager projectsManager)
        {
            this.shapeManager = shapeManager;
            this.projectsManager = projectsManager;
            PanelProjections = new string[] { };
            projectsManager.PropertyChanged += ProjectsManager_PropertyChanged;
        }
        
        private void ProjectsManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "SelectedSequence":
                    if (projectsManager.SelectedSequence != "")
                    {
                        panelSequence = projectsManager.SequencePanels;
                        CurrentShapeIndex = -1; //Reset the index
                        NextShapeIndex = 0;
                        PanelCount = panelSequence.PanelNames.Length;
                        try
                        {
                            projectsManager.ValidateSequencePanels();
                        }
                        catch
                        {
                            throw;
                        }
                        shapeManager.SetShapePositions(getTargetPanelPositions(), true); //Load the firstr panel to shape
                    }

                    break;
            }
        }
        public string GetCurrentPanelName()
        {
            if (CurrentShapeIndex == -1)
            {
                return "Home";
            }
            else
            {
                return panelSequence.PanelNames[CurrentShapeIndex];
            }
        }

        public string GetTargetPanelName()
        {
            if(NextShapeIndex < PanelCount && NextShapeIndex > -1)
            {
                return panelSequence.PanelNames[NextShapeIndex];
            }
            else return "NoPanel" ;
        }

        public void getTargetPanelProjections()
        {
            string projectName = projectsManager.SelectedProject;
            string sequenceName = projectsManager.SelectedSequence;
            string panelName = GetTargetPanelName();
            PanelProjections = projectsManager.GetPanelSequenceProjections(projectName, sequenceName, panelName);
        }


        public void getCurrentPanelProjections()
        {
            string projectName = projectsManager.SelectedProject;
            string sequenceName = projectsManager.SelectedSequence;
            string panelName = GetCurrentPanelName();
            if (panelName == "Home")
            {
                getTargetPanelProjections();
            }
            else
            {
                PanelProjections = projectsManager.GetPanelSequenceProjections(projectName, sequenceName, panelName);
            }
        }

        private double[] getTargetPanelPositions()
        {
            string projectName = projectsManager.SelectedProject;
            string sequenceName = projectsManager.SelectedSequence;
            string panelName = GetTargetPanelName();
            return projectsManager.GetPanelSequencePositions(projectName, sequenceName, panelName);
        }        
        private double[] getCurrentPanelPositions()
        {
            string projectName = projectsManager.SelectedProject;
            string sequenceName = projectsManager.SelectedSequence;
            string panelName = GetCurrentPanelName();
            return projectsManager.GetPanelSequencePositions(projectName, sequenceName, panelName);
        }

        private void SetPosForNextPanel()
        {
            if (NextShapeIndex > -1) //Do not load if next shape is Home (index -1)
            {
                shapeManager.SetShapePositions(getTargetPanelPositions(), true);
            }

        }        
        public void SetPosForCurrentPanel()
        {
            BetweenShapes = true;
            NextShapeIndex = CurrentShapeIndex;
            shapeManager.SetShapePositions(getCurrentPanelPositions(), true);
        }

        internal void UpdateSequenceIndex()
        {
            CurrentShapeIndex = NextShapeIndex;
            NextShapeIndex++;
            BetweenShapes = false;
            if(NextShapeIndex != PanelCount)
            {
               SetPosForNextPanel();
            }
        }

        public void SetMovingFlag()
        {
            BetweenShapes = true;
        }
        
        internal void PointAtPrevPanel()
        {
            NextShapeIndex = CurrentShapeIndex -1;
            SetPosForNextPanel();
        }

        internal void PointAtNextPanel()
        {
            NextShapeIndex = CurrentShapeIndex + 1;
            SetPosForNextPanel();
        }

        internal void SkipNextPanel()
        {
            NextShapeIndex++;
            if (NextShapeIndex != PanelCount)
            {
                SetPosForNextPanel();
            }
        }

        internal void ResetNextPanel()
        {
            NextShapeIndex = CurrentShapeIndex + 1;
            SetPosForNextPanel();
        }
        internal void ResetSequence()
        {
            CurrentShapeIndex = -1;
            NextShapeIndex = 0;
            SetPosForNextPanel();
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
