using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AdapaHMI.Pages;

namespace AdapaHMI
{
    public partial class MainPage : UserControl
    {

        private ProjectsPage projectsPage;
        private LaserProjectorPage laserProjectorPage;
        private EventLogPage eventLogPage;
        private SystemStatusPage systemStatusPage;
        private SettingsPage settingsPage;

        MainForm mainForm;

        public MainPage(MainForm mainForm)
        {
            InitializeComponent();

            this.mainForm = mainForm;

        }

        public Button EventLogButton
        {
            get
            {
                return eventLogButton;
            }
        }


        private void projectsButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(projectsButton);

            // Make projectsPage visible
            projectsPage.Visible = true;

            // Hide other pages
            laserProjectorPage.Visible = false;
            eventLogPage.Visible = false;
            systemStatusPage.Visible = false;
            settingsPage.Visible = false;
        }
        private void laserProjectorButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(laserProjectorButton);

            // Make laserProjectorPage visible
            laserProjectorPage.Visible = true;

            // Hide other pages
            projectsPage.Visible = false;
            eventLogPage.Visible = false;
            systemStatusPage.Visible = false;
            settingsPage.Visible = false;
        }
        private void eventLogButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(eventLogButton);

            // Make eventLogPage visible
            eventLogPage.Visible = true;

            // Hide other pages
            projectsPage.Visible = false;
            laserProjectorPage.Visible = false;
            systemStatusPage.Visible = false;
            settingsPage.Visible = false;
        }
        private void systemStatusButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(systemStatusButton);

            // Make systemStatusPage visible
            systemStatusPage.Visible = true;

            // Hide other pages
            projectsPage.Visible = false;
            laserProjectorPage.Visible = false;
            eventLogPage.Visible = false;
            settingsPage.Visible = false;
        }
        private void settingsButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(settingsButton);

            // Make settingsStatusPage visible
            settingsPage.Visible = true;

            // Hide other pages
            projectsPage.Visible = false;
            laserProjectorPage.Visible = false;
            eventLogPage.Visible = false;
            systemStatusPage.Visible = false;
        }

        private void UpdateSelectedPageIndicator(Button selectedPageButton)
        {
            selectedPageIndicatorLabel.Location = new Point(selectedPageButton.Location.X, selectedPageIndicatorLabel.Location.Y);
            selectedPageIndicatorLabel.Width = selectedPageButton.Width;
        }

        private void MainPage_Load(object sender, EventArgs e)
        {
            // Add Projects page
            projectsPage = new Pages.ProjectsPage(mainForm);
            projectsPage.Dock = DockStyle.Fill;
            projectsPage.Visible = true;
            pagePanel.Controls.Add(projectsPage);

            // Add LaserProjector page
            laserProjectorPage = new Pages.LaserProjectorPage(mainForm);
            laserProjectorPage.Dock = DockStyle.Fill;
            laserProjectorPage.Visible = false;
            pagePanel.Controls.Add(laserProjectorPage);

            // Add EventLog page
            eventLogPage = new Pages.EventLogPage();
            eventLogPage.FormParent = this;
            eventLogPage.Dock = DockStyle.Fill;
            eventLogPage.Visible = false;
            pagePanel.Controls.Add(eventLogPage);

            // Add SystemStatus page
            systemStatusPage = new Pages.SystemStatusPage();
            systemStatusPage.Dock = DockStyle.Fill;
            systemStatusPage.Visible = false;
            pagePanel.Controls.Add(systemStatusPage);

            // Add Settings page
            settingsPage = new Pages.SettingsPage();
            settingsPage.Dock = DockStyle.Fill;
            settingsPage.Visible = false;
            pagePanel.Controls.Add(settingsPage);
        }
    }
}
