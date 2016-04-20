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
        public static MainForm MainForm { get; set; } // TODO: Remove
        //public static InitializationForm initForm;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            MainForm = new MainForm();
            //Application.Run(new InitializationForm());
            Application.Run(MainForm);
        }
    }
}