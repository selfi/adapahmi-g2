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

using Adapa;

using AdapaHMI.Controls;
using AdapaHMI.Managers;

namespace AdapaHMI.Pages.Projects
{
    public partial class SequencePanelPage : UserControl
    {
        ProjectsManager projectsManager;
        ShapeManager shapeManager;
        SequenceManager sequenceManager;
        LaserProjectorStateManager laserProjectorStateManager;
        MotorsStateManager motorsStateManager;
        TemperatureStateManager temperatureStateManager;
        MovementControllerStateManager movementControllerStateManager;

        private const string PreviousPanelButtonText = "Previous panel";
        private const string PreviousPanelButtonReturnText = "Return";     
        
        private const string SkipPanelButtonText = "Skip panel";
        private const string SkipPanelButtonReturnText = "Return";

        public SequencePanelPage(ProjectsManager projectsManager,
            ShapeManager shapeManager,
            SequenceManager sequenceManager,
            LaserProjectorStateManager laserProjectorStateManager,
            MotorsStateManager motorsStateManager,
            TemperatureStateManager temperatureStateManager,
            MovementControllerStateManager movementControllerStateManager)
        {
            InitializeComponent();

            this.projectsManager = projectsManager;
            this.shapeManager = shapeManager;
            this.laserProjectorStateManager = laserProjectorStateManager;
            this.motorsStateManager = motorsStateManager;
            this.temperatureStateManager = temperatureStateManager;
            this.movementControllerStateManager = movementControllerStateManager;
            this.sequenceManager = sequenceManager;


            if (laserProjectorStateManager == null)
            {
                projectionsListBox.Visible = false;
                reloadProjectionsButton.Visible = false;
                projectionsTitleLabel.Title = "";
                contentPanel.Width = this.Width - backButton.Width;

                TargetShapePanel.Width = contentPanel.Width;
                targetShapeButton.Width = contentPanel.Width;
                targetShapingTimePanel.Width = contentPanel.Width;
                minTargetShapingTimePanel.Width = contentPanel.Width;
                maxTargetShapingTimePanel.Width = contentPanel.Width;
                targetShapeDistancePanel.Width = contentPanel.Width;

                CurrentShapePanel.Width = contentPanel.Width;
                currentShapeButton.Width = contentPanel.Width;
                currentShapingTimePanel.Width = contentPanel.Width;
                minCurrentShapingTimePanel.Width = contentPanel.Width;
                maxCurrentShapingTimePanel.Width = contentPanel.Width;

                homingPanel.Width = contentPanel.Width;
                homeButton.Width = contentPanel.Width;
                homePositionSelectPanel.Width = contentPanel.Width;
                homingTimePanel.Width = contentPanel.Width;
                minHomingTimePanel.Width = contentPanel.Width;
                maxHomingTimePanel.Width = contentPanel.Width;
                homeDistancePanel.Width = contentPanel.Width;

                AutoScrollMinSize = new Size(0, 0);
            }
        }

        /// <summary>
        /// set the event handlers
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PanelPage_Load(object sender, EventArgs e)
        {
            projectsManager.PropertyChanged += ProjectsManager_PropertyChanged;
            //sequenceManager.PropertyChanged += SequenceManager_PropertyChanged;

            UpdatePanelHeader();
            UpdatePanelProjections();

            movementControllerStateManager.PropertyChanged += MovementControllerStateManager_PropertyChanged;
            motorsStateManager.PropertyChanged += MotorsStateManager_PropertyChanged;
            if (temperatureStateManager != null)
            {
                temperatureStateManager.PropertyChanged += TemperatureStateManager_PropertyChanged;
            }
            shapeManager.PropertyChanged += ShapeManager_PropertyChanged;

            UpdateBackButtonState();

            UpdateTargetShapingPanelState();
            UpdateHomingPanelState();

            UpdateTargetShapeButtonState();
            UpdateHomeButtonState();
            UpdateMaxShapingDistanceButton();

            UpdateShapingTime();
            UpdateMinimumShapingTime();
            UpdateMaximumShapingTime();
            UpdateShapeDistance();
            UpdateCompletionPercentageTextBox(shapeManager.ShapePositionsMM.Max()/shapeManager.FileShapePositionsMM.Max() * 100);

            UpdateHomingTime();
            UpdateMinimumHomingTime();
            UpdateMaximumHomingTime();
            UpdateHomeDistance();

            UpdatePreviousPanelButtonState();
            UpdateShowHomePanelButtonState();

            if (laserProjectorStateManager != null)
            {
                laserProjectorStateManager.PropertyChanged += LaserProjectorStateManager_PropertyChanged;
                UpdateProjectionsListBoxState();
                projectionsListBox.ListBox.SelectedIndexChanged += projectionsListBox_SelectedIndexChanged;
            }
        }

