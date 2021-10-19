using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapaHMI.Managers
{
    class PitchCorrectionManager
    {
        private PitchCorrectionFile pitchCorrectionFile;
        private ShapeManager shapeManager;

        public PitchCorrectionManager(PitchCorrectionFile pitchCorrectionFile, ShapeManager shapeManager)
        {
            if (pitchCorrectionFile == null) throw new ArgumentException();
            if (shapeManager == null) throw new ArgumentNullException();
            this.pitchCorrectionFile = pitchCorrectionFile;
            this.shapeManager = shapeManager;
        }

        public void LoadPitchCorrectionRatios()
        {
            double[] ratios;
            try
            {
                ratios = pitchCorrectionFile.GetPitchCorrectionRatios();
            }
            catch (Exception ex)
            {
                throw new IOException("", ex);
            }
            shapeManager.SetPitchCorrectionRatios(ratios); //Will throw ArgumentExceptiin if ratios are invalid
        }
    }
}
