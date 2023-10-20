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
        Projects.SequencePanelPage sequencePanelPage;

        ProjectsManager projectsManager;
        ShapeManager shapeManager;
        LaserProjectorStateManager laserProjectorStateManager;
        MotorsStateManager motorsStateManager;
        TemperatureStateManager temperatureStateManager;
        MovementControllerStateManager movementControllerStateManager;
        SequenceManager sequenceManager;

        public ProjectsPage(ProjectsManager projectsManager, 
            ShapeManager shapeManager, 
            LaserProjectorStateManager laserProjectorStateManager, 
            MotorsStateManager motorsStateManager, 
            TemperatureStateManager temperatureStateManager, 
            MovementControllerStateManager movementControllerStateManager,
            SequenceManager sequenceManager)
        {
            InitializeComponent();

            this.projectsManager = projectsManager;
            this.shapeManager = shapeManager;
            this.laserProjectorStateManager = laserProjectorStateManager;
            this.motorsStateManager = motorsStateManager;
            this.temperatureStateManager = temperatureStateManager;
            this.movementControllerStateManager = movementControllerStateManager;
            this.sequenceManager = sequenceManager;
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
                    sequencePanelPage.Visible = false;
                }
                else
                {
                    panelPage.Visible = true;
                    panelSelectPage.Visible = false;
                    sequencePanelPage.Visible = false;
                }
            }

            if (e.PropertyName == "SelectedSequence")
            {
                if (projectsManager.SelectedSequence == "")
                {
                    panelSelectPage.Visible = true;
                    panelPage.Visible = false;
                    sequencePanelPage.Visible = false;
                }
                else
                {
                    panelPage.Visible = false;
                    panelSelectPage.Visible = false;
                    sequencePanelPage.Visible = true;
                }
            }
        }

        private void ProjectsPage_Load(object sender, EventArgs e)
        {
            projectsManager.PropertyChanged += ProjectsManager_PropertyChanged;
            //Constructs and initializes panel select page
            panelSelectPage = new Projects.PanelSelectPage(projectsManager);
            panelSelectPage.Dock = DockStyle.Fill;
            panelSelectPage.Visible = true;
            contentPanel.Controls.Add(panelSelectPage);

            //Constructs and initializes panel page
            panelPage = new Projects.PanelPage(projectsManager, shapeManager, laserProjectorStateManager, motorsStateManager, temperatureStateManager, movementControllerStateManager);
            panelPage.Dock = DockStyle.Fill;
            panelPage.Visible = false;
            contentPanel.Controls.Add(panelPage);

            //Constructs and initializes sequence panel page
            sequencePanelPage = new Projects.SequencePanelPage(projectsManager, shapeManager, sequenceManager, laserProjectorStateManager, motorsStateManager, temperatureStateManager, movementControllerStateManager);
            sequencePanelPage.Dock = DockStyle.Fill;
            sequencePanelPage.Visible = false;
            contentPanel.Controls.Add(sequencePanelPage);
        }
    }
}
