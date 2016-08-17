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
using System.Globalization;

namespace AdapaHMI.Pages.SystemStatus
{
    public partial class TemperaturePage : UserControl
    {
        TemperatureStateManager temperatureStateManager;

        TemperatureDisplayItem[] temperatureDisplayItems;

        public TemperaturePage(TemperatureStateManager temperatureStateManager)
        {
            InitializeComponent();

            this.temperatureStateManager = temperatureStateManager;

            string[] temperatureSensorNames = temperatureStateManager.GetTemperatureSensorNames();
            temperatureDisplayItems = new TemperatureDisplayItem[temperatureStateManager.Temperatures.Count];
            for (int i = 0; i < temperatureDisplayItems.Length; i++)
            {
                temperatureDisplayItems[i] = new TemperatureDisplayItem();
                if (i % 2 == 0) temperatureDisplayItems[i].BackColor = Color.WhiteSmoke;
                temperatureDisplayItems[i].Location = new Point(0, i * 50);
                temperatureDisplayItems[i].NameLabel.Text = temperatureSensorNames[i];
                this.Controls.Add(temperatureDisplayItems[i]);
            }
        }

        private void TemperaturePage_Load(object sender, EventArgs e)
        {
            temperatureStateManager.PropertyChanged += TemperatureStateManager_PropertyChanged;
            UpdateTemperature();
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
                case "Temperatures":
                case "TemperatureStates":
                    UpdateTemperature();
                    break;
            }
        }

        private void UpdateTemperature()
        {
            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";
            nfi.NumberGroupSeparator = "";
            nfi.NumberDecimalDigits = 1;

            for (int i = 0; i < temperatureDisplayItems.Length; i++)
            {
                if (temperatureStateManager.Temperatures[i] == double.NaN || temperatureStateManager.TemperatureStates[i] == SystemState.Unknown)
                {
                    temperatureDisplayItems[i].TemperatureLabel.Text = "- °C";
                }
                else
                {
                    temperatureDisplayItems[i].TemperatureLabel.Text = temperatureStateManager.Temperatures[i].ToString("F1", nfi) + " °C";
                }

                temperatureDisplayItems[i].TemperatureLabel.ForeColor = SystemStatusPage.GetStateColor(temperatureStateManager.TemperatureStates[i]);
                temperatureDisplayItems[i].TemperatureStatePictureBox.Image = SystemStatusPage.GetStateImage(temperatureStateManager.TemperatureStates[i]);
            }
        }
    }
}
