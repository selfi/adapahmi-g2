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
using AdapaHMI.Controls;
using System.IO;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace AdapaHMI.Pages.SystemStatus
{
    public partial class GeneralPage : UserControl
    {
        private MovementControllerStateManager movementControllerStateManager;
        private MotorsStateManager motorsStateManager;
        private LaserProjectorStateManager laserProjectorStateManager;
        private TemperatureStateManager temperatureStateManager;
        private MouldStateManager mouldStateManager;
        private ShapeManager shapeManager;
        private EndStopPositionsManager endStopPositionsManager;

        public GeneralPage(MovementControllerStateManager movementControllerStateManager,
            MotorsStateManager motorsStateManager,
            LaserProjectorStateManager laserProjectorStateManager, 
            TemperatureStateManager temperatureStateManager,
            MouldStateManager mouldStateManager,
            ShapeManager shapeManager,
            EndStopPositionsManager endStopPositionsManager)
        {
            InitializeComponent();

            this.movementControllerStateManager = movementControllerStateManager;
            this.motorsStateManager = motorsStateManager;
            this.laserProjectorStateManager = laserProjectorStateManager;
            this.temperatureStateManager = temperatureStateManager;
            this.mouldStateManager = mouldStateManager;
            this.shapeManager = shapeManager;
            this.endStopPositionsManager = endStopPositionsManager;

            if (laserProjectorStateManager == null)
            {
                laserProjectorPanel.Visible = false;
                temperaturePanel.Location = new Point(temperaturePanel.Location.X, temperaturePanel.Location.Y - laserProjectorPanel.Height);
            }
            if (temperatureStateManager == null)
            {
                temperaturePanel.Visible = false;
            }
        }

        private void GeneralPage_Load(object sender, EventArgs e)
        {
            movementControllerStateManager.PropertyChanged += MovementControllerStateManager_PropertyChanged;
            motorsStateManager.PropertyChanged += MotorsStateManager_PropertyChanged;
            shapeManager.PropertyChanged += ShapeManager_PropertyChanged;
            if (laserProjectorStateManager != null)
            {
                laserProjectorStateManager.PropertyChanged += LaserProjectorStateManager_PropertyChanged;
                UpdateLaserProjectorState();
            }
            if (temperatureStateManager != null)
            {
                temperatureStateManager.PropertyChanged += TemperatureStateManager_PropertyChanged;
                UpdateTemperatureState();
            }
            mouldStateManager.PropertyChanged += MouldStateManager_PropertyChanged;

            UpdateMovementControllerState();
            UpdateEmergencyStopState();
            UpdateMotorsState();
            UpdateMotorsPosition();
            UpdateMotorsPositionCalibrationState();
            UpdateMotorsPositionCalibrationNeeded();
            UpdateMouldState();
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
                    UpdateMovementControllerState();
                    UpdateMotorsPositionCalibrationState();
                    break;
                case "MovementState":
                    UpdateMotorsPositionCalibrationState();
                    break;
                case "EmergencyStopState":
                    UpdateEmergencyStopState();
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
                    UpdateMotorsState();
                    UpdateMotorsPositionCalibrationState();
                    break;
                case "DrivePowerState":
                    UpdateMotorsPositionCalibrationState();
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
        private void LaserProjectorStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => LaserProjectorStateManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "State":
                    UpdateLaserProjectorState();
                    break;
            }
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
                    UpdateTemperatureState();
                    UpdateMotorsPositionCalibrationState();
                    break;
            }
        }
        private void MouldStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MouldStateManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "State":
                    UpdateMouldState();
                    break;
            }
        }

        private void UpdateMovementControllerState()
        {
            movementControllerStatePictureBox.Image = SystemStatusPage.GetStateImage(movementControllerStateManager.State);
        }
        private void UpdateEmergencyStopState()
        {
            emergencyStopStatePictureBox.Image = SystemStatusPage.GetStateImage(movementControllerStateManager.EmergencyStopState);
        }
        
        private void UpdateMotorsState()
        {
            motorsStatePictureBox.Image = SystemStatusPage.GetStateImage(motorsStateManager.State);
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
                motorsPositionCalibrationButton.Visible = false;
            }
            else
            {
                ReadOnlyCollection<ushort> motorsPositionCalibrationNeeded = motorsStateManager.MotorsPositionCalibrationNeeded;
                if (motorsPositionCalibrationNeeded.Count == 0)
                {
                    motorsPositionCalibrationButton.Visible = false;
                }
                else
                {
                    motorsPositionCalibrationButton.Visible = true;
                }
            }
        }
        
        private void UpdateLaserProjectorState()
        {
            laserProjectorStatePictureBox.Image = SystemStatusPage.GetStateImage(laserProjectorStateManager.State);
        }

        private void UpdateTemperatureState()
        {
            temperatureStatePictureBox.Image = SystemStatusPage.GetStateImage(temperatureStateManager.State);
        }

        private void UpdateMouldState()
        {
            mouldStatePictureBox.Image = SystemStatusPage.GetStateImage(mouldStateManager.State);
        }

        private async void motorsPositionCalibrationButton_Click(object sender, EventArgs e)
        {
            if (TouchMessageBox.Show("Start position calibration",
                "Are you sure you want to start position calibration?",
                TouchMessageBoxButtons.OKCancel) != DialogResult.OK) return;

            try
            {
                MessagePopup popup = new MessagePopup("Starting position calibration...");
                try
                {
                    popup.Show();
                    endStopPositionsManager.LoadEndStopPositions();
                    await movementControllerStateManager.StartCalibrationAsync(shapeManager.EndStopPositions);
                }
                finally
                {
                    popup.Close();
                }

                if (MovementPopup.Show(movementControllerStateManager, shapeManager, MovementType.Calibration) == DialogResult.OK)
                {
                    popup = new MessagePopup("Starting homing...");
                    try
                    {
                        popup.Show();
                        await movementControllerStateManager.StartMovementAsync(shapeManager.HomePositions, shapeManager.MaxVelocity);
                    }
                    finally
                    {
                        popup.Close();
                    }
                    MovementPopup.Show(movementControllerStateManager, shapeManager, MovementType.Home);
                }
            }
            catch (IOException)
            {
                TouchMessageBox.Show("Error", "Failed to load calibration file.");
                return;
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
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing calibrate button in GeneralPage:" + Environment.NewLine + ex.ToString());
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
        }
    }
}
