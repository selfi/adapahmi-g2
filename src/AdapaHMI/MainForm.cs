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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapaHMI
{
    public partial class MainForm : Form
    {
        Pages.ProjectsPage projectsPage;
        Pages.LaserProjectorPage laserProjectorPage;
        Pages.EventLogPage eventLogPage;
        Pages.SystemStatusPage systemStatusPage;
        Pages.SettingsPage settingsPage;

        public String StoredPositionsPath { get; set; }

        public Button EventLogButton
        {
            get
            {
                return eventLogButton;
            }
        }

        public MainForm()
        {
            InitializeComponent();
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

            // Make systemStatusPage visible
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

        private void MotorController_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MotorController_PropertyChanged(sender, e)));
                return;
            }

            UpdateStorePositionsNeeded(e);
        }

        private void TraceMotorControllerEvents(PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "IsConnected":
                    break;
                case "IsInitialized":
                    break;
                case "MovementControllerResponding":

                    break;
                case "MotorErrorsList":
                        // PowerFailure

                        // OverTemperature

                        // NotResponding


                        // Driver fault

                        // Driver overcurrent

                        // Encoder misalignment

                    break;
                case "SafetyStopEngaged":
                    break;
                case "HomeCalibrationNeeded":
                    break;
                case "Moving":
                    break;
                case "AtPosition":
                    break;
                case "AtHome":
                    break;

                case "Stalled":
                    break;
            }
        }

        // Storing positions

        public bool StorePositionsNeeded = true;

        public void UpdateStorePositionsNeeded(PropertyChangedEventArgs e)
        {
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool FlushFileBuffers(SafeFileHandle hFile);

        private bool StorePositions(bool isAtHome)
        {
            return true;
        }

        private static int[] ReadStoredPositions(string path)
        {
            int[] positions;
            try
            {
                string positionsString;
                using (StreamReader positionsReader = new StreamReader(path))
                {
                    positionsString = positionsReader.ReadToEnd();
                }

                string[] positionsStringArray = positionsString.Split(',');
                if (positionsStringArray == null || positionsStringArray.Length == 0)
                {
                    return null;
                }
                positions = new int[positionsStringArray.Length];
                for (int i = 0; i < positions.Length; i++)
                {
                    NumberFormatInfo nfi = new NumberFormatInfo();
                    nfi.NumberDecimalSeparator = ".";
                    nfi.NumberGroupSeparator = "";
                    nfi.NumberDecimalDigits = 2;
                    if (!int.TryParse(positionsStringArray[i], System.Globalization.NumberStyles.Integer, nfi, out positions[i]))
                    {
                        return null;
                    }
                }
            }
            catch
            {
                return null;
            }
            return positions;
        }

        public void EnableMenu(bool enable)
        {
            projectsButton.Enabled = enable;
            laserProjectorButton.Enabled = enable;
            eventLogButton.Enabled = enable;
            systemStatusButton.Enabled = enable;
            settingsButton.Enabled = enable;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Initialize GPIO
            if (Properties.Settings.Default.GPIOAvailable)
            {
                if (!OutputPins.Initialize())
                {
                    TouchMessageBox messageBox = new TouchMessageBox("Failed to initialize IO port. Application will exit.");
                    messageBox.ShowDialog();
                    Application.Exit();
                }
                OutputPins.SetPin("Alarm", false);
                OutputPins.SetPin("SystemPower", true);
            }

            // Load any stored positions
            StoredPositionsPath = Path.Combine(Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName), Properties.Settings.Default.StoredPositionsFolder);

            int[] storedPositions = ReadStoredPositions(Path.Combine(StoredPositionsPath, "positions.csv"));
            int[] storedEncoderPositions = ReadStoredPositions(Path.Combine(StoredPositionsPath, "encoderpositions.csv"));

            // Check if there is a shapePositions file we can use
            if (storedPositions == null || storedEncoderPositions == null)
            {
                storedPositions = ReadStoredPositions(Path.Combine(StoredPositionsPath, "shapePositions.csv"));
                if (storedPositions != null)
                {
                    storedEncoderPositions = storedPositions.Clone() as int[];
                }
            }

            // Create motor controller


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

            // Initialize motor controller

        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Properties.Settings.Default.GPIOAvailable)
            {
                OutputPins.Deinitialize();
            }
        }
    }
}