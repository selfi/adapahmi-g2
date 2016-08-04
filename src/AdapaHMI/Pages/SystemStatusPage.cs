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
using System.Diagnostics;

using Adapa;
using Adapa.Mould;
using AdapaHMI.Managers;

namespace AdapaHMI.Pages
{
    public partial class SystemStatusPage : UserControl
    {
        /*private Color errorColor = Color.Red;
        private Color warningColor = Color.Gold;
        private Color okColor = Color.FromArgb(122, 201, 67);

        private Label[] temperatureLabels;
        private System.Collections.Specialized.StringCollection temperatureChannelNames = Properties.Settings.Default.TemperatureChannels;

        private MainForm mainForm;
        private MouldStateManager stateManager;*/

        List<UserControl> systemStatusPages = new List<UserControl>();

        public SystemStatusPage(TemperatureStateManager temperatureStateManager, LaserProjectorStateManager laserProjectorStateManager)
        {
            InitializeComponent();

            systemStatusPages.Add(new SystemStatus.GeneralPage(temperatureStateManager, laserProjectorStateManager));
            systemStatusPages.Add(new SystemStatus.PowerPage());
            systemStatusPages.Add(new SystemStatus.MotorsPage());
            if (temperatureStateManager != null)
            {
                systemStatusPages.Add(new SystemStatus.TemperaturePage(temperatureStateManager));
            }
            for (int i = 0; i < systemStatusPages.Count; i++)
            {
                systemStatusPages[i].Dock = DockStyle.Fill;
                systemStatusPages[i].Visible = false;
                contentPanel.Controls.Add(systemStatusPages[i]);
            }

            categoryListBox.ListBox.SelectedIndexChanged += categoryListBox_SelectedIndexChanged;
            categoryListBox.ListBox.Items.Add("General");
            categoryListBox.ListBox.Items.Add("Power");
            categoryListBox.ListBox.Items.Add("Motors");
            if (temperatureStateManager != null)
            {
                categoryListBox.ListBox.Items.Add("Temperature");
            }

            categoryListBox.ListBox.SelectedIndex = 0;

            /*this.mainForm = mainForm;
            this.stateManager = stateManager;

            // Temperature measurement controls
            temperatureLabels = new Label[Properties.Settings.Default.TemperatureChannels.Count];

            for (int i = 0; i < Properties.Settings.Default.TemperatureChannels.Count; i++)
            {
                temperatureLabels[i] = new Label();
                temperatureLabels[i].Size = new Size(200, 44);
                temperatureLabels[i].Location = new Point(812, 55 + i * 56);
                temperatureLabels[i].TextAlign = ContentAlignment.MiddleCenter;
                temperatureLabels[i].Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                temperatureLabels[i].ForeColor = Color.White;

                temperatureLabels[i].BackColor = errorColor;
                temperatureLabels[i].Text = temperatureChannelNames[i] + ": -";

                this.Controls.Add(temperatureLabels[i]);
            }

            stateManager.PropertyChanged += statusPropertyChanged;
            UpdateStatusControls();*/
        }

        private void categoryListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (categoryListBox.ListBox.SelectedIndex >= 0 && categoryListBox.ListBox.SelectedIndex < systemStatusPages.Count)
            {
                systemStatusPages[categoryListBox.ListBox.SelectedIndex].Visible = true;
            }
            for (int i = 0; i < systemStatusPages.Count; i++)
            {
                if (i != categoryListBox.ListBox.SelectedIndex)
                {
                    systemStatusPages[i].Visible = false;
                }
            }
        }

        public static Color GetStateColor(SystemState state)
        {
            switch (state)
            {
                case SystemState.OK:
                    return Color.FromArgb(122, 201, 67);
                case SystemState.Warning:
                    return Color.Gold;
                case SystemState.Error:
                    return Color.Red;
                case SystemState.Unknown:
                    return Color.Black;
                default:
                    return Color.Black;
            }
        }

        public static Image GetStateImage(SystemState state)
        {
            switch (state)
            {
                case SystemState.OK:
                    return Properties.Resources.green_check_mark_icon;
                case SystemState.Warning:
                    return Properties.Resources.yellow_exclamation_mark_icon;
                case SystemState.Error:
                    return Properties.Resources.red_cross_icon;
                case SystemState.Unknown:
                    return Properties.Resources.question_mark_icon;
                default:
                    return Properties.Resources.question_mark_icon;
            }
        }

