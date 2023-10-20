using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Adapa.Serialization;
using System.Globalization;
using System.Net.Security;

namespace AdapaHMI.Managers
{
    public struct SequenceStruct
    {
        public SequenceStruct(string[] panelNames, string sequenceName)
        {
            SequenceName = sequenceName;
            PanelNames = panelNames;
        }

        public string[] PanelNames { get; }
        public string SequenceName { get; }
    }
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
                if (!projects.SequenceEqual(value))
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

        public string SelectedSequence
        { 
            get
            {
                return selectedSequence;
            }
            private set
            {
                if (value != selectedSequence)
                {
                    selectedSequence = value;
                    OnPropertyChanged("SelectedSequence");
                }
            }
        }
        private string selectedSequence = "";

        private string[] panelProjections = new string[] { };

        private ProjectsFolder projectsFolder;
        private ShapeManager shapeManager;

        public SequenceStruct SequencePanels { private set;  get; }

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

        public void RefreshPanelProjections()
        {
            if (SelectedSequence == "")
            {
                PanelProjections = projectsFolder.GetPanelProjectionNames(SelectedProject, selectedPanel);
            }
            else
            {
                PanelProjections = projectsFolder.GetPanelProjectionNames(SelectedProject, SelectedSequence, selectedPanel);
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
                //Check if it is a sequence or regular panel
                if (projectsFolder.isSequence(SelectedProject, panelName))
                {
                    SequencePanels = projectsFolder.GetSequence(SelectedProject, panelName); //The sequence struct needs to be initialized before changing SelectedSequence and triggering the event
                    SelectedSequence = panelName; //This triggers a PropertyChanged event
                }
                else
                {
                    double[] panelPositions;
                    string[] panelProjectionNames;
                    panelProjectionNames = projectsFolder.GetPanelProjectionNames(SelectedProject, panelName);
#if XML
                    panelPositions = ValidateSelectedPanel(SelectedProject, panelName);
                    double maxScaling = GetPanelAttributes(SelectedProject, panelName).Scaling;
                    shapeManager.SetShapePositions(panelPositions, true, maxScaling); // Will throw ArgumentException if positions are invalid
#elif CSV
                    panelPositions = projectsFolder.GetPanelPositions(SelectedProject, panelName);
                    shapeManager.SetShapePositions(panelPositions, true); // Will throw ArgumentException if positions are invalid
#endif
                    if (SelectedSequence != "") SelectedSequence = ""; //Reset SelectedSequence
                    SelectedPanel = panelName; //This triggers a PropertyChanged event
                    PanelProjections = panelProjectionNames; //This triggers a PropertyChanged event
                }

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

                if (!projectsFolder.VerifyPanelMouldID(serializer.Mould.Id.ToString())) throw new FileLoadException("Mould Id could not be verified");
                if (!projectsFolder.VerifyPanelPositions(serializer.Actuators)) throw new FileLoadException("Actuator positions are not valid");
                panelPositions = new double[serializer.Actuators.Count];
                for (int i = 0; i < serializer.Actuators.Count; i++)
                {
                    panelPositions[i] = serializer.Actuators[i].Position;
                }
            }
            catch (FileLoadException ex)
            {
                throw new FileLoadException(ex.Message, ex);
            }
            return panelPositions;
        }

        public PanelAttributes GetPanelAttributes(string SelectedProject, string panelName)
        {
            XmlSerializableActuatorPositions serializer;
            try
            {
                serializer = projectsFolder.GetXmlElements(SelectedProject, panelName);

                if (!projectsFolder.VerifyPanelMouldID(serializer.Mould.Id.ToString()) ||
                !projectsFolder.VerifyPanelPositions(serializer.Actuators))
                {
                    throw new FileLoadException();
                }
            }
            catch (FileLoadException ex)
            {
                throw new FileLoadException("", ex);
            }
            return serializer.PanelAttributes;
        }

        public double[] GetPanelSequencePositions(string projectName, string sequenceName, string panelName)
        {
            return projectsFolder.GetPanelPositions(projectName, sequenceName, panelName);
        }
        public void ValidateSequencePanels()
        {
            string errorString = "";
            foreach (string panelName in SequencePanels.PanelNames)
            {
                try
                {
                    shapeManager.ValidateShapePositions(projectsFolder.GetPanelPositions(SelectedProject, SelectedSequence, panelName));
                }
                catch(Exception e)
                {
                    errorString += panelName + ": " + e.Message + "\n";
                }
            }
            if (errorString != "")
            {
                SelectedSequence = "";
                throw new ArgumentException(errorString);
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
            PanelProjections = new string[] { };
            SelectedPanel = "";
        }
        public void ClearSelectedSequence()
        {
            PanelProjections = new string[] { };
            SelectedSequence = "";
        }
        public string GetPanelProjectionPath(string projectionName, string seqPanelName = "")
        {
            if (SelectedProject == "" || (SelectedPanel == "" && SelectedSequence == ""))
            {
                throw new InvalidOperationException();
            }
            if (SelectedSequence == "")
            {
                return projectsFolder.GetPanelProjectionPath(SelectedProject, SelectedPanel, projectionName);
            }
            else
            {
                return projectsFolder.GetPanelProjectionPath(SelectedProject, SelectedSequence, seqPanelName, projectionName);
            }

        }

        // INotifyPropertyChanged interface
        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }

        internal string[] GetPanelSequenceProjections(string projectName, string sequenceName, string panelName)
        {
            return projectsFolder.GetPanelProjectionNames(projectName, sequenceName, panelName);
        }
    }
}
