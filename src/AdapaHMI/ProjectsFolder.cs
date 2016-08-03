using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Adapa;
using System.Globalization;

namespace AdapaHMI
{
    public class ProjectsFolder
    {
        private string projectsDirectoryPath;

        public ProjectsFolder(string projectsDirectoryPath)
        {
            if (!Directory.Exists(projectsDirectoryPath))
            {
                throw new DirectoryNotFoundException();
            }
            this.projectsDirectoryPath = projectsDirectoryPath;
        }

        public string[] GetProjectNames()
        {
            try
            {
                string[] directories = Directory.GetDirectories(projectsDirectoryPath);
                string[] directoryNames = directories.Select(dirPath => Path.GetFileName(dirPath)).ToArray();
                NaturalOrderComparer comparer = new NaturalOrderComparer();
                Array.Sort(directoryNames, comparer);
                return directoryNames;
            }
            catch
            {
                return new string[] { };
            }
        }

        public string[] GetPanelNames(string projectName)
        {
            try
            {
                string panelsDirectory = Path.Combine(projectsDirectoryPath, projectName);
                string[] directories = Directory.GetDirectories(panelsDirectory);
                string[] directoryNames = directories.Select(dirPath => Path.GetFileName(dirPath)).ToArray();
                NaturalOrderComparer comparer = new NaturalOrderComparer();
                Array.Sort(directoryNames, comparer);
                return directoryNames;
            }
            catch
            {
                return new string[] { };
            }
        }

        public double[] GetPanelPositions(string projectName, string panelName)
        {
            string panelPositionsFilePath = Path.Combine(projectsDirectoryPath, projectName, panelName, panelName + ".csv");
            try
            {
                string positionsString = File.ReadAllText(panelPositionsFilePath);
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
            catch
            {
                return new double[] { };
            }
        }

        public string[] GetPanelProjectionNames(string projectName, string panelName)
        {
            string panelDirectoryPath = Path.Combine(projectsDirectoryPath, projectName, panelName);
            try
            {
                string[] projectionFilePaths = Directory.GetFiles(panelDirectoryPath, "*.las", SearchOption.TopDirectoryOnly);
                string[] projectionNames = projectionFilePaths.Select(filePath => Path.GetFileName(filePath)).ToArray();
                NaturalOrderComparer comparer = new NaturalOrderComparer();
                Array.Sort(projectionNames, comparer);
                return projectionNames;
            }
            catch
            {
                return new string[] { };
            }
        }

        public string GetPanelProjectionPath(string projectName, string panelName, string projectionName)
        {
            return Path.Combine(projectsDirectoryPath, projectName, panelName, projectionName + ".las");
        }
    }
}
