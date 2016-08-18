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
    // TODO: Update when backButton is enabled. Should only be enabled when not at a position that is towards panel shape (Lock selected panel until mould is moved back to home if shaping was started)
    public partial class PanelPage : UserControl
    {
        ProjectsManager projectsManager;
        ShapeManager shapeManager;
        LaserProjectorStateManager laserProjectorStateManager;

        public PanelPage(ProjectsManager projectsManager, ShapeManager shapeManager, LaserProjectorStateManager laserProjectorStateManager)
        {
            InitializeComponent();

            this.projectsManager = projectsManager;
            this.shapeManager = shapeManager;
            this.laserProjectorStateManager = laserProjectorStateManager;

            if (laserProjectorStateManager == null)
            {
                projectionsListBox.Visible = false;
                projectionsTitleLabel.Title = "";
                contentPanel.Width = this.Width - backButton.Width;

                shapingPanel.Width = contentPanel.Width;
                shapeButton.Width = contentPanel.Width;
                shapingTimePanel.Width = contentPanel.Width;
                minShapingTimePanel.Width = contentPanel.Width;
                maxShapingTimePanel.Width = contentPanel.Width;
                shapeDistancePanel.Width = contentPanel.Width;

                homingPanel.Width = contentPanel.Width;
                homeButton.Width = contentPanel.Width;
                homingTimePanel.Width = contentPanel.Width;
                minHomingTimePanel.Width = contentPanel.Width;
                maxHomingTimePanel.Width = contentPanel.Width;
                homeDistancePanel.Width = contentPanel.Width;
            }
        }

        private void PanelPage_Load(object sender, EventArgs e)
        {
            projectsManager.PropertyChanged += ProjectsManager_PropertyChanged;
            UpdatePanelHeader();
            UpdatePanelProjections();

            shapeManager.PropertyChanged += ShapeManager_PropertyChanged;
            UpdateShapingTime();
            UpdateMinimumShapingTime();
            UpdateMaximumShapingTime();
            UpdateMouldTravel();

            if (laserProjectorStateManager != null)
            {
                laserProjectorStateManager.PropertyChanged += LaserProjectorStateManager_PropertyChanged;
                UpdateProjectionsListBoxState();
            }

            projectionsListBox.ListBox.SelectedIndexChanged += projectionsListBox_SelectedIndexChanged;
        }

        #region Projects manager

        private void ProjectsManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => ProjectsManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "SelectedPanel":
                    UpdatePanelHeader();
                    break;
                case "PanelProjections":
                    UpdatePanelProjections();
                    break;
            }
        }

        private void UpdatePanelHeader()
        {
            panelHeader.Title = "Panel " + projectsManager.SelectedPanel + " | " + projectsManager.SelectedProject;
        }
        private void UpdatePanelProjections()
        {
            if (laserProjectorStateManager != null)
            {
                UpdateProjectionsListBoxState();
                projectionsListBox.ListBox.BeginUpdate();
                projectionsListBox.ListBox.Items.Clear();
                if (projectsManager.PanelProjections.Length == 0)
                {
                    projectionsListBox.ListBox.Items.Add("No projections found");
                }
                else
                {
                    projectionsListBox.ListBox.Items.AddRange(projectsManager.PanelProjections);
                }
                projectionsListBox.ListBox.EndUpdate();
            }
        }

        #endregion

        #region Shape manager

        private void ShapeManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => ShapeManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "ShapingTime":
                    UpdateShapingTime();
                    break;
                case "MinimumShapingTime":
                    UpdateMinimumShapingTime();
                    break;
                case "MaximumShapingTime":
                    UpdateMaximumShapingTime();
                    break;
                case "ShapePositionsMaxTravel":
                    UpdateMouldTravel();
                    break;
            }
        }

        private void UpdateShapingTime()
        {
            TimeSpan shapingTime = shapeManager.ShapingTime;
            shapingTimeMinutesInputTextBox.Text = ((int)Math.Floor(shapingTime.TotalMinutes)).ToString();
            shapingTimeSecondsInputTextBox.Text = shapingTime.Seconds.ToString();
        }
        private void UpdateMinimumShapingTime()
        {
            TimeSpan minShapingTime = shapeManager.MinimumShapingTime;
            minShapingTimeMinutesLabel.Text = ((int)Math.Floor(minShapingTime.TotalMinutes)).ToString();
            minShapingTimeSecondsLabel.Text = minShapingTime.Seconds.ToString();
        }
        private void UpdateMaximumShapingTime()
        {
            TimeSpan maxShapingTime = shapeManager.MaximumShapingTime;
            maxShapingTimeMinutesLabel.Text = ((int)Math.Floor(maxShapingTime.TotalMinutes)).ToString();
            maxShapingTimeSecondsLabel.Text = maxShapingTime.Seconds.ToString();
        }
        private void UpdateMouldTravel()
        {
            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";
            nfi.NumberGroupSeparator = "";
            nfi.NumberDecimalDigits = 2;
            shapeDistanceLabel.Text = shapeManager.ShapePositionsMaxTravel.ToString("F2", nfi);
        }

        #endregion

        #region Laser projector manager

        private void LaserProjectorStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => LaserProjectorStateManager_PropertyChanged(sender, e)));
                return;
            }

            switch (e.PropertyName)
            {
                case "PowerState":
                    UpdateProjectionsListBoxState();
                    break;
            }
        }

        private void UpdateProjectionsListBoxState()
        {
            projectionsListBox.Enabled = (laserProjectorStateManager.PowerState == SystemState.OK) && (projectsManager.PanelProjections.Length > 0);
        }

        private async void projectionsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (projectionsListBox.ListBox.SelectedItem != null)
            {
                string projectionFilePath = projectsManager.GetPanelProjectionPath((string)projectionsListBox.ListBox.SelectedItem);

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

        #endregion

        private void backButton_Click(object sender, EventArgs e)
        {
            projectsManager.ClearSelectedPanel();
        }

        private void shapeButton_Click(object sender, EventArgs e)
        {
            // TODO
            throw new NotImplementedException();
        }

        private void homeButton_Click(object sender, EventArgs e)
        {
            // TODO
            throw new NotImplementedException();
        }

        private void shapingTimeMinutesInputTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            HandleShapeTimeInputKeyPress(e);
        }
        private void shapingTimeMinutesInputTextBox_Validating(object sender, CancelEventArgs e)
        {
            SetShapingTime();
        }
        private void shapingTimeSecondsInputTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            HandleShapeTimeInputKeyPress(e);
        }
        private void shapingTimeSecondsInputTextBox_Validating(object sender, CancelEventArgs e)
        {
            SetShapingTime();
        }

        private void HandleShapeTimeInputKeyPress(KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                e.Handled = true;
                this.ActiveControl = null;
            }
            else if (!char.IsDigit(e.KeyChar))
            {
                if (e.KeyChar != '\b')
                {
                    e.Handled = true;
                }
            }
            else if (shapingTimeSecondsInputTextBox.Text.Length >= 9)
            {
                e.Handled = true;
            }
        }
        private void SetShapingTime()
        {
            int minutes = GetMinutesInput();
            int seconds = GetSecondsInput();
            TimeSpan shapingTime = new TimeSpan(0, minutes, seconds);
            shapeManager.SetShapingTime(shapingTime);
            UpdateShapingTime(); // TODO: More elegant solution?
        }
        private int GetMinutesInput()
        {
            int minutes;
            if (!int.TryParse(shapingTimeMinutesInputTextBox.Text, out minutes))
            {
                shapingTimeMinutesInputTextBox.Text = "0";
                return 0;
            }
            return minutes;
        }
        private int GetSecondsInput()
        {
            int seconds;
            if (!int.TryParse(shapingTimeSecondsInputTextBox.Text, out seconds))
            {
                shapingTimeSecondsInputTextBox.Text = "0";
                return 0;
            }
            return seconds;
        }
    }
}
