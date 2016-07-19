using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using SUSI;
using SUSI.Library;

using Advantech;
using Advantech.Adam;
using Advantech.Common;
using System.Collections.ObjectModel;

namespace AdapaHMI
{
    public class ThermocoupleModule: TemperatureSensorDevice
    {
        private int address;
        private int portNumber;
        private int sensorCount;
        private AdamCom adamCom;
        private Adam4000Config adamConfig;

        protected List<float> temperatureList;
        public ReadOnlyCollection<float> TemperatureList
        {
            get
            {
                return temperatureList.AsReadOnly();
            }
        }

        private float maximumTemperature = Properties.Settings.Default.MaximumMouldOperatingTemperature;
        private float changeThreshold = Properties.Settings.Default.TemperatureChangeThreshold;

        #region Properties
        private bool channelsResponding = true;
        public bool ChannelsResponding
        {
            get
            {
                return channelsResponding;
            }
            private set
            {
                if (channelsResponding != value)
                {
                    OnPropertyChanged("ChannelsNotResponding");
                    channelsResponding = value;
                }
            }
        }

        protected bool maximumTemperatureExceeded = false;
        public bool MaximumTemperatureExceeded
        {
            get
            {
                return maximumTemperatureExceeded;
            }
            protected set
            {
                if (maximumTemperatureExceeded != value)
                {
                    maximumTemperatureExceeded = value;
                    OnPropertyChanged("MaxTemperatureExceeded");
                }
            }
        }
        #endregion

        public ThermocoupleModule(int portNumber, int sensorCount, int address = 0, int measurementInterval = 500) 
        {
            temperatureList = new List<float>();
            this.measurementInterval = measurementInterval;

            for (int i = 0; i < Properties.Settings.Default.TemperatureChannels.Count; i++)
            {
                temperatureList.Add(float.NaN);
            }

            this.address = address;
            this.portNumber = portNumber;
            this.sensorCount = sensorCount;
            adamCom = new AdamCom(portNumber);
            adamCom.Checksum = false;
            ininitalizeTemperatureSensor();
            initializeTimer();
        }

        protected async void ininitalizeTemperatureSensor()
        {
            if(!(await Connect()))
            {
                OnPropertyChanged("TemperatureSensorNotInitialized");
            }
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

        public async Task<bool> Connect()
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
            //Set the input range of individual channels, but I can't make this work. Module does not respond to this command 
            for (int i = 0; i < sensorCount; i++)
            {
                if (!adamCom.AnalogInput(address).SetInputRange(i, Properties.Settings.Default.TemperatureSensorRangeCode))
                {
                    adamCom.CloseComPort();
                    return false;
                }
                await Task.Delay(500);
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

        protected override void readTemperatures()
        {
            bool updateNeeded = false;
            bool measurementSuccesful = true;

            for (int i = 0; i < (Properties.Settings.Default.TemperatureChannels.Count); i++)
            {
                float temperature;
                if (GetTemperature(i, out temperature))
                {
                    if ((temperature > (temperatureList[i] + changeThreshold)) || (temperature < (temperatureList[i] - changeThreshold)) || float.IsNaN(TemperatureList[i]))
                    {
                        temperatureList[i] = temperature;
                        updateNeeded = true;
                    }
                }
                else
                {
                    temperatureList[i] = float.NaN;
                    measurementSuccesful = false;
                }
            }
            ChannelsResponding = measurementSuccesful;
            if (updateNeeded)
            {
                OnPropertyChanged("TemperatureChanged");
                MaximumTemperatureExceeded = temperatureList.Exists(t => t > maximumTemperature);
            }
        }
    }
}
