using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace AdapaHMI
{
    public class XmlLogTraceListener : TraceListener
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool FlushFileBuffers(SafeFileHandle hFile);

        private FileStream fileStream;
        private XmlWriter xmlWriter;

        private object logFileLock = new object();

        private string logDirectoryPath;

        private long logFileSize;
        private long logSizeLimit;
        private long logSize;

        private string logFilePrefix = "log_";
        private string logFileDateTimeFormat = "dd-MM-yyyy_HH-mm-ss";

        private DateTime sessionDateTime;
        private int sessionFileIndex = 0;

        private XmlWriterSettings xmlWriterSettings;

        private string lastEventString = null;

        private class LogFile
        {
            public FileInfo FileInfo { get; set; }
            public DateTime SessionDateTime { get; set; }
            public int SessionFileIndex { get; set; }
        }

        private List<LogFile> logFiles;

        public XmlLogTraceListener(string logDirectoryPath, long logFileSize, long logSizeLimit)
        {
            this.logDirectoryPath = logDirectoryPath;
            this.logFileSize = logFileSize;
            this.logSizeLimit = logSizeLimit;

            if (!Directory.Exists(logDirectoryPath))
            {
                Directory.CreateDirectory(logDirectoryPath);
                logFiles = new List<LogFile>();
                logSize = 0;
            }
            else
            {
                logFiles = GetSortedLogFiles();
                logSize = GetLogSize();
            }
            DriveInfo driveInfo = new DriveInfo(logDirectoryPath);
            // The logSizeLimit should fit within the available space on the drive
            if (driveInfo.AvailableFreeSpace < (logSizeLimit - logSize))
            {
                throw new IOException();
            }

            // Delete old log files until there is space for two log files
            DeleteOldLogFiles();

            sessionDateTime = DateTime.Now;
            fileStream = new FileStream(Path.Combine(logDirectoryPath, logFilePrefix + sessionDateTime.ToString(logFileDateTimeFormat) + "_" + sessionFileIndex.ToString() + ".xml"), FileMode.CreateNew);

            xmlWriterSettings = new XmlWriterSettings();
            xmlWriterSettings.Indent = true;
            xmlWriterSettings.IndentChars = "  "; // TODO: Remove indentation and newline to obfuscate log a bit?
            xmlWriterSettings.NewLineChars = Environment.NewLine;
            xmlWriterSettings.NewLineOnAttributes = true;
            xmlWriterSettings.WriteEndDocumentOnClose = false;
            xmlWriter = XmlWriter.Create(fileStream, xmlWriterSettings);
            xmlWriter.WriteStartDocument();
            xmlWriter.WriteStartElement("LogFile");
            Flush();         
        }

        private long GetLogSize()
        {
            long size = 0; 
            foreach (LogFile logFile in logFiles)
            {
                size += logFile.FileInfo.Length;
            }
            return size;
        }

        private List<LogFile> GetSortedLogFiles()
        {
            DirectoryInfo dirInfo = new DirectoryInfo(logDirectoryPath);
            FileInfo[] fileInfos = dirInfo.GetFiles(logFilePrefix + "*.xml", SearchOption.TopDirectoryOnly);
            List<LogFile> logFiles = new List<LogFile>();
            for (int i = 0; i < fileInfos.Length; i++)
            {
                string filename = fileInfos[i].Name;

                string dateTimeString = filename.Substring(logFilePrefix.Length, logFileDateTimeFormat.Length);
                DateTime sessionDateTime;
                if (!DateTime.TryParseExact(dateTimeString, logFileDateTimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out sessionDateTime))
                {
                    continue;
                }

                string[] filenameParts = filename.Split('_');
                string sessionFileIndexString = filenameParts[filenameParts.Length - 1].Substring(0, filenameParts[filenameParts.Length - 1].Length - ".xml".Length);
                int sessionFileIndex;
                if (!int.TryParse(sessionFileIndexString, out sessionFileIndex))
                {
                    continue;
                }

                LogFile logFile = new LogFile();
                logFile.FileInfo = fileInfos[i];
                logFile.SessionDateTime = sessionDateTime;
                logFile.SessionFileIndex = sessionFileIndex;
                logFiles.Add(logFile);
            }

            logFiles.Sort((x, y) =>
                {
                    if (x.SessionDateTime == y.SessionDateTime)
                    {
                        return x.SessionFileIndex.CompareTo(y.SessionFileIndex);
                    }
                    else
                    {
                        return x.SessionDateTime.CompareTo(y.SessionDateTime);
                    }
                });

            return logFiles;
        }

        private void DeleteOldLogFiles()
        {
            while (logSize > (logSizeLimit - 2 * logFileSize))
            {
                long deletedLogFileSize = logFiles[0].FileInfo.Length;
                logFiles[0].FileInfo.Delete();
                logFiles.RemoveAt(0);
                logSize -= deletedLogFileSize;
            }
        }

        public override void Close()
        {
            if (disposedValue) throw new InvalidOperationException();
            lock (logFileLock)
            {
                xmlWriter.WriteEndElement();
                xmlWriter.WriteEndDocument();
                Flush();
            }
            this.Dispose();
        }

        public override void Flush()
        {
            lock (logFileLock)
            {
                xmlWriter.Flush();
                fileStream.Flush();
                FlushFileBuffers(fileStream.SafeFileHandle);
            }
        }

        public override bool IsThreadSafe
        {
            get
            {
                return true;
            }
        }

        public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string message)
        {
            lock (logFileLock)
            {
                try
                {
                    string time = eventCache.DateTime.ToString("dd/MM/yyyy HH:mm:ss");
                    string type = eventType.ToString();

                    string hashString = "";
                    if (lastEventString != null)
                    {
                        hashString += lastEventString;
                    }
                    hashString += time + source + type + message;

                    SHA256Managed sha256 = new SHA256Managed();
                    string hash = Convert.ToBase64String(sha256.ComputeHash(Encoding.UTF8.GetBytes(hashString)));

                    xmlWriter.WriteStartElement("Event");

                    xmlWriter.WriteElementString("Time", time);
                    xmlWriter.WriteElementString("Source", source);
                    xmlWriter.WriteElementString("Type", type);
                    xmlWriter.WriteElementString("Message", message);
                    xmlWriter.WriteElementString("Hash", hash);

                    xmlWriter.WriteEndElement();

                    Flush();

                    lastEventString = time + source + type + message + hash;

                    if (fileStream.Length >= logFileSize)
                    {
                        xmlWriter.WriteEndElement();
                        xmlWriter.WriteEndDocument();
                        Flush();

                        sessionFileIndex++;
                        FileStream newFileStream = new FileStream(Path.Combine(logDirectoryPath, logFilePrefix + sessionDateTime.ToString(logFileDateTimeFormat) + "_" + sessionFileIndex.ToString() + ".xml"), FileMode.CreateNew);

                        xmlWriter.Dispose();
                        xmlWriter = null;

                        FileInfo fileInfo = new FileInfo(Path.Combine(logDirectoryPath, logFilePrefix + sessionDateTime.ToString(logFileDateTimeFormat) + "_" + (sessionFileIndex - 1).ToString() + ".xml"));
                        
                        LogFile logFile = new LogFile();
                        logFile.FileInfo = fileInfo;
                        logFile.SessionDateTime = sessionDateTime;
                        logFile.SessionFileIndex = sessionFileIndex - 1;
                        logFiles.Add(logFile);
                        logSize += fileInfo.Length;

                        fileStream = newFileStream;

                        xmlWriter = XmlWriter.Create(fileStream, xmlWriterSettings);
                        xmlWriter.WriteStartDocument();
                        xmlWriter.WriteStartElement("LogFile");
                        Flush();

                        DeleteOldLogFiles();
                    }
                }
                catch (Exception)
                {
                }
            }
        }

        #region IDisposable Support
        private bool disposedValue = false; // To detect redundant calls
        protected override void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    lock (logFileLock)
                    {
                        if (xmlWriter != null)
                        {
                            xmlWriter.Dispose(); // Will dispose of the filestream as well
                        }
                    }
                }
                disposedValue = true;
            }

            base.Dispose(disposing);
        }
        #endregion

        public override void Write(string message)
        {
        }

        public override void WriteLine(string message)
        {
        }
    }
}
