using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Diagnostics;

namespace AdapaHMI
{
    class OnScreenKeyboard
    {
        public OnScreenKeyboard()
        {
            Process oskProcess;
            if (Windows.FindProcess("osk", out oskProcess))
            {
                try
                {
                    Windows.ShowWindow(oskProcess.MainWindowHandle, Windows.ShowWindowCommands.Normal);
                }
                catch { }
            }
            else
            {
                Process.Start("osk");
            }
        }

        public bool SetPositionAndSize(int x, int y, int width, int height)
        {
            Process oskProcess;
            try
            {
                if (Windows.FindProcess("osk", out oskProcess))
                {
                    return Windows.SetWindowPos(oskProcess.MainWindowHandle, IntPtr.Zero, x, y, width, height, Windows.SetWindowPosFlags.IgnoreZOrder);
                }
            }
            catch { }
            return false;
        }

        public void WaitForIdle()
        {
            Process oskProcess;
            try
            {
                if (Windows.FindProcess("osk", out oskProcess))
                {
                    oskProcess.WaitForInputIdle();
                }
            }
            catch { }
        }

        public bool Kill()
        {
            Process oskProcess;
            try
            {
                if (Windows.FindProcess("osk", out oskProcess))
                {
                    oskProcess.Kill();
                    return true;
                }
            }
            catch { }
            return false;
        }
    }
}
