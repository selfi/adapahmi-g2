using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Globalization;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Net;

using Adapa;

using AdapaHMI.Controls;
using AdapaHMI.Managers;

namespace AdapaHMI.Pages.Projects
{
    public partial class PanelPage : UserControl
    {
        /*private PanelSelectPage panelSelectPage;

        MainForm mainForm;
        //private OnScreenKeyboard osk;

        private string selectedProjection = "";
        private string SelectedProjection
        {
            get
            {
                return selectedProjection;
            }
            set
            {
                selectedProjection = value;
            }
        }*/

        ProjectsManager projectsManager;

        public PanelPage(ProjectsManager projectsManager)
        {
            InitializeComponent();

            this.projectsManager = projectsManager;

            /*this.panelSelectPage = panelSelectPage;

            this.mainForm = mainForm;*/
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            projectsManager.ClearSelectedPanel();
        }

        /*private void backButton_Click(object sender, EventArgs e)
        {
            panelSelectPage.SelectedPanel = "";
        }

        private void LoadProjections()
        {
            // Show to user that we are loading projections
            projectionsListBox.ListBox.BeginUpdate();
            projectionsListBox.ListBox.Items.Clear();
            projectionsListBox.ListBox.Items.Add("Loading...");
            projectionsListBox.ListBox.EndUpdate();
            Application.DoEvents();

            // Get directory info
            string panelsPath = Path.Combine(Properties.Settings.Default.ProjectsPath, panelSelectPage.SelectedProject);
            string panelPath = Path.Combine(panelsPath, panelSelectPage.SelectedPanel);
            DirectoryInfo panelDirInfo;
            FileInfo[] projectionFiles;
            try
            {
                panelDirInfo = new DirectoryInfo(panelPath);
                projectionFiles = panelDirInfo.GetFiles("*.las");
            }
            catch
            {
                projectionsListBox.ListBox.BeginUpdate();
                projectionsListBox.ListBox.Enabled = false;
                projectionsListBox.ListBox.Items.Clear();
                projectionsListBox.ListBox.Items.Add("No projections found");
                projectionsListBox.ListBox.EndUpdate();
                return;
            }

            if (projectionFiles.Length == 0)
            {
                projectionsListBox.ListBox.BeginUpdate();
                projectionsListBox.ListBox.Enabled = false;
                projectionsListBox.ListBox.Items.Clear();
                projectionsListBox.ListBox.Items.Add("No projections found");
                projectionsListBox.ListBox.EndUpdate();
            }
            else
            {
                string[] files = new string[projectionFiles.Length];
                for (int i = 0; i < files.Length; i++)
                {
                    files[i] = projectionFiles[i].Name;
                }
                NaturalOrderComparer comparer = new NaturalOrderComparer();
                Array.Sort(files, comparer);

                projectionsListBox.ListBox.BeginUpdate();
                projectionsListBox.ListBox.Enabled = true;
                projectionsListBox.ListBox.Items.Clear();
                for (int i = 0; i < files.Length; i++)
                {
                    projectionsListBox.ListBox.Items.Add(files[i]);
                }
                projectionsListBox.ListBox.EndUpdate();
            }
        }

        void projectionsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (projectionsListBox.ListBox.SelectedItem != null && (string)projectionsListBox.ListBox.SelectedItem != SelectedProjection)
            {
                SelectedProjection = (string)projectionsListBox.ListBox.SelectedItem;

                try
                {
                    string lasFilePath = Path.Combine(Properties.Settings.Default.ProjectsPath, panelSelectPage.SelectedProject);
                    lasFilePath = Path.Combine(lasFilePath, panelSelectPage.SelectedPanel);
                    lasFilePath = Path.Combine(lasFilePath, SelectedProjection);

                    using (WebClient client = new WebClient())
                    {
                        client.Credentials = new NetworkCredential("plot", "");
                        client.UploadFile("ftp://" + Properties.Settings.Default.LaserProjectorIP + "/" + SelectedProjection, "STOR", lasFilePath);
                    }
                }
                catch
                {
                    TouchMessageBox.Show("An error occured while starting the projection. Please check the connection to the laser projector.");
                }
            }
        }

        private void minutesInputTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                e.Handled = true;
                //osk.Kill();
                this.ActiveControl = null;
            }
            else if (!char.IsDigit(e.KeyChar))
            {
                if (e.KeyChar != '\b')
                {
                    e.Handled = true;
                }
            }
            else if (minutesInputTextBox.Text.Length >= 9)
            {
                e.Handled = true;
            }
        }

        private void minutesInputTextBox_Validating(object sender, CancelEventArgs e)
        {
        }

        private void secondsInputTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                e.Handled = true;
                //osk.Kill();
                this.ActiveControl = null;
            }
            else if (!char.IsDigit(e.KeyChar))
            {
                if (e.KeyChar != '\b')
                {
                    e.Handled = true;
                }
            }
            else if (secondsInputTextBox.Text.Length >= 9)
            {
                e.Handled = true;
            }
        }

        private void secondsInputTextBox_Validating(object sender, CancelEventArgs e)
        {
        }

        private void PanelPage_VisibleChanged(object sender, EventArgs e)
        {
        }

        private void UpdateButtons()
        {
        }

        private void shapeButton_Click(object sender, EventArgs e)
        {

        }

        private void homeButton_Click(object sender, EventArgs e)
        {
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
        }*/
    }
}
