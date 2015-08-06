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
using System.Globalization;

namespace AdapaHMI.Pages
{
    public partial class SystemStatusPage : UserControl
    {
        private Color errorColor = Color.Red;
        private Color warningColor = Color.Gold;
        private Color okColor = Color.FromArgb(122, 201, 67);

        public SystemStatusPage()
        {
            InitializeComponent();

            UpdateStatusControls();

            Program.MainForm.MotorController.PropertyChanged += MotorController_PropertyChanged;
        }

        void MotorController_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MotorController_PropertyChanged(sender, e)));
                return;
            }

            UpdateStatusControls();
        }

        private void UpdateStatusControls()
        {
            powerButton.Visible = Properties.Settings.Default.GPIOAvailable & (!Program.MainForm.MotorController.IsConnected | Program.MainForm.MotorController.AtHome);

            if (!Program.MainForm.MotorController.IsConnected)
            {
                connectedLabel.Text = "Disconnected";
                connectedLabel.BackColor = errorColor;

                initializedLabel.Visible = false;
                errorsLabel.Visible = false;
                safetyStopEngagedLabel.Visible = false;
                safetyStopButton.Visible = false;
                homeCalibrationNeededLabel.Visible = false;
                calibrateHomePositionButton.Visible = false;
            }
            else
            {
                connectedLabel.Text = "Connected";
                connectedLabel.BackColor = okColor;

                initializedLabel.Visible = true;
                errorsLabel.Visible = true;

                if (!Program.MainForm.MotorController.IsInitialized)
                {
                    initializedLabel.Text = "Not Initialized";
                    initializedLabel.BackColor = errorColor;

                    homeCalibrationNeededLabel.Visible = false;
                    calibrateHomePositionButton.Visible = false;
                }
                else
                {
                    initializedLabel.Text = "Initialized";
                    initializedLabel.BackColor = okColor;

                    homeCalibrationNeededLabel.Visible = true;
                    if (Program.MainForm.MotorController.HomeCalibrationNeeded)
                    {
                        homeCalibrationNeededLabel.Text = "Home Calibration Needed";
                        homeCalibrationNeededLabel.BackColor = warningColor;
                    }
                    else
                    {
                        homeCalibrationNeededLabel.Text = "Home Calibration OK";
                        homeCalibrationNeededLabel.BackColor = okColor;
                    }

                    calibrateHomePositionButton.Visible = !Program.MainForm.MotorController.HasErrors &
                        !Program.MainForm.MotorController.SafetyStopEngaged &
                        Program.MainForm.MotorController.AtHome;
                }

                if (!Program.MainForm.MotorController.HasErrors)
                {
                    errorsLabel.Text = "No Errors";
                    errorsLabel.BackColor = okColor;
                }
                else
                {
                    errorsLabel.Text = "Errors";
                    errorsLabel.BackColor = errorColor;
                }

                if (!Program.MainForm.MotorController.MovementControllerResponding)
                {
                    safetyStopEngagedLabel.Visible = false;
                    safetyStopButton.Visible = false;
                }
                else
                {
                    safetyStopEngagedLabel.Visible = true;
                    safetyStopButton.Visible = Program.MainForm.MotorController.IsIdle;
                    

                    if (Program.MainForm.MotorController.SafetyStopEngaged)
                    {
                        safetyStopEngagedLabel.Text = "Safety Stop Engaged";
                        safetyStopEngagedLabel.BackColor = errorColor;
                        safetyStopButton.Text = "Disengage Safety Stop";
                    }
                    else
                    {
                        safetyStopEngagedLabel.Text = "Safety Stop Disengaged";
                        safetyStopEngagedLabel.BackColor = okColor;
                        safetyStopButton.Text = "Engage Safety Stop";
                    }
                   
                }
            }
        }

        private void calibrateHomePositionButton_Click(object sender, EventArgs e)
        {
            TouchConfirmDialog confirmShapingDialog = new TouchConfirmDialog("Start home calibration", "Are you sure you want to start home calibration?");
            confirmShapingDialog.ShowDialog();
            if (confirmShapingDialog.DialogResult == DialogResult.OK)
            {

                int[] offsets;

                // Load offsets
                if (!LoadHomeOffsets(out offsets))
                {
                    TouchMessageBox messageBox = new TouchMessageBox("Failed to open home offsets file.");
                    messageBox.ShowDialog();
                    return;
                }

                if (Program.MainForm.MotorController.IsConnected & Program.MainForm.MotorController.IsInitialized & !Program.MainForm.MotorController.HasErrors)
                {
                    Program.MainForm.DeleteStoredPositions();
                }

                // Start calibration
                if (Program.MainForm.MotorController.StartHomeCalibration(offsets,
                    Properties.Settings.Default.HomeCalibrationSpeed,
                    Properties.Settings.Default.HomeCalibrationReturnSpeed,
                    Properties.Settings.Default.HomeCalibrationAcceleration,
                    Properties.Settings.Default.ShapingAcceleration,
                    Properties.Settings.Default.HomeCalibrationCurrent,
                    Properties.Settings.Default.ShapingCurrent,
                    Properties.Settings.Default.HomeCalibrationMaxFollowError,
                    Properties.Settings.Default.ShapingMaxFollowError))
                {
                    Program.MainForm.EnableMenu(false);
                    while (!Program.MainForm.MotorController.IsIdle)
                    {
                        Application.DoEvents();
                    }
                    Program.MainForm.EnableMenu(true);
                }
            }
        }

        private bool LoadHomeOffsets(out int[] offsets)
        {
            try
            {
                string offsetsString;
                using (StreamReader offsetsReader = new StreamReader(Properties.Settings.Default.HomeOffsetsPath))
                {
                    offsetsString = offsetsReader.ReadToEnd();
                }
                string[] offsetsStringArray = offsetsString.Split(',');
                if (offsetsStringArray.Length != Properties.Settings.Default.MotorCount)
                {
                    offsets = null;
                    return false;
                }
                offsets = new int[offsetsStringArray.Length];
                for (int i = 0; i < offsets.Length; i++)
                {
                    double positionMM;
                    NumberFormatInfo nfi = new NumberFormatInfo();
                    nfi.NumberDecimalSeparator = ".";
                    nfi.NumberGroupSeparator = "";
                    nfi.NumberDecimalDigits = 2;
                    if (!double.TryParse(offsetsStringArray[i], System.Globalization.NumberStyles.Float, nfi, out positionMM) || positionMM > Properties.Settings.Default.ActuatorTravel)
                    {
                        offsets = null;
                        return false;
                    }
                    offsets[i] = (int)Math.Round((positionMM / Properties.Settings.Default.ActuatorLead) * Properties.Settings.Default.MotorStepsPerRevolution);
                }
                return true;
            }
            catch
            {
                offsets = null;
                return false;
            }
        }

        private void safetyStopButton_Click(object sender, EventArgs e)
        {
            Program.MainForm.MotorController.EngageSafetyStop(!Program.MainForm.MotorController.SafetyStopEngaged);
        }

        private void powerButton_Click(object sender, EventArgs e)
        {
            if (powerButton.Text == "Power off")
            {
                if (Properties.Settings.Default.GPIOAvailable)
                {
                    OutputPins.SetPin("SystemPower", false);
                }
                powerButton.Text = "Power on";
            }
            else
            {
                if (Properties.Settings.Default.GPIOAvailable)
                {
                    OutputPins.SetPin("SystemPower", true);
                }
                powerButton.Text = "Power off";
            }
        }
    }
}