        #region Projects manager

        private void ProjectsManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => ProjectsManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "SelectedSequence":
                    UpdatePanelHeader();
                    break;
                case "PanelProjections":
                    UpdatePanelProjections();
                    break;
            }
        }



        private void UpdatePanelHeader()
        {
            panelHeader.Title = "Panel " + sequenceManager.GetCurrentPanelName() + " | " + "Sequence: " + projectsManager.SelectedSequence + " | " + projectsManager.SelectedProject;
        }
        private void UpdatePanelProjections()
        {
            if (laserProjectorStateManager != null)
            {
                UpdateProjectionsListBoxState();
                projectionsListBox.ListBox.BeginUpdate();
                projectionsListBox.ListBox.Items.Clear();
                if (sequenceManager.PanelProjections.Length == 0)
                {
                    projectionsListBox.ListBox.Items.Add("No projections found");
                }
                else
                {
                    projectionsListBox.ListBox.Items.AddRange(sequenceManager.PanelProjections);
                }
                projectionsListBox.ListBox.EndUpdate();
            }
        }

        #endregion

        #region Sequence manager
        private void SequenceManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => SequenceManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "CurrentShapeIndex":
                    UpdatePanelProjections();
                    break;
            }
        }
        #endregion

        #region MovementController state manager

        private void MovementControllerStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MovementControllerStateManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "State":
                    UpdateTargetShapeButtonState();
                    UpdateHomeButtonState();
                    UpdateMaxShapingDistanceButton();
                    break;
                case "MovementState":
                    UpdateBackButtonState();
                    UpdateTargetShapeButtonState();
                    UpdateCurrentShapeButtonState();
                    UpdatePreviousPanelButtonState();
                    UpdateHomeButtonState();
                    UpdateMaxShapingDistanceButton();
                    break;
                case "ChangingHomeIsNotAllowed":
                    //disable radiobuttons
                    homePositionSelectPanel.Enabled = false;
                    break;
                case "ChangingHomeIsAllowed":
                    //enable radiobuttons
                    homePositionSelectPanel.Enabled = true;
                    break;
            }
        }

        #endregion

        #region Motors state manager

        private void MotorsStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MotorsStateManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "State":
                    UpdateTargetShapeButtonState();
                    UpdateHomeButtonState();
                    UpdateMaxShapingDistanceButton();
                    break;
                case "DrivePowerState":
                    UpdateHomeButtonState();
                    UpdateMaxShapingDistanceButton();
                    break;
            }
        }

        #endregion

        #region Temperature state manager

        private void TemperatureStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => TemperatureStateManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "State":
                    UpdateTargetShapeButtonState();
                    UpdateHomeButtonState();
                    UpdateMaxShapingDistanceButton();
                    break;
            }
        }

        #endregion

        #region Shape manager

        private void ShapeManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => ShapeManager_PropertyChanged(sender, e)));
                return;
            }

            if (projectsManager.SelectedSequence == "") return; //Quick way to "unsubscribe" the SequencePanelPage from ShapeManager when the focus is not in Sequences

            switch (e.PropertyName)
            {
                case "IsAtShape":
                    UpdateSequenceManagerState();
                    UpdateTargetShapingPanelState();
                    UpdateCurrentShapingPanelState();
                    UpdateHomingPanelState();
                    UpdateTargetShapeButtonState();
                    UpdateCurrentShapeButtonState();
                    UpdatePanelHeader();
                    UpdatePreviousPanelButtonState();
                    UpdateSkipPanelButtonState();
                    UpdateShowHomePanelButtonState();
                    UpdateMaxShapingDistanceButton();
                    break;
                case "IsAtHome":
                    UpdateSequenceManagerState();
                    UpdateTargetShapingPanelState();
                    UpdateCurrentShapingPanelState();
                    UpdateBackButtonState();
                    UpdateHomingPanelState();
                    UpdatePreviousPanelButtonState();
                    UpdateShowHomePanelButtonState();
                    UpdateMaxShapingDistanceButton();
                    break;
                case "CanShape":
                    UpdateTargetShapingPanelState();
                    UpdateTargetShapeButtonState();
                    UpdateMaxShapingDistanceButton();
                    break;
                case "IsValid":
                    UpdateBackButtonState();
                    UpdateTargetShapeButtonState();
                    UpdateHomeButtonState();
                    UpdateShapingTime();
                    UpdateHomingTime();
                    break;

                case "ShapingTime":
                    UpdateShapingTime();
                    break;
                case "MinimumShapingTime":
                    UpdateMinimumShapingTime();
                    break;
                case "MaximumShapingTime":
                    UpdateMaximumShapingTime();
                    break;
                case "ShapeDistance":
                    UpdateShapeDistance();
                    break;

                case "HomingTime":
                    UpdateHomingTime();
                    break;
                case "MinimumHomingTime":
                    UpdateMinimumHomingTime();
                    break;
                case "MaximumHomingTime":
                    UpdateMaximumHomingTime();
                    break;
                case "HomeDistance":
                    UpdateHomeDistance();
                    break;
                case "UpdateProperties"://at the end of a change in home position
                    UpdateTargetShapingPanelState();
                    UpdateTargetShapeButtonState();
                    UpdateHomingPanelState();
                    UpdateHomeButtonState();
                    break;
            }
        }

        private void UpdateSequenceManagerState()
        {
            if (shapeManager.IsAtShape)
            {
                sequenceManager.UpdateSequenceIndex();
                sequenceManager.getCurrentPanelProjections();
                UpdatePanelProjections();
            }
            if (shapeManager.IsAtHome)
            {
                sequenceManager.ResetSequence();
            }
        }

        private void UpdatePreviousPanelButtonState()
        {
            previousPanelButton.Text = PreviousPanelButtonText;
            previousPanelButton.Enabled = (sequenceManager.CurrentShapeIndex < sequenceManager.NextShapeIndex) && !shapeManager.IsAtHome && !sequenceManager.BetweenShapes;
        }

        private void UpdateSkipPanelButtonState()
        {
            SkipPanel.Enabled = sequenceManager.CurrentShapeIndex != sequenceManager.PanelCount - 1;
            SkipPanel.Text = SkipPanelButtonText;
        }

        private void UpdateShowHomePanelButtonState()
        {
            showHomePanelButton.Enabled = sequenceManager.NextShapeIndex != -1 && !shapeManager.IsAtHome && sequenceManager.CurrentShapeIndex != 0;
        }

        private void UpdateTargetShapingPanelState()
        {
            TargetShapePanel.Visible = sequenceManager.NextShapeIndex != sequenceManager.PanelCount && sequenceManager.NextShapeIndex != -1;

            if (!targetShapingTimePanel.Visible)
            {
                homingPanel.Location = targetShapeButton.Location;
            }
            else
            {
                homingPanel.Location = new Point(0, 250);
            }
        }

        private void UpdateCurrentShapingPanelState()
        {
            CurrentShapePanel.Visible = sequenceManager.CurrentShapeIndex != -1 && sequenceManager.CurrentShapeIndex != sequenceManager.PanelCount;
        }
        private void UpdateHomingPanelState()
        {
            homingPanel.Visible = sequenceManager.CurrentShapeIndex == -1 ||
                sequenceManager.NextShapeIndex == -1 || sequenceManager.NextShapeIndex == sequenceManager.PanelCount;
        }

        private void UpdateShapingTime()
        {
            targetShapingTimeMinutesInputTextBox.Enabled = shapeManager.IsValid;
            targetShapingTimeMinutesInputPanel.BackColor = shapeManager.IsValid ? Color.White : SystemColors.Control;
            targetShapingTimeSecondsInputTextBox.Enabled = shapeManager.IsValid;
            targetShapingTimeSecondsInputPanel.BackColor = shapeManager.IsValid ? Color.White : SystemColors.Control;

            TimeSpan shapingTime = shapeManager.ShapingTime;
            targetShapingTimeMinutesInputTextBox.Text = ((int)Math.Floor(shapingTime.TotalMinutes)).ToString();
            targetShapingTimeSecondsInputTextBox.Text = shapingTime.Seconds.ToString();
        }
        private void UpdateMinimumShapingTime()
        {
            TimeSpan minShapingTime = shapeManager.MinimumShapingTime;
            minTargetShapingTimeMinutesLabel.Text = ((int)Math.Floor(minShapingTime.TotalMinutes)).ToString();
            minTargetShapingTimeSecondsLabel.Text = minShapingTime.Seconds.ToString();
        }
        private void UpdateMaximumShapingTime()
        {
            TimeSpan maxShapingTime = shapeManager.MaximumShapingTime;
            maxTargetShapingTimeMinutesLabel.Text = ((int)Math.Floor(maxShapingTime.TotalMinutes)).ToString();
            maxTargetShapingTimeSecondsLabel.Text = maxShapingTime.Seconds.ToString();
        }
        private void UpdateShapeDistance()
        {
            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";
            nfi.NumberGroupSeparator = "";
            nfi.NumberDecimalDigits = 2;
            targetShapeDistanceLabel.Text = shapeManager.ShapeDistance.ToString("F2", nfi);
        }

        private void UpdateHomingTime()
        {
            homingTimeMinutesInputTextBox.Enabled = shapeManager.IsValid;
            homingTimeMinutesInputPanel.BackColor = shapeManager.IsValid ? Color.White : SystemColors.Control;
            homingTimeSecondsInputTextBox.Enabled = shapeManager.IsValid;
            homingTimeSecondsInputPanel.BackColor = shapeManager.IsValid ? Color.White : SystemColors.Control;

            TimeSpan homingTime = shapeManager.HomingTime;
            homingTimeMinutesInputTextBox.Text = ((int)Math.Floor(homingTime.TotalMinutes)).ToString();
            homingTimeSecondsInputTextBox.Text = homingTime.Seconds.ToString();
        }
        private void UpdateMinimumHomingTime()
        {
            TimeSpan minHomingTime = shapeManager.MinimumHomingTime;
            minHomingTimeMinutesLabel.Text = ((int)Math.Floor(minHomingTime.TotalMinutes)).ToString();
            minHomingTimeSecondsLabel.Text = minHomingTime.Seconds.ToString();
        }
        private void UpdateMaximumHomingTime()
        {
            TimeSpan maxHomingTime = shapeManager.MaximumHomingTime;
            maxHomingTimeMinutesLabel.Text = ((int)Math.Floor(maxHomingTime.TotalMinutes)).ToString();
            maxHomingTimeSecondsLabel.Text = maxHomingTime.Seconds.ToString();
        }
        private void UpdateHomeDistance()
        {
            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";
            nfi.NumberGroupSeparator = "";
            nfi.NumberDecimalDigits = 2;
            homeDistanceLabel.Text = shapeManager.HomeDistance.ToString("F2", nfi);
        }

        #endregion

        private void UpdateBackButtonState()
        {
            backButton.Enabled = shapeManager.IsAtHome
                && movementControllerStateManager.IsDefaultHomePosition
                && shapeManager.IsValid
                && movementControllerStateManager.MovementState == MovementState.Idle;
        }

        private void UpdateTargetShapeButtonState()
        {
            bool enable = shapeManager.IsValid &&
                motorsStateManager.State == SystemState.OK &&
                movementControllerStateManager.State == SystemState.OK &&
                movementControllerStateManager.MovementState == MovementState.Idle;
            if (temperatureStateManager != null)
            {
                if (temperatureStateManager.State != SystemState.OK)
                {
                    enable = false;
                }
            }
            if (enable)
            {
                NavigationPage.EnableButton(targetShapeButton);
            }
            else
            {
                NavigationPage.DisableButton(targetShapeButton);
            }

            targetShapeButton.Text = "Target Shape: " + sequenceManager.GetTargetPanelName();
        }
        private void UpdateCurrentShapeButtonState()
        {
            bool enable = shapeManager.IsValid &&
                motorsStateManager.State == SystemState.OK &&
                movementControllerStateManager.State == SystemState.OK &&
                movementControllerStateManager.MovementState == MovementState.Idle && sequenceManager.BetweenShapes;
            if (temperatureStateManager != null)
            {
                if (temperatureStateManager.State != SystemState.OK)
                {
                    enable = false;
                }
            }
            if (enable)
            {
                NavigationPage.EnableButton(currentShapeButton);
            }
            else
            {
                NavigationPage.DisableButton(currentShapeButton);
            }

            currentShapeButton.Text = "Current Shape: " + sequenceManager.GetCurrentPanelName();
        }
        private void UpdateMaxShapingDistanceButton()
        {
            bool enable = shapeManager.IsAtHome || !sequenceManager.BetweenShapes;

            if (enable)
            {
                NavigationPage.EnableButton(maxTargetShapingDistanceButton);
            }
            else
            {
                NavigationPage.DisableButton(maxTargetShapingDistanceButton);
            }
        }
        private void UpdateHomeButtonState()
        {
            bool enable = shapeManager.IsValid &&
                movementControllerStateManager.State == SystemState.OK &&
                movementControllerStateManager.MovementState == MovementState.Idle && !shapeManager.IsAtHome;
            if (motorsStateManager.State != SystemState.OK)
            {
                if (motorsStateManager.State != SystemState.Warning || motorsStateManager.DrivePowerState != SystemState.OK ||
                    !movementControllerStateManager.IsDefaultHomePosition)  // Allow only if PositionCalibration has warning state
                {
                    enable = false;
                }
            }
            if (temperatureStateManager != null)
            {
                if (temperatureStateManager.State != SystemState.OK && temperatureStateManager.State != SystemState.Warning)
                {
                    enable = false;
                }
            }
            if (enable)
            {
                NavigationPage.EnableButton(homeButton);
            }
            else
            {
                NavigationPage.DisableButton(homeButton);
            }
        }
        
        #region Laser projector manager

        private void LaserProjectorStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => LaserProjectorStateManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "PowerState":
                    UpdateProjectionsListBoxState();
                    break;
            }
        }

        private void UpdateProjectionsListBoxState()
        {
            projectionsListBox.Enabled = (laserProjectorStateManager.PowerState == SystemState.OK) && (sequenceManager.PanelProjections.Length > 0);
        }

        private async void projectionsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (projectionsListBox.ListBox.SelectedItem != null)
            {
                //MainForm.DisableForm();
                try
                {
                    MessagePopup popup = new MessagePopup("Starting projection...");
                    //popup.Show();
                    try
                    {
                        var currentPanel = sequenceManager.GetCurrentPanelName();
                        string projectionFilePath = projectsManager.GetPanelProjectionPath((string)projectionsListBox.ListBox.SelectedItem, currentPanel == "Home" ? sequenceManager.GetTargetPanelName() : currentPanel);
                        laserProjectorStateManager.SendProjectionFileAsync(projectionFilePath);
                        popup.Close();
                    }
                    catch (TimeoutException)
                    {
                        popup.Close();
                        TouchMessageBox.Show("Error", "Connection to laser projector timed out. Make sure it is connected and turned on.");
                    }
                    catch (Exception ex) when (ex.Message == "The laser projector is not calibrated")
                    {
                        popup.Close();
                        TouchMessageBox.Show("Error", "The laser projector is not calibrated");
                    }
                    catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException)
                    {
                        popup.Close();
                        TouchMessageBox.Show("Error", "Failed to access projection file from storage.");
                    }
                    catch (InvalidOperationException)
                    {
                        // Don't do anything
                        popup.Close();
                    }

                    catch (Exception ex)
                    {
                        // Unknown exception
                        MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when selecting a projection in PanelPage:" + Environment.NewLine + ex.ToString());
                        popup.Close();
                        TouchMessageBox.Show("Error", ex.Message);
                    }
                }
                finally
                {
                    MainForm.EnableForm();
                }
            }
        }

        #endregion

        private void backButton_Click(object sender, EventArgs e)
        {
            projectsManager.ClearSelectedSequence();
        }

        private async void targetShapeButton_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                if (TouchMessageBox.Show("Start shaping",
                "Are you sure you want to start shaping?",
                TouchMessageBoxButtons.OKCancel) != DialogResult.OK) return;

                try
                {
                    sequenceManager.SetMovingFlag();
                    string logString = "Shape started on panel: " + projectsManager.SelectedPanel + " from Project: " + projectsManager.SelectedProject;
                    MainForm.TraceSource.TraceEvent(TraceEventType.Information, 0, logString);
                    await movementControllerStateManager.StartMovementAsync(shapeManager.ToMovePositions, shapeManager.ShapingVelocity);
                    MovementPopup.Show(movementControllerStateManager, shapeManager, MovementType.Shape);
                 }
                catch (InvalidOperationException)
                {
                    // Don't do anything. Happens if we already started the movement
                }
                catch (TimeoutException)
                {
                    // Don't do anything. Happens if motors or movement controller stopped responding between pressing button and selecting ok
                }
                catch (Exception ex)
                {
                    // Unknown exception
                    MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing shape button in PanelPage:" + Environment.NewLine + ex.ToString());
                    TouchMessageBox.Show("Error", "An unknown error occured.");
                }
            }
            finally
            {
                MainForm.EnableForm();
            }
        }

        private async void homeButton_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                if (TouchMessageBox.Show("Start homing",
                "Are you sure you want to start homing?",
                TouchMessageBoxButtons.OKCancel) != DialogResult.OK) return;

                try
                {
                    await movementControllerStateManager.StartMovementAsync(shapeManager.HomePositions, shapeManager.HomingVelocity);
                    MovementPopup.Show(movementControllerStateManager, shapeManager, MovementType.Home);
                }
                catch (InvalidOperationException)
                {
                    // Don't do anything. Happens if we already started the movement
                }
                catch (TimeoutException)
                {
                    // Don't do anything. Happens if motors or movement controller stopped responding between pressing button and selecting ok
                }
                catch (Exception ex)
                {
                    // Unknown exception
                    MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing home button in PanelPage:" + Environment.NewLine + ex.ToString());
                    TouchMessageBox.Show("Error", "An unknown error occured.");
                }
            }
            finally
            {
                MainForm.EnableForm();
            }
        }

        private void shapingTimeMinutesInputTextBox_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                using (TouchNumericKeypad numericKeypad = new TouchNumericKeypad())
                {
                    if (numericKeypad.ShowDialog() == DialogResult.OK)
                    {
                        int minutes = numericKeypad.Value;
                        int seconds = GetTimeInput(targetShapingTimeSecondsInputTextBox);
                        TimeSpan shapingTime = new TimeSpan(0, minutes, seconds);
                        shapeManager.SetShapingTime(shapingTime);
                    }
                }
            }
            catch (Exception ex)
            {
                // Unknown exception
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when inputting shaping time minutes in PanelPage:" + Environment.NewLine + ex.ToString());
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
            finally
            {
                MainForm.EnableForm();
                this.ActiveControl = null;
            }
        }
        private void shapingTimeSecondsInputTextBox_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                using (TouchNumericKeypad numericKeypad = new TouchNumericKeypad())
                {
                    if (numericKeypad.ShowDialog() == DialogResult.OK)
                    {
                        int minutes = GetTimeInput(targetShapingTimeMinutesInputTextBox);
                        int seconds = numericKeypad.Value;
                        TimeSpan shapingTime = new TimeSpan(0, minutes, seconds);
                        shapeManager.SetShapingTime(shapingTime);
                    }
                }
            }
            catch (Exception ex)
            {
                // Unknown exception
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when inputting shaping time seconds in PanelPage:" + Environment.NewLine + ex.ToString());
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
            finally
            {
                MainForm.EnableForm();
                this.ActiveControl = null;
            }
        }

        private void homingTimeMinutesInputTextBox_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                using (TouchNumericKeypad numericKeypad = new TouchNumericKeypad())
                {
                    if (numericKeypad.ShowDialog() == DialogResult.OK)
                    {
                        int minutes = numericKeypad.Value;
                        int seconds = GetTimeInput(homingTimeSecondsInputTextBox);
                        TimeSpan homingTime = new TimeSpan(0, minutes, seconds);
                        shapeManager.SetHomingTime(homingTime);
                    }
                }
            }
            catch (Exception ex)
            {
                // Unknown exception
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when inputting homing time minutes in PanelPage:" + Environment.NewLine + ex.ToString());
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
            finally
            {
                MainForm.EnableForm();
                this.ActiveControl = null;
            }
        }
        private void homingTimeSecondsInputTextBox_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                using (TouchNumericKeypad numericKeypad = new TouchNumericKeypad())
                {
                    if (numericKeypad.ShowDialog() == DialogResult.OK)
                    {
                        int minutes = GetTimeInput(homingTimeMinutesInputTextBox);
                        int seconds = numericKeypad.Value;
                        TimeSpan homingTime = new TimeSpan(0, minutes, seconds);
                        shapeManager.SetHomingTime(homingTime);
                    }
                }
            }
            catch (Exception ex)
            {
                // Unknown exception
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when inputting homing time seconds in PanelPage:" + Environment.NewLine + ex.ToString());
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
            finally
            {
                MainForm.EnableForm();
                this.ActiveControl = null;
            }
        }

        private int GetTimeInput(TextBox textBox)
        {
            int time;
            if (!int.TryParse(textBox.Text, out time))
            {
                textBox.Text = "0";
                return 0;
            }
            return time;
        }

        private void radioButtons_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton button = sender as RadioButton;
            //notify the shapeManager
            try
            {
                if (button.Text.SequenceEqual(MidButton.Text) && button.Checked == true ||
                    button.Text.SequenceEqual(TopButton.Text) && button.Checked == true) //inject the middleMould position
                {
                    movementControllerStateManager.SetMouldForAlternateHome(button.Text, shapeManager.ShapePositions);//Should I set the altHome value everytime

                }

                movementControllerStateManager.startChangingHomePosition(
                    new Tuple<string, string>(button.Text.ToString(), button.Checked.ToString()));

            }
            catch (InvalidOperationException ex)
            {
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0,
                    "Exception occured when changing home position, unknown state" + Environment.NewLine + ex.ToString());
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
        }

        private void maxShapingDistanceButton_Click(object sender, EventArgs e)
        {
            //MainForm.DisableForm();
            try
            {
                using (ShapeSettingsBox shapeSettingsBox = new ShapeSettingsBox(shapeManager.ShapePositionsMM, 
                                                                                shapeManager.FileShapePositionsMM,
                                                                                shapeManager.MaxScalingFactor()))
                {
                    if (shapeSettingsBox.ShowDialog() == DialogResult.OK)
                    {
                        shapeManager.SetShapePositions(shapeSettingsBox.NewPositions);
                    }
                }
                UpdateCompletionPercentageTextBox(shapeManager.ShapePositionsMM.Max()/shapeManager.FileShapePositionsMM.Max() * 100);
            }
            catch (Exception ex)
            {
                // Unknown exception
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when changing the Max. Shaping distance in ShapeSettingsBox:" + Environment.NewLine + ex.ToString());
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
            finally
            {
                this.ActiveControl = null;
            }
        }

        private void completionPercentageTextBox_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                using (TouchNumericKeypad numericKeypad = new TouchNumericKeypad())
                {
                    if (numericKeypad.ShowDialog() == DialogResult.OK)
                    {
                        double completionPercentage = Math.Min((double)numericKeypad.Value/100, shapeManager.ShapePositionsMM.Max()/shapeManager.FileShapePositionsMM.Max());
                        shapeManager.SetPositionToMove(completionPercentage);
                        UpdateCompletionPercentageTextBox(completionPercentage*100);
                    }
                }
            }
            catch (Exception ex)
            {
                // Unknown exception
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when inputting the completion percentage in PanelPage:" + Environment.NewLine + ex.ToString());
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
            finally
            {
                MainForm.EnableForm();
                this.ActiveControl = null;
            }
        }

        private void UpdateCompletionPercentageTextBox(double completionPercentage)
        {
            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";
            nfi.NumberGroupSeparator = "";
            nfi.NumberDecimalDigits = 2;
            completionPercentageTextBox.Text = completionPercentage.ToString("F2", nfi);
        }

        private void reloadProjectionsButton_Click(object sender, EventArgs e)
        {
            sequenceManager.getCurrentPanelProjections();
            UpdatePanelProjections();
        }

        private async void currentShapeButton_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                if (TouchMessageBox.Show("Start shaping",
                "Are you sure you want to start shaping?",
                TouchMessageBoxButtons.OKCancel) != DialogResult.OK) return;

                try
                {
                    sequenceManager.SetPosForCurrentPanel();
                    double[] positions = shapeManager.ShapePositionsMM;
                    string logString = "Shape started on panel: " + projectsManager.SelectedPanel + " from Project: " + projectsManager.SelectedProject;
                    MainForm.TraceSource.TraceEvent(TraceEventType.Information, 0, logString);
                    await movementControllerStateManager.StartMovementAsync(shapeManager.ToMovePositions, shapeManager.ShapingVelocity);
                    MovementPopup.Show(movementControllerStateManager, shapeManager, MovementType.Shape);
                }
                catch (InvalidOperationException)
                {
                    // Don't do anything. Happens if we already started the movement
                }
                catch (TimeoutException)
                {
                    // Don't do anything. Happens if motors or movement controller stopped responding between pressing button and selecting ok
                }
                catch (Exception ex)
                {
                    // Unknown exception
                    MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing shape button in PanelPage:" + Environment.NewLine + ex.ToString());
                    TouchMessageBox.Show("Error", "An unknown error occured.");
                }
            }
            finally
            {
                MainForm.EnableForm();
            }
        }

        private void previousPanelButton_Click(object sender, EventArgs e)
        {
            if (previousPanelButton.Text == PreviousPanelButtonText)
            {
                previousPanelButton.Text = PreviousPanelButtonReturnText;
                SkipPanel.Enabled = false;
                sequenceManager.PointAtPrevPanel();
            }
            else
            {
                previousPanelButton.Text = PreviousPanelButtonText;
                SkipPanel.Enabled = true;
                sequenceManager.PointAtNextPanel();
            }

            UpdateTargetShapingPanelState();
            UpdateCurrentShapingPanelState();
            UpdateHomingPanelState();
            UpdateTargetShapeButtonState();
            UpdateCurrentShapeButtonState();
        }

        private void currentShapingTimeMinutesInputTextBox_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void currentShapingTimeSecondsInputTextBox_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void showHomePanel_Click(object sender, EventArgs e)
        {
            if (CurrentShapePanel.Visible)
            {
                CurrentShapePanel.Visible = false;
                homingPanel.Visible = true;
                previousPanelButton.Visible = false;
                showHomePanelButton.Text = "Show current panel";
            }
            else
            {
                CurrentShapePanel.Visible = true;
                homingPanel.Visible = false;
                previousPanelButton.Visible = true;
                showHomePanelButton.Text = "Home";
                UpdatePreviousPanelButtonState();
            }
        }

        private void SkipPanel_Click(object sender, EventArgs e)
        {
            if (SkipPanel.Text == SkipPanelButtonText)
            {
                SkipPanel.Text = SkipPanelButtonReturnText;
                previousPanelButton.Enabled = false;
                maxTargetShapingDistanceButton.Enabled = true;
                sequenceManager.SkipNextPanel();
            }
            else
            {
                SkipPanel.Text = SkipPanelButtonText;
                UpdatePreviousPanelButtonState();
                UpdateMaxShapingDistanceButton();
                sequenceManager.ResetNextPanel();
            }

            UpdateTargetShapingPanelState();
            UpdateCurrentShapingPanelState();
            UpdateHomingPanelState();
            UpdateTargetShapeButtonState();
            UpdateCurrentShapeButtonState();
        }
    }
}
