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
using System.Threading;
using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Net;

namespace AdapaHMI.Pages.Projects
{
    public partial class PanelPage : UserControl
    {
        private PanelSelectPage panelSelectPage;
        //private OnScreenKeyboard osk;

        private string selectedProjection = "";
        private string SelectedProjection
        {
            get
            {
                return selectedProjection;
            }
            set
            {
                selectedProjection = value;
            }
        }

        int[] motorPositions = null;
        private int[] MotorPositions
        {
            get
            {
                return motorPositions;
            }
            set
            {
                motorPositions = value;
            }
        }

        private int shapingSpeed = 0;
        private int ShapingSpeed
        {
            get
            {
                return shapingSpeed;
            }
            set
            {
                shapingSpeed = value;
            }
        }

        private int minShapingTime = 0;
        private int MinShapingTime
        {
            get
            {
                return minShapingTime;
            }
            set
            {
                minShapingTime = value;
            }
        }

        private int maxShapingTime = 0;
        private int MaxShapingTime
        {
            get
            {
                return maxShapingTime;
            }
            set
            {
                maxShapingTime = value;
            }
        }

        private int maxPosition = 0;
        private int MaxPosition
        {
            get
            {
                return maxPosition;
            }
            set
            {
                maxPosition = value;
            }
        }

        private bool isTargetShape = false;
        private bool IsTargetShape
        {
            get
            {
                return isTargetShape;
            }
            set
            {
                isTargetShape = value;
            }
        }

        private bool inShape = false;
        private bool InShape
        {
            get
            {
                return inShape;
            }
            set
            {
                inShape = value;
            }
        }

        public PanelPage(PanelSelectPage panelSelectPage)
        {
            InitializeComponent();

            this.panelSelectPage = panelSelectPage;
            Program.MainForm.MotorController.PropertyChanged += MotorController_PropertyChanged;
            projectionsListBox.TitleLabel.Title = "Projections";
            projectionsListBox.ListBox.SelectedIndexChanged += projectionsListBox_SelectedIndexChanged;
        }

