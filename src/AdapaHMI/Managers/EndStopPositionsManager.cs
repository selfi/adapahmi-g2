using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapaHMI.Managers
{
    public class EndStopPositionsManager
    {
        private EndStopPositionsFile endStopPositionsFile;
        private ShapeManager shapeManager;

        public EndStopPositionsManager(EndStopPositionsFile endStopPositionsFile, ShapeManager shapeManager)
        {
            if (endStopPositionsFile == null) throw new ArgumentNullException();
            if (shapeManager == null) throw new ArgumentNullException();
            this.endStopPositionsFile = endStopPositionsFile;
            this.shapeManager = shapeManager;
        }

        public void LoadEndStopPositions()
        {
            double[] endStopPositions;
            try
            {
                endStopPositions = endStopPositionsFile.GetEndStopPositions();
            }
            catch (Exception ex)
            {
                throw new IOException("", ex);
            }
            shapeManager.SetEndStopPositions(endStopPositions); // Will throw ArgumentException if positions are invalid
        }
    }
}
