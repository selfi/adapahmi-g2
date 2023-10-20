using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Adapa;
using AdapaHMI.Managers;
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
            return GetPanelPositions(panelPositionsFilePath);
        }

        public double[] GetPanelPositions(string projectName, string sequenceName, string panelName)
        {
            string panelPositionsFilePath = Path.Combine(projectsDirectoryPath, projectName, sequenceName, panelName, panelName + ".csv");
            return GetPanelPositions(panelPositionsFilePath);
        }

        public double[] GetPanelPositions(string panelPositionsFilePath)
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

            if (SecureXml.VerifyXml(xmlDocument))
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
            return GetPanelProjectionNames(panelDirectoryPath);
        }

        public string[] GetPanelProjectionNames(string projectName, string sequenceName, string panelName)
        {
            string panelDirectoryPath = Path.Combine(projectsDirectoryPath, projectName, sequenceName, panelName);
            return GetPanelProjectionNames(panelDirectoryPath);
        }

        public string[] GetPanelProjectionNames(string panelDirectoryPath)
        {
            string[] projectionFilePaths = Directory.GetFiles(panelDirectoryPath, "*.dxf", SearchOption.TopDirectoryOnly); //Find .dxf files
            projectionFilePaths = projectionFilePaths.Concat(Directory.GetFiles(panelDirectoryPath, "*.las", SearchOption.TopDirectoryOnly)).ToArray(); // Find and add .las files
            string[] projectionNames = projectionFilePaths.Select(filePath => Path.GetFileNameWithoutExtension(filePath)).ToArray();
            NaturalOrderComparer comparer = new NaturalOrderComparer();
            Array.Sort(projectionNames, comparer);
            return projectionNames;
        }

        public string GetPanelProjectionPath(string projectName, string sequenceName, string panelName, string projectionName)
        {
            return GetPanelProjectionPath(Path.Combine(projectsDirectoryPath, projectName, sequenceName, panelName, projectionName));
        }

        public string GetPanelProjectionPath(string projectName, string panelName, string projectionName)
        {
            return GetPanelProjectionPath(Path.Combine(projectsDirectoryPath, projectName, panelName, projectionName)); 
        }

        public string GetPanelProjectionPath(string path)
        {
            var pathDxf = Path.Combine(path + ".dxf");
            var pathLas = Path.Combine(path + ".las");
            if (File.Exists(pathDxf))
            {
                return pathDxf;
            }
            else if (File.Exists(pathLas))
            {
                return pathLas;
            }
            else
            {
                throw new ArgumentException("No such projection file exists");
            }
        }



        public bool isSequence(string projectName, string sequenceName)
        {
            string panelPositionsFilePath = Path.Combine(projectsDirectoryPath, projectName, sequenceName, sequenceName + ".xml");
            return (File.Exists(panelPositionsFilePath));
        }

        public SequenceStruct GetSequence(string projectName, string sequenceName)
        {
            if (!isSequence(projectName, sequenceName)) throw new FileNotFoundException("The sequence file for "+ sequenceName + " could not be found");

            string panelPositionsFilePath = Path.Combine(projectsDirectoryPath, projectName, sequenceName, sequenceName + ".xml");

            XmlDocument sequenceDoc = new XmlDocument();
            sequenceDoc.Load(panelPositionsFilePath);

            XmlNode panelsNode = sequenceDoc.DocumentElement.SelectSingleNode("/Panels");
            var count = panelsNode.ChildNodes.Count;
            string[] panelsSequence = new string[count];
            for (int i = 0; i < count; i++)
            {
                panelsSequence[i] = panelsNode.ChildNodes[i].InnerText;
            }
            return new SequenceStruct(panelsSequence, sequenceName);
        }
    }
}
