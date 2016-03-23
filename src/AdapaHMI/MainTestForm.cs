using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

using AdapaHMI.Motors;
using System.Collections.Specialized;

namespace AdapaHMI
{
    public partial class MainTestForm : Form
    {
        MotorController motorController = new MotorController(2);

        public MainTestForm()
        {
            InitializeComponent();

            Trace.Listeners.Add(new TextBoxLogTraceListener(eventLogTextBox));

            motorController.PropertyChanged += motorController_PropertyChanged;
        }

        private void connectButton_Click(object sender, EventArgs e)
        {
            motorController.Connect("COM13", MotorBus.BaudRates[8], Properties.Settings.Default.ReadTimeout, Properties.Settings.Default.WriteTimeout);
        }

        private void disconnectButton_Click(object sender, EventArgs e)
        {
            motorController.Disconnect();
        }

        private void initializeButton_Click(object sender, EventArgs e)
        {
            motorController.Initialize();
        }

        private void homeButton_Click(object sender, EventArgs e)
        {
            motorController.StartMovement(Enumerable.Repeat(0, 2).ToArray(), 1600, 400, 80, 20);
        }

        private void shape1Button_Click(object sender, EventArgs e)
        {
            motorController.StartMovement(new int[] { 11999, 999 }, 1600, 400, 80, 20);
        }

        private void shape2Button_Click(object sender, EventArgs e)
        {
            motorController.StartMovement(new int[] { 5000, 10000 }, 1600, 400, 80, 20);
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            motorController.StopMovement();
        }

        private void homeCalibrationButton_Click(object sender, EventArgs e)
        {
            motorController.StartHomeCalibration(new int[] { 5000, 7000 }, 400, 1600, 400, 400, 50, 80, 20, 20);
        }

        private void toggleSafetyStopButton_Click(object sender, EventArgs e)
        {
            motorController.EngageSafetyStop(!motorController.SafetyStopEngaged);
        }

        private void motorController_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke((Action)(() => motorController_PropertyChanged(sender, e)));
                return;
            }

            /*bool IsConnected
            bool IsInitialized
            bool HasErrors
            bool MovementControllerResponding
            bool SafetyStopEngaged
            bool HomeCalibrationNeeded
            bool AtPosition
            bool AtHome
            bool Moving
            bool Stalled
            bool PositionReached*/

            connectedLabel.Text = motorController.IsConnected.ToString();
            initializedLabel.Text = motorController.IsInitialized.ToString();
            errorsLabel.Text = motorController.HasErrors.ToString();
            movementControllerRespondingLabel.Text = motorController.MovementControllerResponding.ToString();
            safetyStopEngagedLabel.Text = motorController.SafetyStopEngaged.ToString();
            homeCalibrationNeededLabel.Text = motorController.HomeCalibrationNeeded.ToString();

            atPositionLabel.Text = motorController.AtPosition.ToString();
            atHomeLabel.Text = motorController.AtHome.ToString();
            movingLabel.Text = motorController.Moving.ToString();
            stalledLabel.Text = motorController.Stalled.ToString();
            positionReachedLabel.Text = motorController.PositionReached.ToString();

            connectButton.Enabled = !motorController.IsConnected;
            disconnectButton.Enabled = motorController.IsConnected;
            initializeButton.Enabled = !motorController.IsInitialized;

            homeButton.Enabled = motorController.IsConnected && motorController.IsInitialized && !motorController.HasErrors && !motorController.SafetyStopEngaged && !motorController.Moving && !motorController.AtHome;
            shape1Button.Enabled = motorController.IsConnected && motorController.IsInitialized && !motorController.HasErrors && !motorController.SafetyStopEngaged && !motorController.Moving && !motorController.HomeCalibrationNeeded; // TEMP: && motorController.AtHome;
            shape2Button.Enabled = motorController.IsConnected && motorController.IsInitialized && !motorController.HasErrors && !motorController.SafetyStopEngaged && !motorController.Moving && !motorController.HomeCalibrationNeeded; // TEMP: && motorController.AtHome;
            homeCalibrationButton.Enabled = motorController.IsConnected && motorController.IsInitialized && !motorController.HasErrors && !motorController.SafetyStopEngaged && !motorController.Moving && motorController.AtHome;
            stopButton.Enabled = motorController.IsConnected && motorController.IsInitialized && motorController.Moving;

            switch (e.PropertyName)
            {
                case "IsConnected":
                    if (motorController.IsConnected)
                    {
                        Trace.TraceInformation("Connection to the motors was established.");
                    }
                    else
                    {
                        Trace.TraceInformation("Connection to the motors was closed.");
                    }
                    break;
                case "IsInitialized":
                    Trace.TraceInformation("Motor initialization finished.");
                    break;
                case "MovementControllerResponding":
                    if (motorController.MovementControllerResponding)
                    {
                        Trace.TraceInformation("Movement Controller started respnding again.");
                    }
                    else
                    {
                        Trace.TraceError("Movement Controller stopped responding.");
                    }
                    break;
                case "MotorErrorsList":
                    // TODO: Trace removal and addition of errors
                    motorErrorListView.Items.Clear();
                    foreach (MotorController.MotorErrorListItem item in motorController.MotorErrorsList)
                    {
                        ListViewItem lvItem = motorErrorListView.Items.Add(item.Address.ToString());
                        lvItem.SubItems.Add(item.Error.ToString());
                    }
                    break;
                case "SafetyStopEngaged":
                    if (motorController.SafetyStopEngaged)
                    {
                        Trace.TraceInformation("Safety stop has been engaged.");
                    }
                    else
                    {
                        Trace.TraceInformation("Safety stop has been disengaged.");
                    }
                    break;
                case "AtPosition":
                    if (motorController.AtPosition)
                    {
                        Trace.TraceInformation("Motors stopped at position.");
                        if (!motorController.PositionReached)
                        {
                            Trace.TraceWarning("Correct position was not reached in last movement.");
                        }
                    }
                    break;
                case "AtHome":
                    if (motorController.AtHome)
                    {
                        Trace.TraceInformation("Motors stopped at home.");
                    }
                    break;
                case "Moving":
                    if (motorController.Moving)
                    {
                        Trace.TraceInformation("Motors have started moving");
                    }
                    break;
                case "Stalled":
                    if (motorController.Stalled)
                    {
                        Trace.TraceWarning("Motors stalled last movement");
                    }
                    break;
            }
        }
    }
}
