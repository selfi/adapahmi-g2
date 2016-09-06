using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Linq;

using Adapa.Mould;
using Adapa.Mould.Serial;

using AdapaHMI.Pages;
using AdapaHMI.Controls;
using AdapaHMI.Managers;

namespace AdapaHMI
{
    public partial class MainForm : Form
    {
        private NavigationPage navigationPage;

        private PositionsManager positionsManager;
        private ProjectsManager projectsManager;
        private ShapeManager shapeManager;
        private EndStopPositionsManager endStopPositionsManager;

        private MovementControllerStateManager movementControllerStateManager;
        private MotorsStateManager motorsStateManager;
        private LaserProjectorStateManager laserProjectorStateManager = null;
        private TemperatureStateManager temperatureStateManager = null;
        private MouldStateManager mouldStateManager;

        private BusPort controlBusPort;
        private BusPort motorBusPort;
        private Bus controlBus;
        private Bus motorBus;
        private MovementController movementController;
        private Motor[] motors;

        private TemperatureSensorModulePort temperatureSensorModulePort = null;
        private TemperatureSensorModule temperatureSensorModule = null;

        private LaserProjector laserProjector = null;

        private XmlLogTraceListener xmlLogTraceListener;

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
                navigationPage = new NavigationPage(projectsManager,
                    shapeManager,
                    movementControllerStateManager,
                    motorsStateManager, 
                    laserProjectorStateManager, 
                    temperatureStateManager, 
                    mouldStateManager,
                    endStopPositionsManager,
                    this);
                this.Controls.Add(navigationPage);
            }
            else
            {
                EnableClosing();
                Application.Exit();
            }
        }

        private async Task<bool> InitializeAsync()
        {
            InitializationPage initializationPage = new InitializationPage();
            this.Controls.Add(initializationPage);

            Application.DoEvents();

            try
            {
                // TODO: Initialize TraceListener and add to TraceSources?
                xmlLogTraceListener = new XmlLogTraceListener(Properties.Settings.Default.LogDirectoryPath);
                Device.TraceSource.Listeners.Add(xmlLogTraceListener);
                TraceSource.Listeners.Add(xmlLogTraceListener);
                TraceSource.Switch.Level = SourceLevels.All;
            }
            catch (Exception)
            {
                TouchMessageBox.Show("Error", "An unknown error occured. Application will exit.");
                return false;
            }

            try
            {
                if (Properties.Settings.Default.LaserProjectorAvailable)
                {
                    initializationPage.SetProgressText("Initializing laser projector...");
                    Application.DoEvents();
                }

                #region Initialize LaserProjector

                if (Properties.Settings.Default.LaserProjectorAvailable)
                {
                    System.Net.IPAddress lpIpAddress;
                    if (!System.Net.IPAddress.TryParse(Properties.Settings.Default.LaserProjectorIP, out lpIpAddress))
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Laser projector IP address is not valid.");
                        TouchMessageBox.Show("Error", "Laser projector IP address is not valid. Application will exit.");
                        return false;
                    }

                    laserProjector = new LaserProjector(lpIpAddress,
                        Properties.Settings.Default.LaserProjectorFtpUserName,
                        Properties.Settings.Default.LaserProjectorFtpPassword,
                        TimeSpan.FromMilliseconds(Properties.Settings.Default.LaserProjectorConnectionTimeout),
                        TimeSpan.FromMilliseconds(Properties.Settings.Default.LaserProjectorSocketLingerTime));
                }

                #endregion

                if (Properties.Settings.Default.TemperatureSensorModuleAvailable)
                {
                    initializationPage.SetProgressText("Initializing temperature sensor module...");
                    Application.DoEvents();
                }

                #region Initialize TemperatureSensorModule

                TemperatureSensorModuleConfiguration temperatureSensorModuleConfiguration = null;
                if (Properties.Settings.Default.TemperatureSensorModuleAvailable)
                {
                    try
                    {
                        // Load configuration
                        temperatureSensorModuleConfiguration = TemperatureSensorModuleConfiguration.Load(Properties.Settings.Default.TemperatureSensorModuleConfigurationFilePath);
                    }
                    catch (InvalidOperationException)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Temperature sensor module configuration file is not valid.");
                        TouchMessageBox.Show("Error", "Temperature sensor module configuration file is not valid. Application will exit.");
                        return false;
                    }
                    catch (Exception ex) when (ex is ArgumentException || ex is FileNotFoundException || ex is DirectoryNotFoundException)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Temperature sensor module configuration not found in path " + Properties.Settings.Default.TemperatureSensorModuleConfigurationFilePath + ".");
                        TouchMessageBox.Show("Error", "Could not find temperature sensor module configuration file. Application will exit.");
                        return false;
                    }

                    if (temperatureSensorModuleConfiguration.PortName.Length < 4 ||
                        temperatureSensorModuleConfiguration.Address < 0 ||
                        temperatureSensorModuleConfiguration.UpdatePeriod <= 0 ||
                        temperatureSensorModuleConfiguration.TemperatureChannels.Length == 0 ||
                        temperatureSensorModuleConfiguration.TemperatureChannels.Length != temperatureSensorModuleConfiguration.TemperatureSensorNames.Length ||
                        temperatureSensorModuleConfiguration.TemperatureChannels.Length != temperatureSensorModuleConfiguration.TemperatureWarningLevels.Length ||
                        temperatureSensorModuleConfiguration.TemperatureChannels.Length != temperatureSensorModuleConfiguration.TemperatureErrorLevels.Length)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Temperature sensor module configuration file is not valid.");
                        TouchMessageBox.Show("Error", "Temperature sensor module configuration file is not valid. Application will exit.");
                        return false;
                    }

                    temperatureSensorModulePort = new TemperatureSensorModulePort(temperatureSensorModuleConfiguration.PortName,
                        temperatureSensorModuleConfiguration.Address);

                    try
                    {
                        temperatureSensorModulePort.Open();
                    }
                    catch (IOException)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "IOException when opening temperature sensor module port with port name " + temperatureSensorModuleConfiguration.PortName + " and address " + temperatureSensorModuleConfiguration.Address + ".");
                        TouchMessageBox.Show("Error", "Failed to connect to temperature sensor module. Application will exit.");
                        return false;
                    }

                    temperatureSensorModule = new TemperatureSensorModule(temperatureSensorModulePort,
                        temperatureSensorModuleConfiguration.TemperatureChannels,
                        temperatureSensorModuleConfiguration.TemperatureSensorType,
                        false,
                        temperatureSensorModuleConfiguration.UpdatePeriod);
                    try
                    {
                        await temperatureSensorModule.Initialize();
                    }
                    catch (IOException)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Initialization of temperature module failed.");
                        TouchMessageBox.Show("Error", "Failed to initialize temperature sensor module. Application will exit.");
                        return false;
                    }
                }

                #endregion
                
                initializationPage.SetProgressText("Opening bus ports...");
                Application.DoEvents();

                #region Open Bus ports and create buses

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
                    return false;
                }
                catch (UnauthorizedAccessException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "UnauthorizedAccessException when opening control bus port with port name " + Properties.Settings.Default.ControlBusComPort + " and baud rate " + Properties.Settings.Default.ControlBusBaudRate.ToString() + ".");
                    TouchMessageBox.Show("Error", "Failed to access control bus port. Application will exit.");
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
                    return false;
                }
                catch (UnauthorizedAccessException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "UnauthorizedAccessException when opening motor bus port with port name " + Properties.Settings.Default.MotorBusComPort + " and baud rate " + Properties.Settings.Default.MotorBusBaudRate.ToString() + ".");
                    TouchMessageBox.Show("Error", "Failed to access motor bus port. Application will exit.");
                    return false;
                }
                motorBus = new Bus(motorBusPort);
                motorBus.PropagationDelay = TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.MotorBusPropagationDelay);

                #endregion

                #region Device communication attempts and trace listener

                // TODO: Device.TraceSource.Listeners.Add(?);
                Device.CommunicationAttempts = Properties.Settings.Default.DeviceCommunicationAttempts;

                #endregion
                
                initializationPage.SetProgressText("Initializing Movement Controller...");
                Application.DoEvents();

                #region Movement Controller configuration

                MovementController.ProcessingDelay = TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.MovementControllerProcessingDelay);
                MovementController.OnBackgroundUpdateTaskExceptionThrown += MovementController_OnBackgroundUpdateTaskExceptionThrown;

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
                        return false;
                    }

                    // Get motors count and check that it corresponds with the one set in settings
                    ushort motorsCount = (ushort)await movementController.ReadRegisterAsync(MovementControllerRegister.MotorsCount);
                    if (motorsCount != Properties.Settings.Default.MotorsCount)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Motors count on Movement Controller (" + motorsCount + ") is not equal to value from settings file (" + Properties.Settings.Default.MotorsCount + ")");
                        TouchMessageBox.Show("Error", "Movement Controller is not configured correctly. Application will exit.");
                        return false;
                    }
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to Movement Controller failed during initialization.");
                    TouchMessageBox.Show("Error", "Connection to Movement Controller failed. Application will exit.");
                    return false;
                }

                MovementControllerConfiguration movementControllerConfiguration;
                try
                {
                    // Load configuration
                    movementControllerConfiguration = MovementControllerConfiguration.Load(Properties.Settings.Default.MovementControllerConfigurationFilePath);
                }
                catch (InvalidOperationException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Movement Controller configuration file is not valid.");
                    TouchMessageBox.Show("Error", "Movement Controller configuration file is not valid. Application will exit.");
                    return false;
                }
                catch (Exception ex) when (ex is ArgumentException || ex is FileNotFoundException || ex is DirectoryNotFoundException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Movement Controller configuration not found in path " + Properties.Settings.Default.MovementControllerConfigurationFilePath + ".");
                    TouchMessageBox.Show("Error", "Could not find Movement Controller configuration file. Application will exit.");
                    return false;
                }
                
                try
                {
                    // Upload configuration to Movement Controller
                    await movementController.UploadConfigurationAsync(movementControllerConfiguration);

                    // Make sure motor logic power is enabled on Movement Controller
                    await movementController.WriteRegisterAsync(MovementControllerRegister.MotorLogicPowerOn, 1);

                    // Disable motor drive power on Movement Controller if needed
                    if (1 == await movementController.ReadRegisterAsync(MovementControllerRegister.MotorDrivePowerOn))
                    {
                        await movementController.WriteRegisterAsync(MovementControllerRegister.MotorDrivePowerOn, 0);

                        // Wait to make sure drive power is off
                        await Task.Delay(TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.DrivePowerTurnOffTime)); // TODO: Replace with check for low motor voltage?
                    }

                    await movementController.ClearWarnings(MovementControllerWarnings.PrematureStopCommunicationError |
                        MovementControllerWarnings.PrematureStopMotorStall |
                        MovementControllerWarnings.PrematureStopMotorError |
                        MovementControllerWarnings.PrematureStopMotorRestart |
                        MovementControllerWarnings.PrematureStopWrongInitialMotorState |
                        MovementControllerWarnings.CalibrationFailedEndStopNotReached |
                        MovementControllerWarnings.EmergencyStopActivatedHasOccurred);
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to Movement Controller failed during initialization.");
                    TouchMessageBox.Show("Error", "Connection to Movement Controller failed. Application will exit.");
                    return false;
                }

                #endregion
                
                initializationPage.SetProgressText("Initializing motors...");
                Application.DoEvents();

                #region Motor configuration

                Motor.ProcessingDelay = TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.MotorProcessingDelay);
                Motor.MinimumEncoderPositionChange = Properties.Settings.Default.MotorMinimumEncoderPositionChange;
                Motor.OnBackgroundUpdateTaskExceptionThrown += Motor_OnBackgroundUpdateTaskExceptionThrown;

                await Motor.PauseBackgroundUpdateAsync();
                motors = new Motor[Properties.Settings.Default.MotorsCount];
                int i;
                for (i = 0; i < Properties.Settings.Default.MotorsCount; i++)
                {
                    motors[i] = new Motor((ushort)(Properties.Settings.Default.MotorsStartAddress + i), motorBus);
                }

                MotorConfiguration motorConfiguration;
                try
                {
                    // Load configuration
                    motorConfiguration = MotorConfiguration.Load(Properties.Settings.Default.MotorConfigurationFilePath);
                }
                catch (InvalidOperationException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Motor configuration file is not valid.");
                    TouchMessageBox.Show("Error", "Motor configuration file is not valid. Application will exit.");
                    return false;
                }
                catch (Exception ex) when (ex is ArgumentException || ex is FileNotFoundException || ex is DirectoryNotFoundException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Motor configuration not found in path " + Properties.Settings.Default.MotorConfigurationFilePath + ".");
                    TouchMessageBox.Show("Error", "Could not find motor configuration file. Application will exit.");
                    return false;
                }

                try
                {
                    for (i = 0; i < motors.Length; i++)
                    {
                        // Upload configuration without writing mode register.
                        bool resetNeeded = await motors[i].UploadConfigurationAsync(motorConfiguration, false);

                        // Reset motor if needed
                        if (resetNeeded)
                        {
                            await motors[i].ResetAsync();
                            await Task.Delay(TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.MotorResetTime));
                        }
                    }
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to Motor " + motors[i].Address + " failed during initialization.");
                    TouchMessageBox.Show("Error", "Connection to Motor " + motors[i].Address + " failed. Application will exit.");
                    return false;
                }

                #endregion

                initializationPage.SetProgressText("Powering motors...");
                Application.DoEvents();

                #region Enable motor drive power

                try
                {
                    // Enable motor drive power on Movement Controller
                    await movementController.WriteRegisterAsync(MovementControllerRegister.MotorDrivePowerOn, 1);

                    // Tell user to disengage emergency stop if it is engaged
                    MovementControllerWarnings warnings = (MovementControllerWarnings)await movementController.ReadRegisterAsync(MovementControllerRegister.Warnings);
                    if (warnings.HasFlag(MovementControllerWarnings.EmergencyStopActivated))
                    {
                        MessagePopup popup = new MessagePopup("Disengage emergency stop button to continue.");
                        popup.Show();
                        try
                        {
                            do
                            {
                                warnings = (MovementControllerWarnings)await movementController.ReadRegisterAsync(MovementControllerRegister.Warnings);
                            }
                            while (warnings.HasFlag(MovementControllerWarnings.EmergencyStopActivated));
                        }
                        finally
                        {
                            popup.Close();
                        }
                    }
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to Movement Controller failed during initialization.");
                    TouchMessageBox.Show("Error", "Connection to Movement Controller failed. Application will exit.");
                    return false;
                }

                // Wait until drive power has come on
                await Task.Delay(TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.DrivePowerTurnOnTime)); // TODO: Replace with check for low motor voltage?

                // Write smallest possible standby current to motor and put them into passive mode
                try
                {
                    for (i = 0; i < motors.Length; i++)
                    {
                        await motors[i].WriteRegisterAsync(MotorRegister.StandbyCurrent, 1);
                        await motors[i].WriteRegisterAsync(MotorRegister.Mode, (int)MotorMode.Passive);
                    }
                }
                catch (CommandUnavailableException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Going to passive mode with motor " + motors[i].Address + " failed during initialization.");
                    TouchMessageBox.Show("Error", "Failed to turn on power for motor " + motors[i].Address + ". Application will exit.");
                    return false;
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to motor " + motors[i].Address + " failed during initialization.");
                    TouchMessageBox.Show("Error", "Connection to motor " + motors[i].Address + " failed. Application will exit.");
                    return false;
                }

                // Ramp up current
                try
                {
                    TimeSpan stepPeriod = TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.MotorStandbyCurrentRampUpStepPeriod);
                    Stopwatch stepTimer = new Stopwatch();
                    for (int stepIterator = 0; stepIterator < Properties.Settings.Default.MotorStandbyCurrentRampUpSteps; stepIterator++)
                    {
                        byte stepCurrent = (byte)Math.Round(((stepIterator + 1) * ((double)motorConfiguration.StandbyCurrent - 1)) / Properties.Settings.Default.MotorStandbyCurrentRampUpSteps + 1);
                        stepTimer.Restart();
                        await Motor.BroadcastWriteRegisterAsync(motorBus, Device.BroadcastAddress, MotorRegister.StandbyCurrent, stepCurrent);
                        TimeSpan elapsed = stepTimer.Elapsed;
                        if (elapsed < stepPeriod)
                        {
                            await Task.Delay(stepPeriod - elapsed);
                        }
                    }
                }
                catch (TransmissionTimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Transmission failed during current ramp up in initialization.");
                    TouchMessageBox.Show("Error", "A communication error occured while powering motors. Application will exit.");
                    return false;
                }

                // Make sure correct standby current is set on all motors
                try
                {
                    for (i = 0; i < motors.Length; i++)
                    {
                        await motors[i].WriteRegisterAsync(MotorRegister.StandbyCurrent, motorConfiguration.StandbyCurrent);
                    }
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to motor " + motors[i].Address + " failed during initialization.");
                    TouchMessageBox.Show("Error", "Connection to motor " + motors[i].Address + " failed. Application will exit.");
                    return false;
                }

                // Clear low motor voltage warning
                try
                {
                    for (i = 0; i < motors.Length; i++)
                    {
                        await motors[i].ClearWarnings(MotorWarnings.LowMotorVoltageHasOccurred);
                    }
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to motor " + motors[i].Address + " failed during initialization.");
                    TouchMessageBox.Show("Error", "Connection to motor " + motors[i].Address + " failed. Application will exit.");
                    return false;
                }

                #endregion

                initializationPage.SetProgressText("Synchronizing motor positions...");
                Application.DoEvents();

                #region Synchronize positions

                positionsManager = new PositionsManager(movementController, motors);

                if (!await positionsManager.SynchronizeAllPositions())
                {
                    if (!movementController.IsResponding)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to Movement Controller failed during initialization.");
                        TouchMessageBox.Show("Error", "Connection to Movement Controller failed. Application will exit.");
                        return false;
                    }
                    for (i = 0; i < motors.Length; i++)
                    {
                        if (!motors[i].IsResponding)
                        {
                            TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to motor " + motors[i].Address + " failed during initialization.");
                            TouchMessageBox.Show("Error", "Connection to motor " + motors[i].Address + " failed. Application will exit.");
                            return false;
                        }
                    }
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to unknown device failed during initialization.");
                    TouchMessageBox.Show("Error", "Connection to Movement Controller or motors failed. Application will exit.");
                    return false;
                }

                #endregion

                initializationPage.SetProgressText("Opening projects folder...");
                Application.DoEvents();

                #region Create shape manager

                shapeManager = new ShapeManager(positionsManager,
                    Properties.Settings.Default.MotorsCount,
                    Properties.Settings.Default.ActuatorTravel,
                    Properties.Settings.Default.ActuatorLead,
                    Properties.Settings.Default.MotorStepsPerRevolution,
                    movementControllerConfiguration.MovementVelocity,
                    Properties.Settings.Default.ShapingMinimumVelocityResolution,
                    movementControllerConfiguration.MovementAcceleration);

                #endregion

                #region Create EndStopPositions- file and manager, and load positions

                EndStopPositionsFile endStopPositionsFile;
                try
                {
                    endStopPositionsFile = new EndStopPositionsFile(Properties.Settings.Default.EndStopPositionsFilePath);
                }
                catch (FileNotFoundException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "EndStopPositions file does not exist.");
                    TouchMessageBox.Show("Error", "Could not find calibration file. Application will exit.");
                    return false;
                }
                endStopPositionsManager = new EndStopPositionsManager(endStopPositionsFile, shapeManager);

                // Make sure we can load the end stop positions file
                try
                {
                    endStopPositionsManager.LoadEndStopPositions();
                }
                catch (IOException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "EndStopPositions file could not load.");
                    TouchMessageBox.Show("Error", "Could not load calibration file. Application will exit.");
                    return false;
                }
                catch (ArgumentException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "EndStopPositions file is not valid.");
                    TouchMessageBox.Show("Error", "Calibration file is not valid. Application will exit.");
                    return false;
                }

                #endregion

                #region Open projects folder and create ProjectsManager

                ProjectsFolder projectsFolder;
                try
                {
                    projectsFolder = new ProjectsFolder(Properties.Settings.Default.ProjectsPath);
                }
                catch (DirectoryNotFoundException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Projects directory does not exist.");
                    TouchMessageBox.Show("Error", "Could not find Projects directory. Application will exit.");
                    return false;
                }
                projectsManager = new ProjectsManager(projectsFolder, shapeManager);

                #endregion

                initializationPage.SetProgressText("Updating state...");
                Application.DoEvents();

                #region Update properties for movement controller, motors, and temperature sensor module

                try
                {
                    await movementController.UpdateAsync();
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to Movement Controller failed during initialization.");
                    TouchMessageBox.Show("Error", "Connection to Movement Controller failed. Application will exit.");
                    Application.Exit();
                    return false;
                }

                try
                {
                    for (i = 0; i < motors.Length; i++)
                    {
                        await motors[i].UpdateAsync();
                    }
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to motor " + motors[i].Address + " failed during initialization.");
                    TouchMessageBox.Show("Error", "Connection to motor " + motors[i].Address + " failed. Application will exit.");
                    return false;
                }

                try
                {
                    temperatureSensorModule?.UpdateTemperatures();
                }
                catch (IOException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to temperature sensor module failed during initialization.");
                    TouchMessageBox.Show("Error", "Connection to temperature sensor module failed. Application will exit.");
                    return false;
                }

                #endregion

                #region Create Movement controller state manager

                movementControllerStateManager = new MovementControllerStateManager(movementController,
                    motors,
                    positionsManager,
                    TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.DrivePowerTurnOffTime),
                    movementControllerConfiguration.StandbyCurrent);

                #endregion

                #region Create motors state manager

                motorsStateManager = new MotorsStateManager(motorBus, 
                    motors, 
                    movementControllerStateManager, 
                    positionsManager, 
                    movementControllerConfiguration.StandbyCurrent,
                    TimeSpanFromFractionalMilliSeconds(Properties.Settings.Default.MotorStandbyCurrentRampUpStepPeriod),
                    Properties.Settings.Default.MotorStandbyCurrentRampUpSteps);

                await motorsStateManager.Initialize();

                #endregion

                #region Create laser projector state manager

                if (laserProjector != null)
                {
                    laserProjectorStateManager = new LaserProjectorStateManager(laserProjector,
                        Properties.Settings.Default.LaserProjectorLPMPath,
                        movementControllerStateManager);
                }

                #endregion

                #region Create temperature state manager

                if (temperatureSensorModule != null)
                {
                    temperatureStateManager = new TemperatureStateManager(temperatureSensorModule, temperatureSensorModuleConfiguration);
                }

                #endregion

                #region Create Mould state manager

                mouldStateManager = new MouldStateManager(movementControllerStateManager,
                    motorsStateManager,
                    laserProjectorStateManager,
                    temperatureStateManager);

                #endregion

                #region Start background update

                MovementController.StartBackgroundUpdate();
                Motor.StartBackgroundUpdate();
                temperatureSensorModule?.EnableBackgroundUpdate();

                #endregion
            }
            catch (Exception ex)
            {
                TraceSource.TraceEvent(TraceEventType.Critical, 0, "Unknown exception occured while initializing: " + Environment.NewLine + ex.ToString());
                TouchMessageBox.Show("Error", "An unknown error occured. Application will exit.");
                return false;
            }
            finally
            {
                this.Controls.Remove(initializationPage);
            }
            return true;
        }

        private void Motor_OnBackgroundUpdateTaskExceptionThrown(Exception taskException)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => Motor_OnBackgroundUpdateTaskExceptionThrown(taskException)));
                return;
            }

            // TODO: Log
            TouchMessageBox.Show("Error", "An unknown error occured. Application will exit.");
            EnableClosing();
            Application.Exit();
        }

        private void MovementController_OnBackgroundUpdateTaskExceptionThrown(Exception taskException)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MovementController_OnBackgroundUpdateTaskExceptionThrown(taskException)));
                return;
            }

            // TODO: Log
            TouchMessageBox.Show("Error", "An unknown error occured. Application will exit.");
            EnableClosing();
            Application.Exit();
        }

        private TimeSpan TimeSpanFromFractionalMilliSeconds(double value)
        {
            return TimeSpan.FromTicks((long)Math.Round(TimeSpan.TicksPerMillisecond * value));
        }

        private bool allowClosing = false;
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (allowClosing)
            {
                xmlLogTraceListener.Close();
            }
            else
            {
                e.Cancel = true;
            }
        }

        public void EnableClosing()
        {
            allowClosing = true;
        }
    }
}