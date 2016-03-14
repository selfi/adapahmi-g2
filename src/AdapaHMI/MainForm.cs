using AdapaHMI.Motors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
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

        public MotorController MotorController { get; set; }

        public List<MotorController.MotorError> MotorErrors { get; set; }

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

            MotorErrors = new List<Motors.MotorController.MotorError>();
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

            if (!MotorController.IsConnected || !MotorController.IsInitialized || MotorController.HasErrors || !MotorController.MovementControllerResponding || MotorController.SafetyStopEngaged)
            {
                systemStatusButton.Image = Properties.Resources.status_error_icon;
            }
            else if (MotorController.HomeCalibrationNeeded)
            {
                systemStatusButton.Image = Properties.Resources.status_warning_icon;
            }
            else
            {
                systemStatusButton.Image = Properties.Resources.status_ok_icon;
            }

            TraceMotorControllerEvents(e);
        }

        private void TraceMotorControllerEvents(PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "IsConnected":
                    if (MotorController.IsConnected)
                    {
                        Trace.TraceInformation("Connection to the motor bus was established.");
                    }
                    else
                    {
                        Trace.TraceInformation("Connection to the motor bus was closed.");
                    }
                    break;
                case "IsInitialized":
                    if (MotorController.IsConnected & MotorController.IsInitialized)
                    {
                        Trace.TraceInformation("Motor initialization finished.");
                    }
                    break;
                case "MovementControllerResponding":
                    if (MotorController.IsConnected)
                    {
                        if (MotorController.MovementControllerResponding)
                        {
                            Trace.TraceInformation("Movement controller started responding.");
                        }
                        else
                        {
                            Trace.TraceError("Movement controller stopped responding.");
                        }
                    }
                    break;
                case "MotorErrorsList":
                    if (MotorController.IsConnected)
                    {
                        // PowerFailure
                        if (MotorController.MotorsHaveError(MotorController.MotorError.PowerFailure))
                        {
                            if (!MotorErrors.Contains(MotorController.MotorError.PowerFailure))
                            {
                                MotorErrors.Add(MotorController.MotorError.PowerFailure);
                                Trace.TraceError("One or more motors have lost drive power.");
                            }
                        }
                        else
                        {
                            if (MotorErrors.Contains(MotorController.MotorError.PowerFailure))
                            {
                                MotorErrors.Remove(MotorController.MotorError.PowerFailure);
                                Trace.TraceInformation("Motor power restored.");
                            }
                        }

                        // OverTemperature
                        if (MotorController.MotorsHaveError(MotorController.MotorError.OverTemperature))
                        {
                            if (!MotorErrors.Contains(MotorController.MotorError.OverTemperature))
                            {
                                MotorErrors.Add(MotorController.MotorError.OverTemperature);
                                Trace.TraceError("Maximum motor temperature exceeded.");
                            }
                        }
                        else
                        {
                            if (MotorErrors.Contains(MotorController.MotorError.OverTemperature))
                            {
                                MotorErrors.Remove(MotorController.MotorError.OverTemperature);
                                Trace.TraceInformation("Motor over temperature error cleared.");
                            }
                        }

                        // NotResponding
                        if (MotorController.MotorsHaveError(MotorController.MotorError.NotResponding))
                        {
                            if (!MotorErrors.Contains(MotorController.MotorError.NotResponding))
                            {
                                MotorErrors.Add(MotorController.MotorError.NotResponding);
                                Trace.TraceError("One or more motors have stopped responding.");
                            }
                        }
                        else
                        {
                            if (MotorErrors.Contains(MotorController.MotorError.NotResponding))
                            {
                                MotorErrors.Remove(MotorController.MotorError.NotResponding);
                                Trace.TraceInformation("Motors started responding.");
                            }
                        }

                        // Driver fault
                        if (MotorController.MotorsHaveError(MotorController.MotorError.DriverFault))
                        {
                            if (!MotorErrors.Contains(MotorController.MotorError.DriverFault))
                            {
                                MotorErrors.Add(MotorController.MotorError.DriverFault);
                                Trace.TraceError("One or more motors have experienced a driver fault.");
                            }
                        }
                        else
                        {
                            if (MotorErrors.Contains(MotorController.MotorError.DriverFault))
                            {
                                MotorErrors.Remove(MotorController.MotorError.DriverFault);
                                Trace.TraceInformation("Driver fault cleared.");
                            }
                        }

                        // Driver overcurrent
                        if (MotorController.MotorsHaveError(MotorController.MotorError.DriverOverCurrent))
                        {
                            if (!MotorErrors.Contains(MotorController.MotorError.DriverOverCurrent))
                            {
                                MotorErrors.Add(MotorController.MotorError.DriverOverCurrent);
                                Trace.TraceError("One or more motor drivers present an overcurrent error.");
                            }
                        }
                        else
                        {
                            if (MotorErrors.Contains(MotorController.MotorError.DriverOverCurrent))
                            {
                                MotorErrors.Remove(MotorController.MotorError.DriverOverCurrent);
                                Trace.TraceInformation("Overcurrent error cleared.");
                            }
                        }

                        // Encoder misalignment
                        if (MotorController.MotorsHaveError(MotorController.MotorError.EncoderMisalignment))
                        {
                            if (!MotorErrors.Contains(MotorController.MotorError.EncoderMisalignment))
                            {
                                MotorErrors.Add(MotorController.MotorError.EncoderMisalignment);
                                Trace.TraceError("One or more motors have experienced an encoder misalignment error.");
                            }
                        }
                        else
                        {
                            if (MotorErrors.Contains(MotorController.MotorError.EncoderMisalignment))
                            {
                                MotorErrors.Remove(MotorController.MotorError.EncoderMisalignment);
                                Trace.TraceInformation("Encoder misalignment error cleared.");
                            }
                        }
                    }
                    break;
                case "SafetyStopEngaged":
                    if (MotorController.IsConnected)
                    {
                        if (MotorController.SafetyStopEngaged)
                        {
                            Trace.TraceWarning("Motor safety stop has been engaged.");
                        }
                        else
                        {
                            Trace.TraceInformation("Motor safety stop has been disengaged.");
                        }
                    }
                    break;
                case "HomeCalibrationNeeded":
                    if (MotorController.IsConnected & MotorController.IsInitialized)
                    {
                        if (MotorController.HomeCalibrationNeeded)
                        {
                            Trace.TraceWarning("Motors need home calibration.");
                        }
                        else
                        {
                            Trace.TraceInformation("Motor home position calibrated.");
                        }
                    }
                    break;
                case "Moving":
                    if (MotorController.IsConnected & MotorController.IsInitialized & MotorController.Moving)
                    {
                        Trace.TraceInformation("Motors have started moving.");
                    }
                    break;
                case "AtPosition":
                    if (MotorController.IsConnected & MotorController.IsInitialized & MotorController.AtPosition)
                    {
                        Trace.TraceInformation("Motors have stopped at position.");

                        if (!MotorController.PositionReached)
                        {
                            Trace.TraceWarning("Motors did not reach the target position.");
                        }
                    }
                    break;
                case "AtHome":
                    if (MotorController.IsConnected & MotorController.IsInitialized & MotorController.AtHome)
                    {
                        Trace.TraceInformation("Motors have stopped at home.");
                    }
                    break;

                case "Stalled":
                    if (MotorController.IsConnected & MotorController.IsInitialized & MotorController.Stalled)
                    {
                        Trace.TraceWarning("Motors have stalled.");
                    }
                    break;
            }
        }


        // Storing positions

        private bool storePositionsNeeded = true;
        private bool storePositionsHasFailed = false;

        private void UpdateStorePositionsNeeded(PropertyChangedEventArgs e)
        {
            if (!MotorController.IsInitialized) return;
            //while (!MotorController.IsIdle) ;

            if (storePositionsNeeded)
            {
                if (MotorController.AtHome || MotorController.AtPosition)
                {
                    if (!MotorController.MotorsHaveError(MotorController.MotorError.NotResponding))
                    {
                        TouchMessageBox storeMessageBox = new TouchMessageBox("Storing positions... Please do not turn off the mould.");
                        storeMessageBox.Show();
                        storePositionsNeeded = !StorePositions();
                        if (!storePositionsNeeded)
                        {
                            storePositionsHasFailed = false;
                        }
                        storeMessageBox.CloseDialog();
                    }
                }
            }
            else
            {
                if (e.PropertyName == "AtPosition" || e.PropertyName == "AtHome")
                {
                    if (MotorController.AtHome || MotorController.AtPosition)
                    {
                        TouchMessageBox storeMessageBox = new TouchMessageBox("Storing positions... Please do not turn off the mould.");
                        storeMessageBox.Show();

                        storePositionsNeeded = true;
                        if (!MotorController.MotorsHaveError(MotorController.MotorError.NotResponding))
                        {
                            storePositionsNeeded = !StorePositions();
                            storeMessageBox.CloseDialog();
                            if (storePositionsNeeded)
                            {
                                if (!storePositionsHasFailed)
                                {
                                    storePositionsHasFailed = true;
                                    TouchMessageBox messageBox = new TouchMessageBox("Failed to store positions.");
                                    messageBox.ShowDialog();
                                }
                            }
                        }
                        else
                        {
                            storeMessageBox.CloseDialog();
                            if (!storePositionsHasFailed)
                            {
                                storePositionsHasFailed = true;
                                TouchMessageBox messageBox = new TouchMessageBox("Failed to store positions.");
                                messageBox.ShowDialog();
                            }
                        }
                    }
                }
            }
        }

        private bool StorePositions()
        {
            while (!MotorController.IsIdle) ;

            int[] positions;
            int[] encoderPositions;

            if (!MotorController.ReadMotorRegister(Motor.Register.Position, out positions)) return false;
            if (!MotorController.ReadMotorRegister(Motor.Register.EncoderPosition, out encoderPositions)) return false;

            string positionsOutput = "";
            string encoderPositionsOutput = "";
            foreach (int position in positions)
            {
                positionsOutput += position.ToString() + ",";
            }
            foreach (int encoderPosition in encoderPositions)
            {
                encoderPositionsOutput += encoderPosition.ToString() + ",";
            }
            positionsOutput = positionsOutput.Substring(0, positionsOutput.Length - 1);
            encoderPositionsOutput = encoderPositionsOutput.Substring(0, encoderPositionsOutput.Length - 1);

            try
            {
                if (!Directory.Exists(StoredPositionsPath))
                {
                    Directory.CreateDirectory(StoredPositionsPath);
                }

                int i = 0;
                int j = 0;
                if (File.Exists(Path.Combine(StoredPositionsPath, "positions.csv")))
                {
                    i = 1;
                    while (File.Exists(Path.Combine(StoredPositionsPath, "positions" + i + ".csv")))
                    {
                        ++i;
                    }
                    File.WriteAllText(Path.Combine(StoredPositionsPath, "positions" + i + ".csv"), positionsOutput);
                }
                else
                {
                    File.WriteAllText(Path.Combine(StoredPositionsPath, "positions.csv"), positionsOutput);
                }
                if (File.Exists(Path.Combine(StoredPositionsPath, "encoderpositions.csv")))
                {
                    j = 1;
                    while (File.Exists(Path.Combine(StoredPositionsPath, "encoderpositions" + j + ".csv")))
                    {
                        ++j;
                    }
                    File.WriteAllText(Path.Combine(StoredPositionsPath, "encoderpositions" + j + ".csv"), encoderPositionsOutput);
                }
                else
                {
                    File.WriteAllText(Path.Combine(StoredPositionsPath, "encoderpositions.csv"), encoderPositionsOutput);
                }

                if (i > 0)
                {
                    File.Delete(Path.Combine(StoredPositionsPath, "positions.csv"));
                    for (int n = 1; n < i; n++)
                    {
                        File.Delete(Path.Combine(StoredPositionsPath, "positions" + n + ".csv"));
                    }

                    File.Move(Path.Combine(StoredPositionsPath, "positions" + i + ".csv"), Path.Combine(StoredPositionsPath, "positions.csv"));
                }
                if (j > 0)
                {
                    File.Delete(Path.Combine(StoredPositionsPath, "encoderpositions.csv"));
                    for (int n = 1; n < j; n++)
                    {
                        File.Delete(Path.Combine(StoredPositionsPath, "encoderpositions" + n + ".csv"));
                    }

                    File.Move(Path.Combine(StoredPositionsPath, "encoderpositions" + j + ".csv"), Path.Combine(StoredPositionsPath, "encoderpositions.csv"));
                }
            }
            catch
            {
                return false;
            }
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

            // Create motor controller
            MotorController = new Motors.MotorController(Properties.Settings.Default.MotorCount);

            MotorController.PropertyChanged += MotorController_PropertyChanged;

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
            if (!MotorController.Connect(Properties.Settings.Default.MotorBusComPort, Properties.Settings.Default.MotorBusBaudRate))
            {
                TouchMessageBox messageBox = new TouchMessageBox("Failed to connect to motor bus. Make sure the communication port is set correctly. Application will exit.");
                messageBox.ShowDialog();
                Application.Exit();
            }
            else
            {
                bool initialized = false;
                if (storedPositions != null && storedEncoderPositions != null)
                {
                    initialized = MotorController.Initialize(storedPositions, storedEncoderPositions, false);
                }
                else
                {
                    initialized = MotorController.Initialize(false);
                }
                if (!initialized)
                {
                    TouchMessageBox messageBox = new TouchMessageBox("Failed to initialize motors. Make sure all motors are connected. Application will exit.");
                    messageBox.ShowDialog();
                    Application.Exit();
                }
            }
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