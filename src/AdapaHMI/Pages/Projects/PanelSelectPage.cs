using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using AdapaHMI.Managers;

namespace AdapaHMI.Pages.Projects
{
    public partial class PanelSelectPage : UserControl
    {
        ProjectsManager projectsManager;

        public PanelSelectPage(ProjectsManager projectsManager)
        {
            InitializeComponent();

            this.projectsManager = projectsManager;
        }

        private void PanelSelectPage_Load(object sender, EventArgs e)
        {
            projectsManager.PropertyChanged += ProjectsManager_PropertyChanged;

            projectsListBox.ListBox.SelectedIndexChanged += projectsListBox_SelectedIndexChanged;
            panelsListBox.ListBox.SelectedIndexChanged += panelsListBox_SelectedIndexChanged;

            projectsManager.RefreshProjects();
        }

        private void ProjectsManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => ProjectsManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "Projects":
                    projectsListBox.ListBox.Enabled = false;
                    projectsListBox.ListBox.BeginUpdate();
                    projectsListBox.ListBox.Items.Clear();
                    if (projectsManager.Projects.Length == 0)
                    {
                        projectsListBox.ListBox.Items.Add("No projects found");
                    }
                    else
                    {
                        projectsListBox.ListBox.Items.AddRange(projectsManager.Projects);
                        projectsListBox.ListBox.Enabled = true;
                    }
                    projectsListBox.ListBox.EndUpdate();

                    int newIndex = Array.IndexOf(projectsManager.Projects, projectsManager.SelectedProject);
                    if (newIndex >= 0)
                    {
                        projectsListBox.ListBox.SelectedIndex = newIndex;
                    }
                    break;
                case "Panels":
                    panelsListBox.ListBox.Enabled = false;
                    panelsListBox.ListBox.BeginUpdate();
                    panelsListBox.ListBox.Items.Clear();
                    if (projectsManager.Panels.Length == 0)
                    {
                        if (projectsManager.SelectedProject != "")
                        {
                            panelsListBox.ListBox.Items.Add("No panels found");
                        }
                    }
                    else
                    {
                        panelsListBox.ListBox.Items.AddRange(projectsManager.Panels);
                        panelsListBox.ListBox.Enabled = true;
                    }
                    panelsListBox.ListBox.EndUpdate();
                    break;
            }
        }

        private void projectsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (projectsListBox.ListBox.SelectedItem != null)
            {
                try
                {
                    projectsManager.SelectProject((string)projectsListBox.ListBox.SelectedItem);
                }
                catch
                {
                    projectsManager.RefreshProjects();
                }
            }
        }

        private void panelsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (panelsListBox.ListBox.SelectedItem != null)
            {
                try
                {
                    projectsManager.SelectPanel((string)panelsListBox.ListBox.SelectedItem);
                }
                catch
                {
                    projectsManager.RefreshPanels();
                }
            }
        }

        private void PanelSelectPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                projectsManager.RefreshProjects();
            }
        }
    }
}
