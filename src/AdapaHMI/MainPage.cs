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
using AdapaHMI.Pages;
using Adapa;
using Adapa.Mould;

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

        public MouldStateManager monitor;
        public CancellationToken ctIdleMonitor;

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

        //private void MotorMonitor_PropertyChanged(object sender, PropertyChangedEventArgs e)
        //{
        //    if (!monitor.IsConnected || !monitor.IsInitialized || monitor.HasErrors || !monitor.MovementControllerResponding || monitor.MotorDrivePowerOn)
        //    {
        //        systemStatusButton.Image = Properties.Resources.status_error_icon;
        //    }
        //    else if (monitor.HomeCalibrationNeeded)
        //    {
        //        systemStatusButton.Image = Properties.Resources.status_warning_icon;
        //    }
        //    else
        //    {
        //        systemStatusButton.Image = Properties.Resources.status_ok_icon;
        //    }

        //    TraceMotorControllerEvents(e);
        //}

        private void TraceMotorControllerEvents(PropertyChangedEventArgs e)
        {
            //switch (e.PropertyName)
            //{
            //    case "IsConnected":
            //        if (monitor.IsConnected)
            //        {
            //            Trace.TraceInformation("Connection to the motor bus was established.");
            //        }
            //        else
            //        {
            //            Trace.TraceInformation("Connection to the motor bus was closed.");
            //        }
            //        break;
            //    case "IsInitialized":
            //        if (monitor.IsConnected & monitor.IsInitialized)
            //        {
            //            Trace.TraceInformation("Motor initialization finished.");
            //        }
            //        break;
            //    case "MovementControllerResponding":
            //        if (monitor.IsConnected)
            //        {
            //            if (monitor.MovementControllerResponding)
            //            {
            //                Trace.TraceInformation("Movement controller started responding.");
            //            }
            //            else
            //            {
            //                Trace.TraceError("Movement controller stopped responding.");
            //            }
            //        }
            //        break;
            //    case "MotorErrorsList":
            //        if (monitor.IsConnected)
            //        {
            //            // PowerFailure
            //            if (monitor.MotorsHaveError(mouldMonitor.MotorError.PowerFailure))
            //            {
            //                if (!MotorErrors.Contains(mouldMonitor.MotorError.PowerFailure))
            //                {
            //                    MotorErrors.Add(mouldMonitor.MotorError.PowerFailure);
            //                    Trace.TraceError("One or more motors have lost drive power.");
            //                }
            //            }
            //            else
            //            {
            //                if (MotorErrors.Contains(mouldMonitor.MotorError.PowerFailure))
            //                {
            //                    MotorErrors.Remove(mouldMonitor.MotorError.PowerFailure);
            //                    Trace.TraceInformation("Motor power restored.");
            //                }
            //            }

            //            // OverTemperature
            //            if (monitor.MotorsHaveError(mouldMonitor.MotorError.OverTemperature))
            //            {
            //                if (!MotorErrors.Contains(mouldMonitor.MotorError.OverTemperature))
            //                {
            //                    MotorErrors.Add(mouldMonitor.MotorError.OverTemperature);
            //                    Trace.TraceError("Maximum motor temperature exceeded.");
            //                }
            //            }
            //            else
            //            {
            //                if (MotorErrors.Contains(mouldMonitor.MotorError.OverTemperature))
            //                {
            //                    MotorErrors.Remove(mouldMonitor.MotorError.OverTemperature);
            //                    Trace.TraceInformation("Motor over temperature error cleared.");
            //                }
            //            }

            //            // NotResponding
            //            if (monitor.MotorsHaveError(mouldMonitor.MotorError.NotResponding))
            //            {
            //                if (!MotorErrors.Contains(mouldMonitor.MotorError.NotResponding))
            //                {
            //                    MotorErrors.Add(mouldMonitor.MotorError.NotResponding);
            //                    Trace.TraceError("One or more motors have stopped responding.");
            //                }
            //            }
            //            else
            //            {
            //                if (MotorErrors.Contains(mouldMonitor.MotorError.NotResponding))
            //                {
            //                    MotorErrors.Remove(mouldMonitor.MotorError.NotResponding);
            //                    Trace.TraceInformation("Motors started responding.");
            //                }
            //            }

            //            // Driver fault
            //            if (monitor.MotorsHaveError(mouldMonitor.MotorError.DriverFault))
            //            {
            //                if (!MotorErrors.Contains(mouldMonitor.MotorError.DriverFault))
            //                {
            //                    MotorErrors.Add(mouldMonitor.MotorError.DriverFault);
            //                    Trace.TraceError("One or more motors have experienced a driver fault.");
            //                }
            //            }
            //            else
            //            {
            //                if (MotorErrors.Contains(mouldMonitor.MotorError.DriverFault))
            //                {
            //                    MotorErrors.Remove(mouldMonitor.MotorError.DriverFault);
            //                    Trace.TraceInformation("Driver fault cleared.");
            //                }
            //            }

            //            // Driver overcurrent
            //            if (monitor.MotorsHaveError(mouldMonitor.MotorError.DriverOverCurrent))
            //            {
            //                if (!MotorErrors.Contains(mouldMonitor.MotorError.DriverOverCurrent))
            //                {
            //                    MotorErrors.Add(mouldMonitor.MotorError.DriverOverCurrent);
            //                    Trace.TraceError("One or more motor drivers present an overcurrent error.");
            //                }
            //            }
            //            else
            //            {
            //                if (MotorErrors.Contains(mouldMonitor.MotorError.DriverOverCurrent))
            //                {
            //                    MotorErrors.Remove(mouldMonitor.MotorError.DriverOverCurrent);
            //                    Trace.TraceInformation("Overcurrent error cleared.");
            //                }
            //            }

            //            // Encoder misalignment
            //            if (monitor.MotorsHaveError(mouldMonitor.MotorError.EncoderMisalignment))
            //            {
            //                if (!MotorErrors.Contains(mouldMonitor.MotorError.EncoderMisalignment))
            //                {
            //                    MotorErrors.Add(mouldMonitor.MotorError.EncoderMisalignment);
            //                    Trace.TraceError("One or more motors have experienced an encoder misalignment error.");
            //                }
            //            }
            //            else
            //            {
            //                if (MotorErrors.Contains(mouldMonitor.MotorError.EncoderMisalignment))
            //                {
            //                    MotorErrors.Remove(mouldMonitor.MotorError.EncoderMisalignment);
            //                    Trace.TraceInformation("Encoder misalignment error cleared.");
            //                }
            //            }
            //        }
            //        break;
            //    case "MotorDrivePowerOn":
            //        if (monitor.IsConnected)
            //        {
            //            if (!monitor.MotorDrivePowerOn)
            //            {
            //                Trace.TraceWarning("Motor drive power has been switched off.");
            //            }
            //            else
            //            {
            //                Trace.TraceInformation("Motor drive power has been switched on.");
            //            }
            //        }
            //        break;
            //    case "EmergencyStopEngaged":
            //        if (monitor.IsConnected)
            //            if (!monitor.EmergencyStopEngaged)
            //            {
            //                Trace.TraceWarning("Emergency stop button has been pressed");
            //            }
            //            else
            //            {
            //                Trace.TraceWarning("Emergency stop button has been released");
            //            }
            //        break;
            //    case "HomeCalibrationNeeded":
            //        if (monitor.IsConnected & monitor.IsInitialized)
            //        {
            //            if (monitor.HomeCalibrationNeeded)
            //            {
            //                Trace.TraceWarning("Motors need home calibration.");
            //            }
            //            else
            //            {
            //                Trace.TraceInformation("Motor home position calibrated.");
            //            }
            //        }
            //        break;
            //    case "Moving":
            //        if (monitor.IsConnected & monitor.IsInitialized & monitor.Moving)
            //        {
            //            Trace.TraceInformation("Motors have started moving.");
            //        }
            //        break;
            //    case "AtPosition":
            //        if (monitor.IsConnected & monitor.IsInitialized & monitor.AtPosition)
            //        {
            //            Trace.TraceInformation("Motors have stopped at position.");

            //            if (!monitor.PositionReached)
            //            {
            //                Trace.TraceWarning("Motors did not reach the target position.");
            //            }
            //        }
            //        break;
            //    case "AtHome":
            //        if (monitor.IsConnected & monitor.IsInitialized & monitor.AtHome)
            //        {
            //            Trace.TraceInformation("Motors have stopped at home.");
            //        }
            //        break;

            //    case "Stalled":
            //        if (monitor.IsConnected & monitor.IsInitialized & monitor.Stalled)
            //        {
                       
            //        }
            //        break;
            //}
        }

        private void MainPage_Load(object sender, EventArgs e)
        {
            // Set up Motor Monitor
            monitor = new MouldStateManager(mainForm.movementController, mainForm.motors, new ThermocoupleModule(Properties.Settings.Default.TemperatureSensorModuleComPortNumber,Properties.Settings.Default.TemperatureChannels.Count, 1));
            //monitor.PropertyChanged += MotorMonitor_PropertyChanged;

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
            systemStatusPage = new Pages.SystemStatusPage(mainForm, monitor);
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