        /*private void calibrateHomePositionButton_Click(object sender, EventArgs e)
        {
            // TODO
        }

        private void drivePowerButton_Click(object sender, EventArgs e)
        {
            // Temporary method
            if (stateManager.DrivePowerOn)
                {
                    stateManager.TurnDrivePowerOff();
                }
                else
                {
                    stateManager.TurnDrivePowerOn();
                }

        }

        private void errorsInfoButton_Click(object sender, EventArgs e)
        {
            string errorString = "";
            List<int> addresses;

            // Drive power loss
            if (stateManager.DrivePowerLoss)
            {
                addresses = stateManager.MotorStateList.FindAll(m => m.motorErrors.HasFlag(MotorErrors.LowMotorVoltage)).Select(m => (int)m.motor.Address).ToList();
                errorString += "Motor Drive Power Loss: ";
                errorString += numbersToRangesToString(addresses);
                errorString += Environment.NewLine;
            }

            // Motors not responding
            if (!stateManager.MotorsResponding)
            {
                addresses = stateManager.MotorStateList.FindAll(m => m.isNotResponding).Select(m => (int)m.motor.Address).ToList();
                errorString += "Motors not responding: ";
                errorString += numbersToRangesToString(addresses);
                errorString += Environment.NewLine;
            }

            // Encoder missalignment
            if (stateManager.EncoderMisalignment)
            {
                addresses = stateManager.MotorStateList.FindAll(m => m.motorErrors.HasFlag(MotorErrors.EncoderMisalignment)).Select(m => (int)m.motor.Address).ToList();
                errorString += "Encoder missalignment: ";
                errorString += numbersToRangesToString(addresses.Cast<int>().ToList());
                errorString += Environment.NewLine;
            }

            // Driver over current
            if (stateManager.DriverOverCurrent)
            {
                addresses = stateManager.MotorStateList.FindAll(m => m.motorErrors.HasFlag(MotorErrors.DriverOverCurrent)).Select(m => (int)m.motor.Address).ToList();
                errorString += "Driver over current: ";
                errorString += numbersToRangesToString(addresses.Cast<int>().ToList());
                errorString += Environment.NewLine;
            }

            // Over temperature
            if (stateManager.DriverOverTemperature)
            {
                addresses = stateManager.MotorStateList.FindAll(m => m.motorErrors.HasFlag(MotorErrors.DriverOverTemperature)).Select(m => (int)m.motor.Address).ToList();
                errorString += "Driver over current: ";
                errorString += numbersToRangesToString(addresses.Cast<int>().ToList());
                errorString += Environment.NewLine;
            }

            // Motor driver fault
            if (stateManager.DriverFault)
            {
                addresses = stateManager.MotorStateList.FindAll(m => m.motorErrors.HasFlag(MotorErrors.DriverFault)).Select(m => (int)m.motor.Address).ToList();
                errorString += "Driver fault: ";
                errorString += numbersToRangesToString(addresses.Cast<int>().ToList());
                errorString += Environment.NewLine;
            }

            // Show dialog
            TouchMessageBox messageBox = new TouchMessageBox(errorString);
            messageBox.ShowDialog();
        }

        private void statusPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                // Call delegate (in this case statusPropertyChanged(sender, e)) and execute in its class thread (Invoke)
                BeginInvoke((Action)(() => statusPropertyChanged(sender, e)));
                return;
            }

            MouldStateManager stateManager = (MouldStateManager)sender;

            if (e.PropertyName == "NewTemperaturesAvailable")
            {
                for (int i = 0; i < Properties.Settings.Default.TemperatureChannels.Count; i++)
                {
                    UpdateTemperatureLabel(i, stateManager.TemperatureArray[i]);
                }
            }
            else
            {
                UpdateStatusControls();
            }

        }

        private void UpdateStatusControls()
        {
            // Home calibration needed
            if (stateManager.HomeCalibrationNeeded)
            {
                homeCalibrationNeededLabel.Text = "Home Calibration Needed";
                homeCalibrationNeededLabel.BackColor = warningColor;
            }
            else
            {
                homeCalibrationNeededLabel.Text = "Home Calibration OK";
                homeCalibrationNeededLabel.BackColor = okColor;
            }

            bool makeCalibrationButtonVisible = !stateManager.HasErrors & stateManager.DrivePowerOn;

            calibrateHomePositionButton.Visible = makeCalibrationButtonVisible;
            if (makeCalibrationButtonVisible)
            {
                if (!stateManager.AtHome)
                {
                    calibrateHomePositionButton.Text = "Home";
                }
                else
                {
                    calibrateHomePositionButton.Text = "Calibrate Home Position";
                }
            }

            // Drive power
            if (!stateManager.MovementControllerResponding)
            {
                drivePowerLabel.Visible = false;
                drivePowerButton.Visible = false;
            }
            else if (stateManager.EmergencyStopEngaged)
            {
                drivePowerLabel.Text = "Drive Power Off";
                drivePowerLabel.BackColor = errorColor;
                drivePowerButton.Visible = false;
            }
            else
            {
                drivePowerLabel.Visible = true;
                drivePowerButton.Visible = true;
                if (!stateManager.DrivePowerOn)
                {
                    drivePowerLabel.Text = "Drive Power Off";
                    drivePowerLabel.BackColor = errorColor;
                    drivePowerButton.Text = "Turn Drive Power On";
                }
                else
                {
                    drivePowerLabel.Text = "Drive Power On";
                    drivePowerLabel.BackColor = okColor;
                    drivePowerButton.Text = "Turn Drive Power Off";
                }
            }

            // Errors
            if (!stateManager.HasErrors && stateManager.MotorsResponding && stateManager.MovementControllerResponding)
            {
                errorsLabel.Text = "No Errors";
                errorsLabel.BackColor = okColor;

                errorsInfoButton.Visible = false;
            }
            else
            {
                errorsLabel.Text = "Errors";
                errorsLabel.BackColor = errorColor;

                errorsInfoButton.Visible = true;
            }

            // Motor not responding
            if (!stateManager.MotorsResponding)
            {
                motorNotRespondingLabel.Visible = true;
            }
            else
            {
                motorNotRespondingLabel.Visible = false;
            }

            // Movement controller not responding
            if (!stateManager.MovementControllerResponding)
            {
                movementControllerNotRespondingLabel.Visible = true;
            }
            else
            {
                movementControllerNotRespondingLabel.Visible = false;
            }

            // Motor encoder misalignment
            if (stateManager.EncoderMisalignment)
            {
                motorEncoderMisalignmentLabel.Visible = true;
            }
            else
            {
                motorEncoderMisalignmentLabel.Visible = false;
            }

            // Motor driver power loss
            if (stateManager.DrivePowerLoss)
            {
                motorDrivePowerLossLabel.Visible = true;
            }
            else
            {
                motorDrivePowerLossLabel.Visible = false;
            }

                // Motor driver over current
                if (stateManager.DriverOverCurrent)
            {
                motorDriverOverCurrentLabel.Visible = true;
            }
            else
            {
                motorDriverOverCurrentLabel.Visible = false;
            }

            // Motor over temperature
            if (stateManager.DriverOverTemperature)
            {
                motorOverTemperatureLabel.Visible = true;
            }
            else
            {
                motorOverTemperatureLabel.Visible = false;
            }

            // Motor driver fault
            if (stateManager.DriverFault)
            {
                motorDriverFault.Visible = true;
            }
            else
            {
                motorDriverFault.Visible = false;
            }
        }

        private static IEnumerable<Tuple<int, int>> RangeFromNumbers(IEnumerable<int> numberList)
        {
            Tuple<int, int> currentRange = null;
            foreach (var num in numberList)
            {
                if (currentRange == null)
                {
                    currentRange = Tuple.Create(num, num);
                }
                else if (currentRange.Item2 == num - 1)
                {
                    currentRange = Tuple.Create(currentRange.Item1, num);
                }
                else
                {
                    yield return currentRange;
                    currentRange = Tuple.Create(num, num);
                }
            }
            if (currentRange != null)
            {
                yield return currentRange;
            }
        }

        private string numbersToRangesToString(List<int> numbers)
        {
            numbers.Sort();
            List<Tuple<int, int>> numberRanges = RangeFromNumbers(numbers).ToList();

            string ranges = "";
            foreach (Tuple<int, int> range in numberRanges)
            {
                if (range.Item1 == range.Item2)
                {
                    ranges += range.Item1.ToString();
                }
                else
                {
                    ranges += range.Item1.ToString() + "-" + range.Item2.ToString();
                }

                if (range == numberRanges.Last())
                {
                    ranges += ".";
                }
                else
                {
                    ranges += ", ";
                }
            }

            return ranges;
        }

        void UpdateTemperatureLabel(int index, float temperature)
        {
            if (float.IsNaN(temperature))
            {
                temperatureLabels[index].Text = temperatureChannelNames[index] + ": -";
                temperatureLabels[index].BackColor = errorColor;
            }
            else
            {
                if (temperature > Properties.Settings.Default.TemperatureSensorErrorLevel)
                {
                    temperatureLabels[index].BackColor = errorColor;
                }
                else if (temperature > Properties.Settings.Default.TemperatureSensorWarningLevel)
                {
                    temperatureLabels[index].BackColor = warningColor;
                }
                else
                {
                    temperatureLabels[index].BackColor = okColor;
                }
                temperatureLabels[index].Text = temperatureChannelNames[index] + ": " + temperature.ToString("F1") + " °C";
            }
        }*/
    }
}
