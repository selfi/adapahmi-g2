using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapaHMI
{
    public partial class HeaderMenu : UserControl
    {
        public HeaderMenu()
        {
            InitializeComponent();
        }

        public void newEventIcon(bool enable)
        {
            if (enable)
            {
                eventLogButton.Image = Properties.Resources.info_highlighted_icon;
            }
            else eventLogButton.Image = Properties.Resources.info_icon;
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
            Program.MainForm.projectsPage.Visible = true;

            // Hide other pages
            Program.MainForm.laserProjectorPage.Visible = false;
            Program.MainForm.eventLogPage.Visible = false;
            Program.MainForm.systemStatusPage.Visible = false;
            Program.MainForm.settingsPage.Visible = false;
        }
        private void laserProjectorButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(laserProjectorButton);

            // Make laserProjectorPage visible
            Program.MainForm.laserProjectorPage.Visible = true;

            // Hide other pages
            Program.MainForm.projectsPage.Visible = false;
            Program.MainForm.eventLogPage.Visible = false;
            Program.MainForm.systemStatusPage.Visible = false;
            Program.MainForm.settingsPage.Visible = false;
        }
        private void eventLogButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(eventLogButton);

            // Make eventLogPage visible
            Program.MainForm.eventLogPage.Visible = true;

            // Hide other pages
            Program.MainForm.projectsPage.Visible = false;
            Program.MainForm.laserProjectorPage.Visible = false;
            Program.MainForm.systemStatusPage.Visible = false;
            Program.MainForm.settingsPage.Visible = false;
        }
        private void systemStatusButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(systemStatusButton);

            // Make systemStatusPage visible
            Program.MainForm.systemStatusPage.Visible = true;

            // Hide other pages
            Program.MainForm.projectsPage.Visible = false;
            Program.MainForm.laserProjectorPage.Visible = false;
            Program.MainForm.eventLogPage.Visible = false;
            Program.MainForm.settingsPage.Visible = false;
        }
        private void settingsButton_Click(object sender, EventArgs e)
        {
            UpdateSelectedPageIndicator(settingsButton);

            // Make systemStatusPage visible
            Program.MainForm.settingsPage.Visible = true;

            // Hide other pages
            Program.MainForm.projectsPage.Visible = false;
            Program.MainForm.laserProjectorPage.Visible = false;
            Program.MainForm.eventLogPage.Visible = false;
            Program.MainForm.systemStatusPage.Visible = false;
        }
        private void UpdateSelectedPageIndicator(Button selectedPageButton)
        {
            selectedPageIndicatorLabel.Location = new Point(selectedPageButton.Location.X, selectedPageIndicatorLabel.Location.Y);
            selectedPageIndicatorLabel.Width = selectedPageButton.Width;
        }


        public void EnableMenu(bool enable)
        {
            projectsButton.Enabled = enable;
            laserProjectorButton.Enabled = enable;
            eventLogButton.Enabled = enable;
            systemStatusButton.Enabled = enable;
            settingsButton.Enabled = enable;
        }
    }
}
