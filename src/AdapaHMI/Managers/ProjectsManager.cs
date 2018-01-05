using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Adapa.Serialization;
using System.Globalization;

namespace AdapaHMI.Managers
{
    public class ProjectsManager : INotifyPropertyChanged
    {
        public string[] Projects
        {
            get
            {
                return projects;
            }
            private set
            {
                if (value != projects)
                {
                    projects = value;
                    OnPropertyChanged("Projects");
                }
            }
        }
        private string[] projects = new string[] { };

        public string[] Panels
        {
            get
            {
                return panels;
            }
            private set
            {
                if (value != panels)
                {
                    panels = value;
                    OnPropertyChanged("Panels");
                }
            }
        }
        private string[] panels = new string[] { };

        public string SelectedProject
        {
            get
            {
                return selectedProject;
            }
            private set
            {
                if (value != selectedProject)
                {
                    selectedProject = value;
                    OnPropertyChanged("SelectedProject");
                }
            }
        }
        private string selectedProject = "";

        public string SelectedPanel
        {
            get
            {
                return selectedPanel;
            }
            private set
            {
                if (value != selectedPanel)
                {
                    selectedPanel = value;
                    OnPropertyChanged("SelectedPanel");
                }
            }
        }
        private string selectedPanel = "";

        public string[] PanelProjections
        {
            get
            {
                return panelProjections;
            }
            private set
            {
                if (value != panelProjections)
                {
                    panelProjections = value;
                    OnPropertyChanged("PanelProjections");
                }
            }
        }
        private string[] panelProjections = new string[] { };

        private ProjectsFolder projectsFolder;
        private ShapeManager shapeManager;

        public ProjectsManager(ProjectsFolder projectsFolder, ShapeManager shapeManager)
        {
            if (projectsFolder == null) throw new ArgumentNullException();
            if (shapeManager == null) throw new ArgumentNullException();
            this.projectsFolder = projectsFolder;
            this.shapeManager = shapeManager;
        }

        public void RefreshProjects()
        {
            string[] projectNames;
            try
            {
                projectNames = projectsFolder.GetProjectNames();
            }
            catch (Exception ex)
            {
                throw new IOException("", ex);
            }
            if (SelectedProject != "")
            {
                if (!projectNames.Contains(SelectedProject))
                {
                    ClearSelectedProject();
                }
            }
            Projects = projectNames;
        }

        public void RefreshPanels()
        {
            string[] panelNames;
            if (SelectedProject == "")
            {
                panelNames = new string[] { };
            }
            else
            {
                try
                {
                    panelNames = projectsFolder.GetPanelNames(SelectedProject);
                }
                catch (Exception ex)
                {
                    throw new IOException("", ex);
                }
            }
            if (SelectedPanel != "")
            {
                if (!panelNames.Contains(SelectedPanel))
                {
                    ClearSelectedPanel();
                }
            }
            Panels = panelNames;
        }

        public void SelectProject(string projectName)
        {
            if (projectName != SelectedProject)
            {
                if (!Projects.Contains(projectName))
                {
                    throw new InvalidOperationException();
                }
                string[] panelNames;
                try
                {
                    panelNames = projectsFolder.GetPanelNames(projectName);
                }
                catch (Exception ex)
                {
                    throw new IOException("", ex);
                }
                SelectedProject = projectName;
                Panels = panelNames;
            }
        }

        public void SelectPanel(string panelName)
        {
            if (panelName != SelectedPanel)
            {
                if (!Panels.Contains(panelName))
                {
                    throw new InvalidOperationException();
                }
                double[] panelPositions;
                string[] panelProjectionNames;
                try
                {
                    panelPositions = ValidateSelectedPanel(SelectedProject, panelName);
                    //the commented function is the one that was used when the import file was a csv
                    //panelPositions = projectsFolder.GetPanelPositions(SelectedProject, panelName);

                    panelProjectionNames = projectsFolder.GetPanelProjectionNames(SelectedProject, panelName);
                }
                catch (FileNotFoundException ex)
                {
                    throw new FileNotFoundException("", ex);
                }
                //catch (Exception ex)
                //{
                //    throw new IOException("", ex);
                //}
                shapeManager.SetShapePositions(panelPositions); // Will throw ArgumentException if positions are invalid
                SelectedPanel = panelName;
                PanelProjections = panelProjectionNames;
            }
        }

        /// <summary>
        /// this function will load the xml file, verify its signature and if valid, produce an array of doubles
        /// containing the target positions of the actuators of the mould. Currently there is no use for the Id field
        /// of the actuators since I'm just making an array. Ideally, a more complex data structure will be used in the future.
        /// </summary>
        /// <param name="SelectedProject"></param>
        /// <param name="panelName"></param>
        public double[] ValidateSelectedPanel(string SelectedProject, string panelName)
        {
            double[] panelPositions;
            try
            {
                XmlSerializableActuatorPositions serializer = projectsFolder.GetXmlElements(SelectedProject, panelName);

                if (!projectsFolder.VerifyPanelMouldID(serializer.Mould.Id.ToString()) ||
                !projectsFolder.VerifyPanelPositions(serializer.Actuators))
                {
                    throw new FileLoadException();
                }
                panelPositions = new double[serializer.Actuators.Count];
                //panelPositions = new double[2];
                for (int i = 0; i < serializer.Actuators.Count; i++)
                //for (int i = 0; i < 2; i++)
                {
                    panelPositions[i] = serializer.Actuators[i].Position;
                }
            }
            catch (FileLoadException ex)
            {
                throw new FileLoadException("", ex);
            }
            return panelPositions;
        }


        public void ClearSelectedProject()
        {
            ClearSelectedPanel();
            Panels = new string[] { };
            SelectedProject = "";
        }

        public void ClearSelectedPanel()
        {
            PanelProjections = new string[] { };
            SelectedPanel = "";
        }

        public string GetPanelProjectionPath(string projectionName)
        {
            if (SelectedProject == "" || SelectedPanel == "")
            {
                throw new InvalidOperationException();
            }
            return projectsFolder.GetPanelProjectionPath(SelectedProject, SelectedPanel, projectionName);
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
