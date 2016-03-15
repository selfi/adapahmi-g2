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

        public SystemStatusPage()
        {
            InitializeComponent();

            IninitalizeTemperatureSensorModule();

            Program.MainForm.MotorController.PropertyChanged += MotorController_PropertyChanged;
        }

        void IninitalizeTemperatureSensorModule()
        {
            if (Properties.Settings.Default.TemperatureSensorModuleAvailable)
            {
                temperatureSensorModule = new TemperatureSensorModule(Properties.Settings.Default.TemperatureSensorModuleComPortNumber, Properties.Settings.Default.TemperatureSensorCount);

                temperatureLabels = new Label[Properties.Settings.Default.TemperatureSensorCount];
                readTemperatureTimer = new System.Timers.Timer();

                for (int i = 0; i < Properties.Settings.Default.TemperatureSensorCount; i++)
                {
                    temperatureLabels[i] = new Label();
                    temperatureLabels[i].Size = new Size(200, 44);
                    temperatureLabels[i].Location = new Point(812, 55 + i * 56);
                    temperatureLabels[i].TextAlign = ContentAlignment.MiddleCenter;
                    temperatureLabels[i].Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                    temperatureLabels[i].ForeColor = Color.White;

                    temperatureLabels[i].BackColor = errorColor;
                    temperatureLabels[i].Text = "-";

                    this.Controls.Add(temperatureLabels[i]);
                }

                readTemperatureTimer.Elapsed += readTemperatureTimer_Elapsed;
                readTemperatureTimer.Interval = 500;

                Thread temperatureSensorModuleInitThread = new Thread(() => {
                    if (temperatureSensorModule.Connect())
                    {
                        readTemperatureTimer.Enabled = true;
                    }
                });

                temperatureSensorModuleInitThread.Start();
            }
        }

        void readTemperatureTimer_Elapsed(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => readTemperatureTimer_Elapsed(sender, e)));
                return;
            }

            for (int i = 0; i < Properties.Settings.Default.TemperatureSensorCount; i++)
            {
                float temperature;
                if (temperatureSensorModule.GetTemperature(i, out temperature))
                {
                    UpdateTemperatureLabel(i, temperature);
                }
                else
                {
                    temperatureLabels[i].BackColor = errorColor;
                    temperatureLabels[i].Text = "-";
                }
            }
        }

        void UpdateTemperatureLabel(int index, float temperature)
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
            temperatureLabels[index].Text = temperature.ToString("F1") + " °C";
        }

        void MotorController_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MotorController_PropertyChanged(sender, e)));
                return;
            }

            UpdateStatusControls();
        }

        private void UpdateStatusControls()
        {
            // Home calibration needed
            if (Program.MainForm.MotorController.HomeCalibrationNeeded)
            {
                homeCalibrationNeededLabel.Text = "Home Calibration Needed";
                homeCalibrationNeededLabel.BackColor = warningColor;
            }
            else
            {
                homeCalibrationNeededLabel.Text = "Home Calibration OK";
                homeCalibrationNeededLabel.BackColor = okColor;
            }

            bool makeCalibrationButtonVisible = !Program.MainForm.MotorController.HasErrors &
                !Program.MainForm.MotorController.SafetyStopEngaged &
                (Program.MainForm.MotorController.AtHome || Program.MainForm.MotorController.AtPosition);
            calibrateHomePositionButton.Visible = makeCalibrationButtonVisible;
            if (makeCalibrationButtonVisible)
            {
                if (Program.MainForm.MotorController.AtPosition)
                {
                    calibrateHomePositionButton.Text = "Home";
                }
                else
                {
                    calibrateHomePositionButton.Text = "Calibrate Home Position";
                }
            }

            // Drive power
            if (!Program.MainForm.MotorController.MovementControllerResponding)
            {
                drivePowerLabel.Visible = false;
                drivePowerButton.Visible = false;
            }
            else
            {
                drivePowerLabel.Visible = true;

                if (Program.MainForm.MotorController.AtHome || Program.MainForm.MotorController.AtPosition)
                {
                    drivePowerButton.Visible = true;
                }
                else
                {
                    drivePowerButton.Visible = false;
                }

                if (Program.MainForm.MotorController.SafetyStopEngaged)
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
            if (!Program.MainForm.MotorController.HasErrors)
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

            // Drive power loss
            if (Program.MainForm.MotorController.MotorsHaveError(Motors.MotorController.MotorError.PowerFailure))
            {
                motorDrivePowerLossLabel.Visible = true;
            }
            else
            {
                motorDrivePowerLossLabel.Visible = false;
            }

            // Motor not responding
            if (Program.MainForm.MotorController.MotorsHaveError(Motors.MotorController.MotorError.NotResponding))
            {
                motorNotRespondingLabel.Visible = true;
            }
            else
            {
                motorNotRespondingLabel.Visible = false;
            }

            // Movement controller not responding
            if (!Program.MainForm.MotorController.MovementControllerResponding)
            {
                movementControllerNotRespondingLabel.Visible = true;
            }
            else
            {
                movementControllerNotRespondingLabel.Visible = false;
            }

            // Motor encoder misalignment
            if (Program.MainForm.MotorController.MotorsHaveError(Motors.MotorController.MotorError.EncoderMisalignment))
            {
                motorEncoderMisalignmentLabel.Visible = true;
            }
            else
            {
                motorEncoderMisalignmentLabel.Visible = false;
            }

            // Motor driver over current
            if (Program.MainForm.MotorController.MotorsHaveError(Motors.MotorController.MotorError.DriverOverCurrent))
            {
                motorDriverOverCurrentLabel.Visible = true;
            }
            else
            {
                motorDriverOverCurrentLabel.Visible = false;
            }

            // Motor over temperature
            if (Program.MainForm.MotorController.MotorsHaveError(Motors.MotorController.MotorError.OverTemperature))
            {
                motorOverTemperatureLabel.Visible = true;
            }
            else
            {
                motorOverTemperatureLabel.Visible = false;
            }

            // Motor driver fault
            if (Program.MainForm.MotorController.MotorsHaveError(Motors.MotorController.MotorError.DriverFault))
            {
                motorDriverFault.Visible = true;
            }
            else
            {
                motorDriverFault.Visible = false;
            }
        }

        private void calibrateHomePositionButton_Click(object sender, EventArgs e)
        {
            if (Program.MainForm.MotorController.AtPosition)
            {
                TouchConfirmDialog confirmShapingDialog = new TouchConfirmDialog("Move to home", "Are you sure you want to move to home?");
                confirmShapingDialog.ShowDialog();
                if (confirmShapingDialog.DialogResult == DialogResult.OK)
                {
                    Program.MainForm.MotorController.StartMovement(Enumerable.Repeat(0, Properties.Settings.Default.MotorCount).ToArray(), Properties.Settings.Default.ShapingMaxSpeed, Properties.Settings.Default.ShapingAcceleration, Properties.Settings.Default.ShapingCurrent, Properties.Settings.Default.ShapingMaxFollowError);
                }
            }
            else if (Program.MainForm.MotorController.AtHome)
            {
                TouchConfirmDialog confirmShapingDialog = new TouchConfirmDialog("Start home calibration", "Are you sure you want to start home calibration?");
                confirmShapingDialog.ShowDialog();
                if (confirmShapingDialog.DialogResult == DialogResult.OK)
                {
                    int[] offsets;

                    // Load offsets
                    if (!LoadHomeOffsets(out offsets))
                    {
                        TouchMessageBox messageBox = new TouchMessageBox("Failed to open home offsets file.");
                        messageBox.ShowDialog();
                        return;
                    }

                    // Start calibration
                    if (Program.MainForm.MotorController.StartHomeCalibration(offsets,
                        Properties.Settings.Default.HomeCalibrationSpeed,
                        Properties.Settings.Default.HomeCalibrationReturnSpeed,
                        Properties.Settings.Default.HomeCalibrationAcceleration,
                        Properties.Settings.Default.ShapingAcceleration,
                        Properties.Settings.Default.HomeCalibrationCurrent,
                        Properties.Settings.Default.ShapingCurrent,
                        Properties.Settings.Default.HomeCalibrationMaxFollowError,
                        Properties.Settings.Default.ShapingMaxFollowError))
                    {
                        Program.MainForm.EnableMenu(false);
                        while (!Program.MainForm.MotorController.IsIdle)
                        {
                            Application.DoEvents();
                        }
                        Program.MainForm.EnableMenu(true);
                    }
                }
            }
        }

        private bool LoadHomeOffsets(out int[] offsets)
        {
            try
            {
                string offsetsString;
                using (StreamReader offsetsReader = new StreamReader(Properties.Settings.Default.HomeOffsetsPath))
                {
                    offsetsString = offsetsReader.ReadToEnd();
                }
                string[] offsetsStringArray = offsetsString.Split(',');
                if (offsetsStringArray.Length != Properties.Settings.Default.MotorCount)
                {
                    offsets = null;
                    return false;
                }
                offsets = new int[offsetsStringArray.Length];
                for (int i = 0; i < offsets.Length; i++)
                {
                    double positionMM;
                    NumberFormatInfo nfi = new NumberFormatInfo();
                    nfi.NumberDecimalSeparator = ".";
                    nfi.NumberGroupSeparator = "";
                    nfi.NumberDecimalDigits = 2;
                    if (!double.TryParse(offsetsStringArray[i], System.Globalization.NumberStyles.Float, nfi, out positionMM) || positionMM > Properties.Settings.Default.ActuatorTravel)
                    {
                        offsets = null;
                        return false;
                    }
                    offsets[i] = (int)Math.Round((positionMM / Properties.Settings.Default.ActuatorLead) * Properties.Settings.Default.MotorStepsPerRevolution);
                }
                return true;
            }
            catch
            {
                offsets = null;
                return false;
            }
        }

        private void drivePowerButton_Click(object sender, EventArgs e)
        {
            Program.MainForm.MotorController.EngageSafetyStop(!Program.MainForm.MotorController.SafetyStopEngaged);
        }

        private void errorsInfoButton_Click(object sender, EventArgs e)
        {
            Motors.MotorController.MotorErrorListItem[] errorItems = Program.MainForm.MotorController.MotorErrorsList;
            if (errorItems.Length == 0) return;

            string[] motorErrorNames = Enum.GetNames(typeof(Motors.MotorController.MotorError));
            Motors.MotorController.MotorError[] motorErrorValues = Enum.GetValues(typeof(Motors.MotorController.MotorError)).Cast<Motors.MotorController.MotorError>().ToArray();
            List<int>[] motorErrorAddresses = new List<int>[motorErrorNames.Length];
            for (int i = 0; i < motorErrorAddresses.Length; i++)
            {
                motorErrorAddresses[i] = new List<int>();
            }

            foreach (Motors.MotorController.MotorErrorListItem errorItem in errorItems)
            {
                int index = Array.IndexOf(motorErrorValues, errorItem.Error);
                Debug.Assert(index != -1);
                motorErrorAddresses[index].Add(errorItem.Address);
            }

            string[] motorErrorAdressRanges = new string[motorErrorNames.Length];

            for (int i = 0; i < motorErrorAddresses.Length; i++)
            {
                motorErrorAdressRanges[i] = "";
                motorErrorAddresses[i].Sort();

                Tuple<int, int>[] addressRanges = RangeFromNumbers(motorErrorAddresses[i]).ToArray();

                for (int j = 0; j < addressRanges.Length; j++)
                {
                    if (addressRanges[j].Item1 == addressRanges[j].Item2)
                    {
                        motorErrorAdressRanges[i] += addressRanges[j].Item1.ToString();
                    }
                    else
                    {
                        motorErrorAdressRanges[i] += addressRanges[j].Item1.ToString() + "-" + addressRanges[j].Item2.ToString();
                    }

                    if (j == addressRanges.Length - 1)
                    {
                        motorErrorAdressRanges[i] += ".";
                    }
                    else
                    {
                        motorErrorAdressRanges[i] += ", ";
                    }
                }
            }

            string errorString = "";

            for (int i = 0; i < motorErrorNames.Length; i++)
            {
                if (motorErrorAddresses[i].Count != 0)
                {
                    errorString += motorErrorNames[i] + ": ";
                    errorString += motorErrorAdressRanges[i];
                    errorString += Environment.NewLine;
                }
            }

            errorString.TrimEnd(Environment.NewLine.ToCharArray());

            TouchMessageBox messageBox = new TouchMessageBox(errorString);
            messageBox.ShowDialog();
        }

        /// <summary>
        /// e.g. 1,3,5,6,7,8,9,10,12
        /// becomes
        /// (1,1),(3,3),(5,10),(12,12)
        /// </summary>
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
    }
}
