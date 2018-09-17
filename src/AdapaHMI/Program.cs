using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO;
using System.Diagnostics;
using System.Globalization;

namespace AdapaHMI
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //load custom config file
            //AppDomain.CurrentDomain.SetData("APP_CONFIG_FILE","C:\Users\Riccardo\Documents\Sourcetree\adapaaps\adapahmi-g2\src\AdapaHMI\Properties\Settings.settings");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}