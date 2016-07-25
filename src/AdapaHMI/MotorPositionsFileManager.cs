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
        /// Creates a new motor positions file manager.
        /// </summary>
        /// <exception cref="ArgumentNullException">positionsDirectoryPath is null.</exception>
        /// <exception cref="IOException">The directory specified by positionsDirectoryPath is a file.</exception>
        /// <exception cref="IOException">The network name is not known.</exception>
        /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
        /// <exception cref="ArgumentException">positionsDirectoryPath is a zero-length string, contains only white space, or contains one or more invalid characters. You can query for invalid characters by using the System.IO.Path.GetInvalidPathChars method.</exception>
        /// <exception cref="ArgumentException">positionsDirectoryPath is prefixed with, or contains, only a colon character (:).</exception>
        /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length. For example, on Windows-based platforms, paths must be less than 248 characters and file names must be less than 260 characters.</exception>
        /// <exception cref="DirectoryNotFoundException">The specified path is invalid (for example, it is on an unmapped drive).</exception>
        /// <exception cref="NotSupportedException">positionsDirectoryPath contains a colon character (:) that is not part of a drive label ("C:\").</exception>
        /// <param name="positionsDirectoryPath">Path to the directory where motor positions are stored.</param>
        public MotorPositionsFileManager(string positionsDirectoryPath)
        {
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
        /// Saves the Positions, EncoderPositions, and TargetPositions to a file.
        /// </summary>
        /// // TODO: Exceptions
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
        /// Load newest motor positions file.
        /// </summary>
        /// // TODO: Exceptions
        /// <returns>Value indicating whether new positions were loaded.</returns>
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
        /// Gets position files sorted after their index.
        /// </summary>
        /// <exception cref="ArgumentException">path is a zero-length string, contains only white space, or contains one or more invalid characters. You can query for invalid characters with the System.IO.Path.GetInvalidPathChars method.</exception>
        /// <exception cref="ArgumentException">searchPattern does not contain a valid pattern.</exception>
        /// <exception cref="ArgumentNullException">path or searchpattern is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">searchOption is not a valid System.IO.SearchOption value.</exception>
        /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission.</exception>
        /// <exception cref="DirectoryNotFoundException">The specified path is not found or is invalid (for example, it is on an unmapped drive).</exception>
        /// <exception cref="PathTooLongException">The specified path, file name, or both exceed the system-defined maximum length. For example, on Windows-based platforms, paths must be less than 248 characters and file names must be less than 260 characters.</exception>
        /// <exception cref="IOException">path is a file name.</exception>
        /// <exception cref="IOException">A network error has occurred.</exception>
        /// <returns>Key value pair of the index of the file and the file name.</returns>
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
