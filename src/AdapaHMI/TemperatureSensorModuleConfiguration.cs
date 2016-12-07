using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Adapa.Mould;
using Adapa.Serialization;

namespace AdapaHMI
{
    public class TemperatureSensorModuleConfiguration : XmlSerializable<TemperatureSensorModuleConfiguration>
    {
        public string PortName { get; set; }
        public int Address { get; set; }
        public double UpdatePeriod { get; set; }
        public TemperatureSensorType TemperatureSensorType { get; set; }
        public int[] TemperatureChannels { get; set; } 
        public string[] TemperatureSensorNames { get; set; }
        public double[] TemperatureWarningOnLevels { get; set; }
        public double[] TemperatureWarningOffLevels { get; set; }
        public double[] TemperatureErrorOnLevels { get; set; }
        public double[] TemperatureErrorOffLevels { get; set; }
    }
}
