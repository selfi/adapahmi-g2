using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SUSI;
using SUSI.Library;

using Advantech;
using Advantech.Adam;
using Advantech.Common;

namespace AdapaHMI.Resources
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
            // Set the input range of individual channels, but I can't make this work. Module does not respond to this command 
            //for (int i = 0; i < sensorCount; i++)
            //{
            //    if (!adamCom.AnalogInput(address).SetInputRange(i, Properties.Settings.Default.TemperatureSensorRangeCode))
            //    {
            //        adamCom.CloseComPort();
            //        return false;
            //    }

            //    await Task.Delay(500);
            //}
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
}
