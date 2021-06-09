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

        const int WidthScalingParameter = 1090;

        public LaserProjectorPage(LaserProjectorStateManager laserProejctorStateManager)
        {
            InitializeComponent();

            this.laserProjectorStateManager = laserProejctorStateManager;

            // Change control width based on the screen resolution
            Control[] controlArray = { projectionLabel, laserProjectorOnButton, laserProjectorOffButton, laserProjectorCalibrateButton, laserProjectorOpenLpmButton };
            foreach (Control control in controlArray)
            {
                control.Width = NavigationPage.CurrentScreenWidth * control.Width / WidthScalingParameter;
            }
            if (NavigationPage.CurrentScreenWidth >= 1280)
            {
                projectionLabel.Anchor = AnchorStyles.Left;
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
                NavigationPage.DisableButton(laserProjectorOpenLpmButton);
            }
            else
            {
                NavigationPage.EnableButton(laserProjectorOnButton);
                NavigationPage.EnableButton(laserProjectorOffButton);
                NavigationPage.EnableButton(laserProjectorCalibrateButton);
                NavigationPage.EnableButton(laserProjectorOpenLpmButton);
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
            MainForm.DisableForm();
            try
            {
                MessagePopup popup = new MessagePopup("Starting laser projector calibration...");
                popup.Show();
                try
                {
                    laserProjectorStateManager.Calibrate();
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

        private void laserProjectorOpenLpmButton_Click(object sender, EventArgs e)
        {
            try
            {
                laserProjectorStateManager.OpenLPM();
            }
            catch (FileNotFoundException)
            {
                MainForm.DisableForm();
                TouchMessageBox.Show("Error", "Could not find LPM.");
                MainForm.EnableForm();
            }
            catch (Exception ex)
            {
                // Unknown exception
                MainForm.TraceSource.TraceEvent(TraceEventType.Error, 0, "Exception occured when pressing open LPM button in LaserProjectorPage:" + Environment.NewLine + ex.ToString());
                MainForm.DisableForm();
                TouchMessageBox.Show("Error", "An unknown error occured.");
                MainForm.EnableForm();
            }
        }
    }
}
