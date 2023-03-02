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

using AdapaHMI.Controls;
using AdapaHMI.Managers;

namespace AdapaHMI.Pages
{
    public partial class LaserProjectorPage : UserControl
    {
        private LaserProjectorStateManager laserProjectorStateManager;
        private Dictionary<string, ProjectorResultsControl> resultsControls;

        const int WidthScalingParameter = 1090;

        public LaserProjectorPage(LaserProjectorStateManager laserProejctorStateManager)
        {
            InitializeComponent();
            this.laserProjectorStateManager = laserProejctorStateManager;

            // Change control width based on the screen resolution
            Control[] controlArray = { projectionLabel, laserProjectorOnButton, laserProjectorOffButton, laserProjectorCalibrateButton};
            foreach (Control control in controlArray)
            {
                control.Width = NavigationPage.CurrentScreenWidth * control.Width / WidthScalingParameter;
            }
            if (NavigationPage.CurrentScreenWidth >= 1280)
            {
                projectionLabel.Anchor = AnchorStyles.Left;
            }
            resultsControls = new Dictionary<string, ProjectorResultsControl>();
            for (int i = 0; i < laserProjectorStateManager.Projectors.Count; i++)
            {
                resultsControls.Add(laserProjectorStateManager.Projectors[i], new ProjectorResultsControl(laserProejctorStateManager.Projectors[i])
                {
                    Location = new Point(panel1.Bounds.X, panel1.Bounds.Bottom * (1 + i))
                });
                resultsControls[laserProejctorStateManager.Projectors[i]].Visible = true;
                resultsControls[laserProejctorStateManager.Projectors[i]].Enabled = true;
                resultsControls[laserProejctorStateManager.Projectors[i]].Show();
                resultsControls[laserProejctorStateManager.Projectors[i]].BringToFront();
                this.Controls.Add(resultsControls[laserProejctorStateManager.Projectors[i]]);
            }
        }

        private void LaserProjectorPage_Load(object sender, EventArgs e)
        {
            laserProjectorStateManager.PropertyChanged += LaserProjectorStateManager_PropertyChanged;
            UpdateButtonStates();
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
                UpdateButtonStates();
            }
        }

        private void UpdateButtonStates()
        {
            if (laserProjectorStateManager.PowerState != SystemState.OK)
            {
                NavigationPage.DisableButton(laserProjectorOnButton);
                NavigationPage.DisableButton(laserProjectorOffButton);
                NavigationPage.DisableButton(laserProjectorCalibrateButton);
            }
            else
            {
                NavigationPage.EnableButton(laserProjectorOnButton);
                NavigationPage.EnableButton(laserProjectorOffButton);
                NavigationPage.EnableButton(laserProjectorCalibrateButton);
            }
        }

        private void laserProjectorOnButton_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                MessagePopup popup = new MessagePopup("Turning on projection...");
                popup.Show();
                try
                {
                    laserProjectorStateManager.EnableProjection();
                    popup.Close();
                }
                catch (TimeoutException)
                {
                    popup.Close();
                    TouchMessageBox.Show("Error", "Connection to laser projector timed out. Make sure it is connected and turned on.");
                }
                catch (FileNotFoundException)
                {
                    popup.Close();
                    TouchMessageBox.Show("Error", "Could not find a projection, please select one");
                }
                catch (InvalidOperationException)
                {
                    // Don't do anything
                    popup.Close();
                }
                catch (Exception ex)
                {
                    // Unknown exception
                    MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing on button in LaserProjectorPage:" + Environment.NewLine + ex.ToString());
                    popup.Close();
                    TouchMessageBox.Show("Error", "An unknown error occured.");
                }
            }
            finally
            {
                MainForm.EnableForm();
            }
        }

        private void laserProjectorOffButton_Click(object sender, EventArgs e)
        {
            MainForm.DisableForm();
            try
            {
                MessagePopup popup = new MessagePopup("Turning off projection...");
                popup.Show();
                try
                {
                    laserProjectorStateManager.DisableProjection();
                    popup.Close();
                }
                catch (TimeoutException)
                {
                    popup.Close();
                    TouchMessageBox.Show("Error", "Connection to laser projector timed out. Make sure it is connected and turned on.");
                }
                catch (FileNotFoundException)
                {
                    popup.Close();
                    TouchMessageBox.Show("Error", "Could not find a projection file, please select one");
                }
                catch (InvalidOperationException)
                {
                    // Don't do anything
                    popup.Close();
                }
                catch (Exception ex)
                {
                    // Unknown exception
                    MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing off button in LaserProjectorPage:" + Environment.NewLine + ex.ToString());
                    popup.Close();
                    TouchMessageBox.Show("Error", "An unknown error occured.");
                }
            }
            finally
            {
                MainForm.EnableForm();
            }
        }

        private void laserProjectorCalibrateButton_Click(object sender, EventArgs e)
        {
            //MainForm.DisableForm();
            try
            {
                MessagePopup popup = new MessagePopup("Starting laser projector calibration...");
                //popup.Show();
                try
                {
                    var projectors = laserProjectorStateManager.Projectors.ToArray();
                    laserProjectorStateManager.Calibrate(projectors);
                    laserProjectorStateManager.ProjectMarkers();
                    var results = laserProjectorStateManager.getCalResults();
                    foreach( var result in results )
                    {
                        resultsControls[result.Key].printResults(result.Value);
                    }

                    popup.Close();
                }
                catch (TimeoutException)
                {
                    popup.Close();
                    TouchMessageBox.Show("Error", "Connection to laser projector timed out. Make sure it is connected and turned on.");
                }
                catch (InvalidOperationException)
                {
                    // Don't do anything
                    popup.Close();
                }
                catch (Exception ex)
                {
                    // Unknown exception
                    MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing calibrate button in LaserProjectorPage:" + Environment.NewLine + ex.ToString());
                    popup.Close();
                    TouchMessageBox.Show("Error", "An unknown error occured.");
                }
            }
            finally
            {
                MainForm.EnableForm();
            }
        }
    }
}
