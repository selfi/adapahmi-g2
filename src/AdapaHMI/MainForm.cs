using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Linq;

using Adapa.Mould;
using Adapa.Mould.Serial;
using AdapaHMI.Controls;
using AdapaHMI.Managers;
using AdapaHMI.Pages;
using AdapaHMI.Properties;
using Projectors;

namespace AdapaHMI
{
    public partial class MainForm : Form
    {
        private NavigationPage navigationPage;

        private PositionsManager positionsManager;
        private ProjectsManager projectsManager;
        private ShapeManager shapeManager;
        private EndStopPositionsManager endStopPositionsManager;
        private PitchCorrectionManager pitchCorrectionManager;

        private MovementControllerStateManager movementControllerStateManager;
        private MotorsStateManager motorsStateManager;
        private LaserProjectorStateManager laserProjectorStateManager = null;
        private TemperatureStateManager temperatureStateManager = null;
        private MouldStateManager mouldStateManager;

        private BusPort controlBusPort;
        private BusPort motorBusPort;
        private Bus controlBus;
        private Bus motorBus;
        private MovementController movementController = null;
        private Motor[] motors = null;

        private TemperatureSensorModulePort temperatureSensorModulePort = null;
        private TemperatureSensorModule temperatureSensorModule = null;

        private IntegrationLaserProjectors laserProjector;

