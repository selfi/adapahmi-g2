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
    public partial class GeneralPage : UserControl
    {
        TemperatureStateManager temperatureStateManager;

        public GeneralPage(TemperatureStateManager temperatureStateManager)
        {
            InitializeComponent();

            this.temperatureStateManager = temperatureStateManager;
        }

        private void GeneralPage_Load(object sender, EventArgs e)
        {
            if (temperatureStateManager == null)
            {
                temperaturePanel.Visible = false;
            }
            else
            {
                UpdateTemperatureState();
                temperatureStateManager.PropertyChanged += TemperatureStateManager_PropertyChanged;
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
    }
}
