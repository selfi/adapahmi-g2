using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

using Adapa;

using AdapaHMI;

namespace AdapaHMI.Pages.Projects
{
    public partial class PanelSelectPage : UserControl, INotifyPropertyChanged
    {
        public PanelSelectPage()
        {
            InitializeComponent();

            projectsListBox.TitleLabel.Title = "Projects";
            panelsListBox.TitleLabel.Title = "Panels";

            projectsListBox.ListBox.SelectedIndexChanged += projectsListBox_SelectedIndexChanged;
            panelsListBox.ListBox.SelectedIndexChanged += ListBox_SelectedIndexChanged;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }

        private string selectedProject = "";
        public string SelectedProject
        {
            get
            {
                return selectedProject;
            }
            set
            {
                if (value != selectedProject)
                {
                    selectedProject = value;
                    OnPropertyChanged("SelectedProject");
                    SelectedPanel = "";
                    RefreshPanels();
                }
            }
        }

        private string selectedPanel = "";
        public string SelectedPanel
        {
            get
            {
                return selectedPanel;
            }
            set
            {
                if (value != selectedPanel)
                {
                    selectedPanel = value;
                    OnPropertyChanged("SelectedPanel");
                }
            }
        }

        void projectsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (projectsListBox.ListBox.SelectedItem != null)
            {
                SelectedProject = (string)projectsListBox.ListBox.SelectedItem;
            }
        }

        void ListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (panelsListBox.ListBox.SelectedItem != null)
            {
                SelectedPanel = (string)panelsListBox.ListBox.SelectedItem;
            }
        }

        private void PanelSelectPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                if (SelectedPanel == "")
                {
                    RefreshProjects();
                }
            }
        }

        private void RefreshProjects()
        {
            // Show to user that we are refreshing
            projectsListBox.ListBox.BeginUpdate();
            projectsListBox.ListBox.Enabled = false;
            projectsListBox.ListBox.Items.Clear();
            projectsListBox.ListBox.Items.Add("Refreshing...");
            projectsListBox.ListBox.EndUpdate();
            Application.DoEvents();

            // Get directory info
            DirectoryInfo projectsDirInfo;
            DirectoryInfo[] projectDirs;
            try
            {
                projectsDirInfo = new DirectoryInfo(Properties.Settings.Default.ProjectsPath);
                projectDirs = projectsDirInfo.GetDirectories();
            }
            catch
            {
                projectsListBox.ListBox.BeginUpdate();
                projectsListBox.ListBox.Enabled = false;
                projectsListBox.ListBox.Items.Clear();
                projectsListBox.ListBox.Items.Add("No projects found");
                projectsListBox.ListBox.EndUpdate();
                SelectedProject = "";
                return;
            }

            // Update listbox
            if (projectDirs.Length == 0)
            {
                projectsListBox.ListBox.BeginUpdate();
                projectsListBox.ListBox.Enabled = false;
                projectsListBox.ListBox.Items.Clear();
                projectsListBox.ListBox.Items.Add("No projects found");
                projectsListBox.ListBox.EndUpdate();
                SelectedProject = "";
            }
            else
            {
                string[] directories = new string[projectDirs.Length];
                for (int i = 0; i < directories.Length; i++)
                {
                    directories[i] = projectDirs[i].Name;
                }
                NaturalOrderComparer comparer = new NaturalOrderComparer();
                Array.Sort(directories, comparer);

                projectsListBox.ListBox.BeginUpdate();
                projectsListBox.ListBox.Enabled = true;
                projectsListBox.ListBox.Items.Clear();
                for (int i = 0; i < directories.Length; i++)
                {
                    projectsListBox.ListBox.Items.Add(directories[i]);
                }
                int newIndex = Array.IndexOf(directories, SelectedProject);
                if (newIndex >= 0)
                {
                    projectsListBox.ListBox.SelectedIndex = newIndex;
                }
                else
                {
                    SelectedProject = "";
                }
                projectsListBox.ListBox.EndUpdate();
            }
        }

        private void RefreshPanels()
        {
            if (SelectedProject == "")
            {
                panelsListBox.ListBox.Items.Clear();
                return;
            }

            // Show to user that we are refreshing
            panelsListBox.ListBox.BeginUpdate();
            panelsListBox.ListBox.Items.Clear();
            panelsListBox.ListBox.Items.Add("Refreshing...");
            panelsListBox.ListBox.EndUpdate();
            Application.DoEvents();

            // Get directory info
            string panelsPath = Path.Combine(Properties.Settings.Default.ProjectsPath, SelectedProject);
            DirectoryInfo panelsDirInfo;
            DirectoryInfo[] panelDirs;
            try
            {
                panelsDirInfo = new DirectoryInfo(panelsPath);
                panelDirs = panelsDirInfo.GetDirectories();
            }
            catch
            {
                panelsListBox.ListBox.BeginUpdate();
                panelsListBox.ListBox.Enabled = false;
                panelsListBox.ListBox.Items.Clear();
                panelsListBox.ListBox.Items.Add("No panels found");
                panelsListBox.ListBox.EndUpdate();
                SelectedPanel = "";
                return;
            }

            // Update listbox
            if (panelDirs.Length == 0)
            {
                panelsListBox.ListBox.BeginUpdate();
                panelsListBox.ListBox.Enabled = false;
                panelsListBox.ListBox.Items.Clear();
                panelsListBox.ListBox.Items.Add("No panels found");
                panelsListBox.ListBox.EndUpdate();
                SelectedPanel = "";
            }
            else
            {
                string[] directories = new string[panelDirs.Length];
                for (int i = 0; i < directories.Length; i++)
                {
                    directories[i] = panelDirs[i].Name;
                }
                NaturalOrderComparer comparer = new NaturalOrderComparer();
                Array.Sort(directories, comparer);

                panelsListBox.ListBox.BeginUpdate();
                panelsListBox.ListBox.Enabled = true;
                panelsListBox.ListBox.Items.Clear();
                for (int i = 0; i < directories.Length; i++)
                {
                    panelsListBox.ListBox.Items.Add(directories[i]);
                }
                panelsListBox.ListBox.EndUpdate();
            }
        }

        private void PanelSelectPage_Load(object sender, EventArgs e)
        {
            RefreshProjects();
        }
    }
}