        void MotorController_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MotorController_PropertyChanged(sender, e)));
                return;
            }

            UpdateState(e);
            UpdateButtons();
        }

        private int GetMinutesInput()
        {
            try
            {
                return int.Parse(minutesInputTextBox.Text);
            }
            catch
            {
                minutesInputTextBox.Text = "0";
                return 0;
            }
        }

        private int GetSecondsInput()
        {
            try
            {
                return int.Parse(secondsInputTextBox.Text);
            }
            catch
            {
                secondsInputTextBox.Text = "0";
                return 0;
            }
        }

        private void UpdateShapingSpeedAndTime()
        {
            // Get minutes and seconds input
            int shapingTime = GetSecondsInput() + GetMinutesInput() * 60;
            // Limit the time
            if (shapingTime < MinShapingTime)
            {
                shapingTime = MinShapingTime;
            }
            else if (shapingTime > MaxShapingTime)
            {
                shapingTime = MaxShapingTime;
            }
            // Get the corresponding speed
            ShapingSpeed = GetShapingSpeed(MaxPosition, shapingTime);
            int minSpeed = GetMinimumSpeed(MaxPosition);
            // Limit the speed
            if (ShapingSpeed < minSpeed)
            {
                ShapingSpeed = minSpeed;
            }
            else if (ShapingSpeed > Properties.Settings.Default.ShapingMaxSpeed)
            {
                ShapingSpeed = Properties.Settings.Default.ShapingMaxSpeed;
            }
            // Recalculate seconds and minutes input
            shapingTime = GetShapingTime(MaxPosition, ShapingSpeed);
            minutesInputTextBox.Text = (shapingTime / 60).ToString();
            secondsInputTextBox.Text = (shapingTime % 60).ToString();
        }

        private int GetShapingSpeed(int maxPosition, int shapingTime)
        {
            double discriminant = shapingTime * shapingTime - (4 * (double)maxPosition) / Properties.Settings.Default.ShapingAcceleration;
            if (discriminant < 0)
            {
                return int.MaxValue;
            }
            return (int)Math.Round(-0.5 * Properties.Settings.Default.ShapingAcceleration * (Math.Sqrt(discriminant) - shapingTime));
        }

        private int GetShapingTime(int maxPosition, int shapingSpeed)
        {
            double accelerationTime = (double)shapingSpeed / Properties.Settings.Default.ShapingAcceleration;
            double accelerationSteps = 0.5 * Properties.Settings.Default.ShapingAcceleration * accelerationTime * accelerationTime;

            if (2 * accelerationSteps > maxPosition)
            {
                return (int)Math.Round(2 * Math.Sqrt(maxPosition / Properties.Settings.Default.ShapingAcceleration));
            }
            else
            {
                return (int)Math.Round(2 * accelerationTime + (maxPosition - 2 * accelerationSteps) / shapingSpeed);
            }
        }

        private int GetMinimumShapingTime(int maxPosition)
        {
            return GetShapingTime(maxPosition, Properties.Settings.Default.ShapingMaxSpeed);
        }

        private int GetMaximumShapingTime(int maxPosition)
        {
            return GetShapingTime(maxPosition, GetMinimumSpeed(maxPosition));
        }

        private int GetMinimumSpeed(int maxPosition)
        {
            return (int)Math.Round(Properties.Settings.Default.ShapingMinSpeedResolution * ((double)maxPosition / Properties.Settings.Default.MotorStepsPerRevolution) * Properties.Settings.Default.ActuatorLead);
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            panelSelectPage.SelectedPanel = "";
        }

        private void LoadMotorPositions()
        {
            string positionsPath = Path.Combine(Properties.Settings.Default.ProjectsPath, panelSelectPage.SelectedProject);
            positionsPath = Path.Combine(positionsPath, panelSelectPage.SelectedPanel);
            positionsPath = Path.Combine(positionsPath, panelSelectPage.SelectedPanel + ".csv");

            try
            {
                string positionsString;
                using (StreamReader positionsReader = new StreamReader(positionsPath))
                {
                    positionsString = positionsReader.ReadToEnd();
                }
                string[] positionsStringArray = positionsString.Split(',');
                if (positionsStringArray.Length != Properties.Settings.Default.MotorCount)
                {
                    TouchMessageBox messageBox = new TouchMessageBox("Shaping file not valid.");
                    messageBox.ShowDialog();
                    MotorPositions = null;
                    return;
                }
                int[] positions = new int[positionsStringArray.Length];
                for (int i = 0; i < positions.Length; i++)
                {
                    double positionMM;
                    NumberFormatInfo nfi = new NumberFormatInfo();
                    nfi.NumberDecimalSeparator = ".";
                    nfi.NumberGroupSeparator = "";
                    nfi.NumberDecimalDigits = 2;
                    if (!double.TryParse(positionsStringArray[i], System.Globalization.NumberStyles.Float, nfi, out positionMM) || positionMM > Properties.Settings.Default.ActuatorTravel)
                    {
                        TouchMessageBox messageBox = new TouchMessageBox("Shaping file not valid.");
                        messageBox.ShowDialog();
                        MotorPositions = null;
                        return;
                    }

                    positions[i] = (int)Math.Round((positionMM / Properties.Settings.Default.ActuatorLead) * Properties.Settings.Default.MotorStepsPerRevolution);
                }
                MotorPositions = positions;
            }
            catch
            {
                TouchMessageBox messageBox = new TouchMessageBox("An error occured while accessing shaping file.");
                messageBox.ShowDialog();
                MotorPositions = null;
                return;
            }
        }

        private void LoadProjections()
        {
            // Show to user that we are loading projections
            projectionsListBox.ListBox.BeginUpdate();
            projectionsListBox.ListBox.Items.Clear();
            projectionsListBox.ListBox.Items.Add("Loading...");
            projectionsListBox.ListBox.EndUpdate();
            Application.DoEvents();

            // Get directory info
            string panelsPath = Path.Combine(Properties.Settings.Default.ProjectsPath, panelSelectPage.SelectedProject);
            string panelPath = Path.Combine(panelsPath, panelSelectPage.SelectedPanel);
            DirectoryInfo panelDirInfo;
            FileInfo[] projectionFiles;
            try
            {
                panelDirInfo = new DirectoryInfo(panelPath);
                projectionFiles = panelDirInfo.GetFiles("*.las");
            }
            catch
            {
                projectionsListBox.ListBox.BeginUpdate();
                projectionsListBox.ListBox.Enabled = false;
                projectionsListBox.ListBox.Items.Clear();
                projectionsListBox.ListBox.Items.Add("No projections found");
                projectionsListBox.ListBox.EndUpdate();
                return;
            }

            if (projectionFiles.Length == 0)
            {
                projectionsListBox.ListBox.BeginUpdate();
                projectionsListBox.ListBox.Enabled = false;
                projectionsListBox.ListBox.Items.Clear();
                projectionsListBox.ListBox.Items.Add("No projections found");
                projectionsListBox.ListBox.EndUpdate();
            }
            else
            {
                string[] files = new string[projectionFiles.Length];
                for (int i = 0; i < files.Length; i++)
                {
                    files[i] = projectionFiles[i].Name;
                }
                NumericComparer comparer = new NumericComparer();
                Array.Sort(files, comparer);

                projectionsListBox.ListBox.BeginUpdate();
                projectionsListBox.ListBox.Enabled = true;
                projectionsListBox.ListBox.Items.Clear();
                for (int i = 0; i < files.Length; i++)
                {
                    projectionsListBox.ListBox.Items.Add(files[i]);
                }
                projectionsListBox.ListBox.EndUpdate();
            }
        }

        void projectionsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (projectionsListBox.ListBox.SelectedItem != null && (string)projectionsListBox.ListBox.SelectedItem != SelectedProjection)
            {
                SelectedProjection = (string)projectionsListBox.ListBox.SelectedItem;

                try
                {
                    string lasFilePath = Path.Combine(Properties.Settings.Default.ProjectsPath, panelSelectPage.SelectedProject);
                    lasFilePath = Path.Combine(lasFilePath, panelSelectPage.SelectedPanel);
                    lasFilePath = Path.Combine(lasFilePath, SelectedProjection);

                    using (WebClient client = new WebClient())
                    {
                        client.Credentials = new NetworkCredential("plot", "");
                        client.UploadFile("ftp://" + Properties.Settings.Default.ZLaserProjectorIP + "/" + SelectedProjection, "STOR", lasFilePath);
                    }
                }
                catch
                {
                    TouchMessageBox messageBox = new TouchMessageBox("An error occured while starting the projection. Please check the connection to the laser projector.");
                    messageBox.ShowDialog();
                }
            }
        }

        /*private void minutesInputTextBox_Click(object sender, EventArgs e)
        {
            osk = new OnScreenKeyboard();
            do
            {
                osk.WaitForIdle();
            }
            while (!osk.SetPositionAndSize(0, 384, 1024, 384)); // TODO: Will loop infinitely in Windows 10

            minutesInputTextBox.SelectAll();
            minutesInputTextBox.Focus();
        }*/

        private void minutesInputTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                e.Handled = true;
                //osk.Kill();
                this.ActiveControl = null;
            }
            else if (!char.IsDigit(e.KeyChar))
            {
                if (e.KeyChar != '\b')
                {
                    e.Handled = true;
                }
            }
            else if (minutesInputTextBox.Text.Length >= 9)
            {
                e.Handled = true;
            }
        }

        private void minutesInputTextBox_Validating(object sender, CancelEventArgs e)
        {
            UpdateShapingSpeedAndTime();
        }

        /*private void secondsInputTextBox_Click(object sender, EventArgs e)
        {
            osk = new OnScreenKeyboard();
            do
            {
                osk.WaitForIdle();
            }
            while (!osk.SetPositionAndSize(0, 384, 1024, 384));

            secondsInputTextBox.SelectAll();
            secondsInputTextBox.Focus();
        }*/

        private void secondsInputTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                e.Handled = true;
                //osk.Kill();
                this.ActiveControl = null;
            }
            else if (!char.IsDigit(e.KeyChar))
            {
                if (e.KeyChar != '\b')
                {
                    e.Handled = true;
                }
            }
            else if (secondsInputTextBox.Text.Length >= 9)
            {
                e.Handled = true;
            }
        }

        private void secondsInputTextBox_Validating(object sender, CancelEventArgs e)
        {
            // Add to minutes if 60 seconds or more
            int seconds = GetSecondsInput();

            if (seconds >= 60)
            {
                int minutes = GetMinutesInput();

                minutes += seconds / 60;
                minutesInputTextBox.Text = minutes.ToString();
                seconds = seconds % 60;
                secondsInputTextBox.Text = seconds.ToString();
            }

            UpdateShapingSpeedAndTime();
        }

        private void PanelPage_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                panelHeader.Title = panelSelectPage.SelectedPanel + " | " + panelSelectPage.SelectedProject;

                // Load panel motor positions
                Application.DoEvents();
                LoadMotorPositions();
                Application.DoEvents();

                if (MotorPositions == null)
                {
                    // Set minutes and seconds to 0
                    minutesInputTextBox.Text = "0";
                    secondsInputTextBox.Text = "0";

                    membraneTravelLabel.Text = "-";
                    minShapingTimeLabel.Text = "-";
                    maxShapingTimeLabel.Text = "-";

                    IsTargetShape = false;
                }
                else
                {
                    // Update max position
                    MaxPosition = 0;
                    foreach (int position in MotorPositions)
                    {
                        if (position > MaxPosition)
                        {
                            MaxPosition = position;
                        }
                    }

                    // Update membrane travel
                    NumberFormatInfo nfi = new NumberFormatInfo();
                    nfi.NumberDecimalSeparator = ".";
                    nfi.NumberGroupSeparator = "";
                    nfi.NumberDecimalDigits = 2;
                    membraneTravelLabel.Text = (((double)maxPosition / Properties.Settings.Default.MotorStepsPerRevolution) * Properties.Settings.Default.ActuatorLead).ToString("F2", nfi) + " mm";

                    // Update minimum shaping time
                    MinShapingTime = GetMinimumShapingTime(maxPosition);
                    minShapingTimeLabel.Text = MinShapingTime / 60 + " Minutes, " + MinShapingTime % 60 + " Seconds";

                    // Update maximum shaping time
                    MaxShapingTime = GetMaximumShapingTime(maxPosition);
                    maxShapingTimeLabel.Text = MaxShapingTime / 60 + " Minutes, " + MaxShapingTime % 60 + " Seconds";

                    // Update actual shaping speed and time
                    UpdateShapingSpeedAndTime();

                    if (Program.MainForm.MotorController.AtPosition)
                    {
                        int[] targetPositions;
                        if (Program.MainForm.MotorController.ReadMotorRegister(Motors.Motor.Register.TargetPosition, out targetPositions))
                        {
                            IsTargetShape = true;
                            for (int i = 0; i < motorPositions.Length; i++)
                            {
                                if (motorPositions[i] != targetPositions[i] - Motors.MotorController.HomePosition)
                                {
                                    IsTargetShape = false;
                                    break;
                                }
                            }

                            int[] positions;
                            if (Program.MainForm.MotorController.ReadMotorRegister(Motors.Motor.Register.Position, out positions))
                            {
                                InShape = true;
                                for (int i = 0; i < positions.Length; i++)
                                {
                                    if (positions[i] != targetPositions[i])
                                    {
                                        InShape = false;
                                    }
                                }
                            }
                            else
                            {
                                InShape = false;
                            }
                        }
                        else
                        {
                            IsTargetShape = false;
                        }
                    }
                    else if (Program.MainForm.MotorController.AtHome)
                    {
                        IsTargetShape = true;
                    }
                    else
                    {
                        IsTargetShape = false;
                    }
                }

                // Load available projections and populate listbox with them
                LoadProjections();

                UpdateButtons();
            }
        }

        private void UpdateState(PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "AtHome")
            {
                if (Program.MainForm.MotorController.AtHome)
                {
                    IsTargetShape = true;
                    InShape = false;
                }
            }
            else if (e.PropertyName == "AtPosition")
            {
                if (this.Visible)
                {
                    if (Program.MainForm.MotorController.AtPosition)
                    {
                        while (!Program.MainForm.MotorController.IsIdle) ;

                        if (Properties.Settings.Default.GPIOAvailable)
                        {
                            OutputPins.SetPin("Alarm", true);
                            Thread alarmOffThread = new Thread(() =>
                            {
                                Thread.Sleep(1000 * Properties.Settings.Default.AlarmDuration);
                                OutputPins.SetPin("Alarm", false);
                            });
                            alarmOffThread.Start();
                        }

                        if (Program.MainForm.MotorController.PositionReached)
                        {
                            InShape = true;
                            TouchMessageBox messageBox = new TouchMessageBox("Shaping finished.");
                            messageBox.ShowDialog();
                        }
                        else
                        {
                            InShape = false;
                            if (Program.MainForm.MotorController.Stalled)
                            {
                                TouchMessageBox messageBox = new TouchMessageBox("Movement stopped prematurely due to a stall.");
                                messageBox.ShowDialog();
                            }
                            else
                            {
                                TouchMessageBox messageBox = new TouchMessageBox("Movement stopped prematurely.");
                                messageBox.ShowDialog();
                            }
                        }
                    }
                }
            }
        }

        private void UpdateButtons()
        {
            shapeButton.Visible = Program.MainForm.MotorController.IsConnected &
                Program.MainForm.MotorController.IsInitialized &
                !Program.MainForm.MotorController.HasErrors &
                !Program.MainForm.MotorController.SafetyStopEngaged &
                !Program.MainForm.MotorController.HomeCalibrationNeeded &
                !Program.MainForm.MotorController.Moving &
                motorPositions != null &
                !InShape &
                IsTargetShape;

            homeButton.Visible = Program.MainForm.MotorController.IsConnected &
                Program.MainForm.MotorController.IsInitialized &
                Program.MainForm.MotorController.AtPosition &
                !Program.MainForm.MotorController.HasErrors &
                !Program.MainForm.MotorController.SafetyStopEngaged;

            backButton.Enabled = Program.MainForm.MotorController.AtHome | !IsTargetShape;

            stopButton.Visible = Program.MainForm.MotorController.IsConnected &
                Program.MainForm.MotorController.IsInitialized &
                Program.MainForm.MotorController.Moving;
        }

        private void shapeButton_Click(object sender, EventArgs e)
        {
            TouchConfirmDialog confirmShapingDialog = new TouchConfirmDialog("Start shaping", "Are you sure you want to start shaping?");
            confirmShapingDialog.ShowDialog();
            if (confirmShapingDialog.DialogResult == DialogResult.OK)
            {
                // Store shape positions
                if (!StoreShapePositions())
                {
                    TouchMessageBox messageBox = new TouchMessageBox("Storing shape positions failed. Shaping will not start.");
                    return;
                }

                // Delete any stored positions
                if (!DeleteStoredPositions())
                {
                    Program.MainForm.StorePositionsNeeded = true;
                    Program.MainForm.UpdateStorePositionsNeeded(new PropertyChangedEventArgs(""));
                    TouchMessageBox messageBox = new TouchMessageBox("Storing shape positions failed. Shaping will not start.");
                    return;
                }

                Program.MainForm.MotorController.StartMovement(motorPositions, (ushort)ShapingSpeed, Properties.Settings.Default.ShapingAcceleration, Properties.Settings.Default.ShapingCurrent, Properties.Settings.Default.ShapingMaxFollowError);
            }
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool FlushFileBuffers(SafeFileHandle hFile);

        private bool StoreShapePositions()
        {
            string shapePositionsOutput = "";
            foreach (int position in motorPositions)
            {
                shapePositionsOutput += (position + Motors.MotorController.HomePosition).ToString() + ",";
            }

            shapePositionsOutput = shapePositionsOutput.Substring(0, shapePositionsOutput.Length - 1);

            try
            {
                if (!Directory.Exists(Program.MainForm.StoredPositionsPath))
                {
                    Directory.CreateDirectory(Program.MainForm.StoredPositionsPath);
                }

                string shapePositionsPath = Path.Combine(Program.MainForm.StoredPositionsPath, "shapePositions.csv");

                if (File.Exists(shapePositionsPath))
                {
                    File.Delete(shapePositionsPath);
                }
                File.WriteAllText(shapePositionsPath, shapePositionsOutput);
                using (FileStream fileStream = File.Open(shapePositionsPath, FileMode.Open))
                {
                    bool result = FlushFileBuffers(fileStream.SafeFileHandle);
                    Debug.Assert(result);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        private bool DeleteStoredPositions()
        {
            try
            {
                string positionsPath = Path.Combine(Program.MainForm.StoredPositionsPath, "positions.csv");
                if (File.Exists(positionsPath))
                {
                    File.Delete(positionsPath);
                }
                File.WriteAllText(positionsPath, "");
                using (FileStream fileStream = File.Open(positionsPath, FileMode.Open))
                {
                    bool result = FlushFileBuffers(fileStream.SafeFileHandle);
                    Debug.Assert(result);
                }
                string encoderPositionsPath = Path.Combine(Program.MainForm.StoredPositionsPath, "encoderpositions.csv");
                if (File.Exists(encoderPositionsPath))
                {
                    File.Delete(encoderPositionsPath);
                }
                File.WriteAllText(encoderPositionsPath, "");
                using (FileStream fileStream = File.Open(encoderPositionsPath, FileMode.Open))
                {
                    bool result = FlushFileBuffers(fileStream.SafeFileHandle);
                    Debug.Assert(result);
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        private void homeButton_Click(object sender, EventArgs e)
        {
            TouchConfirmDialog confirmShapingDialog = new TouchConfirmDialog("Move to home", "Are you sure you want to move to home?");
            confirmShapingDialog.ShowDialog();
            if (confirmShapingDialog.DialogResult == DialogResult.OK)
            {
                if (IsTargetShape)
                {
                    Program.MainForm.MotorController.StartMovement(Enumerable.Repeat(0, Properties.Settings.Default.MotorCount).ToArray(), (ushort)ShapingSpeed, Properties.Settings.Default.ShapingAcceleration, Properties.Settings.Default.ShapingCurrent, Properties.Settings.Default.ShapingMaxFollowError);
                }
                else
                {
                    Program.MainForm.MotorController.StartMovement(Enumerable.Repeat(0, Properties.Settings.Default.MotorCount).ToArray(), Properties.Settings.Default.ShapingMaxSpeed, Properties.Settings.Default.ShapingAcceleration, Properties.Settings.Default.ShapingCurrent, Properties.Settings.Default.ShapingMaxFollowError);
                }
            }
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            Program.MainForm.MotorController.StopMovement();
        }
    }
}
