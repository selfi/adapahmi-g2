using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using AdapaHMI.Managers;
using Adapa;
using System.Collections.ObjectModel;
using AdapaHMI.Controls;
using System.IO;
using System.Diagnostics;

namespace AdapaHMI.Pages.SystemStatus
{
    public partial class MotorsPage : UserControl
    {
        private MotorsStateManager motorsStateManager;
        private MovementControllerStateManager movementControllerStateManager;
        private ShapeManager shapeManager;
        private EndStopPositionsManager endStopPositionsManager;
        private TemperatureStateManager temperatureStateManager;

        public MotorsPage(MotorsStateManager motorsStateManager, MovementControllerStateManager movementControllerStateManager, ShapeManager shapeManager, EndStopPositionsManager endStopPositionsManager, TemperatureStateManager temperatureStateManager)
        {
            InitializeComponent();

            this.motorsStateManager = motorsStateManager;
            this.movementControllerStateManager = movementControllerStateManager;
            this.shapeManager = shapeManager;
            this.endStopPositionsManager = endStopPositionsManager;
            this.temperatureStateManager = temperatureStateManager;
        }

        private void MotorsPage_Load(object sender, EventArgs e)
        {
            movementControllerStateManager.PropertyChanged += MovementControllerStateManager_PropertyChanged;
            shapeManager.PropertyChanged += ShapeManager_PropertyChanged;
            if (temperatureStateManager != null)
            {
                temperatureStateManager.PropertyChanged += TemperatureStateManager_PropertyChanged;
            }
            motorsStateManager.PropertyChanged += MotorsStateManager_PropertyChanged;
            UpdateComponents();
        }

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
                    UpdateMotorsPositionCalibrationState();
                    UpdateDrivePowerState();
                    break;
            }
        }

        private void ShapeManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => ShapeManager_PropertyChanged(sender, e)));
                return;
            }
            switch (e.PropertyName)
            {
                case "IsValid":
                    UpdateMotorsPositionCalibrationState();
                    break;
                case "IsAtHome":
                    UpdateMotorsPositionCalibrationState();
                    break;
            }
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
                case "State":
                    UpdateMotorsPositionCalibrationState();
                    break;
                case "MovementState":
                    UpdateMotorsPositionCalibrationState();
                    break;
                case "EmergencyStopState":
                    UpdateDrivePowerState();
                    break;
            }
        }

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
                    UpdateMotorsPositionCalibrationState();
                    break;
                case "LogicPowerState":
                    UpdateLogicPowerState();
                    break;
                case "DrivePowerState":
                    UpdateDrivePowerState();
                    UpdateMotorsPositionCalibrationState();
                    break;
                case "MotorsRespondingState":
                    UpdateMotorsRespondingState();
                    break;
                case "MotorsNotResponding":
                    UpdateMotorsNotResponding();
                    break;
                case "MotorsPosition":
                    UpdateMotorsPosition();
                    break;
                case "MotorsPositionCalibrationState":
                    UpdateMotorsPositionCalibrationState();
                    UpdateMotorsPositionCalibrationNeeded();
                    break;
                case "MotorsPositionCalibrationNeeded":
                    UpdateMotorsPositionCalibrationNeeded();
                    break;
                case "MotorsEncoderAlignmentState":
                    UpdateMotorsEncoderAlignmentState();
                    break;
                case "MotorsEncoderAccuracyReduced":
                case "MotorsEncoderMisaligned":
                    UpdateMotorsEncoderMisaligned();
                    break;
                case "MotorsDriveVoltageState":
                    UpdateMotorsDriveVoltageState();
                    break;
                case "MotorsLowDriveVoltage":
                    UpdateMotorsLowDriveVoltage();
                    break;
                case "MotorsDriverTemperatureState":
                    UpdateMotorsDriverTemperatureState();
                    break;
                case "MotorsDriverOverTemperature":
                    UpdateMotorsDriverOverTemperature();
                    break;
                case "MotorsDriverCurrentState":
                    UpdateMotorsDriverCurrentState();
                    break;
                case "MotorsDriverOverCurrent":
                    UpdateMotorsDriverOverCurrent();
                    break;
                case "MotorsPreDriverState":
                    UpdateMotorsPreDriverState();
                    break;
                case "MotorsPreDriverFault":
                    UpdateMotorsPreDriverFault();
                    break;
            }
        }

        private void UpdateComponents()
        {
            UpdateLogicPowerState();
            UpdateDrivePowerState();
            UpdateMotorsRespondingState();
            UpdateMotorsNotResponding();
            UpdateMotorsPosition();
            UpdateMotorsPositionCalibrationState();
            UpdateMotorsPositionCalibrationNeeded();
            UpdateMotorsEncoderAlignmentState();
            UpdateMotorsEncoderMisaligned();
            UpdateMotorsDriveVoltageState();
            UpdateMotorsLowDriveVoltage();
            UpdateMotorsDriverTemperatureState();
            UpdateMotorsDriverOverTemperature();
            UpdateMotorsDriverCurrentState();
            UpdateMotorsDriverOverCurrent();
            UpdateMotorsPreDriverState();
            UpdateMotorsPreDriverFault();
        }

        private void UpdateLogicPowerState()
        {
            logicPowerStatePictureBox.Image = SystemStatusPage.GetStateImage(motorsStateManager.LogicPowerState);
        }
        private void UpdateDrivePowerState()
        {
            drivePowerStatePictureBox.Image = SystemStatusPage.GetStateImage(motorsStateManager.DrivePowerState);

            bool allowDrivePowerToggling = true;
            if (temperatureStateManager != null && temperatureStateManager.State == SystemState.Error)
            {
                allowDrivePowerToggling = false;
            }

            if (allowDrivePowerToggling)
            {
                if (motorsStateManager.DrivePowerState == SystemState.OK)
                {
                    drivePowerToggleButton.Text = "Turn off";
                    drivePowerToggleButton.Visible = true;
                    NavigationPage.EnableButton(drivePowerToggleButton);
                }
                else if (motorsStateManager.DrivePowerState == SystemState.Warning)
                {
                    if (movementControllerStateManager.EmergencyStopState != SystemState.Warning)
                    {
                        drivePowerToggleButton.Text = "Turn on";
                        drivePowerToggleButton.Visible = true;
                        NavigationPage.EnableButton(drivePowerToggleButton);
                    }
                    else
                    {
                        drivePowerToggleButton.Visible = false;
                    }
                }
                else
                {
                    drivePowerToggleButton.Visible = true;
                    NavigationPage.DisableButton(drivePowerToggleButton);
                }
            }
            else
            {
                NavigationPage.DisableButton(drivePowerToggleButton);
            }
        }
        private void UpdateMotorsRespondingState()
        {
            motorsRespondingStatePictureBox.Image = SystemStatusPage.GetStateImage(motorsStateManager.MotorsRespondingState);
        }
        private void UpdateMotorsNotResponding()
        {
            if (motorsStateManager.MotorsRespondingState == SystemState.Unknown)
            {
                motorsNotRespondingLabel.Text = "";
            }
            else
            {
                ReadOnlyCollection<ushort> motorsNotResponding = motorsStateManager.MotorsNotResponding;
                if (motorsNotResponding.Count == 0)
                {
                    motorsNotRespondingLabel.Text = "";
                }
                else
                {
                    motorsNotRespondingLabel.Text = "(" + intervalStringFromSortedNumbers(motorsNotResponding) + ")";
                }
            }
        }
        private void UpdateMotorsPosition()
        {
            motorsPositionLabel.Text = motorsStateManager.MotorsPosition.ToString();
        }
        private void UpdateMotorsPositionCalibrationState()
        {
            motorsPositionCalibrationStatePictureBox.Image = SystemStatusPage.GetStateImage(motorsStateManager.MotorsPositionCalibrationState);

            bool enable = shapeManager.IsAtHome && shapeManager.IsValid &&
                movementControllerStateManager.State == SystemState.OK &&
                movementControllerStateManager.MovementState == MovementState.Idle;
            if (motorsStateManager.State != SystemState.OK)
            {
                if (motorsStateManager.State != SystemState.Warning || motorsStateManager.DrivePowerState != SystemState.OK) // Allow only if PositionCalibration has warning state
                {
                    enable = false;
                }
            }
            if (temperatureStateManager != null)
            {
                if (temperatureStateManager.State != SystemState.OK)
                {
                    enable = false;
                }
            }
            if (enable)
            {
                NavigationPage.EnableButton(motorsPositionCalibrationButton);
            }
            else
            {
                NavigationPage.DisableButton(motorsPositionCalibrationButton);
            }
        }
        private void UpdateMotorsPositionCalibrationNeeded()
        {
            if (motorsStateManager.MotorsPositionCalibrationState == SystemState.Unknown)
            {
                motorsPositionCalibrationNeededLabel.Text = "";
            }
            else
            {
                ReadOnlyCollection<ushort> motorsPositionCalibrationNeeded = motorsStateManager.MotorsPositionCalibrationNeeded;
                if (motorsPositionCalibrationNeeded.Count == 0)
                {
                    motorsPositionCalibrationNeededLabel.Text = "";
                }
                else
                {
                    motorsPositionCalibrationNeededLabel.Text = "(" + intervalStringFromSortedNumbers(motorsPositionCalibrationNeeded) + ")";
                }
            }
        }
        private void UpdateMotorsEncoderAlignmentState()
        {
            motorsEncoderAlignmentStatePictureBox.Image = SystemStatusPage.GetStateImage(motorsStateManager.MotorsEncoderAlignmentState);
        }
        private void UpdateMotorsEncoderMisaligned()
        {
            if (motorsStateManager.MotorsEncoderAlignmentState == SystemState.Unknown)
            {
                motorsEncoderMisalignedLabel.Text = "";
            }
            else
            {
                ReadOnlyCollection<ushort> motorsEncoderAccuracyReduced = motorsStateManager.MotorsEncoderAccuracyReduced;
                ReadOnlyCollection<ushort> motorsEncoderMisaligned = motorsStateManager.MotorsEncoderMisaligned;

                if (motorsEncoderAccuracyReduced.Count == 0 &&
                    motorsEncoderMisaligned.Count == 0)
                {
                    motorsEncoderMisalignedLabel.Text = "";
                }
                else if (motorsEncoderMisaligned.Count > 0)
                {
                    motorsEncoderMisalignedLabel.Text = "(" + intervalStringFromSortedNumbers(motorsEncoderMisaligned) + ")";
                }
                else
                {
                    motorsEncoderMisalignedLabel.Text = "(" + intervalStringFromSortedNumbers(motorsEncoderAccuracyReduced) + ")";
                }
            }
        }
        private void UpdateMotorsDriveVoltageState()
        {
            motorsDriveVoltageStatePictureBox.Image = SystemStatusPage.GetStateImage(motorsStateManager.MotorsDriveVoltageState);
        }
        private void UpdateMotorsLowDriveVoltage()
        {
            if (motorsStateManager.MotorsDriveVoltageState == SystemState.Unknown)
            {
                motorsLowDriveVoltageLabel.Text = "";
            }
            else
            {
                ReadOnlyCollection<ushort> motorsLowDriveVoltage = motorsStateManager.MotorsLowDriveVoltage;
                if (motorsLowDriveVoltage.Count == 0)
                {
                    motorsLowDriveVoltageLabel.Text = "";
                }
                else
                {
                    motorsLowDriveVoltageLabel.Text = "(" + intervalStringFromSortedNumbers(motorsLowDriveVoltage) + ")";
                }
            }
        }
        private void UpdateMotorsDriverTemperatureState()
        {
            motorsDriverTemperatureStatePictureBox.Image = SystemStatusPage.GetStateImage(motorsStateManager.MotorsDriverTemperatureState);
        }
        private void UpdateMotorsDriverOverTemperature()
        {
            if (motorsStateManager.MotorsDriverTemperatureState == SystemState.Unknown)
            {
                motorsDriverOverTemperatureLabel.Text = "";
            }
            else
            {
                ReadOnlyCollection<ushort> motorsDriverOverTemperature = motorsStateManager.MotorsDriverOverTemperature;
                if (motorsDriverOverTemperature.Count == 0)
                {
                    motorsDriverOverTemperatureLabel.Text = "";
                }
                else
                {
                    motorsDriverOverTemperatureLabel.Text = "(" + intervalStringFromSortedNumbers(motorsDriverOverTemperature) + ")";
                }
            }
        }
        private void UpdateMotorsDriverCurrentState()
        {
            motorsDriverCurrentStatePictureBox.Image = SystemStatusPage.GetStateImage(motorsStateManager.MotorsDriverCurrentState);
            motorsDriverCurrentClearErrorButton.Enabled = (motorsStateManager.MotorsDriverCurrentState == SystemState.Error);
        }
        private void UpdateMotorsDriverOverCurrent()
        {
            if (motorsStateManager.MotorsDriverCurrentState == SystemState.Unknown)
            {
                motorsDriverCurrentClearErrorButton.Visible = false;
                motorsDriverOverCurrentLabel.Text = "";
            }
            else
            {
                ReadOnlyCollection<ushort> motorsDriverOverCurrent = motorsStateManager.MotorsDriverOverCurrent;
                if (motorsDriverOverCurrent.Count == 0)
                {
                    motorsDriverCurrentClearErrorButton.Visible = false;
                    motorsDriverOverCurrentLabel.Text = "";
                }
                else
                {
                    motorsDriverCurrentClearErrorButton.Visible = true;
                    motorsDriverOverCurrentLabel.Text = "(" + intervalStringFromSortedNumbers(motorsDriverOverCurrent) + ")";
                }
            }
        }
        private void UpdateMotorsPreDriverState()
        {
            motorsPreDriverStatePictureBox.Image = SystemStatusPage.GetStateImage(motorsStateManager.MotorsPreDriverState);
            motorsPreDriverClearErrorButton.Enabled = (motorsStateManager.MotorsPreDriverState == SystemState.Error);
        }
        private void UpdateMotorsPreDriverFault()
        {
            if (motorsStateManager.MotorsPreDriverState == SystemState.Unknown)
            {
                motorsPreDriverClearErrorButton.Visible = false;
                motorsPreDriverFaultLabel.Text = "";
            }
            else
            {
                ReadOnlyCollection<ushort> motorsPreDriverFault = motorsStateManager.MotorsPreDriverFault;
                if (motorsPreDriverFault.Count == 0)
                {
                    motorsPreDriverClearErrorButton.Visible = false;
                    motorsPreDriverFaultLabel.Text = "";
                }
                else
                {
                    motorsPreDriverClearErrorButton.Visible = true;
                    motorsPreDriverFaultLabel.Text = "(" + intervalStringFromSortedNumbers(motorsPreDriverFault) + ")";
                }
            }
        }

        private string intervalStringFromSortedNumbers(IEnumerable<ushort> sortedNumbers)
        {
            Interval<ushort>[] intervals = intervalsFromSortedNumbers(sortedNumbers).ToArray();
            string interval = "";
            for (int i = 0; i < intervals.Length; i++)
            {
                if (intervals[i].IsDegenerate)
                {
                    interval += intervals[i].Minimum;
                }
                else
                {
                    interval += intervals[i].Minimum + "-" + intervals[i].Maximum;
                }

                if (i < intervals.Length - 1)
                {
                    interval += ", ";
                }
            }
            return interval;
        }
        private IEnumerable<Interval<ushort>> intervalsFromSortedNumbers(IEnumerable<ushort> sortedNumbers)
        {
            Interval<ushort>? currentInterval = null;
            foreach (var number in sortedNumbers)
            {
                if (!currentInterval.HasValue)
                {
                    currentInterval = new Interval<ushort>(number, number);
                }
                else if (currentInterval.Value.Maximum == number - 1)
                {
                    currentInterval = new Interval<ushort>(currentInterval.Value.Minimum, number);
                }
                else
                {
                    yield return currentInterval.Value;
                    currentInterval = new Interval<ushort>(number, number);
                }
            }
            if (currentInterval.HasValue)
            {
                yield return currentInterval.Value;
            }
        }

        private async void drivePowerToggleButton_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                MessagePopup popup;
                if (movementControllerStateManager.MotorDrivePowerState == SystemState.Warning)
                {
                    popup = new MessagePopup("Turning on drive power...");
                }
                else
                {
                    popup = new MessagePopup("Turning off drive power...");
                }
                popup.Show();
                try
                {
                    await movementControllerStateManager.SetDrivePowerAsync(movementControllerStateManager.MotorDrivePowerState == SystemState.Warning);
                    popup.Close();
                }
                catch (TimeoutException)
                {
                    // Don't care
                    popup.Close();
                }
                catch (Exception ex)
                {
                    // Unknown exception
                    MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing drive power toggle button in MotorsPage:" + Environment.NewLine + ex.ToString());
                    popup.Close();
                    TouchMessageBox.Show("Error", "An unknown error occured.");
                }
            }
            finally
            {
                MainForm.EnableForm();
            }
        }

        private async void motorsPositionCalibrationButton_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                if (TouchMessageBox.Show("Start position calibration",
                "Are you sure you want to start position calibration?",
                TouchMessageBoxButtons.OKCancel) != DialogResult.OK) return;

                try
                {
                    endStopPositionsManager.LoadEndStopPositions();
                    await movementControllerStateManager.StartCalibrationAsync(shapeManager.EndStopPositions);
                    if (MovementPopup.Show(movementControllerStateManager, shapeManager, MovementType.Calibration) == DialogResult.OK)
                    {
                        await movementControllerStateManager.StartMovementAsync(shapeManager.HomePositions, shapeManager.MaxVelocity);
                        MovementPopup.Show(movementControllerStateManager, shapeManager, MovementType.Home);
                    }
                }
                catch (IOException)
                {
                    TouchMessageBox.Show("Error", "Failed to load calibration file.");
                }
                catch (ArgumentException)
                {
                    TouchMessageBox.Show("Error", "Calibration file is not valid.");
                }
                catch (InvalidOperationException)
                {
                    // Don't do anything.
                }
                catch (TimeoutException)
                {
                    // Don't do anything. Happens if motors or movement controller stopped responding between pressing button and selecting ok
                }
                catch (Exception ex)
                {
                    // Unknown exception
                    MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing calibrate button in MotorsPage:" + Environment.NewLine + ex.ToString());
                    TouchMessageBox.Show("Error", "An unknown error occured.");
                }
            }
            finally
            {
                MainForm.EnableForm();
            }
        }

        private async void motorsDriverCurrentClearErrorButton_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                MessagePopup popup = new MessagePopup("Clearing driver current errors...");
                popup.Show();
                try
                {
                    await motorsStateManager.ClearDriverOverCurrentErrorsAsync();
                    popup.Close();
                }
                catch (TimeoutException)
                {
                    // Don't care
                    popup.Close();
                }
                catch (Exception ex)
                {
                    // Unknown exception
                    MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing driver current clear error button in MotorsPage:" + Environment.NewLine + ex.ToString());
                    popup.Close();
                    TouchMessageBox.Show("Error", "An unknown error occured.");
                }
            }
            finally
            {
                MainForm.EnableForm();
            }
        }

        private async void motorsPreDriverClearErrorButton_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                MessagePopup popup = new MessagePopup("Clearing pre-driver errors...");
                popup.Show();
                try
                {
                    await motorsStateManager.ClearPreDriverFaultErrorsAsync();
                    popup.Close();
                }
                catch (TimeoutException)
                {
                    // Don't care
                    popup.Close();
                }
                catch (Exception ex)
                {
                    // Unknown exception
                    MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing pre-driver clear error button in MotorsPage:" + Environment.NewLine + ex.ToString());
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
}
