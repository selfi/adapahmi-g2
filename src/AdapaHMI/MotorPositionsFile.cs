using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Adapa.Serialization;

namespace AdapaHMI
{
    public class MotorPositionsFile : XmlSerializable<MotorPositionsFile>
    {
        public int[] Positions { get; set; }
        public int[] EncoderPositions { get; set; }
        public int[] TargetPositions { get; set; }
    }
}
