using AdapaHMI.Managers;
using AdapaHMI.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdapaHMI.Controls
{
    public enum MovementType
    {
        Calibration,
        Home,
        Shape
    }

    public partial class MovementPopup : Form
    {
        private MovementControllerStateManager movementControllerStateManager;
        private ShapeManager shapeManager;
        private MovementType movementType;

        private Stopwatch movementStopwatch = new Stopwatch();
        private TimeSpan movementTime = TimeSpan.Zero;
        private System.Windows.Forms.Timer progressUpdateTimer = new Timer();
        private double progress = 0.0;

        private bool stopRequested = false;

        public static DialogResult Show(MovementControllerStateManager movementControllerStateManager, ShapeManager shapeManager, MovementType movementType)
        {
            using (MovementPopup movementPopup = new MovementPopup(movementControllerStateManager, shapeManager, movementType))
            {
                return movementPopup.ShowDialog();
            }
        }

        private static Size currentFormSize;

        private MovementPopup(MovementControllerStateManager movementControllerStateManager, ShapeManager shapeManager, MovementType movementType)
        {
            InitializeComponent();

            this.movementControllerStateManager = movementControllerStateManager;
            this.shapeManager = shapeManager;
            this.movementType = movementType;

            if (movementType == MovementType.Calibration)
            {
                timeRemainingLabel.Visible = false;
                progressBarPanel.Visible = false;
                stopButton.Location = new Point(stopButton.Location.X, timeRemainingLabel.Location.Y);
                this.Height = stopButton.Location.Y + stopButton.Height + 17;
            }

            currentFormSize = this.Size;

            this.TopMost = true;
        }

        private void MovementPopup_Load(object sender, EventArgs e)
        {
            movementControllerStateManager.PropertyChanged += MovementControllerStateManager_PropertyChanged;
            UpdateControls();
        }

        private void MovementControllerStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MovementControllerStateManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "MovementState":
                    UpdateControls();
                    break;
            }
        }

        private void UpdateControls()
        {
            switch (movementControllerStateManager.MovementState)
            {
                case MovementState.Idle:
                    MovementError movementError = movementControllerStateManager.LastMovementError;
                    ushort lastErrorMotorAddress = movementControllerStateManager.LastErrorMotorAddress;
                    if (movementError != MovementError.None)
                    {
                        Debug.Assert(movementError != MovementError.WrongInitialMotorState);

                        switch (movementError)
                        {
                            case MovementError.MovementControllerRestarted:
                                if (movementType == MovementType.Calibration)
                                {
                                    ShowErrorMessage("Calibration stopped because the Movement controller restarted.");
                                }
                                else
                                {
                                    ShowErrorMessage("Movement stopped because the Movement controller restarted.");
                                }
                                break;
                            case MovementError.MotorRestart:
                                if (movementType == MovementType.Calibration)
                                {
                                    ShowErrorMessage("Calibration stopped because motor " + lastErrorMotorAddress + " restarted.");
                                }
                                else
                                {
                                    ShowErrorMessage("Movement stopped because motor " + lastErrorMotorAddress + " restarted.");
                                }
                                break;
                            case MovementError.MotorStall:
                                ShowErrorMessage("Movement stopped because motor " + lastErrorMotorAddress + " stalled.");
                                break;
                            case MovementError.MotorError:
                                if (movementType == MovementType.Calibration)
                                {
                                    ShowErrorMessage("Calibration stopped because of an error on motor " + lastErrorMotorAddress + ".");
                                }
                                else
                                {
                                    ShowErrorMessage("Movement stopped because of an error on motor " + lastErrorMotorAddress + ".");
                                }
                                break;
                            case MovementError.MotorCommunicationError:
                                if (movementType == MovementType.Calibration)
                                {
                                    ShowErrorMessage("Calibration stopped because of a communication error with motor " + lastErrorMotorAddress + ".");
                                }
                                else
                                {
                                    ShowErrorMessage("Movement stopped because of a communication error with motor " + lastErrorMotorAddress + ".");
                                }
                                break;
                            case MovementError.EndStopNotReached:
                                ShowErrorMessage("Calibration failed because motor " + lastErrorMotorAddress + " did not reach its mechanical end-stop.");
                                break;
                            case MovementError.EmergencyStopButtonPressed:
                                ShowWarningMessage("Movement stopped because the emergency stop button was pressed.");
                                break;
                        }

                        DialogResult = DialogResult.Abort;
                    }
                    else
                    {
                        if (stopRequested)
                        {
                            DialogResult = DialogResult.Cancel;
                        }
                        else
                        {
                            DialogResult = DialogResult.OK;
                        }
                    }
                    CloseDialog();
                    break;
                case MovementState.StartingCalibration:
                    titleLabel.Title = "Starting calibration...";
                    break;
                case MovementState.Calibrating:
                    titleLabel.Title = "Calibrating...";
                    break;
                case MovementState.StoppingCalibration:
                    titleLabel.Title = "Stopping calibration...";
                    break;
                case MovementState.StartingMovement:
                    titleLabel.Title = "Starting movement...";
                    timeRemainingLabel.Text = "Time remaining:";
                    break;
                case MovementState.Moving:
                    if (movementTime == TimeSpan.Zero)
                    {
                        if (movementType == MovementType.Home)
                        {
                            movementTime = shapeManager.HomingTime;
                        }
                        else
                        {
                            movementTime = shapeManager.ShapingTime;
                        }
                        movementStopwatch.Start();
                        UpdateProgress();
                        progressUpdateTimer.Interval = Math.Max(1, (int)Math.Floor(movementTime.TotalMilliseconds / progressBarPanel.Width));
                        progressUpdateTimer.Tick += Timer_Tick;
                        progressUpdateTimer.Start();
                    }
                    break;
                case MovementState.StoppingMovement:
                    if (progressUpdateTimer.Enabled)
                    {
                        progressUpdateTimer.Stop();
                    }
                    titleLabel.Title = "Stopping movement...";
                    timeRemainingLabel.Text = "Time remaining:";
                    break;
            }

            if (movementControllerStateManager.MovementState == MovementState.Unknown)
            {
                NavigationPage.DisableButton(stopButton);
            }
            else
            {
                NavigationPage.EnableButton(stopButton);
            }
        }

        private void ShowErrorMessage(string message)
        {
            DisableForm();
            TouchMessageBox.Show("Error", message);
            EnableForm();
        }

        private void ShowWarningMessage(string message)
        {
            DisableForm();
            TouchMessageBox.Show("Warning", message);
            EnableForm();
        }

        private static Form disableForm = null;
        public static void DisableForm()
        {
            if (disableForm == null)
            {
                disableForm = new Form();
                disableForm.FormBorderStyle = FormBorderStyle.None;
                disableForm.BackColor = Color.Black;
                disableForm.Opacity = 0.5;
                disableForm.WindowState = FormWindowState.Normal;
                disableForm.StartPosition = FormStartPosition.CenterScreen;
                disableForm.Size = currentFormSize;
                disableForm.TopMost = true;
                disableForm.Show();
            }
        }

        public static void EnableForm()
        {
            if (disableForm != null)
            {
                disableForm.Close();
                disableForm = null;
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateProgress();
        }

        private void UpdateProgress()
        {
            TimeSpan elapsed = movementStopwatch.Elapsed;
            TimeSpan remaining;
            if (elapsed > movementTime)
            {
                progress = 1.0;
                remaining = TimeSpan.Zero;
            }
            else
            {
                progress = (double)elapsed.Ticks / movementTime.Ticks;
                remaining = movementTime - elapsed;
            }
            int progressPercentage = (int)Math.Round(progress * 100);
            if (movementType == MovementType.Home)
            {
                titleLabel.Title = "Homing... " + progressPercentage.ToString() + "%";
            }
            else
            {
                titleLabel.Title = "Shaping... " + progressPercentage.ToString() + "%";
            }
            timeRemainingLabel.Text = "Time remaining: " + ((int)Math.Floor(remaining.TotalMinutes)).ToString() + " minute(s), " + remaining.Seconds.ToString() + " second(s)";
            progressBarPanel.Invalidate();
        }

        private void progressBarPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillRectangle(SystemBrushes.Highlight, 0, 0, (float)progress * ((Panel)sender).Width, ((Panel)sender).Height);
        }

        private async void stopButton_Click(object sender, EventArgs e)
        {
            stopRequested = true;
            NavigationPage.DisableButton(stopButton);
            try
            {
                await movementControllerStateManager.StopMovementAsync();
            }
            catch (TimeoutException)
            {
                // Don't do anything. Happens if motors or movement controller stopped responding between pressing button and selecting ok
            }
            catch (Exception ex)
            {
                // Unknown exception
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing stop button in MovementPopup:" + Environment.NewLine + ex.ToString());
                ShowErrorMessage("An unknown error occured.");
            }
            NavigationPage.EnableButton(stopButton);
        }

        private void MovementPopup_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }

        private void CloseDialog()
        {
            movementControllerStateManager.PropertyChanged -= MovementControllerStateManager_PropertyChanged;
            this.FormClosing -= MovementPopup_FormClosing;
            this.Close();
        }
    }
}
