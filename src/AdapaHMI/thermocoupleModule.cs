using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Advantech.Common;
using Advantech.Adam;

namespace AdapaHMI
{
    class thermocoupleModule
    {
        class TemperatureSensorModule
        {
            private int address;
            private int portNumber;
            private int sensorCount;
            private AdamCom adamCom;
            private Adam4000Config adamConfig;

            public TemperatureSensorModule(int portNumber, int sensorCount, int address = 0)
            {
                this.address = address;
                this.portNumber = portNumber;
                this.sensorCount = sensorCount;
                adamCom = new AdamCom(portNumber);
                adamCom.Checksum = false;
            }

            public bool Disconnect()
            {
                return adamCom.CloseComPort();
            }

            public bool IsConnected
            {
                get
                {
                    return adamCom.IsOpen;
                }
            }

            public bool Connect()
            {
                if (!adamCom.OpenComPort()) return false;
                if (!adamCom.SetComPortState(Baudrate.Baud_9600, Databits.Eight, Parity.None, Stopbits.One))
                {
                    adamCom.CloseComPort();
                    return false;
                }
                if (!adamCom.SetComPortTimeout(500, 500, 0, 500, 0))
                {
                    adamCom.CloseComPort();
                    return false;
                }
                if (!adamCom.Configuration(address).GetModuleConfig(out adamConfig))
                {
                    adamCom.CloseComPort();
                    return false;
                }
                if (adamConfig.Format != Adam4000_DataFormat.EngineerUnit)
                {
                    adamConfig.Format = Adam4000_DataFormat.EngineerUnit;
                    if (!adamCom.Configuration(address).SetModuleConfig(adamConfig))
                    {
                        adamCom.CloseComPort();
                        return false;
                    }
                }
                for (int i = 0; i < sensorCount; i++)
                {
                    if (!adamCom.AnalogInput(address).SetInputRange(i, Properties.Settings.Default.TemperatureSensorRangeCode))
                    {
                        adamCom.CloseComPort();
                        return false;
                    }

                    //Thread.Sleep(500);
                }
                return true;
            }

            public bool GetTemperature(int channel, out float temperature)
            {
                Adam4000_ChannelStatus status;

                if (!adamCom.AnalogInput(address).GetValue(channel, out temperature, out status))
                {
                    return false;
                }
                if (status != Adam4000_ChannelStatus.Normal)
                {
                    return false;
                }
                return true;
            }
        }

        public thermocoupleModule()
        { }

        private TemperatureSensorModule temperatureSensorModule;
        //private Label[] temperatureLabels;
        private System.Timers.Timer readTemperatureTimer;

        void IninitalizeTemperatureSensorModule()
        {
            if (Properties.Settings.Default.TemperatureSensorModuleAvailable)
            {
                temperatureSensorModule = new TemperatureSensorModule(Properties.Settings.Default.TemperatureSensorModuleComPortNumber, Properties.Settings.Default.TemperatureSensorCount);

                //temperatureLabels = new Label[Properties.Settings.Default.TemperatureSensorCount];
                readTemperatureTimer = new System.Timers.Timer();

                for (int i = 0; i < Properties.Settings.Default.TemperatureSensorCount; i++)
                {
                    //temperatureLabels[i] = new Label();
                    //temperatureLabels[i].Size = new Size(200, 44);
                    //temperatureLabels[i].Location = new Point(812, 55 + i * 56);
                    //temperatureLabels[i].TextAlign = ContentAlignment.MiddleCenter;
                    //temperatureLabels[i].Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    //temperatureLabels[i].ForeColor = Color.White;

                    //temperatureLabels[i].BackColor = errorColor;
                    //temperatureLabels[i].Text = "-";

                    //this.Controls.Add(temperatureLabels[i]);
                }

                readTemperatureTimer.Elapsed += readTemperatureTimer_Elapsed;
                readTemperatureTimer.Interval = 500;

                //Thread temperatureSensorModuleInitThread = new Thread(() => {
                //    if (temperatureSensorModule.Connect())
                //    {
                //        readTemperatureTimer.Enabled = true;
                //    }
                //});

                //temperatureSensorModuleInitThread.Start();
            }
        }

        void readTemperatureTimer_Elapsed(object sender, EventArgs e)
        {
            //if (InvokeRequired)
            //{
            //    BeginInvoke((Action)(() => readTemperatureTimer_Elapsed(sender, e)));
            //    return;
            //}

            //for (int i = 0; i < Properties.Settings.Default.TemperatureSensorCount; i++)
            //{
            //    float temperature;
            //    if (temperatureSensorModule.GetTemperature(i, out temperature))
            //    {
            //        UpdateTemperatureLabel(i, temperature);
            //    }
            //    else
            //    {
            //        temperatureLabels[i].BackColor = errorColor;
            //        temperatureLabels[i].Text = "-";
            //    }
            //}
        }

        void UpdateTemperatureLabel(int index, float temperature)
        {
            if (temperature > Properties.Settings.Default.TemperatureSensorErrorLevel)
            {
                //temperatureLabels[index].BackColor = errorColor;
            }
            else if (temperature > Properties.Settings.Default.TemperatureSensorWarningLevel)
            {
                //temperatureLabels[index].BackColor = warningColor;
            }
            else
            {
                //temperatureLabels[index].BackColor = okColor;
            }
            //temperatureLabels[index].Text = temperature.ToString("F1") + " °C";
        }
    }
}
