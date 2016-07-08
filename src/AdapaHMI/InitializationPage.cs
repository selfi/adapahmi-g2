using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Adapa.Mould;
using Adapa.Mould.Motor;
using Adapa.Mould.Serial;

namespace AdapaHMI
{
    public partial class InitializationPage : UserControl
    {

        MainForm mainForm;
        public Task initializationTask {get; set; }

        public InitializationPage(MainForm mainForm)
        {
            this.mainForm = mainForm;
            InitializeComponent();
        }

        private void InitializationPage_Load(object sender, EventArgs e)
        {
            initializationTask = initializationAsync();
        }

        async Task initializationAsync()
        {
            // Configure buses 
            /* TODO: 
             - Check that COM ports are not the same
             - Check that ports exist in the first place
             - Add timeouts
            */

            BusPort motorBusPort = new BusPort(Properties.Settings.Default.MotorBusComPort, (BaudRate)Properties.Settings.Default.MotorBusBaudRate);
            BusPort controlBusPort = new BusPort(Properties.Settings.Default.ControlBusComPort, (BaudRate)Properties.Settings.Default.ControlBusBaudRate);

            motorBusPort.ReceiveTimeoutConstant = TimeSpan.FromMilliseconds(Properties.Settings.Default.ReceiveTimeoutConstant);
            motorBusPort.ReceiveInterCharacterTimeoutConstant = TimeSpan.FromMilliseconds(Properties.Settings.Default.ReceiveInterCharacterTimeoutConstant);
            motorBusPort.TransmitTimeoutConstant = TimeSpan.FromMilliseconds(Properties.Settings.Default.TransmitTimeoutConstant);

            controlBusPort.ReceiveTimeoutConstant = TimeSpan.FromMilliseconds(Properties.Settings.Default.ReceiveTimeoutConstant);
            controlBusPort.ReceiveInterCharacterTimeoutConstant = TimeSpan.FromMilliseconds(Properties.Settings.Default.ReceiveInterCharacterTimeoutConstant);
            controlBusPort.TransmitTimeoutConstant = TimeSpan.FromMilliseconds(Properties.Settings.Default.TransmitTimeoutConstant);

            motorBusPort.Open();
            controlBusPort.Open();

            Bus motorBus = new Bus(motorBusPort);
            Bus controlBus = new Bus(controlBusPort);

            motorBus.BusPropagationDelay = TimeSpan.FromMilliseconds(Properties.Settings.Default.BusPropagationDelay);
            controlBus.SlaveProcessingDelay = TimeSpan.FromMilliseconds(Properties.Settings.Default.SlaveProcessingDelay);

            Task<bool> motorInitializationTask = initializeMotorsAsync(mainForm, controlBus, motorBus);

            if (Properties.Settings.Default.TemperatureSensorCount > 0)
            {
                //TODO: Initialize temperature sensors
            }

            if (Properties.Settings.Default.GPIOAvailable)
            {
                //TODO: Initialize GPIO
            }
            if (!(await motorInitializationTask))
            {
                //Inialization failed
                TouchMessageBox messageBox = new TouchMessageBox("Failed to initialize motors. Application will exit.", mainForm);

                messageBox.ShowDialog();
                Application.Exit();
            }
        }

        async Task<bool> initializeMotorsAsync(MainForm mainForm, Bus controlBus, Bus motorBus)
        {

            bool motorsInitalized = true;
            //List<Task<bool>> configurationTasks = new List<Task<bool>>();

            //// Movement controller
            ////mainForm.movementController = new MovementController(1, controlBus);

            //// Set up motors
            //#region MotorSetup
            //await mainForm.movementController.WriteRegisterAsync(MovementController.Register.MotorLogicPowerOn, (byte)1); //Don't start configuring the motors before the logic power has been turned on
            //await mainForm.movementController.WriteRegisterAsync(MovementController.Register.MotorDrivePowerOn, (byte)1); //Don't start configuring the motors before the drive power is on.

            //Task<bool> configureMovementControllerTask = configureMovementControllerAsync(mainForm.movementController);
            //configurationTasks.Add(configureMovementControllerTask);

            //mainForm.motors = new List<Motor>();

            //for (int i = 1; i <= Properties.Settings.Default.MotorCount; i++)
            //{
            //    mainForm.motors.Add(new Motor((ushort)i, motorBus));
            //    configurationTasks.Add(configureMotorAsync(mainForm.motors[i-1]));
            //}

            //int configuredMotors = 0;

            //while (configurationTasks.Count > 0)
            //{
            //    Task<bool> finishedTask = await Task.WhenAny(configurationTasks);
            //    configurationTasks.Remove(finishedTask);

            //    if (finishedTask == configureMovementControllerTask)
            //    {
            //        if (await finishedTask)
            //        {
            //            // Show movement controller as configured in screen
            //        }
            //        else
            //        {
            //            // Show movement as failed to configure
            //            motorsInitalized = false;
            //        }
            //    }
            //    else
            //    {
            //        if (await finishedTask)
            //        {
            //            configuredMotors++;
            //        }
            //        else
            //        {
            //            // Show motor as failed to configure
            //            motorsInitalized = false;
            //        }
            //    }
            //}

            //if (configuredMotors == Properties.Settings.Default.MotorCount)
            //{
            //    // Show motors as configured in screen
            //}
            //else
            //{
            //    // Show motors as not configured in screen
            //}
            //#endregion MotorSetup

            return motorsInitalized;
        }

