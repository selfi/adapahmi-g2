using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapaHMI
{
    class PitchCorrectionFile
    {
        private string pitchCorrectionFilePath;

        public PitchCorrectionFile(string pitchCorrectionFilePath)
        {
            if (!File.Exists(pitchCorrectionFilePath))
            {
                throw new FileNotFoundException();
            }
            this.pitchCorrectionFilePath = pitchCorrectionFilePath;
        }

        public double[] GetPitchCorrectionRatios()
        {
            string ratiosString = File.ReadAllText(pitchCorrectionFilePath);
            string[] ratiosStringArray = ratiosString.Split(',');
            double[] ratios = new double[ratiosStringArray.Length];
            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";
            nfi.NumberGroupSeparator = "";
            for (int i = 0; i < ratios.Length; i++)
            {
                double ratio;
                if (!double.TryParse(ratiosStringArray[i], NumberStyles.Float, nfi, out ratio))
                {
                    return new double[] { };
                }
                ratios[i] = ratio;
            }
            return ratios;
        }
    }
}
