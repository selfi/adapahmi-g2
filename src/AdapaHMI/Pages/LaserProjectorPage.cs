using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Net;
using System.Threading;

using AdapaHMI.Controls;
using AdapaHMI.Managers;

namespace AdapaHMI.Pages
{
    public partial class LaserProjectorPage : UserControl
    {
        private LaserProjectorStateManager laserProjectorStateManager;

        public LaserProjectorPage(LaserProjectorStateManager laserProejctorStateManager)
        {
            InitializeComponent();

            this.laserProjectorStateManager = laserProejctorStateManager;
        }

        private void LaserProjectorPage_Load(object sender, EventArgs e)
        {
            laserProjectorStateManager.PropertyChanged += LaserProjectorStateManager_PropertyChanged;
            UpdateButtonStates();
        }

        private void LaserProjectorStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => LaserProjectorStateManager_PropertyChanged(sender, e)));
                return;
            }
            if (e.PropertyName == "PowerState")
            {
                UpdateButtonStates();
            }
        }

        private void UpdateButtonStates()
        {
            if (laserProjectorStateManager.PowerState != SystemState.OK)
            {
                DisableButton(laserProjectorOnButton);
                DisableButton(laserProjectorOffButton);
                DisableButton(laserProjectorCalibrateButton);
            }
            else
            {
                EnableButton(laserProjectorOnButton);
                EnableButton(laserProjectorOffButton);
                EnableButton(laserProjectorCalibrateButton);
            }
        }

        private void DisableButton(Button button)
        {
            button.FlatAppearance.BorderColor = Color.Silver;
            button.Enabled = false;
        }

        private void EnableButton(Button button)
        {
            button.FlatAppearance.BorderColor = SystemColors.Highlight;
            button.Enabled = true;
        }

        private void laserProjectorOnButton_Click(object sender, EventArgs e)
        {
            MessagePopup popup = new MessagePopup("Turning on projection...");
            popup.Show();
            try
            {
                laserProjectorStateManager.EnableProjection();
                popup.Close();
            }
            catch (TimeoutException)
            {
                popup.Close();
                TouchMessageBox.Show("Error", "Connection to laser projector timed out. Make sure it is connected and turned on.");
            }
            catch (InvalidOperationException)
            {
                // Don't do anything
                popup.Close();
            }
            catch (Exception ex)
            {
                // Unknown exception
                // TODO: Log
                popup.Close();
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
        }

        private void laserProjectorOffButton_Click(object sender, EventArgs e)
        {
            MessagePopup popup = new MessagePopup("Turning off projection...");
            popup.Show();
            try
            {
                laserProjectorStateManager.DisableProjection();
                popup.Close();
            }
            catch (TimeoutException)
            {
                popup.Close();
                TouchMessageBox.Show("Error", "Connection to laser projector timed out. Make sure it is connected and turned on.");
            }
            catch (InvalidOperationException)
            {
                // Don't do anything
                popup.Close();
            }
            catch (Exception ex)
            {
                // Unknown exception
                // TODO: Log
                popup.Close();
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
        }

        private void laserProjectorCalibrateButton_Click(object sender, EventArgs e)
        {
            MessagePopup popup = new MessagePopup("Starting laser projector calibration...");
            popup.Show();
            try
            {
                laserProjectorStateManager.Calibrate();
                popup.Close();
            }
            catch (TimeoutException)
            {
                popup.Close();
                TouchMessageBox.Show("Error", "Connection to laser projector timed out. Make sure it is connected and turned on.");
            }
            catch (InvalidOperationException)
            {
                // Don't do anything
                popup.Close();
            }
            catch (Exception ex)
            {
                // Unknown exception
                // TODO: Log
                popup.Close();
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
        }

        private void laserProjectorOpenLpmButton_Click(object sender, EventArgs e)
        {
            try
            {
                laserProjectorStateManager.OpenLPM();
            }
            catch (FileNotFoundException)
            {
                TouchMessageBox.Show("Error", "Could not find LPM.");
            }
            catch (Exception ex)
            {
                // Unknown exception
                // TODO: Log
                TouchMessageBox.Show("Error", "An unknown error occured.");
            }
        }     
    }
}
