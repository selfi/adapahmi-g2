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
        ProjectsManager projectsManager;
        LaserProjectorStateManager laserProjectorStateManager;

        public PanelPage(ProjectsManager projectsManager, LaserProjectorStateManager laserProjectorStateManager)
        {
            InitializeComponent();

            this.projectsManager = projectsManager;
            this.laserProjectorStateManager = laserProjectorStateManager;

            if (laserProjectorStateManager == null)
            {
                projectionsListBox.Visible = false;
                projectionsTitleLabel.Title = "";
                contentPanel.Width = this.Width - backButton.Width;
                actionButton.Width = contentPanel.Width;
                shapingTimePanel.Width = contentPanel.Width;
                minShapingTimePanel.Width = contentPanel.Width;
                maxShapingTimePanel.Width = contentPanel.Width;
                mouldTravelPanel.Width = contentPanel.Width;
            }
            else
            {
                UpdateProjectionsListBoxState();
            }
        }

        private void PanelPage_Load(object sender, EventArgs e)
        {
            if (laserProjectorStateManager != null)
            {
                laserProjectorStateManager.PropertyChanged += LaserProjectorStateManager_PropertyChanged;
            }
            projectionsListBox.ListBox.SelectedIndexChanged += projectionsListBox_SelectedIndexChanged;
            UpdateProjectionsListBoxState();
        }

        private async void projectionsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (projectionsListBox.ListBox.SelectedItem != null) // TODO: Make sure there is a SelectedProjection?
            {
                string projectionFilePath = ""; // TODO: Get filepath from some manager (projectsManager?)

                MessagePopup popup = new MessagePopup("Starting projection...");
                popup.Show();
                try
                {
                    await laserProjectorStateManager.SendProjectionFileAsync(projectionFilePath);
                    popup.Close();
                }
                catch (TimeoutException)
                {
                    popup.Close();
                    TouchMessageBox.Show("Error", "Connection to laser projector timed out. Make sure it is connected and turned on.");
                }
                catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException)
                {
                    popup.Close();
                    TouchMessageBox.Show("Error", "Failed to access projection file from storage.");
                }
                catch (InvalidOperationException)
                {
                    // Don't do anything
                    popup.Close();
                }
                catch (Exception ex)
                {
                    // Unknown exception
                    // TODO: Log
                    popup.Close();
                    TouchMessageBox.Show("Error", "An unknown error occured.");
                }
            }
        }

        private void LaserProjectorStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => LaserProjectorStateManager_PropertyChanged(sender, e)));
                return;
            }
            if (e.PropertyName == "PowerState")
            {
                UpdateProjectionsListBoxState();
            }
        }
        private void UpdateProjectionsListBoxState()
        {
            projectionsListBox.Enabled = (laserProjectorStateManager.PowerState == SystemState.OK);
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            projectsManager.ClearSelectedPanel();
        }

        /*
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