        private XmlLogTraceListener xmlLogTraceListener = null;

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
            this.ControlBox = false;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.ResizeRedraw, true); // this is to avoid visual artifacts
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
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
                await EnableClosing();
                Application.Exit();
            }
        }

        private void ShowErrorMessage(string message)
        {
            DisableForm();
            TouchMessageBox.Show("Error", message);
            EnableForm();
        }

        private async Task<bool> InitializeAsync()
        {
            InitializationPage initializationPage = new InitializationPage(this);
            this.Controls.Add(initializationPage);

            Application.DoEvents();

            try
            {
                xmlLogTraceListener = new XmlLogTraceListener(Settings.Default.LogDirectoryPath, Settings.Default.LogFileSize, Settings.Default.LogSizeLimit);

                TraceSource.Switch.Level = SourceLevels.All;
                Device.TraceSource.Switch.Level = SourceLevels.All;
                MotorsStateManager.TraceSource.Switch.Level = SourceLevels.All;
                MovementControllerStateManager.TraceSource.Switch.Level = SourceLevels.All;
                TemperatureStateManager.TraceSource.Switch.Level = SourceLevels.All;

                TraceSource.Listeners.Add(xmlLogTraceListener);
                Device.TraceSource.Listeners.Add(xmlLogTraceListener);
                MotorsStateManager.TraceSource.Listeners.Add(xmlLogTraceListener);
                MovementControllerStateManager.TraceSource.Listeners.Add(xmlLogTraceListener);
                TemperatureStateManager.TraceSource.Listeners.Add(xmlLogTraceListener);
            }
            catch (Exception)
            {
                ShowErrorMessage("An error occured while initializing event log. Application will exit.");
                return false;
            }

            try
            {
                TraceSource.TraceEvent(TraceEventType.Information, 0, "Initialization started.");

                string configString = "Configuration:" + Environment.NewLine;
                configString += "ActuatorLead: " + Settings.Default.ActuatorLead + Environment.NewLine;
                configString += "ActuatorTravel: " + Settings.Default.ActuatorTravel + Environment.NewLine;
                configString += "MotorsStartAddress: " + Settings.Default.MotorsStartAddress + Environment.NewLine;
                configString += "MotorsCount: " + Settings.Default.MotorsCount + Environment.NewLine;
                configString += "MotorStepsPerRevolution: " + Settings.Default.MotorStepsPerRevolution + Environment.NewLine;
                configString += "ShapingMinimumVelocityResolution: " + Settings.Default.ShapingMinimumVelocityResolution + Environment.NewLine;
                configString += "TemperatureSensorModuleAvailable: " + Settings.Default.TemperatureSensorModuleAvailable;
                TraceSource.TraceEvent(TraceEventType.Information, 0, configString);

                if (Settings.Default.LaserProjectorAvailable)
                {
                    initializationPage.SetProgressText("Initializing laser projector...");
                    Application.DoEvents();
                }

                #region Initialize LaserProjector

                if (Settings.Default.LaserProjectorAvailable)
                {
                    string LaserType = Settings.Default.LaserProjectorType;
                    Console.WriteLine(LaserType);
                    int ProjectorID;
                    //ILaserProjectors laserProjector;
                    try
                    {
                        switch (LaserType)
                        {
                            case "LapLaser":
                                ProjectorID = 1;
                                //LapLaser doesn't need a license, but for consistency, an empty string is passed
                                laserProjector = new IntegrationLaserProjectors(
                                    ProjectorID,
                                    Settings.Default.LaserProjectorLapLaserIP,
                                    Settings.Default.LaserProjectorLapLaserPort,
                                    Settings.Default.LaserProjectorLapLaserCalibration,
                                    Settings.Default.LaserProjectorLapLaserServer
                                );
                                break;
                            case "ZLaser":
                                ProjectorID = 2;
                                laserProjector = new IntegrationLaserProjectors(
                                    ProjectorID,
                                    Settings.Default.LaserProjectorZLaserIP,
                                    Settings.Default.LaserProjectorZLaserPort,
                                    Settings.Default.LaserProjectorZLaserCalibration,
                                    Settings.Default.LaserProjectorZLaserServer,
                                    Settings.Default.LaserProjectorZLaserLicence,
                                    Settings.Default.LaserProjectorZLaserStablePoints
                                );
                                laserProjector.maximumstablepoints = Settings.Default.LaserProjectorZLaserStablePoints;

                                break;

                            default:
                                throw new Exception(
                                    "No valid Projector type has been selected, avaible : LapLaser, ZLaser");
                                //break;
                        }
                    }
                    catch (Exception Ex)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Laser projector IP address is not valid.");
                        ShowErrorMessage(Ex.Message);
                        return false;
                    }
                }

                #endregion

                if (Settings.Default.TemperatureSensorModuleAvailable)
                {
                    initializationPage.SetProgressText("Initializing temperature sensor module...");
                    Application.DoEvents();
                }

                #region Initialize TemperatureSensorModule

                TemperatureSensorModuleConfiguration temperatureSensorModuleConfiguration = null;
                if (Settings.Default.TemperatureSensorModuleAvailable)
                {
                    try
                    {
                        // Load configuration
                        temperatureSensorModuleConfiguration = TemperatureSensorModuleConfiguration.Load(Settings.Default.TemperatureSensorModuleConfigurationFilePath);
                    }
                    catch (InvalidOperationException)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Temperature sensor module configuration file is not valid.");
                        ShowErrorMessage("Temperature sensor module configuration file is not valid. Application will exit.");
                        return false;
                    }
                    catch (Exception ex) when (ex is ArgumentException || ex is FileNotFoundException || ex is DirectoryNotFoundException)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Temperature sensor module configuration not found in path " + Settings.Default.TemperatureSensorModuleConfigurationFilePath + ".");
                        ShowErrorMessage("Could not find temperature sensor module configuration file. Application will exit.");
                        return false;
                    }

                    if (temperatureSensorModuleConfiguration.PortName.Length < 4 ||
                        temperatureSensorModuleConfiguration.Address < 0 ||
                        temperatureSensorModuleConfiguration.UpdatePeriod <= 0 ||
                        temperatureSensorModuleConfiguration.TemperatureChannels.Length == 0 ||
                        temperatureSensorModuleConfiguration.TemperatureChannels.Length != temperatureSensorModuleConfiguration.TemperatureSensorNames.Length ||
                        temperatureSensorModuleConfiguration.TemperatureChannels.Length != temperatureSensorModuleConfiguration.TemperatureWarningOffLevels.Length ||
                        temperatureSensorModuleConfiguration.TemperatureChannels.Length != temperatureSensorModuleConfiguration.TemperatureWarningOnLevels.Length ||
                        temperatureSensorModuleConfiguration.TemperatureChannels.Length != temperatureSensorModuleConfiguration.TemperatureErrorOffLevels.Length ||
                        temperatureSensorModuleConfiguration.TemperatureChannels.Length != temperatureSensorModuleConfiguration.TemperatureErrorOnLevels.Length)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Temperature sensor module configuration file is not valid.");
                        ShowErrorMessage("Temperature sensor module configuration file is not valid. Application will exit.");
                        return false;
                    }

                    configString = "TemperatureSensorModule configuration:" + Environment.NewLine;
                    for (int j = 0; j < temperatureSensorModuleConfiguration.TemperatureChannels.Length; j++)
                    {
                        configString += "Channel " +
                            temperatureSensorModuleConfiguration.TemperatureChannels[j] +
                            " (" +
                            temperatureSensorModuleConfiguration.TemperatureSensorNames[j] +
                            "): Warning on above " +
                            temperatureSensorModuleConfiguration.TemperatureWarningOnLevels[j] +
                            " °C off below " +
                            temperatureSensorModuleConfiguration.TemperatureWarningOffLevels[j] +
                            " °C, Error on above " +
                            temperatureSensorModuleConfiguration.TemperatureErrorOnLevels[j] +
                            " °C off below " +
                            temperatureSensorModuleConfiguration.TemperatureErrorOffLevels[j] +
                            " °C.";
                        if (j != temperatureSensorModuleConfiguration.TemperatureChannels.Length - 1)
                        {
                            configString += Environment.NewLine;
                        }
                    }
                    TraceSource.TraceEvent(TraceEventType.Information, 0, configString);

                    temperatureSensorModulePort = new TemperatureSensorModulePort(temperatureSensorModuleConfiguration.PortName,
                        temperatureSensorModuleConfiguration.Address);

                    try
                    {
                        temperatureSensorModulePort.Open();
                    }
                    catch (IOException)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "IOException when opening temperature sensor module port with port name " + temperatureSensorModuleConfiguration.PortName + " and address " + temperatureSensorModuleConfiguration.Address + ".");
                        ShowErrorMessage("Failed to connect to temperature sensor module. Application will exit.");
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
                        ShowErrorMessage("Failed to initialize temperature sensor module. Application will exit.");
                        return false;
                    }
                }

                #endregion

                initializationPage.SetProgressText("Opening bus ports...");
                Application.DoEvents();

                #region Open Bus ports and create buses

                controlBusPort = new BusPort(Settings.Default.ControlBusComPort, Settings.Default.ControlBusBaudRate);
                controlBusPort.ReceiveInterCharacterTimeoutConstant = TimeSpanFromFractionalMilliSeconds(Settings.Default.ControlBusReceiveInterCharacterTimeoutConstant);
                controlBusPort.ReceiveTimeoutConstant = TimeSpanFromFractionalMilliSeconds(Settings.Default.ControlBusReceiveTimeoutConstant);
                controlBusPort.TransmitTimeoutConstant = TimeSpanFromFractionalMilliSeconds(Settings.Default.ControlBusTransmitTimeoutConstant);
                try
                {
                    controlBusPort.Open();
                }
                catch (IOException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "IOException when opening control bus port with port name " + Settings.Default.ControlBusComPort + " and baud rate " + Settings.Default.ControlBusBaudRate.ToString() + ".");
                    ShowErrorMessage("Failed to open control bus port. Application will exit.");
                    return false;
                }
                catch (UnauthorizedAccessException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "UnauthorizedAccessException when opening control bus port with port name " + Settings.Default.ControlBusComPort + " and baud rate " + Settings.Default.ControlBusBaudRate.ToString() + ".");
                    ShowErrorMessage("Failed to access control bus port. Application will exit.");
                    return false;
                }
                controlBus = new Bus(controlBusPort);
                controlBus.PropagationDelay = TimeSpanFromFractionalMilliSeconds(Settings.Default.ControlBusPropagationDelay);

                motorBusPort = new BusPort(Settings.Default.MotorBusComPort, Settings.Default.MotorBusBaudRate);
                motorBusPort.ReceiveInterCharacterTimeoutConstant = TimeSpanFromFractionalMilliSeconds(Settings.Default.MotorBusReceiveInterCharacterTimeoutConstant);
                motorBusPort.ReceiveTimeoutConstant = TimeSpanFromFractionalMilliSeconds(Settings.Default.MotorBusReceiveTimeoutConstant);
                motorBusPort.TransmitTimeoutConstant = TimeSpanFromFractionalMilliSeconds(Settings.Default.MotorBusTransmitTimeoutConstant);
                try
                {
                    motorBusPort.Open();
                }
                catch (IOException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "IOException when opening motor bus port with port name " + Settings.Default.MotorBusComPort + " and baud rate " + Settings.Default.MotorBusBaudRate.ToString() + ".");
                    ShowErrorMessage("Failed to open motor bus port. Application will exit.");
                    return false;
                }
                catch (UnauthorizedAccessException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "UnauthorizedAccessException when opening motor bus port with port name " + Settings.Default.MotorBusComPort + " and baud rate " + Settings.Default.MotorBusBaudRate.ToString() + ".");
                    ShowErrorMessage("Failed to access motor bus port. Application will exit.");
                    return false;
                }
                motorBus = new Bus(motorBusPort);
                motorBus.PropagationDelay = TimeSpanFromFractionalMilliSeconds(Settings.Default.MotorBusPropagationDelay);

                #endregion

                #region Device communication attempts

                Device.CommunicationAttempts = Settings.Default.DeviceCommunicationAttempts;

                #endregion

                initializationPage.SetProgressText("Initializing Movement Controller...");
                Application.DoEvents();

                #region Movement Controller configuration

                MovementController.ProcessingDelay = TimeSpanFromFractionalMilliSeconds(Settings.Default.MovementControllerProcessingDelay);
                MovementController.OnBackgroundUpdateTaskExceptionThrown += MovementController_OnBackgroundUpdateTaskExceptionThrown;

                await MovementController.PauseBackgroundUpdateAsync();
                movementController = new MovementController(Settings.Default.MovementControllerAddress, controlBus, motorBus);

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
                    if (motorsStartAddress != Settings.Default.MotorsStartAddress)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Motors start address on Movement Controller (" + motorsStartAddress + ") is not equal to value from settings file (" + Settings.Default.MotorsStartAddress + ")");
                        ShowErrorMessage("Movement Controller is not configured correctly. Application will exit.");
                        return false;
                    }

                    // Get motors count and check that it corresponds with the one set in settings
                    ushort motorsCount = (ushort)await movementController.ReadRegisterAsync(MovementControllerRegister.MotorsCount);
                    if (motorsCount != Settings.Default.MotorsCount)
                    {
                        TraceSource.TraceEvent(TraceEventType.Critical, 0, "Motors count on Movement Controller (" + motorsCount + ") is not equal to value from settings file (" + Settings.Default.MotorsCount + ")");
                        ShowErrorMessage("Movement Controller is not configured correctly. Application will exit.");
                        return false;
                    }
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to Movement Controller failed during initialization.");
                    ShowErrorMessage("Connection to Movement Controller failed. Application will exit.");
                    return false;
                }

                MovementControllerConfiguration movementControllerConfiguration;
                try
                {
                    // Load configuration
                    movementControllerConfiguration = MovementControllerConfiguration.Load(Settings.Default.MovementControllerConfigurationFilePath);
                }
                catch (InvalidOperationException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Movement Controller configuration file is not valid.");
                    ShowErrorMessage("Movement Controller configuration file is not valid. Application will exit.");
                    return false;
                }
                catch (Exception ex) when (ex is ArgumentException || ex is FileNotFoundException || ex is DirectoryNotFoundException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Movement Controller configuration not found in path " + Settings.Default.MovementControllerConfigurationFilePath + ".");
                    ShowErrorMessage("Could not find Movement Controller configuration file. Application will exit.");
                    return false;
                }

                configString = "Movement Controller configuration:" + Environment.NewLine;
                configString += "PositionReadPeriod: " + movementControllerConfiguration.PositionReadPeriod + Environment.NewLine;
                configString += "MovementVelocity: " + movementControllerConfiguration.MovementVelocity + Environment.NewLine;
                configString += "CalibrationVelocity: " + movementControllerConfiguration.CalibrationVelocity + Environment.NewLine;
                configString += "MovementAcceleration: " + movementControllerConfiguration.MovementAcceleration + Environment.NewLine;
                configString += "CalibrationAcceleration: " + movementControllerConfiguration.CalibrationAcceleration + Environment.NewLine;
                configString += "MovementCurrent: " + movementControllerConfiguration.MovementCurrent + Environment.NewLine;
                configString += "CalibrationCurrent: " + movementControllerConfiguration.CalibrationCurrent + Environment.NewLine;
                configString += "StandbyCurrent: " + movementControllerConfiguration.StandbyCurrent + Environment.NewLine;
                configString += "MovementMaxFollowError: " + movementControllerConfiguration.MovementMaxFollowError + Environment.NewLine;
                configString += "CalibrationMaxFollowError: " + movementControllerConfiguration.CalibrationMaxFollowError;
                TraceSource.TraceEvent(TraceEventType.Information, 0, configString);

                try
                {
                    // Upload configuration to Movement Controller
                    await movementController.UploadConfigurationAsync(movementControllerConfiguration);

                    // Make sure motor logic power is enabled on Movement Controller
                    await movementController.WriteRegisterAsync(MovementControllerRegister.MotorLogicPowerOn, 1);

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
                    ShowErrorMessage("Connection to Movement Controller failed. Application will exit.");
                    return false;
                }

                #endregion

                initializationPage.SetProgressText("Initializing motors...");
                Application.DoEvents();

                #region Motor configuration

                Motor.ProcessingDelay = TimeSpanFromFractionalMilliSeconds(Settings.Default.MotorProcessingDelay);
                Motor.MinimumEncoderPositionChange = Settings.Default.MotorMinimumEncoderPositionChange;
                Motor.OnBackgroundUpdateTaskExceptionThrown += Motor_OnBackgroundUpdateTaskExceptionThrown;

                await Motor.PauseBackgroundUpdateAsync();
                motors = new Motor[Settings.Default.MotorsCount];
                int i;
                for (i = 0; i < Settings.Default.MotorsCount; i++)
                {
                    motors[i] = new Motor((ushort)(Settings.Default.MotorsStartAddress + i), motorBus);
                }

                MotorConfiguration motorConfiguration;
                try
                {
                    // Load configuration
                    motorConfiguration = MotorConfiguration.Load(Settings.Default.MotorConfigurationFilePath);
                }
                catch (InvalidOperationException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Motor configuration file is not valid.");
                    ShowErrorMessage("Motor configuration file is not valid. Application will exit.");
                    return false;
                }
                catch (Exception ex) when (ex is ArgumentException || ex is FileNotFoundException || ex is DirectoryNotFoundException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Motor configuration not found in path " + Settings.Default.MotorConfigurationFilePath + ".");
                    ShowErrorMessage("Could not find motor configuration file. Application will exit.");
                    return false;
                }

                configString = "Motor configuration:" + Environment.NewLine;

                configString += "Mode: " + motorConfiguration.Mode + Environment.NewLine;

                configString += "InvertMotorDirection: " + motorConfiguration.InvertMotorDirection + Environment.NewLine;
                configString += "InvertEncoderDirection: " + motorConfiguration.InvertEncoderDirection + Environment.NewLine;
                configString += "Velocity: " + motorConfiguration.Velocity + Environment.NewLine;
                configString += "Acceleration: " + motorConfiguration.Acceleration + Environment.NewLine;
                configString += "CurrentScale: " + motorConfiguration.CurrentScale + Environment.NewLine;
                configString += "RunCurrent: " + motorConfiguration.RunCurrent + Environment.NewLine;
                configString += "StandbyCurrent: " + motorConfiguration.StandbyCurrent + Environment.NewLine;
                configString += "FullStepsPerRevolution: " + motorConfiguration.FullStepsPerRevolution + Environment.NewLine;
                configString += "MaxFollowError: " + motorConfiguration.MaxFollowError + Environment.NewLine;
                configString += "FreewheelModeOnError: " + motorConfiguration.FreewheelModeOnError + Environment.NewLine;

                configString += "DriverDeadTime: " + motorConfiguration.DriverDeadTime + Environment.NewLine;
                configString += "DriverOffTime: " + motorConfiguration.DriverOffTime + Environment.NewLine;
                configString += "DriverBlankingTime: " + motorConfiguration.DriverBlankingTime + Environment.NewLine;
                configString += "DriverAdaptiveBlankingTime: " + motorConfiguration.DriverAdaptiveBlankingTime + Environment.NewLine;
                configString += "DriverDecayTime: " + motorConfiguration.DriverDecayTime + Environment.NewLine;
                configString += "DriverDecayMode: " + motorConfiguration.DriverDecayMode + Environment.NewLine;
                configString += "DriverOverCurrentProtectionThreshold: " + motorConfiguration.DriverOverCurrentProtectionThreshold + Environment.NewLine;
                configString += "DriverOverCurrentProtectionDeglitchTime: " + motorConfiguration.DriverOverCurrentProtectionDeglitchTime + Environment.NewLine;
                configString += "DriverLowSideGateDriveTime: " + motorConfiguration.DriverLowSideGateDriveTime + Environment.NewLine;
                configString += "DriverHighSideGateDriveTime: " + motorConfiguration.DriverHighSideGateDriveTime + Environment.NewLine;
                configString += "DriverLowSideGateDriveCurrent: " + motorConfiguration.DriverLowSideGateDriveCurrent + Environment.NewLine;
                configString += "DriverHighSideGateDriveCurrent: " + motorConfiguration.DriverHighSideGateDriveCurrent + Environment.NewLine;

                configString += "GroupBroadcastAddress: " + motorConfiguration.Mode;

                TraceSource.TraceEvent(TraceEventType.Information, 0, configString);

                try
                {
                    for (i = 0; i < motors.Length; i++)
                    {
                        // Put motor into freewheel mode
                        await motors[i].WriteRegisterAsync(MotorRegister.Mode, (int)MotorMode.Freewheel);

                        // Upload configuration without writing mode register.
                        if (!await motors[i].UploadConfigurationAsync(motorConfiguration, false))
                        {
                            // Reset motor if needed
                            await motors[i].ResetAsync();
                            await Task.Delay(TimeSpanFromFractionalMilliSeconds(Settings.Default.MotorResetTime));
                        }
                    }
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to Motor " + motors[i].Address + " failed during initialization.");
                    ShowErrorMessage("Connection to Motor " + motors[i].Address + " failed. Application will exit.");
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
                        DisableForm();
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
                            EnableForm();
                        }
                    }
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to Movement Controller failed during initialization.");
                    ShowErrorMessage("Connection to Movement Controller failed. Application will exit.");
                    return false;
                }

                // Wait until drive power has come on
                await Task.Delay(TimeSpanFromFractionalMilliSeconds(Settings.Default.DrivePowerTurnOnTime)); // TODO: Replace with check for low motor voltage?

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
                    ShowErrorMessage("Failed to turn on power for motor " + motors[i].Address + ". Application will exit.");
                    return false;
                }
                catch (TimeoutException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to motor " + motors[i].Address + " failed during initialization.");
                    ShowErrorMessage("Connection to motor " + motors[i].Address + " failed. Application will exit.");
                    return false;
                }

                // Ramp up current
                try
                {
                    TimeSpan stepPeriod = TimeSpanFromFractionalMilliSeconds(Settings.Default.MotorStandbyCurrentRampUpStepPeriod);
                    Stopwatch stepTimer = new Stopwatch();
                    for (int stepIterator = 0; stepIterator < Settings.Default.MotorStandbyCurrentRampUpSteps; stepIterator++)
                    {
                        byte stepCurrent = (byte)Math.Round(((stepIterator + 1) * ((double)motorConfiguration.StandbyCurrent - 1)) / Settings.Default.MotorStandbyCurrentRampUpSteps + 1);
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
                    ShowErrorMessage("A communication error occurred while powering motors. Application will exit.");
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
                    ShowErrorMessage("Connection to motor " + motors[i].Address + " failed. Application will exit.");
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
                    ShowErrorMessage("Connection to motor " + motors[i].Address + " failed. Application will exit.");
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
                        ShowErrorMessage("Connection to Movement Controller failed. Application will exit.");
                        return false;
                    }
                    for (i = 0; i < motors.Length; i++)
                    {
                        if (!motors[i].IsResponding)
                        {
                            TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to motor " + motors[i].Address + " failed during initialization.");
                            ShowErrorMessage("Connection to motor " + motors[i].Address + " failed. Application will exit.");
                            return false;
                        }
                    }
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to unknown device failed during initialization.");
                    ShowErrorMessage("Connection to Movement Controller or motors failed. Application will exit.");
                    return false;
                }

                #endregion

                initializationPage.SetProgressText("Opening projects folder...");
                Application.DoEvents();

                #region Create Movement controller state manager

                movementControllerStateManager = new MovementControllerStateManager(movementController,
                    motors,
                    positionsManager,
                    TimeSpanFromFractionalMilliSeconds(Settings.Default.DrivePowerTurnOffTime),
                    movementControllerConfiguration.StandbyCurrent);

                #endregion

                #region Create shape manager

                shapeManager = new ShapeManager(movementControllerStateManager,
                    positionsManager,
                    Settings.Default.MotorsCount,
                    Settings.Default.ActuatorTravel,
                    Settings.Default.ActuatorLead,
                    Settings.Default.MotorStepsPerRevolution,
                    movementControllerConfiguration.MovementVelocity,
                    Properties.Settings.Default.ShapingMinimumVelocityResolution,
                    movementControllerConfiguration.MovementAcceleration);

                #endregion

                #region Create PitchCorrection- file and manager and load correction factors
                PitchCorrectionFile pitchCorrectionFile;
                try
                {
                    TraceSource.TraceEvent(TraceEventType.Information, 0, "Fetching PitchCorrection file.");
                    pitchCorrectionFile = new PitchCorrectionFile(Properties.Settings.Default.PitchCorrectionFile);
                }
                catch (FileNotFoundException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "PitchCorrection file does not exist.");
                    ShowErrorMessage("Could not find pitch calibration file. Application will exit.");
                    return false;
                }
                // Load the Pitch correction ratios
                pitchCorrectionManager = new PitchCorrectionManager(pitchCorrectionFile, shapeManager);
                try
                {
                    pitchCorrectionManager.LoadPitchCorrectionRatios();
                }
                catch (IOException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "PitchCorrection file could not load.");
                    ShowErrorMessage("Could not load pitch calibration file. Application will exit.");
                    return false;
                }
                catch (ArgumentException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "PitchCorrection file is not valid.");
                    ShowErrorMessage("Pitch calibration file is not valid. Application will exit.");
                    return false;
                }
                #endregion

                #region Create EndStopPositions- file and manager, and load positions

                EndStopPositionsFile endStopPositionsFile;
                try
                {
                    endStopPositionsFile = new EndStopPositionsFile(Settings.Default.EndStopPositionsFilePath);
                }
                catch (FileNotFoundException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "EndStopPositions file does not exist.");
                    ShowErrorMessage("Could not find EndStopPositions calibration file. Application will exit.");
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
                    ShowErrorMessage("Could not load calibration file. Application will exit.");
                    return false;
                }
                catch (ArgumentException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "EndStopPositions file is not valid.");
                    ShowErrorMessage("Calibration file is not valid. Application will exit.");
                    return false;
                }

                #endregion



                #region Open projects folder and create ProjectsManager

                ProjectsFolder projectsFolder;
                try
                {
                    projectsFolder = new ProjectsFolder(Settings.Default.ProjectsPath);
                }
                catch (DirectoryNotFoundException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Projects directory does not exist.");
                    ShowErrorMessage("Could not find Projects directory. Application will exit.");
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
                    ShowErrorMessage("Connection to Movement Controller failed. Application will exit.");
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
                    ShowErrorMessage("Connection to motor " + motors[i].Address + " failed. Application will exit.");
                    return false;
                }

                try
                {
                    temperatureSensorModule?.UpdateTemperatures();
                }
                catch (IOException)
                {
                    TraceSource.TraceEvent(TraceEventType.Critical, 0, "Connection to temperature sensor module failed during initialization.");
                    ShowErrorMessage("Connection to temperature sensor module failed. Application will exit.");
                    return false;
                }

                #endregion



                #region Create motors state manager

                motorsStateManager = new MotorsStateManager(motorBus,
                    motors,
                    movementControllerStateManager,
                    positionsManager,
                    movementControllerConfiguration.StandbyCurrent,
                    TimeSpanFromFractionalMilliSeconds(Settings.Default.MotorStandbyCurrentRampUpStepPeriod),
                    Settings.Default.MotorStandbyCurrentRampUpSteps);

                await motorsStateManager.Initialize();

                #endregion

                #region Create laser projector state manager

                if (laserProjector != null)
                {
                    laserProjectorStateManager = new LaserProjectorStateManager(laserProjector,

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

                TraceSource.TraceEvent(TraceEventType.Information, 0, "Initialization finished successfully.");
            }
            catch (Exception ex)
            {
                TraceSource.TraceEvent(TraceEventType.Critical, 0, "Unknown exception occurred while initializing:" + Environment.NewLine + ex.ToString());
                ShowErrorMessage(ex.Message.ToString());
                ShowErrorMessage("An unknown error occurred. Application will exit.");
                return false;
            }
            finally
            {
                this.Controls.Remove(initializationPage);
            }
            return true;
        }

        private async void Motor_OnBackgroundUpdateTaskExceptionThrown(Exception taskException)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => Motor_OnBackgroundUpdateTaskExceptionThrown(taskException)));
                return;
            }

            TraceSource.TraceEvent(TraceEventType.Critical, 0, "Motor background update task terminated with exception:" + Environment.NewLine + taskException.ToString());
            ShowErrorMessage("An unknown error occurred. Application will exit.");
            await EnableClosing();
            Application.Exit();
        }

        private async void MovementController_OnBackgroundUpdateTaskExceptionThrown(Exception taskException)
        {
            if (InvokeRequired)
            {
                BeginInvoke((Action)(() => MovementController_OnBackgroundUpdateTaskExceptionThrown(taskException)));
                return;
            }

            TraceSource.TraceEvent(TraceEventType.Critical, 0, "Movement Controller background update task terminated with exception:" + Environment.NewLine + taskException.ToString());
            ShowErrorMessage("An unknown error occurred. Application will exit.");
            await EnableClosing();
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
                if (xmlLogTraceListener != null)
                {
                    xmlLogTraceListener.Close();
                }
            }
            else
            {
                e.Cancel = true;
            }
        }

        private static Form disableForm = null;
        public static void DisableForm()
        {
            if (disableForm == null)
            {
                disableForm = new Form();
                disableForm.FormBorderStyle = FormBorderStyle.None;
                disableForm.BackColor = Color.Black;
                disableForm.Opacity = 0.5;
                disableForm.WindowState = FormWindowState.Maximized;
                disableForm.ShowInTaskbar = false;
                disableForm.TopMost = true;
                disableForm.Show();
            }
        }

        public static void EnableForm()
        {
            if (disableForm != null)
            {
                disableForm.Close();
                disableForm = null;
            }
        }

        public async Task EnableClosing()
        {
            if (MovementController.IsBackgroundUpdateStarted)
            {
                await MovementController.PauseBackgroundUpdateAsync();
            }
            if (Motor.IsBackgroundUpdateStarted)
            {
                await Motor.PauseBackgroundUpdateAsync();
            }

            if (movementController != null)
            {
                await movementController.DisableBackgroundUpdate();
            }
            if (motors != null)
            {
                for (int i = 0; i < motors.Length; i++)
                {
                    await motors[i].DisableBackgroundUpdate();
                }
            }

            MovementController.StartBackgroundUpdate();
            Motor.StartBackgroundUpdate();

            allowClosing = true;
        }

        //Resize borderless from any border instead of just the lower right corner
        protected override void WndProc(ref Message m)
        {
            const int wmNcHitTest = 0x84;
            const int htLeft = 10;
            const int htRight = 11;
            const int htTop = 12;
            const int htTopLeft = 13;
            const int htTopRight = 14;
            const int htBottom = 15;
            const int htBottomLeft = 16;
            const int htBottomRight = 17;

            if (m.Msg == wmNcHitTest)
            {
                int x = (int)(m.LParam.ToInt64() & 0xFFFF);
                int y = (int)((m.LParam.ToInt64() & 0xFFFF0000) >> 16);
                Point pt = PointToClient(new Point(x, y));
                Size clientSize = ClientSize;
                ///allow resize on the lower right corner
                if (pt.X >= clientSize.Width - 16 && pt.Y >= clientSize.Height - 16 && clientSize.Height >= 16)
                {
                    m.Result = (IntPtr)(IsMirrored ? htBottomLeft : htBottomRight);
                    return;
                }
                ///allow resize on the lower left corner
                if (pt.X <= 16 && pt.Y >= clientSize.Height - 16 && clientSize.Height >= 16)
                {
                    m.Result = (IntPtr)(IsMirrored ? htBottomRight : htBottomLeft);
                    return;
                }
                ///allow resize on the upper right corner
                if (pt.X <= 16 && pt.Y <= 16 && clientSize.Height >= 16)
                {
                    m.Result = (IntPtr)(IsMirrored ? htTopRight : htTopLeft);
                    return;
                }
                ///allow resize on the upper left corner
                if (pt.X >= clientSize.Width - 16 && pt.Y <= 16 && clientSize.Height >= 16)
                {
                    m.Result = (IntPtr)(IsMirrored ? htTopLeft : htTopRight);
                    return;
                }
                ///allow resize on the top border
                if (pt.Y <= 16 && clientSize.Height >= 16)
                {
                    m.Result = (IntPtr)(htTop);
                    return;
                }
                ///allow resize on the bottom border
                if (pt.Y >= clientSize.Height - 16 && clientSize.Height >= 16)
                {
                    m.Result = (IntPtr)(htBottom);
                    return;
                }
                ///allow resize on the left border
                if (pt.X <= 16 && clientSize.Height >= 16)
                {
                    m.Result = (IntPtr)(htLeft);
                    return;
                }
                ///allow resize on the right border
                if (pt.X >= clientSize.Width - 16 && clientSize.Height >= 16)
                {
                    m.Result = (IntPtr)(htRight);
                    return;
                }
            }
            base.WndProc(ref m);
        }

        //Create drop shadow behind the borderless form
        private const int CS_DROPSHADOW = 0x20000;
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }
    }
}