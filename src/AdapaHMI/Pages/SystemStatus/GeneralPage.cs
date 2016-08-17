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

namespace AdapaHMI.Pages.SystemStatus
{
    // TODO: Update when calibrate button is visible and enabled
    public partial class GeneralPage : UserControl
    {
        private MovementControllerStateManager movementControllerStateManager;
        private MotorsStateManager motorsStateManager;
        private LaserProjectorStateManager laserProjectorStateManager;
        private TemperatureStateManager temperatureStateManager;
        private MouldStateManager mouldStateManager;

        public GeneralPage(MovementControllerStateManager movementControllerStateManager,
            MotorsStateManager motorsStateManager,
            LaserProjectorStateManager laserProjectorStateManager, 
            TemperatureStateManager temperatureStateManager,
            MouldStateManager mouldStateManager)
        {
            InitializeComponent();

            this.movementControllerStateManager = movementControllerStateManager;
            this.motorsStateManager = motorsStateManager;
            this.laserProjectorStateManager = laserProjectorStateManager;
            this.temperatureStateManager = temperatureStateManager;
            this.mouldStateManager = mouldStateManager;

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
            UpdateMovementControllerState();
            UpdateEmergencyStopState();
            motorsStateManager.PropertyChanged += MotorsStateManager_PropertyChanged;
            UpdateMotorsState();
            UpdateMotorsPosition();
            UpdateMotorsPositionCalibrationState();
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
                    break;
                case "EmergencyStopState":
                    UpdateEmergencyStopState();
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
                    break;
                case "MotorsPosition":
                    UpdateMotorsPosition();
                    break;
                case "MotorsPositionCalibrationState":
                    UpdateMotorsPositionCalibrationState();
                    break;
            }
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
        private void UpdateLaserProjectorState()
        {
            laserProjectorStatePictureBox.Image = SystemStatusPage.GetStateImage(laserProjectorStateManager.State);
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
                    break;
            }
        }
        private void UpdateTemperatureState()
        {
            temperatureStatePictureBox.Image = SystemStatusPage.GetStateImage(temperatureStateManager.State);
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
        private void UpdateMouldState()
        {
            mouldStatePictureBox.Image = SystemStatusPage.GetStateImage(mouldStateManager.State);
        }

        private void motorsPositionCalibrationButton_Click(object sender, EventArgs e)
        {
            // TODO
            throw new NotImplementedException();
        }
    }
}
