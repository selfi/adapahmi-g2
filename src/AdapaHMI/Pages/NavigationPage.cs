using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;

using AdapaHMI.Managers;

namespace AdapaHMI.Pages
{
    // TODO: Update eventLogButton image on event.
    public partial class NavigationPage : UserControl
    {
        private ProjectsPage projectsPage;
        private LaserProjectorPage laserProjectorPage = null;
        private EventLogPage eventLogPage;
        private SystemStatusPage systemStatusPage;

        private PowerPage powerPage;

        private ProjectsManager projectsManager;
        private ShapeManager shapeManager;
        private EndStopPositionsManager endStopPositionsManager;

        private MovementControllerStateManager movementControllerStateManager;
        private MotorsStateManager motorsStateManager;
        private LaserProjectorStateManager laserProjectorStateManager;
        private TemperatureStateManager temperatureStateManager;
        private MouldStateManager mouldStateManager;

        public static void DisableButton(Button button)
        {
            button.FlatAppearance.BorderColor = Color.Silver;
            button.Enabled = false;
        }

        public static void EnableButton(Button button)
        {
            button.FlatAppearance.BorderColor = button.ForeColor;
            button.Enabled = true;
        }

        public NavigationPage(ProjectsManager projectsManager, 
            ShapeManager shapeManager,
            MovementControllerStateManager movementControllerStateManager, 
            MotorsStateManager motorsStateManager, 
            LaserProjectorStateManager laserProjectorStateManager, 
            TemperatureStateManager temperatureStateManager, 
            MouldStateManager mouldStateManager,
            EndStopPositionsManager endStopPositionsManager)
        {
            InitializeComponent();

            this.projectsManager = projectsManager;
            this.shapeManager = shapeManager;
            this.movementControllerStateManager = movementControllerStateManager;
            this.motorsStateManager = motorsStateManager;
            this.laserProjectorStateManager = laserProjectorStateManager;
            this.temperatureStateManager = temperatureStateManager;
            this.mouldStateManager = mouldStateManager;
            this.endStopPositionsManager = endStopPositionsManager;

            if (laserProjectorStateManager == null)
            {
                laserProjectorButton.Visible = false;
                eventLogButton.Location = new Point(eventLogButton.Location.X - laserProjectorButton.Width, eventLogButton.Location.Y);
                systemStatusButton.Location = new Point(systemStatusButton.Location.X - laserProjectorButton.Width, systemStatusButton.Location.Y);
            }
        }

        private void projectsButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(projectsButton);
            // Make projectsPage visible
            setVisiblePage(projectsPage);
        }
        private void laserProjectorButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(laserProjectorButton);
            // Make laserProjectorPage visible
            setVisiblePage(laserProjectorPage);
        }
        private void eventLogButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(eventLogButton);
            // Make eventLogPage visible
            setVisiblePage(eventLogPage);
        }
        private void systemStatusButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(systemStatusButton);
            // Make systemStatusPage visible
            setVisiblePage(systemStatusPage);
        }

        private void powerButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(powerButton);
            // Make powerPage visible
            setVisiblePage(powerPage);
        }

        private void setVisiblePage(UserControl page)
        {
            projectsPage.Visible = page is ProjectsPage;
            if (laserProjectorPage != null) laserProjectorPage.Visible = page is LaserProjectorPage;
            eventLogPage.Visible = page is EventLogPage;
            systemStatusPage.Visible = page is SystemStatusPage;

            powerPage.Visible = page is PowerPage;
        }

        private void UpdateSelectedPageIndicator(Button selectedPageButton)
        {
            selectedPageIndicatorLabel.Width = selectedPageButton.Width;
            selectedPageIndicatorLabel.Location = new Point(selectedPageButton.Location.X, selectedPageIndicatorLabel.Location.Y);
        }

        private void NavigationPage_Load(object sender, EventArgs e)
        {
            // Add Projects page
            projectsPage = new ProjectsPage(projectsManager, shapeManager, laserProjectorStateManager, motorsStateManager, temperatureStateManager, movementControllerStateManager);
            projectsPage.Dock = DockStyle.Fill;
            projectsPage.Visible = true;
            pagePanel.Controls.Add(projectsPage);

            if (laserProjectorStateManager != null)
            {
                // Add LaserProjector page
                laserProjectorPage = new LaserProjectorPage(laserProjectorStateManager);
                laserProjectorPage.Dock = DockStyle.Fill;
                laserProjectorPage.Visible = false;
                pagePanel.Controls.Add(laserProjectorPage);
            }

            // Add EventLog page
            eventLogPage = new EventLogPage();
            eventLogPage.Dock = DockStyle.Fill;
            eventLogPage.Visible = false;
            pagePanel.Controls.Add(eventLogPage);

            // Add SystemStatus page
            systemStatusPage = new SystemStatusPage(movementControllerStateManager, motorsStateManager, laserProjectorStateManager, temperatureStateManager, mouldStateManager, shapeManager, endStopPositionsManager);
            systemStatusPage.Dock = DockStyle.Fill;
            systemStatusPage.Visible = false;
            pagePanel.Controls.Add(systemStatusPage);

            // Add Power page
            powerPage = new PowerPage();
            powerPage.Dock = DockStyle.Fill;
            powerPage.Visible = false;
            pagePanel.Controls.Add(powerPage);

            mouldStateManager.PropertyChanged += MouldStateManager_PropertyChanged;
            UpdateSystemStatus();
        }

        private void MouldStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MouldStateManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "State":
                    UpdateSystemStatus();
                    break;
            }
        }

        private void UpdateSystemStatus()
        {
            systemStatusButton.Image = SystemStatusPage.GetStateImage(mouldStateManager.State);
        }
    }
}
