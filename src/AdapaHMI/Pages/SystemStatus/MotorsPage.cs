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

namespace AdapaHMI.Pages.SystemStatus
{
    public partial class MotorsPage : UserControl
    {
        private MotorsStateManager motorsStateManager;
        private MovementControllerStateManager movementControllerStateManager;
        private ShapeManager shapeManager;
        private TemperatureStateManager temperatureStateManager;

        public MotorsPage(MotorsStateManager motorsStateManager, MovementControllerStateManager movementControllerStateManager, ShapeManager shapeManager, TemperatureStateManager temperatureStateManager)
        {
            InitializeComponent();

            this.motorsStateManager = motorsStateManager;
            this.movementControllerStateManager = movementControllerStateManager;
            this.shapeManager = shapeManager;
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

            if (motorsStateManager.DrivePowerState == SystemState.OK)
            {
                drivePowerToggleButton.Text = "Turn off";
                NavigationPage.EnableButton(drivePowerToggleButton);
            }
            else if (motorsStateManager.DrivePowerState == SystemState.Warning)
            {
                drivePowerToggleButton.Text = "Turn on";
                NavigationPage.EnableButton(drivePowerToggleButton);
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
                if (temperatureStateManager.State != SystemState.OK && temperatureStateManager.State != SystemState.Warning)
                {
                    enable = false;
                }
            }
            if (enable)
            {
                NavigationPage.EnableButton(motorsPositionCalibrateButton);
            }
            else
            {
                NavigationPage.DisableButton(motorsPositionCalibrateButton);
            }
        }
        private void UpdateMotorsPositionCalibrationNeeded()
        {
            if (motorsStateManager.MotorsPositionCalibrationState == SystemState.Unknown)
            {
                motorsPositionCalibrateButton.Visible = false;
                motorsPositionCalibrationNeededLabel.Text = "";
            }
            else
            {
                ReadOnlyCollection<ushort> motorsPositionCalibrationNeeded = motorsStateManager.MotorsPositionCalibrationNeeded;
                if (motorsPositionCalibrationNeeded.Count == 0)
                {
                    motorsPositionCalibrateButton.Visible = false;
                    motorsPositionCalibrationNeededLabel.Text = "";
                }
                else
                {
                    motorsPositionCalibrateButton.Visible = true;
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
            NavigationPage.DisableButton(drivePowerToggleButton);
            try
            {
                await movementControllerStateManager.SetDrivePowerAsync(motorsStateManager.DrivePowerState == SystemState.Warning);
            }
            catch (TimeoutException)
            {
                // Don't care
            }
            catch (Exception)
            {
                // Unknown exception
                // TODO: Log
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
            UpdateDrivePowerState();
        }

        private async void motorsPositionCalibrateButton_Click(object sender, EventArgs e)
        {
            if (TouchMessageBox.Show("Start position calibration", "Are you sure you want to start position calibration?", TouchMessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                // TODO: Instead of disabling buttons, shouldn't we use a popup window?
                NavigationPage.DisableButton(motorsPositionCalibrateButton);
                try
                {
                    // TODO: Load end stop positions with ShapeManager (and ProjectsManager?)
                    await movementControllerStateManager.StartCalibrationAsync(Enumerable.Repeat(-10000, Properties.Settings.Default.MotorsCount).ToArray());

                    // TODO: Move back to home somehow
                }
                catch (InvalidOperationException)
                {
                    // Don't do anything.
                }
                catch (TimeoutException)
                {
                    // Don't do anything. Happens if motors or movement controller stopped responding between pressing button and selecting ok
                }
                catch (Exception)
                {
                    // Unknown exception
                    // TODO: Log
                    TouchMessageBox.Show("Error", "An unknown error occured.");
                }
                UpdateMotorsPositionCalibrationState();
            }
        }

        private async void motorsDriverCurrentClearErrorButton_Click(object sender, EventArgs e)
        {
            NavigationPage.DisableButton(motorsPreDriverClearErrorButton);
            try
            {
                await motorsStateManager.ClearDriverOverCurrentErrorsAsync();
            }
            catch (TimeoutException)
            {
                // Don't care
            }
            catch (Exception)
            {
                // Unknown exception
                // TODO: Log
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
            UpdateMotorsDriverCurrentState();
        }

        private async void motorsPreDriverClearErrorButton_Click(object sender, EventArgs e)
        {
            NavigationPage.DisableButton(motorsPreDriverClearErrorButton);
            try
            {
                await motorsStateManager.ClearPreDriverFaultErrorsAsync();
            }
            catch (TimeoutException)
            {
                // Don't care
            }
            catch (Exception)
            {
                // Unknown exception
                // TODO: Log
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
            UpdateMotorsPreDriverState();
        }
    }
}
