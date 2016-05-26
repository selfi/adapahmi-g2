using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Globalization;
using System.Threading;
using System.Diagnostics;

namespace AdapaHMI.Pages
{
    public partial class SystemStatusPage : UserControl
    {
        private Color errorColor = Color.Red;
        private Color warningColor = Color.Gold;
        private Color okColor = Color.FromArgb(122, 201, 67);

        private TemperatureSensorModule temperatureSensorModule;
        private Label[] temperatureLabels;
        private System.Timers.Timer readTemperatureTimer;

        public SystemStatusPage()
        {
            InitializeComponent();
        }

        private void calibrateHomePositionButton_Click(object sender, EventArgs e)
        {
           
        }

        private void drivePowerButton_Click(object sender, EventArgs e)
        {
        }

        private void errorsInfoButton_Click(object sender, EventArgs e)
        {
        }
    }
}
