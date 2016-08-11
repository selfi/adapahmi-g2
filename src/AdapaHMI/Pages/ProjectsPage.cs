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

using AdapaHMI.Managers;

namespace AdapaHMI.Pages
{
    public partial class ProjectsPage : UserControl
    {
        Projects.PanelSelectPage panelSelectPage;
        Projects.PanelPage panelPage;

        ProjectsManager projectsManager;
        ShapeManager shapeManager;
        LaserProjectorStateManager laserProjectorStateManager;

        public ProjectsPage(ProjectsManager projectsManager, ShapeManager shapeManager, LaserProjectorStateManager laserProjectorStateManager)
        {
            InitializeComponent();

            this.projectsManager = projectsManager;
            this.shapeManager = shapeManager;
            this.laserProjectorStateManager = laserProjectorStateManager;
        }

        private void ProjectsManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => ProjectsManager_PropertyChanged(sender, e)));
                return;
            }

            if (e.PropertyName == "SelectedPanel")
            {
                if (projectsManager.SelectedPanel == "")
                {
                    panelSelectPage.Visible = true;
                    panelPage.Visible = false;
                }
                else
                {
                    panelPage.Visible = true;
                    panelSelectPage.Visible = false;
                }
            }
        }

        private void ProjectsPage_Load(object sender, EventArgs e)
        {
            projectsManager.PropertyChanged += ProjectsManager_PropertyChanged;

            panelSelectPage = new Projects.PanelSelectPage(projectsManager);
            panelSelectPage.Dock = DockStyle.Fill;
            panelSelectPage.Visible = true;
            contentPanel.Controls.Add(panelSelectPage);

            panelPage = new Projects.PanelPage(projectsManager, shapeManager, laserProjectorStateManager);
            panelPage.Dock = DockStyle.Fill;
            panelPage.Visible = false;
            contentPanel.Controls.Add(panelPage);
        }
    }
}