        async Task<bool> configureMotorAsync(Motor motor)
        {
            try
            {
                // CurrentScale
                //await motor.WriteRegisterAsync(Motor.Register.CurrentScale, Properties.MotorSettings.Default.MotorCurrentScale);
                //await motor.StoreRegisterAsync(Motor.Register.CurrentScale, Properties.MotorSettings.Default.MotorCurrentScale);

                //// StandbyCurrent
                //await motor.WriteRegisterAsync(Motor.Register.StandbyCurrent, Properties.MotorSettings.Default.MotorStandbyCurrent);
                //await motor.StoreRegisterAsync(Motor.Register.StandbyCurrent, Properties.MotorSettings.Default.MotorStandbyCurrent);

                //// RunCurrent
                //await motor.WriteRegisterAsync(Motor.Register.RunCurrent, Properties.MotorSettings.Default.ShapingCurrent);
                //await motor.StoreRegisterAsync(Motor.Register.RunCurrent, Properties.MotorSettings.Default.ShapingCurrent);

                //// Mode
                //await motor.WriteRegisterAsync(Motor.Register.Mode, (int)Motor.Mode.Passive);
                //await motor.StoreRegisterAsync(Motor.Register.Mode, (int)Motor.Mode.Positioning);

                //// Velocity
                //await motor.WriteRegisterAsync(Motor.Register.Velocity, Properties.MotorSettings.Default.ShapingMaxSpeed);
                //await motor.StoreRegisterAsync(Motor.Register.Velocity, Properties.MotorSettings.Default.ShapingMaxSpeed);

                //// Acceleration
                //await motor.WriteRegisterAsync(Motor.Register.Acceleration, (int)Properties.MotorSettings.Default.ShapingAcceleration);
                //await motor.StoreRegisterAsync(Motor.Register.Acceleration, (int)Properties.MotorSettings.Default.ShapingAcceleration);

                //// StandbyDelay
                //await motor.WriteRegisterAsync(Motor.Register.StandbyDelay, Properties.MotorSettings.Default.MotorStandbyDelay);
                //await motor.StoreRegisterAsync(Motor.Register.StandbyDelay, Properties.MotorSettings.Default.MotorStandbyDelay);

                //// MaxFollowError
                //await motor.WriteRegisterAsync(Motor.Register.MaxFollowError, (int)Properties.MotorSettings.Default.ShapingMaxFollowError);
                //await motor.StoreRegisterAsync(Motor.Register.MaxFollowError, (int)Properties.MotorSettings.Default.ShapingMaxFollowError);

                //// FreeWheelOnError
                //await motor.WriteRegisterAsync(Motor.Register.MaxFollowError, Properties.MotorSettings.Default.MotorFreeWheelModeOnError ? 1 : 0);
                //await motor.StoreRegisterAsync(Motor.Register.MaxFollowError, Properties.MotorSettings.Default.MotorFreeWheelModeOnError ? 1 : 0);

                //// Clear initialization needed bit
                //await motor.WriteRegisterAsync(Motor.Register.Warnings, ~(byte)Motor.Warnings.InitializationNeeded);

            }
            catch (Exception ex) when (ex is TimeoutException || ex is UnauthorizedAccessException)
            {
                return false;
            }
            return true;
        }

        async Task<bool> configureMovementControllerAsync (MovementController movementController)
        {
            try
            {
                //// Set AtPositionWindow ??

                //// Set PositioningAttemps
                //await movementController.WriteRegisterAsync(MovementController.Register.PositioningAttempts, Properties.MovControllerSettings.Default.PositioningAttempts);

                //// Set StopOnStall ??

                //// Set MotorComAttempts.
                //await movementController.WriteRegisterAsync(MovementController.Register.MotorCommunicationAttempts, Properties.MovControllerSettings.Default.MotorBusCommunicationAttempts);

                //// Clear initialization needed bit.
                //await movementController.WriteRegisterAsync(MovementController.Register.Warnings, ~(byte)MovementController.Warnings.InitializationNeeded);
            }
            catch(Exception ex) when (ex is TimeoutException || ex is UnauthorizedAccessException)
            {
                // Show movement controller could not be connected
                return false;
            }
            return true;
        }
    }
}
