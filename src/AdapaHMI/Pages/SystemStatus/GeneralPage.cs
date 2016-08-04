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

namespace AdapaHMI.Pages.SystemStatus
{
    public partial class GeneralPage : UserControl
    {
        TemperatureStateManager temperatureStateManager;
        LaserProjectorStateManager laserProjectorStateManager;

        public GeneralPage(TemperatureStateManager temperatureStateManager, LaserProjectorStateManager laserProjectorStateManager)
        {
            InitializeComponent();

            this.temperatureStateManager = temperatureStateManager;
            this.laserProjectorStateManager = laserProjectorStateManager;

            if (laserProjectorStateManager == null)
            {
                laserProjectorPanel.Visible = false;
                temperaturePanel.Location = new Point(temperaturePanel.Location.X, temperaturePanel.Location.Y - laserProjectorPanel.Height);
            }
            else
            {
                UpdateLaserProjectorState();
            }

            if (temperatureStateManager == null)
            {
                temperaturePanel.Visible = false;
            }
            else
            {
                UpdateTemperatureState();
            } 
        }

        private void GeneralPage_Load(object sender, EventArgs e)
        {
            if (temperatureStateManager != null)
            {
                temperatureStateManager.PropertyChanged += TemperatureStateManager_PropertyChanged;
            }
            if (laserProjectorStateManager != null)
            {
                laserProjectorStateManager.PropertyChanged += LaserProjectorStateManager_PropertyChanged;
            }
        }

        private void TemperatureStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => TemperatureStateManager_PropertyChanged(sender, e)));
                return;
            }
            UpdateTemperatureState();
        }
        private void UpdateTemperatureState()
        {
            temperatureStatePictureBox.Image = SystemStatusPage.GetStateImage(temperatureStateManager.State);
        }

        private void LaserProjectorStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => LaserProjectorStateManager_PropertyChanged(sender, e)));
                return;
            }
            UpdateLaserProjectorState();
        }
        private void UpdateLaserProjectorState()
        {
            laserProjectorStatePictureBox.Image = SystemStatusPage.GetStateImage(laserProjectorStateManager.State);
            laserProjectorCheckButton.Visible = (laserProjectorStateManager.State == SystemState.Error);
        }
        private void laserProjectorCheckButton_Click(object sender, EventArgs e)
        {
            MessagePopup popup = new MessagePopup("Checking connection to laser projector...");
            popup.Show();
            try
            {
                laserProjectorStateManager.DisableProjection();
                popup.Close();
            }
            catch (Exception ex) when (ex is InvalidOperationException || ex is TimeoutException)
            {
                // These are expected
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
    }
}
