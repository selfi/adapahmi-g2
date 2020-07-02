using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Adapa;
using Adapa.Serialization;
using System.Globalization;
using Adapa.Cryptography;
using System.Security.Cryptography;
using System.Diagnostics;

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
            string[] directories = Directory.GetDirectories(projectsDirectoryPath);
            string[] directoryNames = directories.Select(dirPath => Path.GetFileName(dirPath)).ToArray();
            NaturalOrderComparer comparer = new NaturalOrderComparer();
            Array.Sort(directoryNames, comparer);
            return directoryNames;
        }

        public string[] GetPanelNames(string projectName)
        {
            string panelsDirectory = Path.Combine(projectsDirectoryPath, projectName);
            string[] directories = Directory.GetDirectories(panelsDirectory);
            string[] directoryNames = directories.Select(dirPath => Path.GetFileName(dirPath)).ToArray();
            NaturalOrderComparer comparer = new NaturalOrderComparer();
            Array.Sort(directoryNames, comparer);
            return directoryNames;
        }

#if CSV
        public double[] GetPanelPositions(string projectName, string panelName)
        {
            string panelPositionsFilePath = Path.Combine(projectsDirectoryPath, projectName, panelName, panelName + ".csv");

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
                    throw new ArgumentException("A position from the file cannot be interpreted correctly");
                }
                positions[i] = position;
            }
            return positions;
        }
#endif

            /// <summary>
            /// Verifies the XML, if valid returns Actuators, which is a list of Actuator objects, holding the travel and id.
            /// </summary>
            /// <param name="projectName"></param>
            /// <param name="panelName"></param>
            /// <returns></returns>
        public XmlSerializableActuatorPositions GetXmlElements(string projectName, string panelName)
        {
            string panelPositionsFilePath = Path.Combine(projectsDirectoryPath, projectName, panelName, panelName + ".xml");

            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(panelPositionsFilePath);

            CspParameters cspParams = new CspParameters();
            cspParams.KeyContainerName = "ADAPA_KEY";
            RSACryptoServiceProvider rsaKey = new RSACryptoServiceProvider(cspParams);

            if (SecureXml.VerifyXml(xmlDocument, rsaKey))
            {
                XmlSerializableActuatorPositions serializer = XmlSerializableActuatorPositions.Load(panelPositionsFilePath);
                return serializer;
            }
            else
            {
                throw (new FileLoadException("Panel could not be verified"));
            }
        }

        public bool VerifyPanelMouldID(string mouldID)
        {
            return string.Equals(mouldID, Properties.Settings.Default.MouldID);
        }

        public bool VerifyPanelPositions(Actuators actuatorsList)
        {
            bool valid = true;
            foreach (var act in actuatorsList)
            {
                if (act.Position > Properties.Settings.Default.ActuatorTravel)
                {
                    valid = false;
                }
            }
            return valid;
        }

        public string[] GetPanelProjectionNames(string projectName, string panelName)
        {
            string panelDirectoryPath = Path.Combine(projectsDirectoryPath, projectName, panelName);

            string[] projectionFilePaths = Directory.GetFiles(panelDirectoryPath, "*.las", SearchOption.TopDirectoryOnly);
            string[] projectionNames = projectionFilePaths.Select(filePath => Path.GetFileNameWithoutExtension(filePath)).ToArray();
            NaturalOrderComparer comparer = new NaturalOrderComparer();
            Array.Sort(projectionNames, comparer);
            return projectionNames;
        }

        public string GetPanelProjectionPath(string projectName, string panelName, string projectionName)
        {
            return Path.Combine(projectsDirectoryPath, projectName, panelName, projectionName + ".las");
        }
    }
}
