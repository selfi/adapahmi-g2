using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Diagnostics;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

using Adapa;
using Adapa.Mould;

using AdapaHMI.Pages;
using AdapaHMI.Managers;

namespace AdapaHMI.Pages
{
    // TODO: Update eventLogButton image on event and systemStatusButton image when mould state changes.
    public partial class NavigationPage : UserControl
    {
        private ProjectsPage projectsPage;
        private LaserProjectorPage laserProjectorPage;
        private EventLogPage eventLogPage;
        private SystemStatusPage systemStatusPage;

        private OptionsPage optionsPage;
        private PowerPage powerPage;

        public NavigationPage()
        {
            InitializeComponent();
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

        private void optionsButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(optionsButton);
            // Make optionsPage visible
            setVisiblePage(optionsPage);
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
            laserProjectorPage.Visible = page is LaserProjectorPage;
            eventLogPage.Visible = page is EventLogPage;
            systemStatusPage.Visible = page is SystemStatusPage;

            optionsPage.Visible = page is OptionsPage;
            powerPage.Visible = page is PowerPage;
        }

        private void UpdateSelectedPageIndicator(Button selectedPageButton)
        {
            selectedPageIndicatorLabel.Location = new Point(selectedPageButton.Location.X, selectedPageIndicatorLabel.Location.Y);
            selectedPageIndicatorLabel.Width = selectedPageButton.Width;
        }

        private void MainPage_Load(object sender, EventArgs e)
        {
            // Add Projects page
            projectsPage = new ProjectsPage();
            projectsPage.Dock = DockStyle.Fill;
            projectsPage.Visible = true;
            pagePanel.Controls.Add(projectsPage);

            // Add LaserProjector page
            laserProjectorPage = new LaserProjectorPage();
            laserProjectorPage.Dock = DockStyle.Fill;
            laserProjectorPage.Visible = false;
            pagePanel.Controls.Add(laserProjectorPage);

            // Add EventLog page
            eventLogPage = new EventLogPage();
            eventLogPage.Dock = DockStyle.Fill;
            eventLogPage.Visible = false;
            pagePanel.Controls.Add(eventLogPage);

            // Add SystemStatus page
            systemStatusPage = new SystemStatusPage();
            systemStatusPage.Dock = DockStyle.Fill;
            systemStatusPage.Visible = false;
            pagePanel.Controls.Add(systemStatusPage);

            // Add Options page
            optionsPage = new OptionsPage();
            optionsPage.Dock = DockStyle.Fill;
            optionsPage.Visible = false;
            pagePanel.Controls.Add(optionsPage);

            // Add Power page
            powerPage = new PowerPage();
            powerPage.Dock = DockStyle.Fill;
            powerPage.Visible = false;
            pagePanel.Controls.Add(powerPage);
        }
    }
}
