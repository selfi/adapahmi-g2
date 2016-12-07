using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using AdapaHMI.Controls;
using AdapaHMI.Managers;
using System.Diagnostics;

namespace AdapaHMI.Pages.SystemStatus
{
    public partial class LaserProjectorPage : UserControl
    {
        LaserProjectorStateManager laserProjectorStateManager;

        public LaserProjectorPage(LaserProjectorStateManager laserProjectorStateManager)
        {
            InitializeComponent();

            this.laserProjectorStateManager = laserProjectorStateManager;
        }

        private void LaserProjectorPage_Load(object sender, EventArgs e)
        {
            laserProjectorStateManager.PropertyChanged += LaserProjectorStateManager_PropertyChanged;

            UpdatePowerState();
            UpdateRespondingState();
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
                case "PowerState":
                    UpdatePowerState();
                    UpdateRespondingState();
                    break;
                case "RespondingState":
                    UpdateRespondingState();
                    break;
            }
        }

        private void UpdatePowerState()
        {
            powerStatePictureBox.Image = SystemStatusPage.GetStateImage(laserProjectorStateManager.PowerState);
        }

        private void UpdateRespondingState()
        {
            respondingStatePictureBox.Image = SystemStatusPage.GetStateImage(laserProjectorStateManager.RespondingState);
            checkRespondingButton.Visible = laserProjectorStateManager.RespondingState != SystemState.OK && laserProjectorStateManager.PowerState == SystemState.OK;
        }

        private void checkRespondingButton_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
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
                    MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing check responding button in LaserProjectorPage (under SystemStatus):" + Environment.NewLine + ex.ToString());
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
