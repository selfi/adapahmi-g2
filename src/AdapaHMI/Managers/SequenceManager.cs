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

        public int PanelCount { get; private set; }

        string panelName;
        public string PanelName { 
            get 
            {
                return panelName;
            } 
            set 
            {
                panelName = value;
                getPanelPositions();
                SetPanelPositions();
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
                        panelName = panelSequence.PanelNames[0];
                        PanelCount = panelSequence.PanelNames.Length;
                        try
                        {
                            projectsManager.ValidateSequencePanels();
                        }
                        catch
                        {
                            throw;
                        }
                        getPanelProjections();
                        shapeManager.SetShapePositions(getPanelPositions(), true); //Load the firstr panel to shape
                    }

                    break;
            }
        }

        public void getPanelProjections()
        {
            string projectName = projectsManager.SelectedProject;
            string sequenceName = projectsManager.SelectedSequence;
            PanelProjections = projectsManager.GetPanelSequenceProjections(projectName, sequenceName, panelName);
        }
        private double[] getPanelPositions()
        {
            string projectName = projectsManager.SelectedProject;
            string sequenceName = projectsManager.SelectedSequence;
            return projectsManager.GetPanelSequencePositions(projectName, sequenceName, panelName);
        }      
        public void SetPanelPositions()
        {
            shapeManager.SetShapePositions(getPanelPositions(), true);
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
