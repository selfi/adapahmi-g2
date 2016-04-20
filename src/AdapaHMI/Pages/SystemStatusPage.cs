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

            IninitalizeTemperatureSensorModule();
        }

        void IninitalizeTemperatureSensorModule()
        {
            if (Properties.Settings.Default.TemperatureSensorModuleAvailable)
            {
                temperatureSensorModule = new TemperatureSensorModule(Properties.Settings.Default.TemperatureSensorModuleComPortNumber, Properties.Settings.Default.TemperatureSensorCount);

                temperatureLabels = new Label[Properties.Settings.Default.TemperatureSensorCount];
                readTemperatureTimer = new System.Timers.Timer();

                for (int i = 0; i < Properties.Settings.Default.TemperatureSensorCount; i++)
                {
                    temperatureLabels[i] = new Label();
                    temperatureLabels[i].Size = new Size(200, 44);
                    temperatureLabels[i].Location = new Point(812, 55 + i * 56);
                    temperatureLabels[i].TextAlign = ContentAlignment.MiddleCenter;
                    temperatureLabels[i].Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    temperatureLabels[i].ForeColor = Color.White;

                    temperatureLabels[i].BackColor = errorColor;
                    temperatureLabels[i].Text = "-";

                    this.Controls.Add(temperatureLabels[i]);
                }

                readTemperatureTimer.Elapsed += readTemperatureTimer_Elapsed;
                readTemperatureTimer.Interval = 500;

                Thread temperatureSensorModuleInitThread = new Thread(() => {
                    if (temperatureSensorModule.Connect())
                    {
                        readTemperatureTimer.Enabled = true;
                    }
                });

                temperatureSensorModuleInitThread.Start();
            }
        }

        void readTemperatureTimer_Elapsed(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => readTemperatureTimer_Elapsed(sender, e)));
                return;
            }

            for (int i = 0; i < Properties.Settings.Default.TemperatureSensorCount; i++)
            {
                float temperature;
                if (temperatureSensorModule.GetTemperature(i, out temperature))
                {
                    UpdateTemperatureLabel(i, temperature);
                }
                else
                {
                    temperatureLabels[i].BackColor = errorColor;
                    temperatureLabels[i].Text = "-";
                }
            }
        }

        void UpdateTemperatureLabel(int index, float temperature)
        {
            if (temperature > Properties.Settings.Default.TemperatureSensorErrorLevel)
            {
                temperatureLabels[index].BackColor = errorColor;
            }
            else if (temperature > Properties.Settings.Default.TemperatureSensorWarningLevel)
            {
                temperatureLabels[index].BackColor = warningColor;
            }
            else
            {
                temperatureLabels[index].BackColor = okColor;
            }
            temperatureLabels[index].Text = temperature.ToString("F1") + " °C";
        }

        void MotorController_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MotorController_PropertyChanged(sender, e)));
                return;
            }

            UpdateStatusControls();
        }

        private void UpdateStatusControls()
        {
            // Home calibration needed
            
            // Drive power
           
            // Errors
            
            // Drive power loss
           
            // Motor not responding
           
            // Movement controller not responding
           
            // Motor encoder misalignment
            
            // Motor driver over current
            
            // Motor over temperature
            
            // Motor driver fault
            
        }

        private void calibrateHomePositionButton_Click(object sender, EventArgs e)
        {
           
        }

        private bool LoadHomeOffsets(out int[] offsets)
        {
            try
            {
                string offsetsString;
                using (StreamReader offsetsReader = new StreamReader(Properties.Settings.Default.HomeOffsetsPath))
                {
                    offsetsString = offsetsReader.ReadToEnd();
                }
                string[] offsetsStringArray = offsetsString.Split(',');
                if (offsetsStringArray.Length != Properties.Settings.Default.MotorCount)
                {
                    offsets = null;
                    return false;
                }
                offsets = new int[offsetsStringArray.Length];
                for (int i = 0; i < offsets.Length; i++)
                {
                    double positionMM;
                    NumberFormatInfo nfi = new NumberFormatInfo();
                    nfi.NumberDecimalSeparator = ".";
                    nfi.NumberGroupSeparator = "";
                    nfi.NumberDecimalDigits = 2;
                    if (!double.TryParse(offsetsStringArray[i], System.Globalization.NumberStyles.Float, nfi, out positionMM) || positionMM > Properties.Settings.Default.ActuatorTravel)
                    {
                        offsets = null;
                        return false;
                    }
                    offsets[i] = (int)Math.Round((positionMM / Properties.Settings.Default.ActuatorLead) * Properties.Settings.Default.MotorStepsPerRevolution);
                }
                return true;
            }
            catch
            {
                offsets = null;
                return false;
            }
        }

        private void drivePowerButton_Click(object sender, EventArgs e)
        {
        }

        private void errorsInfoButton_Click(object sender, EventArgs e)
        {
 
        }

        /// <summary>
        /// e.g. 1,3,5,6,7,8,9,10,12
        /// becomes
        /// (1,1),(3,3),(5,10),(12,12)
        /// </summary>
        private static IEnumerable<Tuple<int, int>> RangeFromNumbers(IEnumerable<int> numberList)
        {
            Tuple<int, int> currentRange = null;
            foreach (var num in numberList)
            {
                if (currentRange == null)
                {
                    currentRange = Tuple.Create(num, num);
                }
                else if (currentRange.Item2 == num - 1)
                {
                    currentRange = Tuple.Create(currentRange.Item1, num);
                }
                else
                {
                    yield return currentRange;
                    currentRange = Tuple.Create(num, num);
                }
            }
            if (currentRange != null)
            {
                yield return currentRange;
            }
        }
    }
}
