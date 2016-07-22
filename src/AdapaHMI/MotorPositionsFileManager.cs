using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace AdapaHMI
{
    public class MotorPositionsFileManager
    {
        /// <summary>
        /// Positions.
        /// </summary>
        public List<int> Positions { get; private set; }
        /// <summary>
        /// Encoder positions.
        /// </summary>
        public List<int> EncoderPositions { get; private set; }
        /// <summary>
        /// Target position.
        /// </summary>
        public List<int> TargetPositions { get; private set; }

        private string positionsDirectoryPath = null;

        private string filenamePrefix = "MotorPositions";
        private string filenamePostfix = ".xml";

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool FlushFileBuffers(SafeFileHandle hFile);

        /// <summary>
        /// // TODO
        /// </summary>
        /// <param name="positionsDirectoryPath"></param>
        public MotorPositionsFileManager(string positionsDirectoryPath)
        {
            if (positionsDirectoryPath == null) throw new ArgumentNullException();

            if (!Directory.Exists(positionsDirectoryPath))
            {
                Directory.CreateDirectory(positionsDirectoryPath);
            }

            this.positionsDirectoryPath = positionsDirectoryPath;

            Positions = new List<int>();
            EncoderPositions = new List<int>();
            TargetPositions = new List<int>();
        }
        /// <summary>
        /// // TODO
        /// </summary>
        public void Save()
        {
            // Get highest index
            List<KeyValuePair<int, string>> positionsIndexFilenamePairs = GetSortedIndexFilenamePairs();
            int indexToWrite = 0;
            if (positionsIndexFilenamePairs.Count != 0)
            {
                indexToWrite = positionsIndexFilenamePairs[0].Key + 1;
            }

            // Write file with highest index + 1
            MotorPositionsFile positionsFile = new MotorPositionsFile();
            positionsFile.Positions = Positions.ToArray();
            positionsFile.EncoderPositions = EncoderPositions.ToArray();
            positionsFile.TargetPositions = TargetPositions.ToArray();

            string writePath = Path.Combine(positionsDirectoryPath, filenamePrefix + indexToWrite.ToString() + filenamePostfix);
            positionsFile.Save(writePath);
            using (FileStream fileStream = File.Open(writePath, FileMode.Open))
            {
                bool result = FlushFileBuffers(fileStream.SafeFileHandle);
                Debug.Assert(result);
            }

            if (indexToWrite != 0)
            {
                // Delete other files
                for (int i = 0; i < positionsIndexFilenamePairs.Count; i++)
                {
                    try
                    {
                        File.Delete(Path.Combine(positionsDirectoryPath, positionsIndexFilenamePairs[i].Value));
                        positionsIndexFilenamePairs.RemoveAt(i);
                        i--;
                    }
                    catch
                    {
                    }
                }

                // Change to index 0
                if (positionsIndexFilenamePairs.Count == 0)
                {
                    try
                    {
                        string newPath = Path.Combine(positionsDirectoryPath, filenamePrefix + "0" + filenamePostfix);
                        positionsFile.Save(newPath);
                        using (FileStream fileStream = File.Open(newPath, FileMode.Open))
                        {
                            bool result = FlushFileBuffers(fileStream.SafeFileHandle);
                            Debug.Assert(result);
                        }
                        File.Delete(Path.Combine(positionsDirectoryPath, filenamePrefix + indexToWrite.ToString() + filenamePostfix));
                    }
                    catch
                    {
                    }
                }
            }
        }
        /// <summary>
        /// // TODO
        /// </summary>
        /// <returns></returns>
        public bool Load()
        {
            List<KeyValuePair<int, string>> positionsIndexFilenamePairs = GetSortedIndexFilenamePairs();
            if (positionsIndexFilenamePairs.Count == 0) return false;

            // Get MotorPositionsFile from file with highest index
            MotorPositionsFile positionsFile = null;
            try
            {
                positionsFile = MotorPositionsFile.Load(Path.Combine(positionsDirectoryPath, positionsIndexFilenamePairs[0].Value));
            }
            catch (InvalidOperationException)
            {
                // XML file not valid
            }

            // Add new data if file was valid
            if (positionsFile != null)
            {
                Positions.Clear();
                EncoderPositions.Clear();
                TargetPositions.Clear();

                Positions.AddRange(positionsFile.Positions);
                EncoderPositions.AddRange(positionsFile.EncoderPositions);
                TargetPositions.AddRange(positionsFile.TargetPositions);
            }

            // Try to delete positions file if it was not valid together with all other positions files
            for (int i = 0; i < positionsIndexFilenamePairs.Count; i++)
            {
                if (i == 0 && positionsFile != null) continue;

                try
                {
                    File.Delete(Path.Combine(positionsDirectoryPath, positionsIndexFilenamePairs[i].Value));
                    positionsIndexFilenamePairs.RemoveAt(i);
                    i--;
                }
                catch
                {
                }
            }

            // If file is valid, it's index is not 0, and there are no other positions files, copy it to file with index 0, and delete the higher index file
            if (positionsFile != null && positionsIndexFilenamePairs.Count == 1 && positionsIndexFilenamePairs[0].Key != 0)
            {
                try
                {
                    string newPath = Path.Combine(positionsDirectoryPath, filenamePrefix + "0" + filenamePostfix);
                    positionsFile.Save(newPath);
                    using (FileStream fileStream = File.Open(newPath, FileMode.Open))
                    {
                        bool result = FlushFileBuffers(fileStream.SafeFileHandle);
                        Debug.Assert(result);
                    }
                    File.Delete(Path.Combine(positionsDirectoryPath, positionsIndexFilenamePairs[0].Value));
                }
                catch
                {
                }
            }

            return positionsFile != null;
        }

        /// <summary>
        /// // TODO
        /// </summary>
        /// <returns></returns>
        private List<KeyValuePair<int, string>> GetSortedIndexFilenamePairs()
        {
            // Get file names of all .xml files that starts with "MotorPositions"
            string[] positionsFilePaths = Directory.GetFiles(positionsDirectoryPath, filenamePrefix + "*" + filenamePostfix, SearchOption.TopDirectoryOnly);

            // Return empty list if there aren't any
            if (positionsFilePaths.Length == 0)
            {
                return new List<KeyValuePair<int, string>>();
            }

            List<KeyValuePair<int, string>> indexFilenamePairs = new List<KeyValuePair<int, string>>(positionsFilePaths.Length);

            // Get indices for all files.
            for (int i = 0; i < positionsFilePaths.Length; i++)
            {
                string filename = Path.GetFileName(positionsFilePaths[i]);
                string indexString = filename.Substring(filenamePrefix.Length, filename.Length - filenamePrefix.Length - filenamePostfix.Length);
                int index;
                if (int.TryParse(indexString, out index))
                {
                    indexFilenamePairs.Add(new KeyValuePair<int, string>(index, filename));
                }
            }

            // Return false if none of the files had a valid index
            if (indexFilenamePairs.Count == 0) return indexFilenamePairs;

            // Sort so highest file index have lowest index in the list
            indexFilenamePairs.Sort(delegate (KeyValuePair<int, string> x, KeyValuePair<int, string> y)
            {
                if (x.Key == y.Key) return 0;
                else if (x.Key > y.Key) return -1;
                else return 1;
            });

            return indexFilenamePairs;
        }
    }
}
