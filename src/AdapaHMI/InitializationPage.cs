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
using Adapa.Serial;
using Adapa;

namespace AdapaHMI
{
    public partial class InitializationPage : UserControl
    {

        MainForm mainForm;

        public InitializationPage(MainForm mainForm)
        {
            this.mainForm = mainForm;
            InitializeComponent();
        }

        private async void InitializationPage_Load(object sender, EventArgs e)
        {

            // Configure buses 
            /* TODO: 
             - Check that COM ports are not the same
             - Check that ports exist in the first place
             - Add timeouts
            */

            mainForm.motorBus = new BusMaster(new BusPort(Properties.Settings.Default.MotorBusComPort, (BaudRate)Properties.Settings.Default.MotorBusBaudRate));
            mainForm.controlBus = new BusMaster(new BusPort(Properties.Settings.Default.ControlBusComPort, (BaudRate)Properties.Settings.Default.ControlBusBaudRate));

            Task<bool> motorInitializationTask = initializeMotors(mainForm.movementController, mainForm.motors, mainForm.motorBus, mainForm.controlBus);

            if (Properties.Settings.Default.TemperatureSensorCount > 0)
            {
                //TODO: Initialize temperature sensors
            }
            
            if (Properties.Settings.Default.GPIOAvailable)
            {
                //TODO: Initialize GPIO
            }

            if(!await motorInitializationTask)
            {
                //Inialization failed
                TouchMessageBox messageBox = new TouchMessageBox("Failed to initialize motors. Application will exit.", mainForm);
                
                messageBox.ShowDialog();
                Application.Exit();
            }
            


        }

        async Task<bool> initializeMotors(MovementController movementController, List<Motor> motors, BusMaster motorBus, BusMaster controlBus)
        {

            bool motorsInitalized = true;
            
            // Create list of tasks
            List<Task<bool>> configurationTasks = new List<Task<bool>>();

            // Movement controller
            movementController = new MovementController(0, controlBus);
            Task<bool> configureMovementControllerTask = configureMovementControllerAsync(movementController);
            configurationTasks.Add(configureMovementControllerTask);


            // Set up motors
            #region MotorSetup
            await movementController.WriteRegisterAsync(MovementController.Register.MotorLogicPowerOn, 1); //Don't start configuring the motors before the logic power has been turned on

            for (int i = 1; i <= Properties.Settings.Default.MotorCount; i++)
            {
                motors[i] = new Motor((ushort)i, motorBus);
                configurationTasks.Add(configureMotorAsync(motors[i]));
            }

            int configuredMotors = 0;

            while (configurationTasks.Count > 0)
            {
                Task<bool> finishedTask = await Task.WhenAny(configurationTasks);

                if (finishedTask == configureMovementControllerTask)
                {
                    if (await finishedTask)
                    {
                        // Show movement controller as configured in screen
                    }
                    else
                    {
                        // Show movement as failed to configure
                        motorsInitalized = false;
                    }
                }
                else
                {
                    if (await finishedTask)
                    {
                        configuredMotors++;
                    }
                    else
                    {
                        // Show motor as failed to configure
                        motorsInitalized = false;
                    }
                }
            }

            if (configuredMotors == Properties.Settings.Default.MotorCount)
            {
                // Show motors as configured in screen
            }
            else
            {
                // Show motors as not configured in screen
            }
            #endregion MotorSetup

            return motorsInitalized;
        }

        async Task<bool> configureMotorAsync(Motor motor)
        {
            try
            {
                // CurrentScale
                await motor.WriteRegisterAsync(Motor.Register.CurrentScale, Properties.MotorSettings.Default.MotorCurrentScale);
                await motor.StoreRegisterAsync(Motor.Register.CurrentScale, Properties.MotorSettings.Default.MotorCurrentScale);

                // StandbyCurrent
                await motor.WriteRegisterAsync(Motor.Register.StandbyCurrent, Properties.MotorSettings.Default.MotorStandbyCurrent);
                await motor.StoreRegisterAsync(Motor.Register.StandbyCurrent, Properties.MotorSettings.Default.MotorStandbyCurrent);

                // RunCurrent
                await motor.WriteRegisterAsync(Motor.Register.RunCurrent, Properties.MotorSettings.Default.ShapingCurrent);
                await motor.StoreRegisterAsync(Motor.Register.RunCurrent, Properties.MotorSettings.Default.ShapingCurrent);

                // Mode
                await motor.WriteRegisterAsync(Motor.Register.Mode, (int)Motor.Mode.Passive);
                await motor.StoreRegisterAsync(Motor.Register.Mode, (int)Motor.Mode.Positioning);

                // Velocity
                await motor.WriteRegisterAsync(Motor.Register.Velocity, Properties.MotorSettings.Default.ShapingMaxSpeed);
                await motor.StoreRegisterAsync(Motor.Register.Velocity, Properties.MotorSettings.Default.ShapingMaxSpeed);

                // Acceleration
                await motor.WriteRegisterAsync(Motor.Register.Acceleration, (int)Properties.MotorSettings.Default.ShapingAcceleration);
                await motor.StoreRegisterAsync(Motor.Register.Acceleration, (int)Properties.MotorSettings.Default.ShapingAcceleration);

                // StandbyDelay
                await motor.WriteRegisterAsync(Motor.Register.StandbyDelay, Properties.MotorSettings.Default.MotorStandbyDelay);
                await motor.StoreRegisterAsync(Motor.Register.StandbyDelay, Properties.MotorSettings.Default.MotorStandbyDelay);

                // MaxFollowError
                await motor.WriteRegisterAsync(Motor.Register.MaxFollowError, (int)Properties.MotorSettings.Default.ShapingMaxFollowError);
                await motor.StoreRegisterAsync(Motor.Register.MaxFollowError, (int)Properties.MotorSettings.Default.ShapingMaxFollowError);

                // FreeWheelOnError
                await motor.WriteRegisterAsync(Motor.Register.MaxFollowError, Properties.MotorSettings.Default.MotorFreeWheelModeOnError ? 1 : 0);
                await motor.StoreRegisterAsync(Motor.Register.MaxFollowError, Properties.MotorSettings.Default.MotorFreeWheelModeOnError ? 1 : 0);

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
                // Drive power
                if(await mainForm.movementController.ReadRegisterAsync(MovementController.Register.MotorDrivePowerOn) == 1)
                {
                    await mainForm.movementController.WriteRegisterAsync(MovementController.Register.MotorDrivePowerOn, 0);
                }

                // Set AtPositionWindow ??

                // Set PositioningAttemps
                await mainForm.movementController.WriteRegisterAsync(MovementController.Register.PositioningAttempts, Properties.MovControllerSettings.Default.PositioningAttempts);

                // Set StopOnStall ??

                // Set MotorComAttempts
                await mainForm.movementController.WriteRegisterAsync(MovementController.Register.MotorCommunicationAttempts, Properties.MovControllerSettings.Default.MotorBusCommunicationAttempts);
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
