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
        SequenceManager sequenceManager;
        LaserProjectorStateManager laserProjectorStateManager;
        MotorsStateManager motorsStateManager;
        TemperatureStateManager temperatureStateManager;
        MovementControllerStateManager movementControllerStateManager;

        public SequencePanelPage(ProjectsManager projectsManager,
            SequenceManager sequenceManager,
            LaserProjectorStateManager laserProjectorStateManager,
            MotorsStateManager motorsStateManager,
            TemperatureStateManager temperatureStateManager,
            MovementControllerStateManager movementControllerStateManager)
        {
            InitializeComponent();

            this.projectsManager = projectsManager;
            this.sequenceManager = sequenceManager;
            this.laserProjectorStateManager = laserProjectorStateManager;
            this.motorsStateManager = motorsStateManager;
            this.temperatureStateManager = temperatureStateManager;
            this.movementControllerStateManager = movementControllerStateManager;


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

            UpdatePanelHeader();
            UpdatePanelProjections();

            movementControllerStateManager.PropertyChanged += MovementControllerStateManager_PropertyChanged;
            motorsStateManager.PropertyChanged += MotorsStateManager_PropertyChanged;
            if (temperatureStateManager != null)
            {
                temperatureStateManager.PropertyChanged += TemperatureStateManager_PropertyChanged;
            }
            sequenceManager.PropertyChanged += SequenceManager_PropertyChanged;

            UpdateBackButtonState();

            UpdateShapingPanelState();
            UpdateHomingPanelState();

            UpdateShapeButtonState();
            UpdateHomeButtonState();
            UpdateMaxShapingDistanceButton();

            UpdateShapingTime();
            UpdateMinimumShapingTime();
            UpdateMaximumShapingTime();
            UpdateShapeDistance();
            UpdateCompletionPercentageTextBox(sequenceManager.ShapePositionsMM.Max()/sequenceManager.FileShapePositionsMM.Max() * 100);

            UpdateHomingTime();
            UpdateMinimumHomingTime();
            UpdateMaximumHomingTime();
            UpdateHomeDistance();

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
                case "SelectedPanel":
                    UpdatePanelHeader();
                    break;
                case "PanelProjections":
                    UpdatePanelProjections();
                    break;
            }
        }

        private void UpdatePanelHeader()
        {
            panelHeader.Title = "Panel " + projectsManager.SelectedPanel + " | " + projectsManager.SelectedProject;
        }
        private void UpdatePanelProjections()
        {
            if (laserProjectorStateManager != null)
            {
                UpdateProjectionsListBoxState();
                projectionsListBox.ListBox.BeginUpdate();
                projectionsListBox.ListBox.Items.Clear();
                if (projectsManager.PanelProjections.Length == 0)
                {
                    projectionsListBox.ListBox.Items.Add("No projections found");
                }
                else
                {
                    projectionsListBox.ListBox.Items.AddRange(projectsManager.PanelProjections);
                }
                projectionsListBox.ListBox.EndUpdate();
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
                    UpdateShapeButtonState();
                    UpdateHomeButtonState();
                    UpdateMaxShapingDistanceButton();
                    break;
                case "MovementState":
                    UpdateBackButtonState();
                    UpdateShapeButtonState();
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
                    UpdateShapeButtonState();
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
                    UpdateShapeButtonState();
                    UpdateHomeButtonState();
                    UpdateMaxShapingDistanceButton();
                    break;
            }
        }

        #endregion

        #region Shape manager

        private void SequenceManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => SequenceManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "IsAtShape":
                    UpdateShapingPanelState();
                    break;
                case "IsAtHome":
                    UpdateBackButtonState();
                    UpdateHomingPanelState();
                    UpdateMaxShapingDistanceButton();
                    break;
                case "CanShape":
                    UpdateShapingPanelState();
                    UpdateShapeButtonState();
                    UpdateMaxShapingDistanceButton();
                    break;
                case "IsValid":
                    UpdateBackButtonState();
                    UpdateShapeButtonState();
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
                    UpdateShapingPanelState();
                    UpdateShapeButtonState();
                    UpdateHomingPanelState();
                    UpdateHomeButtonState();
                    break;
            }
        }

        private void UpdateShapingPanelState()
        {
            //if (!sequenceManager.CanShape)
            //{
            //    TargetShapePanel.Visible = false;
            //    homingPanel.Location = TargetShapePanel.Location;
            //}
            //else
            //{
            //    TargetShapePanel.Visible = true;
            //    homingPanel.Location = new Point(0, 250);
            //}
            throw new NotImplementedException();
        }
        private void UpdateHomingPanelState()
        {
            //homingPanel.Visible = true;//!shapeManager.IsAtHome;
            //homeButton.Visible = !sequenceManager.IsAtHome;
            throw new NotImplementedException();
        }

        private void UpdateShapingTime()
        {
            targetShapingTimeMinutesInputTextBox.Enabled = sequenceManager.IsValid;
            targetShapingTimeMinutesInputPanel.BackColor = sequenceManager.IsValid ? Color.White : SystemColors.Control;
            targetShapingTimeSecondsInputTextBox.Enabled = sequenceManager.IsValid;
            targetShapingTimeSecondsInputPanel.BackColor = sequenceManager.IsValid ? Color.White : SystemColors.Control;

            TimeSpan shapingTime = sequenceManager.ShapingTime;
            targetShapingTimeMinutesInputTextBox.Text = ((int)Math.Floor(shapingTime.TotalMinutes)).ToString();
            targetShapingTimeSecondsInputTextBox.Text = shapingTime.Seconds.ToString();
        }
        private void UpdateMinimumShapingTime()
        {
            TimeSpan minShapingTime = sequenceManager.MinimumShapingTime;
            minTargetShapingTimeMinutesLabel.Text = ((int)Math.Floor(minShapingTime.TotalMinutes)).ToString();
            minTargetShapingTimeSecondsLabel.Text = minShapingTime.Seconds.ToString();
        }
        private void UpdateMaximumShapingTime()
        {
            TimeSpan maxShapingTime = sequenceManager.MaximumShapingTime;
            maxTargetShapingTimeMinutesLabel.Text = ((int)Math.Floor(maxShapingTime.TotalMinutes)).ToString();
            maxTargetShapingTimeSecondsLabel.Text = maxShapingTime.Seconds.ToString();
        }
        private void UpdateShapeDistance()
        {
            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";
            nfi.NumberGroupSeparator = "";
            nfi.NumberDecimalDigits = 2;
            targetShapeDistanceLabel.Text = sequenceManager.ShapeDistance.ToString("F2", nfi);
        }

        private void UpdateHomingTime()
        {
            homingTimeMinutesInputTextBox.Enabled = sequenceManager.IsValid;
            homingTimeMinutesInputPanel.BackColor = sequenceManager.IsValid ? Color.White : SystemColors.Control;
            homingTimeSecondsInputTextBox.Enabled = sequenceManager.IsValid;
            homingTimeSecondsInputPanel.BackColor = sequenceManager.IsValid ? Color.White : SystemColors.Control;

            TimeSpan homingTime = sequenceManager.HomingTime;
            homingTimeMinutesInputTextBox.Text = ((int)Math.Floor(homingTime.TotalMinutes)).ToString();
            homingTimeSecondsInputTextBox.Text = homingTime.Seconds.ToString();
        }
        private void UpdateMinimumHomingTime()
        {
            TimeSpan minHomingTime = sequenceManager.MinimumHomingTime;
            minHomingTimeMinutesLabel.Text = ((int)Math.Floor(minHomingTime.TotalMinutes)).ToString();
            minHomingTimeSecondsLabel.Text = minHomingTime.Seconds.ToString();
        }
        private void UpdateMaximumHomingTime()
        {
            TimeSpan maxHomingTime = sequenceManager.MaximumHomingTime;
            maxHomingTimeMinutesLabel.Text = ((int)Math.Floor(maxHomingTime.TotalMinutes)).ToString();
            maxHomingTimeSecondsLabel.Text = maxHomingTime.Seconds.ToString();
        }
        private void UpdateHomeDistance()
        {
            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";
            nfi.NumberGroupSeparator = "";
            nfi.NumberDecimalDigits = 2;
            homeDistanceLabel.Text = sequenceManager.HomeDistance.ToString("F2", nfi);
        }

        #endregion

        private void UpdateBackButtonState()
        {
            backButton.Enabled = sequenceManager.IsAtHome
                && movementControllerStateManager.IsDefaultHomePosition
                && sequenceManager.IsValid
                && movementControllerStateManager.MovementState == MovementState.Idle;
        }

        private void UpdateShapeButtonState()
        {
            bool enable = sequenceManager.CanShape && sequenceManager.IsValid &&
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
        }

        private void UpdateMaxShapingDistanceButton()
        {
            bool enable = sequenceManager.IsAtHome && movementControllerStateManager.IsDefaultHomePosition && sequenceManager.CanShape;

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
            bool enable = sequenceManager.IsValid &&
                movementControllerStateManager.State == SystemState.OK &&
                movementControllerStateManager.MovementState == MovementState.Idle;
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
            projectionsListBox.Enabled = (laserProjectorStateManager.PowerState == SystemState.OK) && (projectsManager.PanelProjections.Length > 0);
        }

        private async void projectionsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (projectionsListBox.ListBox.SelectedItem != null)
            {
                string projectionFilePath = projectsManager.GetPanelProjectionPath((string)projectionsListBox.ListBox.SelectedItem);

                //MainForm.DisableForm();
                try
                {
                    MessagePopup popup = new MessagePopup("Starting projection...");
                    //popup.Show();
                    try
                    {
                        await laserProjectorStateManager.SendProjectionFileAsync(projectionFilePath);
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
                        TouchMessageBox.Show("Error", "An unknown error occured.");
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
            projectsManager.ClearSelectedPanel();
        }

        private async void shapeButton_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                if (TouchMessageBox.Show("Start shaping",
                "Are you sure you want to start shaping?",
                TouchMessageBoxButtons.OKCancel) != DialogResult.OK) return;

                try
                {
                    double[] positions = sequenceManager.ShapePositionsMM;
                    string logString = "Shape started on panel: " + projectsManager.SelectedPanel + " from Project: " + projectsManager.SelectedProject;
                    MainForm.TraceSource.TraceEvent(TraceEventType.Information, 0, logString);
                    await movementControllerStateManager.StartMovementAsync(sequenceManager.ToMovePositions, sequenceManager.ShapingVelocity);
                    MovementPopup.Show(movementControllerStateManager, sequenceManager.shapeManager, MovementType.Shape);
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
                    await movementControllerStateManager.StartMovementAsync(sequenceManager.HomePositions, sequenceManager.HomingVelocity);
                    MovementPopup.Show(movementControllerStateManager, sequenceManager.shapeManager, MovementType.Home);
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
                        sequenceManager.SetShapingTime(shapingTime);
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
                        sequenceManager.SetShapingTime(shapingTime);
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
                        sequenceManager.SetHomingTime(homingTime);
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
                        sequenceManager.SetHomingTime(homingTime);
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
                    movementControllerStateManager.SetMouldForAlternateHome(button.Text, sequenceManager.ShapePositions);//Should I set the altHome value everytime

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
                using (ShapeSettingsBox shapeSettingsBox = new ShapeSettingsBox(sequenceManager.ShapePositionsMM, 
                                                                                sequenceManager.FileShapePositionsMM,
                                                                                sequenceManager.MaxScalingFactor()))
                {
                    if (shapeSettingsBox.ShowDialog() == DialogResult.OK)
                    {
                        sequenceManager.SetShapePositions(shapeSettingsBox.NewPositions);
                    }
                }
                UpdateCompletionPercentageTextBox(sequenceManager.ShapePositionsMM.Max()/sequenceManager.FileShapePositionsMM.Max() * 100);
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
                        double completionPercentage = Math.Min((double)numericKeypad.Value/100, sequenceManager.ShapePositionsMM.Max()/sequenceManager.FileShapePositionsMM.Max());
                        sequenceManager.SetPositionToMove(completionPercentage);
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
            projectsManager.RefreshPanelProjections();
            this.UpdatePanelProjections();
        }

        private void currentShapeButton_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void previousPanelButton_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void currentShapingTimeMinutesInputTextBox_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void currentShapingTimeSecondsInputTextBox_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
