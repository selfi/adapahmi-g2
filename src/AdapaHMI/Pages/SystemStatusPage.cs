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

namespace AdapaHMI.Pages
{
    public partial class SystemStatusPage : UserControl
    {
        private Color errorColor = Color.Red;
        private Color warningColor = Color.Gold;
        private Color okColor = Color.FromArgb(122, 201, 67);

        private TemperatureSensorModule temperatureSensorModule;
        private Label[] temperatureLabels;
        private System.Timers.Timer readTemperatureTimer;

        private MainForm mainForm;
        private MouldStateManager monitor;

        public SystemStatusPage(MainForm mainForm, MouldStateManager monitor)
        {
            InitializeComponent();

            this.mainForm = mainForm;
            this.monitor = monitor;

            monitor.PropertyChanged += statusPropertyChanged;
            UpdateStatusControls();
        }

        private void calibrateHomePositionButton_Click(object sender, EventArgs e)
        {
            // TODO
        }

        private async void drivePowerButton_Click(object sender, EventArgs e)
        {
            // Temporary method
            if (monitor.DrivePowerOn)
            {
                monitor.TurnDrivePowerOff();
            }
            else
            {
                monitor.TurnDrivePowerOn();
            }
        }

        private void errorsInfoButton_Click(object sender, EventArgs e)
        {
            string errorString = "";
            List<int> addresses;

            // Drive power loss
            if (monitor.DrivePowerLoss)
            {
                addresses = monitor.MotorStateList.FindAll(m => m.motorErrors.HasFlag(MotorErrors.LowMotorVoltage)).Select(m => (int)m.motor.Address).ToList();
                errorString += "Motor Drive Power Loss: ";
                errorString += numbersToRangesToString(addresses);
                errorString += Environment.NewLine;
            }

            // Motors not responding
            if (!monitor.MotorsResponding)
            {
                addresses = monitor.MotorStateList.FindAll(m => m.isNotResponding).Select(m => (int)m.motor.Address).ToList();
                errorString += "Motors not responding: ";
                errorString += numbersToRangesToString(addresses);
                errorString += Environment.NewLine;
            }

            // Encoder missalignment
            if (monitor.EncoderMisalignment)
            {
                addresses = monitor.MotorStateList.FindAll(m => m.motorErrors.HasFlag(MotorErrors.EncoderMisalignment)).Select(m => (int)m.motor.Address).ToList();
                errorString += "Encoder missalignment: ";
                errorString += numbersToRangesToString(addresses.Cast<int>().ToList());
                errorString += Environment.NewLine;
            }

            // Driver over current
            if (monitor.DriverOverCurrent)
            {
                addresses = monitor.MotorStateList.FindAll(m => m.motorErrors.HasFlag(MotorErrors.DriverOverCurrent)).Select(m => (int)m.motor.Address).ToList();
                errorString += "Driver over current: ";
                errorString += numbersToRangesToString(addresses.Cast<int>().ToList());
                errorString += Environment.NewLine;
            }

            // Over temperature
            if (monitor.DriverOverTemperature)
            {
                addresses = monitor.MotorStateList.FindAll(m => m.motorErrors.HasFlag(MotorErrors.DriverOverTemperature)).Select(m => (int)m.motor.Address).ToList();
                errorString += "Driver over current: ";
                errorString += numbersToRangesToString(addresses.Cast<int>().ToList());
                errorString += Environment.NewLine;
            }

            // Motor driver fault
            if (monitor.DriverFault)
            {
                addresses = monitor.MotorStateList.FindAll(m => m.motorErrors.HasFlag(MotorErrors.DriverFault)).Select(m => (int)m.motor.Address).ToList();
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
            UpdateStatusControls();
            UpdateDrivePowerControls();
        }

        private void UpdateStatusControls()
        {
            // Home calibration needed
            if (monitor.HomeCalibrationNeeded)
            {
                homeCalibrationNeededLabel.Text = "Home Calibration Needed";
                homeCalibrationNeededLabel.BackColor = warningColor;
            }
            else
            {
                homeCalibrationNeededLabel.Text = "Home Calibration OK";
                homeCalibrationNeededLabel.BackColor = okColor;
            }

            bool makeCalibrationButtonVisible = !monitor.HasErrors &
                !monitor.DrivePowerOn &
                (monitor.AtHome || monitor.AtTargetPosition);

            calibrateHomePositionButton.Visible = makeCalibrationButtonVisible;
            if (makeCalibrationButtonVisible)
            {
                if (!monitor.AtHome)
                {
                    calibrateHomePositionButton.Text = "Home";
                }
                else
                {
                    calibrateHomePositionButton.Text = "Calibrate Home Position";
                }
            }

            // Errors
            if (!monitor.HasErrors && monitor.MotorsResponding && monitor.MovementControllerResponding)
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
            if (!monitor.MotorsResponding)
            {
                motorNotRespondingLabel.Visible = true;
            }
            else
            {
                motorNotRespondingLabel.Visible = false;
            }

            // Movement controller not responding
            if (!monitor.MovementControllerResponding)
            {
                movementControllerNotRespondingLabel.Visible = true;
            }
            else
            {
                movementControllerNotRespondingLabel.Visible = false;
            }

            // Motor encoder misalignment
            if (monitor.EncoderMisalignment)
            {
                motorEncoderMisalignmentLabel.Visible = true;
            }
            else
            {
                motorEncoderMisalignmentLabel.Visible = false;
            }

            // Motor driver power loss
            if (monitor.DrivePowerLoss)
            {
                motorDrivePowerLossLabel.Visible = true;
            }
            else
            {
                motorDrivePowerLossLabel.Visible = false;
            }

                // Motor driver over current
                if (monitor.DriverOverCurrent)
            {
                motorDriverOverCurrentLabel.Visible = true;
            }
            else
            {
                motorDriverOverCurrentLabel.Visible = false;
            }

            // Motor over temperature
            if (monitor.DriverOverTemperature)
            {
                motorOverTemperatureLabel.Visible = true;
            }
            else
            {
                motorOverTemperatureLabel.Visible = false;
            }

            // Motor driver fault
            if (monitor.DriverFault)
            {
                motorDriverFault.Visible = true;
            }
            else
            {
                motorDriverFault.Visible = false;
            }
        }

        private void UpdateDrivePowerControls()
        {
            // Drive power
            if (!monitor.MovementControllerResponding)
            {
                drivePowerLabel.Visible = false;
                drivePowerButton.Visible = false;
            }
            else if (monitor.EmergencyStopEngaged)
            {
                drivePowerLabel.Text = "Drive Power Off";
                drivePowerLabel.BackColor = errorColor;
                drivePowerButton.Visible = false;
            }
            else
            {
                drivePowerLabel.Visible = true;
                drivePowerButton.Visible = true;
                if (!monitor.DrivePowerOn)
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
    }
}
