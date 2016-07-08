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
        private mouldMonitor monitor;

        public SystemStatusPage(MainForm mainForm, mouldMonitor monitor)
        {
            InitializeComponent();

            this.mainForm = mainForm;
            this.monitor = monitor;

            monitor.PropertyChanged += MotorMonitor_PropertyChanged;
        }

        private void calibrateHomePositionButton_Click(object sender, EventArgs e)
        {
            // Calibration happens
            // Cancel idleMonitor
                //Launch calibrationMonitor?
        }

        private async void drivePowerButton_Click(object sender, EventArgs e)
        {
            //if (await mainForm.movementController.ReadRegisterAsync(MovementController.Register.MotorDrivePowerOn) == 0)
            //{
            //    await mainForm.movementController.WriteRegisterAsync(MovementController.Register.MotorDrivePowerOn, 1);
            //}
            //else
            //{
            //    await mainForm.movementController.WriteRegisterAsync(MovementController.Register.MotorDrivePowerOn, 0);
            //}
        }

        private void errorsInfoButton_Click(object sender, EventArgs e)
        {
        }

        private void MotorMonitor_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            UpdateStatusControls();
        }

        private void UpdateStatusControls()
        {
            //// Home calibration needed
            //if (monitor.HomeCalibrationNeeded)
            //{
            //    homeCalibrationNeededLabel.Text = "Home Calibration Needed";
            //    homeCalibrationNeededLabel.BackColor = warningColor;
            //}
            //else
            //{
            //    homeCalibrationNeededLabel.Text = "Home Calibration OK";
            //    homeCalibrationNeededLabel.BackColor = okColor;
            //}

            //bool makeCalibrationButtonVisible = !monitor.HasErrors &
            //    !monitor.MotorDrivePowerOn &
            //    (monitor.AtHome || monitor.AtPosition);
            //calibrateHomePositionButton.Visible = makeCalibrationButtonVisible;
            //if (makeCalibrationButtonVisible)
            //{
            //    if (monitor.AtPosition)
            //    {
            //        calibrateHomePositionButton.Text = "Home";
            //    }
            //    else
            //    {
            //        calibrateHomePositionButton.Text = "Calibrate Home Position";
            //    }
            //}

            //// Drive power
            //if (!monitor.MovementControllerResponding)
            //{
            //    drivePowerLabel.Visible = false;
            //    drivePowerButton.Visible = false;
            //} else if (monitor.EmergencyStopEngaged)
            //{
            //    drivePowerLabel.Text = "Drive Power Off";
            //    drivePowerLabel.BackColor = errorColor;
            //    drivePowerButton.Visible = false;
            //}
            //else
            //{
            //    drivePowerLabel.Visible = true;
            //    drivePowerButton.Visible = true;

            //    if (!monitor.MotorDrivePowerOn)
            //    {
            //        drivePowerLabel.Text = "Drive Power Off";
            //        drivePowerLabel.BackColor = errorColor;
            //        drivePowerButton.Text = "Turn Drive Power On";
            //    }
            //    else
            //    {
            //        drivePowerLabel.Text = "Drive Power On";
            //        drivePowerLabel.BackColor = okColor;
            //        drivePowerButton.Text = "Turn Drive Power Off";
            //    }
            //}

            //// Errors
            //if (!monitor.HasErrors)
            //{
            //    errorsLabel.Text = "No Errors";
            //    errorsLabel.BackColor = okColor;

            //    errorsInfoButton.Visible = false;
            //}
            //else
            //{
            //    errorsLabel.Text = "Errors";
            //    errorsLabel.BackColor = errorColor;

            //    errorsInfoButton.Visible = true;
            //}

            //// Drive power loss
            //if (monitor.MotorsHaveError(mouldMonitor.MotorError.PowerFailure))
            //{
            //    motorDrivePowerLossLabel.Visible = true;
            //}
            //else
            //{
            //    motorDrivePowerLossLabel.Visible = false;
            //}

            //// Motor not responding
            //if (monitor.MotorsHaveError(mouldMonitor.MotorError.NotResponding))
            //{
            //    motorNotRespondingLabel.Visible = true;
            //}
            //else
            //{
            //    motorNotRespondingLabel.Visible = false;
            //}

            //// Movement controller not responding
            //if (!monitor.MovementControllerResponding)
            //{
            //    movementControllerNotRespondingLabel.Visible = true;
            //}
            //else
            //{
            //    movementControllerNotRespondingLabel.Visible = false;
            //}

            //// Motor encoder misalignment
            //if (monitor.MotorsHaveError(mouldMonitor.MotorError.EncoderMisalignment))
            //{
            //    motorEncoderMisalignmentLabel.Visible = true;
            //}
            //else
            //{
            //    motorEncoderMisalignmentLabel.Visible = false;
            //}

            //// Motor driver over current
            //if (monitor.MotorsHaveError(mouldMonitor.MotorError.DriverOverCurrent))
            //{
            //    motorDriverOverCurrentLabel.Visible = true;
            //}
            //else
            //{
            //    motorDriverOverCurrentLabel.Visible = false;
            //}

            //// Motor over temperature
            //if (monitor.MotorsHaveError(mouldMonitor.MotorError.OverTemperature))
            //{
            //    motorOverTemperatureLabel.Visible = true;
            //}
            //else
            //{
            //    motorOverTemperatureLabel.Visible = false;
            //}

            //// Motor driver fault
            //if (monitor.MotorsHaveError(mouldMonitor.MotorError.DriverFault))
            //{
            //    motorDriverFault.Visible = true;
            //}
            //else
            //{
            //    motorDriverFault.Visible = false;
            //}
        }
    }
}
