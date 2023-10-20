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
using System.Diagnostics;
using Adapa.Mould;

namespace AdapaHMI.Pages
{
    public partial class PowerPage : UserControl
    {
        private MovementControllerStateManager movementControllerStateManager;
        private ShapeManager shapeManager;
        private MotorsStateManager motorsStateManager;
        private TemperatureStateManager temperatureStateManager;
        private MainForm mainForm;

        const int WidthScalingParameter = 1090;
        public PowerPage(MovementControllerStateManager movementControllerStateManager, ShapeManager shapeManager, MotorsStateManager motorsStateManager, TemperatureStateManager temperatureStateManager, MainForm mainForm)
        {
            InitializeComponent();

            this.movementControllerStateManager = movementControllerStateManager;
            this.shapeManager = shapeManager;
            this.motorsStateManager = motorsStateManager;
            this.temperatureStateManager = temperatureStateManager;
            this.mainForm = mainForm;

            // Change button width based on the screen resolution
            Button[] buttonArray = { exitToWindowsButton, drivePowerToggleButton, shutDownButton };
            foreach (Button button in buttonArray)
            {
                button.Width = NavigationPage.CurrentScreenWidth * button.Width / WidthScalingParameter;
            }
        }

        private void PowerPage_Load(object sender, EventArgs e)
        {
            if (temperatureStateManager != null)
            {
                temperatureStateManager.PropertyChanged += TemperatureStateManager_PropertyChanged;
            }
            movementControllerStateManager.PropertyChanged += MovementControllerStateManager_PropertyChanged;
            motorsStateManager.PropertyChanged += MotorsStateManager_PropertyChanged;
            UpdateDrivePowerButtonState();
            shapeManager.PropertyChanged += ShapeManager_PropertyChanged;
            UpdateExitToWindowsButtonAndShutDownButtonState();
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
                case "DrivePowerState":
                    UpdateDrivePowerButtonState();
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
                    UpdateDrivePowerButtonState();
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
                case "IsAtHome":
                    UpdateExitToWindowsButtonAndShutDownButtonState();
                    break;
                case "IsValid":
                    UpdateExitToWindowsButtonAndShutDownButtonState();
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
                case "EmergencyStopState":
                    UpdateDrivePowerButtonState();
                    break;
                case "MovementState":
                    UpdateExitToWindowsButtonAndShutDownButtonState();
                    break;
            }
        }

        private void UpdateDrivePowerButtonState()
        {
            if (motorsStateManager.DrivePowerState == SystemState.OK)
            {
                drivePowerToggleButton.Text = "Turn off drive power";
                NavigationPage.EnableButton(drivePowerToggleButton);
            }
            else if (motorsStateManager.DrivePowerState == SystemState.Warning)
            {
                drivePowerToggleButton.Text = "Turn on drive power";

                bool allowDrivePowerTurnOn = true;
                if (temperatureStateManager != null && temperatureStateManager.State == SystemState.Error)
                {
                    allowDrivePowerTurnOn = false;
                }
                if (movementControllerStateManager.EmergencyStopState == SystemState.Warning)
                {
                    allowDrivePowerTurnOn = false;
                }

                if (allowDrivePowerTurnOn)
                {
                    NavigationPage.EnableButton(drivePowerToggleButton);
                }
                else
                {
                    NavigationPage.DisableButton(drivePowerToggleButton);
                }
            }
            else
            {
                NavigationPage.DisableButton(drivePowerToggleButton);
            }
        }

        private void UpdateExitToWindowsButtonAndShutDownButtonState()
        {
            bool enable = shapeManager.IsAtHome
                && movementControllerStateManager.IsDefaultHomePosition
                && shapeManager.IsValid
                && movementControllerStateManager.MovementState == MovementState.Idle;
            if (enable)
            {
                NavigationPage.EnableButton(exitToWindowsButton);
                NavigationPage.EnableButton(shutDownButton);
            }
            else
            {
                NavigationPage.DisableButton(exitToWindowsButton);
                NavigationPage.DisableButton(shutDownButton);
            }
        }

        private async void exitToWindowsButton_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            if (TouchMessageBox.Show("Exit to windows",
                "Are you sure you want to exit to windows?",
                TouchMessageBoxButtons.OKCancel) != DialogResult.OK)
            {
                MainForm.EnableForm();
                return;
            }
            await mainForm.EnableClosing();
            //laserProjectorStateManager.


            Application.Exit();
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
                    MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing drive power toggle button in PowerPage:" + Environment.NewLine + ex.ToString());
                    popup.Close();
                    TouchMessageBox.Show("Error", "An unknown error occured.");
                }
            }
            finally
            {
                MainForm.EnableForm();
            }
        }

        private async void shutDownButton_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            if (TouchMessageBox.Show("Shut down",
                "Are you sure you want to shut down?",
                TouchMessageBoxButtons.OKCancel) != DialogResult.OK)
            {
                MainForm.EnableForm();
                return;
            }
            MessagePopup popup = new MessagePopup("Shutting down...");
            popup.Show();
            try
            {
                await mainForm.EnableClosing();

                await movementControllerStateManager.SetDrivePowerAsync(false);
                await movementControllerStateManager.SetLogicPowerAsync(false);

                ProcessStartInfo processStartInfo = new ProcessStartInfo("shutdown", "/s /t 0");
                processStartInfo.CreateNoWindow = true;
                processStartInfo.UseShellExecute = false;
                Process.Start(processStartInfo);
            }
            catch (TimeoutException)
            {
                // Don't care
                popup.Close();
                MainForm.EnableForm();
            }
            catch (Exception ex)
            {
                // Unknown exception
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing shut down button in PowerPage:" + Environment.NewLine + ex.ToString());
                popup.Close();
                TouchMessageBox.Show("Error", "An unknown error occured.");
                MainForm.EnableForm();
            }
        }
    }
}
