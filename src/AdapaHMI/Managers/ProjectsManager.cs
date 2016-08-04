using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AdapaHMI.Managers
{
    public class ProjectsManager : INotifyPropertyChanged
    {
        private ProjectsFolder projectsFolder;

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

        // INotifyPropertyChanged interface
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }

        public ProjectsManager(ProjectsFolder projectsFolder)
        {
            if (projectsFolder == null) throw new ArgumentNullException();
            this.projectsFolder = projectsFolder;
        }

        public void RefreshProjects()
        {
            string[] projectNames = projectsFolder.GetProjectNames();
            Projects = projectNames;
            if (SelectedProject != "")
            {
                if (!projectNames.Contains(SelectedProject))
                {
                    ClearSelectedProject();
                }
            }
        }

        public void RefreshPanels()
        {
            if (SelectedProject == "") return;

            string[] panelNames = projectsFolder.GetPanelNames(SelectedProject);
            if (SelectedPanel != "")
            {
                if (!panelNames.Contains(SelectedPanel))
                {
                    ClearSelectedPanel();
                }
            }
        }

        public void SelectProject(string projectName)
        {
            if (projectName != SelectedProject)
            {
                if (!Projects.Contains(projectName))
                {
                    throw new InvalidOperationException();
                }
                SelectedProject = projectName;
                Panels = projectsFolder.GetPanelNames(projectName);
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
                SelectedPanel = panelName;
                // TODO: Get panel info
            }
        }

        public void ClearSelectedProject()
        {
            ClearSelectedPanel();
            Panels = new string[] { };
            SelectedProject = "";
        }

        public void ClearSelectedPanel()
        {
            SelectedPanel = "";
        }
    }
}
