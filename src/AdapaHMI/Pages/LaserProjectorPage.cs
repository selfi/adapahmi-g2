using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Net;
using System.Threading;

namespace AdapaHMI.Pages
{
    public partial class LaserProjectorPage : UserControl
    {
        MainForm mainForm;

        public LaserProjectorPage(MainForm mainForm)
        {
            InitializeComponent();

            this.mainForm = mainForm;
        }

        private void projectorOnButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
                {
                    IPEndPoint iep = new IPEndPoint(IPAddress.Parse(Properties.Settings.Default.ZLaserProjectorIP), 23);
                    socket.Connect(iep);
                    ASCIIEncoding enc = new ASCIIEncoding();
                    byte[] content = enc.GetBytes("ZN;");
                    socket.LingerState = new LingerOption(true, 1);
                    socket.Send(content);
                }
            }
            catch
            {
                TouchMessageBox messageBox = new TouchMessageBox("An error occured while turning on projection. Please check the connection to the laser projector.", mainForm);
                messageBox.ShowDialog();
            }
        }

        private void projectorOffButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
                {
                    IPEndPoint iep = new IPEndPoint(IPAddress.Parse(Properties.Settings.Default.ZLaserProjectorIP), 23);
                    socket.Connect(iep);
                    ASCIIEncoding enc = new ASCIIEncoding();
                    byte[] content = enc.GetBytes("ZF;");
                    socket.LingerState = new LingerOption(true, 1);
                    socket.Send(content);
                }
            }
            catch
            {
                TouchMessageBox messageBox = new TouchMessageBox("An error occured while turning off projection. Please check the connection to the laser projector.", mainForm);
                messageBox.ShowDialog();
            }
        }

        private void openLPMButton_Click(object sender, EventArgs e)
        {
            Process lpmProcess;
            string lpmFileName = Path.GetFileNameWithoutExtension(Properties.Settings.Default.ZLaserLPMPath);
            if (Windows.FindProcess(lpmFileName, out lpmProcess))
            {
                try
                {
                    Windows.ShowWindow(lpmProcess.MainWindowHandle, Windows.ShowWindowCommands.Restore);
                    Windows.ShowWindow(lpmProcess.MainWindowHandle, Windows.ShowWindowCommands.ShowMaximized);
                }
                catch { }
            }
            else
            {
                lpmProcess = Process.Start(Properties.Settings.Default.ZLaserLPMPath);
                try
                {
                    Windows.ShowWindow(lpmProcess.MainWindowHandle, Windows.ShowWindowCommands.ShowMaximized);
                }
                catch { }
            }
        }

        private void calibrateButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
                {
                    IPEndPoint iep = new IPEndPoint(IPAddress.Parse(Properties.Settings.Default.ZLaserProjectorIP), 23);
                    socket.Connect(iep);
                    ASCIIEncoding enc = new ASCIIEncoding();
                    byte[] content = enc.GetBytes("ZD;");
                    socket.LingerState = new LingerOption(true, 1);
                    socket.Send(content);
                }
            }
            catch
            {
                TouchMessageBox messageBox = new TouchMessageBox("An error occured while calibrating projector. Please check the connection to the laser projector.", mainForm);
                messageBox.ShowDialog();
            }
        }
    }
}
