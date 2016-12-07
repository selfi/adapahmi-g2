using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapaHMI
{
    public class EndStopPositionsFile
    {
        private string endStopPositionsFilePath;

        public EndStopPositionsFile(string endStopPositionsFilePath)
        {
            if (!File.Exists(endStopPositionsFilePath))
            {
                throw new FileNotFoundException();
            }
            this.endStopPositionsFilePath = endStopPositionsFilePath;
        }

        public double[] GetEndStopPositions()
        {
            string positionsString = File.ReadAllText(endStopPositionsFilePath);
            string[] positionsStringArray = positionsString.Split(',');
            double[] positions = new double[positionsStringArray.Length];
            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";
            nfi.NumberGroupSeparator = "";
            for (int i = 0; i < positions.Length; i++)
            {
                double position;
                if (!double.TryParse(positionsStringArray[i], NumberStyles.Float, nfi, out position))
                {
                    return new double[] { };
                }
                positions[i] = position;
            }
            return positions;
        }
    }
}
