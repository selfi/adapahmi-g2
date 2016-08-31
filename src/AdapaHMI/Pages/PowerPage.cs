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

namespace AdapaHMI.Pages
{
    // TODO: Update enabled and visibility for buttons
    public partial class PowerPage : UserControl
    {
        private MovementControllerStateManager movementControllerStateManager;

        public PowerPage(MovementControllerStateManager movementControllerStateManager)
        {
            InitializeComponent();

            this.movementControllerStateManager = movementControllerStateManager;
        }

        private void PowerPage_Load(object sender, EventArgs e)
        {
            movementControllerStateManager.PropertyChanged += MovementControllerStateManager_PropertyChanged;
            UpdateDrivePowerButtonState();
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
                case "MotorDrivePowerState":
                    UpdateDrivePowerButtonState();
                    break;
            }
        }

        private void UpdateDrivePowerButtonState()
        {
            if (movementControllerStateManager.MotorDrivePowerState == SystemState.OK)
            {
                drivePowerToggleButton.Text = "Turn off";
                NavigationPage.EnableButton(drivePowerToggleButton);
            }
            else if (movementControllerStateManager.MotorDrivePowerState == SystemState.Warning)
            {
                drivePowerToggleButton.Text = "Turn on";
                NavigationPage.EnableButton(drivePowerToggleButton);
            }
            else
            {
                NavigationPage.DisableButton(drivePowerToggleButton);
            }
        }

        private void UpdateExitToWindowsButtonState()
        {
            // TODO
        }

        private void UpdateShutDownButtonState()
        {
            // TODO
        }

        private void exitToWindowsButton_Click(object sender, EventArgs e)
        {
            // TODO
        }

        private async void drivePowerToggleButton_Click(object sender, EventArgs e)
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
            catch (Exception)
            {
                // Unknown exception
                // TODO: Log
                popup.Close();
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
        }

        private void shutDownButton_Click(object sender, EventArgs e)
        {
            // TODO
        }
    }
}
