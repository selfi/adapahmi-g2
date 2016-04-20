using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapaHMI
{
    public partial class MainForm : Form
    {
        public Pages.ProjectsPage projectsPage;
        public Pages.LaserProjectorPage laserProjectorPage;
        public Pages.EventLogPage eventLogPage;
        public Pages.SystemStatusPage systemStatusPage;
        public Pages.SettingsPage settingsPage;
        HeaderMenu headerMenu;
        InitializationPage initializationPage;

        public String StoredPositionsPath { get; set; }

        public MainForm()
        {
            InitializeComponent();
        }

        public Button EventLogButton
        {
            get
            {
                return headerMenu.EventLogButton;
            }
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Properties.Settings.Default.GPIOAvailable)
            {
                OutputPins.Deinitialize();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Show initialization screen
            pagePanel.Visible = false;
            initializationPage = new InitializationPage();
            initializationPage.Visible = true;
            this.Controls.Add(initializationPage);
            initializationPage.Visible = false;
            pagePanel.Visible = true;

            // Add Menu
            headerMenu = new HeaderMenu();
            headerMenu.Visible = true;
            this.Controls.Add(headerMenu);

            // Add Projects page
            projectsPage = new Pages.ProjectsPage();
            projectsPage.Dock = DockStyle.Fill;
            projectsPage.Visible = true;
            pagePanel.Controls.Add(projectsPage);

            // Add LaserProjector page
            laserProjectorPage = new Pages.LaserProjectorPage();
            laserProjectorPage.Dock = DockStyle.Fill;
            laserProjectorPage.Visible = false;
            pagePanel.Controls.Add(laserProjectorPage);

            // Add EventLog page
            eventLogPage = new Pages.EventLogPage();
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