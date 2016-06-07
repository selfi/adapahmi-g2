using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

using Adapa;
using Adapa.Serial;

namespace AdapaHMI
{
    public partial class MainForm : Form
    {
        MainPage mainPage;
        InitializationPage initializationPage;

        public BusMaster controlBus;
        public BusMaster motorBus;
        public MovementController movementController;
        public List<Motor> motors;

        public String StoredPositionsPath { get; set; }

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Properties.Settings.Default.GPIOAvailable)
            {
                OutputPins.Deinitialize();
            }
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            // Show initialization screen
            initializationPage = new InitializationPage(this);
            initializationPage.Visible = true;
            this.Controls.Add(initializationPage);
            initializationPage.Visible = false;

            await initializationPage.initializationTask;
         
            mainPage = new MainPage(this);
            mainPage.Visible = true;
            this.Controls.Add(mainPage);
        }
    }
}