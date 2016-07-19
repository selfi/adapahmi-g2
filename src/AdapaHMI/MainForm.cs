using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.IO;

using Adapa.Mould;
using Adapa.Mould.Serial;

using AdapaHMI.Pages;
using AdapaHMI.Controls;
using System.Diagnostics;
using System.Threading;

namespace AdapaHMI
{
    public partial class MainForm : Form
    {
        private NavigationPage navigationPage;

        private BusPort controlBusPort;
        private BusPort motorBusPort;

        private Bus controlBus;
        private Bus motorBus;

        private MovementController movementController;
        private List<Motor> motors;

        private static readonly TraceSource traceSource = new TraceSource("MainFormTraceSource");

        public static TraceSource TraceSource
        {
            get
            {
                return traceSource;
            }
        }

        public MainForm()
        {
            InitializeComponent();
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            if (await InitializeAsync())
            {
                navigationPage = new NavigationPage(this);
                this.Controls.Add(navigationPage);
            }
        }

        private async Task<bool> InitializeAsync()
        {
            InitializationPage initializationPage = new InitializationPage();
            this.Controls.Add(initializationPage);

            Application.DoEvents();

            // TODO: Initialize TraceListener and add TraceSources?

            try
            {
                #region Bus ports and buses

                // Open BusPorts and create Bus objects
                initializationPage.SetProgressText("Opening bus ports...");
                Application.DoEvents();

                controlBusPort = new BusPort(Properties.Settings.Default.ControlBusComPort, Properties.Settings.Default.ControlBusBaudRate);
                controlBusPort.ReceiveInterCharacterTimeoutConstant = TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.ControlBusReceiveInterCharacterTimeoutConstant);
                controlBusPort.ReceiveTimeoutConstant = TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.ControlBusReceiveTimeoutConstant);
                controlBusPort.TransmitTimeoutConstant = TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.ControlBusTransmitTimeoutConstant);
                try
                {
                    controlBusPort.Open();
                }
                catch (IOException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "IOException when opening control bus port with port name " + Properties.Settings.Default.ControlBusComPort + " and baud rate " + Properties.Settings.Default.ControlBusBaudRate.ToString() + ".");
                    TouchMessageBox.Show("Error", "Failed to open control bus port. Application will exit.");
                    Application.Exit();
                    return false;
                }
                catch (UnauthorizedAccessException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "UnauthorizedAccessException when opening control bus port with port name " + Properties.Settings.Default.ControlBusComPort + " and baud rate " + Properties.Settings.Default.ControlBusBaudRate.ToString() + ".");
                    TouchMessageBox.Show("Error", "Failed to access control bus port. Application will exit.");
                    Application.Exit();
                    return false;
                }
                controlBus = new Bus(controlBusPort);
                controlBus.PropagationDelay = TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.ControlBusPropagationDelay);

                motorBusPort = new BusPort(Properties.Settings.Default.MotorBusComPort, Properties.Settings.Default.MotorBusBaudRate);
                motorBusPort.ReceiveInterCharacterTimeoutConstant = TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.MotorBusReceiveInterCharacterTimeoutConstant);
                motorBusPort.ReceiveTimeoutConstant = TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.MotorBusReceiveTimeoutConstant);
                motorBusPort.TransmitTimeoutConstant = TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.MotorBusTransmitTimeoutConstant);
                try
                {
                    motorBusPort.Open();
                }
                catch (IOException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "IOException when opening motor bus port with port name " + Properties.Settings.Default.MotorBusComPort + " and baud rate " + Properties.Settings.Default.MotorBusBaudRate.ToString() + ".");
                    TouchMessageBox.Show("Error", "Failed to open motor bus port. Application will exit.");
                    Application.Exit();
                    return false;
                }
                catch (UnauthorizedAccessException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "UnauthorizedAccessException when opening motor bus port with port name " + Properties.Settings.Default.MotorBusComPort + " and baud rate " + Properties.Settings.Default.MotorBusBaudRate.ToString() + ".");
                    TouchMessageBox.Show("Error", "Failed to access motor bus port. Application will exit.");
                    Application.Exit();
                    return false;
                }
                motorBus = new Bus(motorBusPort);
                motorBus.PropagationDelay = TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.MotorBusPropagationDelay);

                #endregion

                #region Device

                // TODO: Device.TraceSource.Listeners.Add(?);
                Device.CommunicationAttempts = Properties.Settings.Default.DeviceCommunicationAttempts;

                #endregion

                #region Movement Controller

                // Initialize Movement Controller
                initializationPage.SetProgressText("Initializing Movement Controller...");
                Application.DoEvents();

                MovementController.ProcessingDelay = TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.MovementControllerProcessingDelay);
                MovementController.OnBackgroundUpdateTaskExceptionThrown += MovementController_OnBackgroundUpdateTaskExceptionThrown; // TODO

                await MovementController.PauseBackgroundUpdateAsync();
                movementController = new MovementController(Properties.Settings.Default.MovementControllerAddress, controlBus, motorBus);

                try
                {
                    // Stop Movement Controller in the odd case that it is doing a movement.
                    MovementControllerStatus status = (MovementControllerStatus)await movementController.ReadRegisterAsync(MovementControllerRegister.Status);
                    if (!status.HasFlag(MovementControllerStatus.Idle))
                    {
                        await movementController.StopAsync();
                        do
                        {
                            status = (MovementControllerStatus)await movementController.ReadRegisterAsync(MovementControllerRegister.Status);
                        }
                        while (!status.HasFlag(MovementControllerStatus.Idle));
                    }

                    // Get motors start address and check that it corresponds with the one set in settings
                    ushort motorsStartAddress = (ushort)await movementController.ReadRegisterAsync(MovementControllerRegister.MotorsStartAddress);
                    if (motorsStartAddress != Properties.Settings.Default.MotorsStartAddress)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Motors start address on Movement Controller (" + motorsStartAddress + ") is not equal to value from settings file (" + Properties.Settings.Default.MotorsStartAddress + ")");
                        TouchMessageBox.Show("Error", "Movement Controller is not configured correctly. Application will exit.");
                        Application.Exit();
                        return false;
                    }

                    // Get motors count and check that it corresponds with the one set in settings
                    ushort motorsCount = (ushort)await movementController.ReadRegisterAsync(MovementControllerRegister.MotorsCount);
                    if (motorsCount != Properties.Settings.Default.MotorsCount)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Motors count on Movement Controller (" + motorsCount + ") is not equal to value from settings file (" + Properties.Settings.Default.MotorsCount + ")");
                        TouchMessageBox.Show("Error", "Movement Controller is not configured correctly. Application will exit.");
                        Application.Exit();
                        return false;
                    }
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Movement Controller connection failed during initialization.");
                    TouchMessageBox.Show("Error", "Connection to Movement Controller failed. Application will exit.");
                    Application.Exit();
                    return false;
                }

                MovementControllerConfiguration configuration;
                try
                {
                    // Load configuration
                    configuration = MovementControllerConfiguration.FromFile(Properties.Settings.Default.MovementControllerConfigurationFilePath);
                }
                catch (Exception ex) when (ex is ArgumentException || ex is FileNotFoundException || ex is DirectoryNotFoundException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Movement Controller configuration not found in path " + Properties.Settings.Default.MovementControllerConfigurationFilePath + ".");
                    TouchMessageBox.Show("Error", "Could not find Movement Controller configuration file. Application will exit.");
                    Application.Exit();
                    return false;
                }
                
                try
                {
                    // Upload configuration to Movement Controller
                    await movementController.UploadConfigurationAsync(configuration);

                    // Enable drive power on Movement Controller
                    await movementController.WriteRegisterAsync(MovementControllerRegister.MotorDrivePowerOn, 1); // TODO: Wait until we are ramping up motor current?

                    // Update properties
                    await movementController.UpdateAsync();
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Movement Controller connection failed during initialization.");
                    TouchMessageBox.Show("Error", "Connection to Movement Controller failed. Application will exit.");
                    Application.Exit();
                    return false;
                }

                #endregion

                #region Motor

                // TODO
                /*Motor.ProcessingDelay = TimeSpan.FromMilliseconds(1);
                if (Motor.IsBackgroundUpdateStarted) await Motor.PauseBackgroundUpdateAsync();
                motors = new List<Motor>(motorsCount);
                for (int i = 0; i < motorsCount; i++)
                {
                    motors.Add(new Motor((ushort)(i + 1), motorBus));
                }*/

                #endregion

                #region Laser projector

                // TODO

                #endregion

                #region Temperature Sensors

                // TODO

                #endregion

                #region Stored positions

                // TODO

                #endregion

                #region Managers

                // TODO

                #endregion

                // TODO: Add property changed event handlers to movementController
                // TODO: Add property changed event handlers to motors

                MovementController.StartBackgroundUpdate();
                // TEMP: Motor.StartBackgroundUpdate();
            }
            catch (Exception ex)
            {
                TraceSource.TraceEvent(TraceEventType.Error, 0, "Unknown exception occured while initializing:" + Environment.NewLine + ex.ToString());
                TouchMessageBox.Show("Error", "Unknown error occured. Application will exit.");
                Application.Exit();
                return false;
            }
            finally
            {
                this.Controls.Remove(initializationPage);
            }
            return true;
        }

        private void MovementController_OnBackgroundUpdateTaskExceptionThrown(Exception taskException)
        {
            // TODO
            throw new NotImplementedException();
        }

        private TimeSpan TimeSpanFromFractionalMilliSeconds(double value)
        {
            return TimeSpan.FromTicks((long)Math.Round(TimeSpan.TicksPerMillisecond * value)); ;
        }

        /*
        async Task initializationAsync()
        {
            // Configure buses 
            //TODO: 
            // - Check that COM ports are not the same
            // - Check that ports exist in the first place
            // - Add timeouts
            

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

            if (!(await motorInitializationTask))
            {
                //Inialization failed
                TouchMessageBox messageBox = new TouchMessageBox("Failed to initialize motors. Application will exit.");

                messageBox.ShowDialog();
                Application.Exit();
            }
        }
        async Task<bool> initializeMotorsAsync(MainForm mainForm, Bus controlBus, Bus motorBus)
        {

            bool motorsInitalized = true;
            List<Task<bool>> configurationTasks = new List<Task<bool>>();

            // Movement controller
            mainForm.movementController = new MovementController(1, controlBus, motorBus);

            // Set up motors
            #region MotorSetup
            await mainForm.movementController.WriteRegisterAsync(MovementControllerRegister.MotorLogicPowerOn, (byte)1); //Don't start configuring the motors before the logic power has been turned on
            await mainForm.movementController.WriteRegisterAsync(MovementControllerRegister.MotorDrivePowerOn, (byte)1); //Don't start configuring the motors before the drive power is on.

            Task<bool> configureMovementControllerTask = configureMovementControllerAsync(mainForm.movementController);
            configurationTasks.Add(configureMovementControllerTask);

            

            mainForm.motors = new List<Motor>();

            for (int i = 1; i <= Properties.Settings.Default.MotorCount; i++)
            {
                mainForm.motors.Add(new Motor((ushort)i, motorBus));
                configurationTasks.Add(configureMotorAsync(mainForm.motors[i - 1]));
            }

            int configuredMotors = 0;

            while (configurationTasks.Count > 0)
            {
                Task<bool> finishedTask = await Task.WhenAny(configurationTasks);
                configurationTasks.Remove(finishedTask);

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
                //CurrentScale
                await motor.WriteRegisterAsync(MotorRegister.CurrentScale, Properties.MotorSettings.Default.MotorCurrentScale);
                await motor.StoreRegisterAsync(MotorRegister.CurrentScale, Properties.MotorSettings.Default.MotorCurrentScale);

                // StandbyCurrent
                await motor.WriteRegisterAsync(MotorRegister.StandbyCurrent, Properties.MotorSettings.Default.MotorStandbyCurrent);
                await motor.StoreRegisterAsync(MotorRegister.StandbyCurrent, Properties.MotorSettings.Default.MotorStandbyCurrent);

                // RunCurrent
                await motor.WriteRegisterAsync(MotorRegister.RunCurrent, Properties.MotorSettings.Default.ShapingCurrent);
                await motor.StoreRegisterAsync(MotorRegister.RunCurrent, Properties.MotorSettings.Default.ShapingCurrent);

                // Mode
                await motor.WriteRegisterAsync(MotorRegister.Mode, (int)MotorMode.Passive);
                await motor.StoreRegisterAsync(MotorRegister.Mode, (int)MotorMode.Positioning);

                // Velocity
                await motor.WriteRegisterAsync(MotorRegister.Velocity, Properties.MotorSettings.Default.ShapingMaxSpeed);
                await motor.StoreRegisterAsync(MotorRegister.Velocity, Properties.MotorSettings.Default.ShapingMaxSpeed);

                // Acceleration
                await motor.WriteRegisterAsync(MotorRegister.Acceleration, (int)Properties.MotorSettings.Default.ShapingAcceleration);
                await motor.StoreRegisterAsync(MotorRegister.Acceleration, (int)Properties.MotorSettings.Default.ShapingAcceleration);

                // StandbyDelay
                await motor.WriteRegisterAsync(MotorRegister.StandbyDelay, Properties.MotorSettings.Default.MotorStandbyDelay);
                await motor.StoreRegisterAsync(MotorRegister.StandbyDelay, Properties.MotorSettings.Default.MotorStandbyDelay);

                // MaxFollowError
                await motor.WriteRegisterAsync(MotorRegister.MaxFollowError, (int)Properties.MotorSettings.Default.ShapingMaxFollowError);
                await motor.StoreRegisterAsync(MotorRegister.MaxFollowError, (int)Properties.MotorSettings.Default.ShapingMaxFollowError);

                // FreeWheelOnError
                await motor.WriteRegisterAsync(MotorRegister.MaxFollowError, Properties.MotorSettings.Default.MotorFreeWheelModeOnError ? 1 : 0);
                await motor.StoreRegisterAsync(MotorRegister.MaxFollowError, Properties.MotorSettings.Default.MotorFreeWheelModeOnError ? 1 : 0);

                // Clear initialization needed bit
                await motor.WriteRegisterAsync(MotorRegister.Warnings, ~(byte)MotorWarnings.InitializationNeeded);

            }
            catch (Exception ex) when (ex is TimeoutException || ex is UnauthorizedAccessException)
            {
                return false;
            }
            return true;
        }
        async Task<bool> configureMovementControllerAsync(MovementController movementController)
        {
            try
            {
                // Set AtPositionWindow ??

                // Set PositioningAttemps
                await movementController.WriteRegisterAsync(MovementControllerRegister.PositioningAttempts, Properties.MovControllerSettings.Default.PositioningAttempts);

                // Set StopOnStall ??

                // Set MotorComAttempts.
                await movementController.WriteRegisterAsync(MovementControllerRegister.MotorCommunicationAttempts, Properties.MovControllerSettings.Default.MotorBusCommunicationAttempts);

                //// Clear initialization needed bit.
                //await movementController.WriteRegisterAsync(MovementControllerRegister.Warnings, ~(byte)MovementControllerWarnings.InitializationNeeded);
            }
            catch (Exception ex) when (ex is TimeoutException || ex is UnauthorizedAccessException)
            {
                // Show movement controller could not be connected
                return false;
            }
            return true;
        }
        */
    }
}