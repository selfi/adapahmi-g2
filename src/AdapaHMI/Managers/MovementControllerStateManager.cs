using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Diagnostics;

using Adapa.Mould;
using Adapa.Mould.Serial;
using System.Threading;

namespace AdapaHMI.Managers
{
    public enum MovementState
    {
        Idle,
        StartingMovement,
        Moving,
        StoppingMovement,
        StartingCalibration,
        Calibrating,
        StoppingCalibration,
        Unknown
    }

    public enum MovementError
    {
        None,
        MovementControllerRestarted,
        WrongInitialMotorState,
        MotorCommunicationError,
        MotorStall,
        MotorError,
        MotorRestart,
        EndStopNotReached,
        EmergencyStopButtonPressed,
        Unknown
    }

    public enum whereTo
    {
        Default = 0,
        Middle = 1,
        Top = 2
    }

    /// <summary>
    /// handles the state of the MovementController
    /// checks if the movement happened with errors
    /// </summary>
    public class MovementControllerStateManager : ISystemState, INotifyPropertyChanged, IDisposable
    {
        private static readonly TraceSource traceSource = new TraceSource("MovementControllerStateManagerTraceSource");
        public static TraceSource TraceSource
        {
            get
            {
                return traceSource;
            }
        }

        public SystemState State
        {
            get
            {
                return state;
            }
            private set
            {
                if (value != state)
                {
                    state = value;
                    OnPropertyChanged("State");
                }
            }
        }
        private SystemState state = SystemState.OK;

        public SystemState RespondingState
        {
            get
            {
                return respondingState;
            }
            private set
            {
                if (value != respondingState)
                {
                    respondingState = value;
                    OnPropertyChanged("RespondingState");
                    UpdateAllStateExceptResponding();
                }
            }
        }
        private SystemState respondingState;

        public MovementState MovementState
        {
            get
            {
                return movementState;
            }
            private set
            {
                if (value != movementState)
                {
                    movementState = value;
                    OnPropertyChanged("MovementState");
                }
            }
        }
        private MovementState movementState;

        public SystemState MotorLogicPowerState
        {
            get
            {
                return motorLogicPowerState;
            }
            private set
            {
                if (value != motorLogicPowerState)
                {
                    motorLogicPowerState = value;
                    OnPropertyChanged("MotorLogicPowerState");
                }
            }
        }
        private SystemState motorLogicPowerState;

        public SystemState MotorDrivePowerState
        {
            get
            {
                return motorDrivePowerState;
            }
            private set
            {
                if (value != motorDrivePowerState)
                {
                    motorDrivePowerState = value;
                    OnPropertyChanged("MotorDrivePowerState");
                }
            }
        }
        private SystemState motorDrivePowerState;

        public SystemState EmergencyStopState
        {
            get
            {
                return emergencyStopState;
            }
            private set
            {
                if (value != emergencyStopState)
                {
                    emergencyStopState = value;
                    OnPropertyChanged("EmergencyStopState");
                }
            }
        }
        private SystemState emergencyStopState;

        public MovementError LastMovementError
        {
            get
            {
                return lastMovementError;
            }
            private set
            {
                if (value != lastMovementError)
                {
                    lastMovementError = value;
                    OnPropertyChanged("LastMovementError");
                }
            }
        }
        private MovementError lastMovementError;

        public ushort LastErrorMotorAddress
        {
            get
            {
                return lastErrorMotorAddres;
            }
            private set
            {
                if (value != lastErrorMotorAddres)
                {
                    lastErrorMotorAddres = value;
                    OnPropertyChanged("LastErrorMotorAddress");
                }
            }
        }
        private ushort lastErrorMotorAddres;

        public int[] HomePosition
        {
            get
            {
                return homePosition;
            }
            private set
            {
                homePosition = value;
            }
        }
        private int[] homePosition;

        public bool IsDefaultHomePosition
        {
            get
            {
                return isDefaultHomePosition;
            }
            private set
            {
                isDefaultHomePosition = value;
            }
        }
        private bool isDefaultHomePosition;

        SemaphoreSlim movementControllerLock = new SemaphoreSlim(1, 1);
        private readonly string m_Locker = "THREAD_LOCKER";

        public bool ChangingHomeIsAllowed
        {
            get
            {
                if (changingHomeIsAllowed == true)
                {
                    OnPropertyChanged("ChangingHomeIsAllowed");
                }
                else
                {
                    OnPropertyChanged("ChangingHomeIsNotAllowed");
                }
                return changingHomeIsAllowed;
            }
            private set
            {
                changingHomeIsAllowed = value;
                if (value == true)
                {
                    OnPropertyChanged("ChangingHomeIsAllowed");
                }
                else
                {
                    OnPropertyChanged("ChangingHomeIsNotAllowed");
                }
            }
        }
        private bool changingHomeIsAllowed;

        public async Task SetLogicPowerAsync(bool on)
        {
            await movementControllerLock.WaitAsync();
            try
            {
                // Pause updating
                await MovementController.PauseBackgroundUpdateAsync();
                try
                {
                    if (!movementController.IsResponding) throw new TimeoutException();
                    // Write drive power
                    await movementController.WriteRegisterAsync(MovementControllerRegister.MotorLogicPowerOn, on ? 1 : 0);
                }
                finally
                {
                    // Resume updating
                    MovementController.StartBackgroundUpdate();
                }
            }
            finally
            {
                movementControllerLock.Release();
            }
        }
        public async Task SetDrivePowerAsync(bool on)
        {
            await movementControllerLock.WaitAsync();
            try
            {
                // Pause updating
                await MovementController.PauseBackgroundUpdateAsync();
                try
                {
                    if (!movementController.IsResponding) throw new TimeoutException();
                    // Write drive power
                    await movementController.WriteRegisterAsync(MovementControllerRegister.MotorDrivePowerOn, on ? 1 : 0);
                }
                finally
                {
                    // Resume updating
                    MovementController.StartBackgroundUpdate();
                }
            }
            finally
            {
                movementControllerLock.Release();
            }
        }

        public async Task StartMovementAsync(int[] targetPositions, int movementVelocity)
        {
            if (targetPositions == null) throw new ArgumentNullException();
            if (targetPositions.Length != motors.Length) throw new ArgumentException();

            if (movementStarted) throw new InvalidOperationException();

            ChangingHomeIsAllowed = false;
            await movementControllerLock.WaitAsync();
            try
            {
                // Pause updating
                await MovementController.PauseBackgroundUpdateAsync();
                try
                {
                    if (!movementController.IsResponding)
                    {
                        throw new TimeoutException();
                    }

                    // Pause motor updating
                    await Motor.PauseBackgroundUpdateAsync();
                    try
                    {
                        foreach (Motor motor in motors)
                        {
                            if (!motor.IsResponding) throw new TimeoutException();
                        }

                        MotorWarnings[] motorWarnings = new MotorWarnings[motors.Length];
                        for (int i = 0; i < motors.Length; i++)
                        {
                            motorWarnings[i] = (MotorWarnings)await motors[i].ReadRegisterAsync(MotorRegister.Warnings);
                        }
                        if (targetPositions.Any((targetPos) => targetPos != 0) && motorWarnings.Any((warning) => warning.HasFlag(MotorWarnings.PositionCalibrationNeeded)))
                        {
                            throw new InvalidOperationException();
                        }
                        TraceSource.TraceEvent(TraceEventType.Information, 0, "Setting movement speed...");
                        await movementController.WriteRegisterAsync(MovementControllerRegister.MovementVelocity, movementVelocity);
                        TraceSource.TraceEvent(TraceEventType.Information, 0, "Movement speed set to " + movementVelocity + ".");
                        TraceSource.TraceEvent(TraceEventType.Information, 0, "Starting movement...");
                        await movementController.MoveAsync(targetPositions);
                        movementStarted = true;

                        int[] positions = positionsManager.Positions;
                        string positionsString = "";
                        for (int i = 0; i < positions.Length; i++)
                        {
                            positionsString += positions[i].ToString();
                            if (i != positions.Length - 1)
                            {
                                positionsString += ", ";
                            }
                        }
                        string targetPositionsString = "";
                        for (int i = 0; i < targetPositions.Length; i++)
                        {
                            targetPositionsString += targetPositions[i].ToString();
                            if (i != targetPositions.Length - 1)
                            {
                                targetPositionsString += ", ";
                            }
                        }
                        string logString = "Movement started from positions " + positionsString + " to target positions " + targetPositionsString + " with velocity " + movementVelocity + ".";
                        TraceSource.TraceEvent(TraceEventType.Information, 0, logString);
                    }
                    catch (Exception ex)
                    {
                        // Resume motor updating if starting movement fails
                        TraceSource.TraceEvent(TraceEventType.Error, 0, "Movement start throw an exception. Ex: " + ex.Message);
                        Motor.StartBackgroundUpdate();
                        throw;
                    }
                }
                finally
                {
                    // Resume updating
                    MovementController.StartBackgroundUpdate();
                }
            }
            finally
            {
                movementControllerLock.Release();
                ChangingHomeIsAllowed = true;
            }
        }

        public async Task StartCalibrationAsync(int[] endStopPositions)
        {
            if (endStopPositions == null) throw new ArgumentNullException();
            if (endStopPositions.Length != motors.Length) throw new ArgumentException();

            if (movementStarted) throw new InvalidOperationException();

            await movementControllerLock.WaitAsync();
            try
            {
                // Pause updating
                await MovementController.PauseBackgroundUpdateAsync();
                try
                {
                    if (!movementController.IsResponding)
                    {
                        throw new TimeoutException();
                    }

                    // Pause motor updating
                    await Motor.PauseBackgroundUpdateAsync();
                    try
                    {
                        foreach (Motor motor in motors)
                        {
                            if (!motor.IsResponding) throw new TimeoutException();
                        }
                        TraceSource.TraceEvent(TraceEventType.Information, 0, "Reading positions from movement controller...");
                        int[] movementControllerPositions = await movementController.ReadPositionsAsync(0, (ushort)motors.Length);
                        if (movementControllerPositions.Any((pos) => pos != 0))
                        {
                            throw new InvalidOperationException();
                        }
                        for (int i = 0; i < motors.Length; i++)
                        {
                            await motors[i].InitializeAsync(0, 0, true);
                        }
                        TraceSource.TraceEvent(TraceEventType.Information, 0, "Starting calibration...");
                        await movementController.CalibratePositionsAsync(endStopPositions);
                        movementStarted = true;

                        string endStopPositionsString = "";
                        for (int i = 0; i < endStopPositions.Length; i++)
                        {
                            endStopPositionsString += endStopPositions[i].ToString();
                            if (i != endStopPositions.Length - 1)
                            {
                                endStopPositionsString += ", ";
                            }
                        }
                        TraceSource.TraceEvent(TraceEventType.Information, 0, "Calibration started with end-stop positions " + endStopPositionsString + ".");
                    }
                    catch (Exception)
                    {
                        // Resume motor updating if starting movement fails
                        Motor.StartBackgroundUpdate();
                        throw;
                    }
                }
                finally
                {
                    // Resume updating
                    MovementController.StartBackgroundUpdate();
                }
            }
            finally
            {
                movementControllerLock.Release();
            }
        }

        public async Task StopMovementAsync()
        {
            await movementControllerLock.WaitAsync();
            try
            {
                // Pause updating
                await MovementController.PauseBackgroundUpdateAsync();
                try
                {
                    if (!movementController.IsResponding)
                    {
                        throw new TimeoutException();
                    }
                    await movementController.StopAsync();
                }
                finally
                {
                    // Resume updating
                    MovementController.StartBackgroundUpdate();
                }
            }
            finally
            {
                movementControllerLock.Release();
            }
        }

        private MovementController movementController;
        private Motor[] motors;
        private PositionsManager positionsManager;
        private TimeSpan drivePowerRestoreDelay;
        private byte motorsStandbyCurrent;

        private readonly int ZERO;
        private int? altMouldPos; //steps
        public int GetAlternatePosition()
        {
            if (altMouldPos == null)
            {
                throw new ArgumentNullException();
            }
            return (int)altMouldPos;
        }
        public void SetMouldForAlternateHome(string positionString, int[] shapePositions)
        {
            int actuatorTravelInSteps = (int)Math.Round(
                (Properties.Settings.Default.ActuatorTravel / Properties.Settings.Default.ActuatorLead)
                * Properties.Settings.Default.MotorStepsPerRevolution);

            if (shapePositions.Any(elem => elem < 0) ||
                shapePositions.Any(elem => elem > actuatorTravelInSteps))
            {
                throw new ArgumentOutOfRangeException();
            }
            whereTo pos;
            Enum.TryParse(positionString, out pos); //throws exception if it fails
            switch (pos)
            {
                default:
                case whereTo.Default: //it should switch here
                    altMouldPos = null;
                    break;
                case whereTo.Middle:
                    altMouldPos = (shapePositions.Max() + shapePositions.Min()) / 2;
                    break;
                case whereTo.Top:
                    altMouldPos = shapePositions.Max();
                    break;
            }

        }

        private bool movementStarted = false;

        public MovementControllerStateManager(MovementController movementController, Motor[] motors,
            PositionsManager positionsManager, TimeSpan drivePowerRestoreDelay, byte motorsStandbyCurrent)
        {
            this.movementController = movementController;
            this.motors = motors;
            this.positionsManager = positionsManager;

            ZERO = 0;
            altMouldPos = null;

            this.drivePowerRestoreDelay = drivePowerRestoreDelay;
            this.motorsStandbyCurrent = motorsStandbyCurrent;
            this.homePosition = Enumerable.Repeat(ZERO, motors.Length).ToArray();//at the beginning home is always at zero
            IsDefaultHomePosition = true;

            UpdateRespondingState(); // Will also update all other state

            movementController.PropertyChanged += MovementController_PropertyChanged;
            movementController.Updated += MovementController_Updated;
            ChangingHomeIsAllowed = true;
        }

        private async Task MovementController_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "IsResponding":
                    UpdateRespondingState();
                    await HandleIsResponding();
                    break;
                case "MotorLogicPowerOn":
                    UpdateMotorLogicPowerState();
                    break;
                case "MotorDrivePowerOn":
                    UpdateMotorDrivePowerState();
                    break;
                case "LastErrorMotorAddress":
                    UpdateLastErrorMotorAddress();
                    break;
                case "Warnings":
                    await HandleInitializationNeeded();
                    UpdateEmergencyStopState();
                    break;
            }
        }

        private async Task MovementController_Updated(object sender, EventArgs e)
        {
            await HandleMovement();
            await HandleEmergencyStop();
        }

        private async Task HandleIsResponding()
        {
            if (movementState == MovementState.Idle)
            {
                if (movementController.IsResponding)
                {
                    TraceSource.TraceEvent(TraceEventType.Information, 0, "Movement Controller started responding.");
                    await positionsManager.SynchronizeAllPositions();
                }
                else
                {
                    TraceSource.TraceEvent(TraceEventType.Error, 0, "Movement Controller stopped responding.");
                }
            }
        }
        private async Task HandleInitializationNeeded()
        {
            if (movementState == MovementState.Idle)
            {
                if (movementController.Warnings.HasFlag(MovementControllerWarnings.InitializationNeeded))
                {
                    TraceSource.TraceEvent(TraceEventType.Error, 0, "Movement Controller restarted.");
                    await positionsManager.SynchronizeAllPositions();
                }
            }
        }
        private async Task HandleEmergencyStop()
        {
            if (movementState == MovementState.Idle)
            {
                if (!movementController.Warnings.HasFlag(MovementControllerWarnings.EmergencyStopActivated) &&
                movementController.Warnings.HasFlag(MovementControllerWarnings.EmergencyStopActivatedHasOccurred))
                {
                    if (!movementController.IsResponding) return;
                    try
                    {
                        await movementController.ClearWarnings(MovementControllerWarnings.EmergencyStopActivatedHasOccurred);
                    }
                    catch (TimeoutException)
                    {
                    }
                }
            }
        }
        private async Task HandleMovement()
        {
            if (movementStarted && movementController.Status.HasFlag(MovementControllerStatus.Idle))
            {
                bool errorOccured = false;
                if (!movementController.IsResponding)
                {
                    errorOccured = true;
                    LastMovementError = MovementError.Unknown;
                }
                else
                {
                    try
                    {
                        MovementControllerWarnings warnings = (MovementControllerWarnings)await movementController.ReadRegisterAsync(MovementControllerRegister.Warnings);
                        bool emergencyStopPressed = warnings.HasFlag(MovementControllerWarnings.EmergencyStopActivated) || warnings.HasFlag(MovementControllerWarnings.EmergencyStopActivatedHasOccurred);
                        warnings &= ~(MovementControllerWarnings.EmergencyStopActivated | MovementControllerWarnings.EmergencyStopActivatedHasOccurred);

                        if (warnings != MovementControllerWarnings.None)
                        {
                            errorOccured = true;

                            if (warnings.HasFlag(MovementControllerWarnings.InitializationNeeded))
                            {
                                LastMovementError = MovementError.MovementControllerRestarted;
                            }
                            else if (warnings.HasFlag(MovementControllerWarnings.PrematureStopWrongInitialMotorState))
                            {
                                LastMovementError = MovementError.WrongInitialMotorState;
                            }
                            else if (warnings.HasFlag(MovementControllerWarnings.PrematureStopCommunicationError))
                            {
                                LastMovementError = MovementError.MotorCommunicationError;
                            }
                            else if (warnings.HasFlag(MovementControllerWarnings.PrematureStopMotorStall))
                            {
                                LastMovementError = MovementError.MotorStall;
                            }
                            else if (warnings.HasFlag(MovementControllerWarnings.PrematureStopMotorError))
                            {
                                if (emergencyStopPressed)
                                {
                                    LastMovementError = MovementError.EmergencyStopButtonPressed;
                                }
                                else
                                {
                                    LastMovementError = MovementError.MotorError;
                                }
                            }
                            else if (warnings.HasFlag(MovementControllerWarnings.PrematureStopMotorRestart))
                            {
                                LastMovementError = MovementError.MotorRestart;
                            }
                            else // MovementControllerWarnings.CalibrationFailedEndStopNotReached
                            {
                                LastMovementError = MovementError.EndStopNotReached;
                            }
                        }
                        else
                        {
                            LastMovementError = MovementError.None;
                        }

                        if (!movementController.MotorDrivePowerOn)
                        {
                            await RestoreDrivePower();
                        }
                    }
                    catch (TimeoutException)
                    {
                        errorOccured = true;
                        LastMovementError = MovementError.Unknown;
                    }
                }

                if (errorOccured)
                {
                    foreach (Motor motor in motors)
                    {
                        if (!motor.IsResponding) continue;
                        try
                        {
                            await motor.WriteRegisterAsync(MotorRegister.StandbyCurrent, motorsStandbyCurrent);
                            await motor.WriteRegisterAsync(MotorRegister.Mode, (int)MotorMode.Passive);
                        }
                        catch (TimeoutException)
                        {
                        }
                        catch (CommandUnavailableException)
                        {
                        }
                    }
                }

                await positionsManager.SynchronizeAllPositions();

                movementStarted = false;
                if (LastMovementError == MovementError.None)
                {
                    TraceSource.TraceEvent(TraceEventType.Information, 0, "Movement finished without error.");
                }
                else
                {
                    TraceSource.TraceEvent(TraceEventType.Error, 0, "Movement stopped with error \"" + LastMovementError + "\" and last error motor address " + LastErrorMotorAddress + ".");
                }

                Motor.StartBackgroundUpdate();
            }
            UpdateMovementState();
        }
        private async Task RestoreDrivePower()
        {
            // Wait until all motors have stopped due to low voltage before restoring power 
            bool allMotorsLowDrivePower = false;
            do
            {
                allMotorsLowDrivePower = true;
                foreach (Motor motor in motors)
                {
                    if (!motor.IsResponding)
                    {
                        await Task.Delay(drivePowerRestoreDelay);
                        allMotorsLowDrivePower = true;
                        break;
                    }
                    try
                    {
                        MotorErrors errors = (MotorErrors)await motor.ReadRegisterAsync(MotorRegister.Errors);
                        allMotorsLowDrivePower &= errors.HasFlag(MotorErrors.LowMotorVoltage);
                    }
                    catch (TimeoutException)
                    {
                        await Task.Delay(drivePowerRestoreDelay);
                        allMotorsLowDrivePower = true;
                        break;
                    }
                }
            }
            while (!allMotorsLowDrivePower);
            // Restore drive power
            await movementController.WriteRegisterAsync(MovementControllerRegister.MotorDrivePowerOn, 1);
        }
        private void UpdateLastErrorMotorAddress()
        {
            LastErrorMotorAddress = movementController.LastErrorMotorAddress;
        }

        public void startChangingHomePosition(Tuple<string, string> button)
        {
            string logString = "The " + button.Item1 + " radio button has been set to: " + button.Item2 + ".";
            TraceSource.TraceEvent(TraceEventType.Information, 0, logString);
            //changing home position is an atomic operation, also the input is validated
            Monitor.TryEnter(m_Locker);

            ChangingHomeIsAllowed = false;
            whereTo buttonType;
            Enum.TryParse(button.Item1, out buttonType);
            bool buttonState = Convert.ToBoolean(button.Item2);
            
            switch (buttonType)
            {
                default:
                case whereTo.Default: //it should switch here
                    if (buttonState == true)
                    {
                        IsDefaultHomePosition = true;
                        altMouldPos = null; //re-nullify the variable that was set using SetMouldForAlternateHome();
                        int[] logValue = HomePosition;
                        HomePosition = Enumerable.Repeat(ZERO, motors.Length).ToArray();
                        logString = "Home position changed from [ " + string.Join(",", logValue) + " ] to [ " + string.Join(",", HomePosition) + " ].";
                        TraceSource.TraceEvent(TraceEventType.Information, 0, logString);
                        OnPropertyChanged("NewHomePosition");
                    }
                    else
                    {
                        IsDefaultHomePosition = false;
                    }
                    break;
                case whereTo.Middle:
                    if (buttonState == true)
                    {
                        int[] logValue = HomePosition;
                        HomePosition = Enumerable.Repeat(GetAlternatePosition(), motors.Length).ToArray();
                        logString = "Home position changed from [ " + string.Join(",", logValue) + " ] to [ " + string.Join(",", HomePosition) + " ].";
                        TraceSource.TraceEvent(TraceEventType.Information, 0, logString);
                        OnPropertyChanged("NewHomePosition");
                    }
                    else
                    {
                        altMouldPos = null;
                    }
                    break;
                case whereTo.Top:
                    if (buttonState == true)
                    {
                        int[] logValue = HomePosition;
                        HomePosition = Enumerable.Repeat(GetAlternatePosition(), motors.Length).ToArray();
                        logString = "Home position changed from [ " + string.Join(",", logValue) + " ] to [ " + string.Join(",", HomePosition) + " ].";
                        TraceSource.TraceEvent(TraceEventType.Information, 0, logString);
                        OnPropertyChanged("NewHomePosition");
                    }
                    else
                    {
                        altMouldPos = null;
                    }
                    break;
            }            
            ChangingHomeIsAllowed = (true); //this is to inform the view
            Monitor.Exit(m_Locker);
        }

        #region State updating

        private void UpdateState()
        {
            State = RespondingState;
        }
        private void UpdateAllStateExceptResponding()
        {
            UpdateMovementState();
            UpdateMotorLogicPowerState();
            UpdateMotorDrivePowerState();
            UpdateEmergencyStopState();
            UpdateState();
        }

        private void UpdateRespondingState()
        {
            if (movementController.IsResponding)
            {
                RespondingState = SystemState.OK;
            }
            else
            {
                RespondingState = SystemState.Error;
            }
        }
        private void UpdateMovementState()
        {
            if (RespondingState != SystemState.OK)
            {
                MovementState = MovementState.Unknown;
            }
            else
            {
                if (movementController.Status.HasFlag(MovementControllerStatus.Idle) && !movementStarted) // use movementStarted to make sure that we don't switch to idle before it has been handled
                {
                    MovementState = MovementState.Idle;
                }
                else if (movementController.Status.HasFlag(MovementControllerStatus.StartingMovement))
                {
                    MovementState = MovementState.StartingMovement;
                }
                else if (movementController.Status.HasFlag(MovementControllerStatus.Moving))
                {
                    MovementState = MovementState.Moving;
                }
                else if (movementController.Status.HasFlag(MovementControllerStatus.StoppingMovement))
                {
                    MovementState = MovementState.StoppingMovement;
                }
                else if (movementController.Status.HasFlag(MovementControllerStatus.StartingCalibration))
                {
                    MovementState = MovementState.StartingCalibration;
                }
                else if (movementController.Status.HasFlag(MovementControllerStatus.Calibrating))
                {
                    MovementState = MovementState.Calibrating;
                }
                else if (movementController.Status.HasFlag(MovementControllerStatus.StoppingCalibration))
                {
                    MovementState = MovementState.StoppingCalibration;
                }
                else
                {
                    MovementState = MovementState.Unknown;
                }
            }
        }
        private void UpdateMotorLogicPowerState()
        {
            if (RespondingState != SystemState.OK)
            {
                MotorLogicPowerState = SystemState.Unknown;
            }
            else
            {
                if (movementController.MotorLogicPowerOn)
                {
                    MotorLogicPowerState = SystemState.OK;
                }
                else
                {
                    MotorLogicPowerState = SystemState.Warning;
                }
            }
        }
        private void UpdateMotorDrivePowerState()
        {
            if (RespondingState != SystemState.OK)
            {
                MotorDrivePowerState = SystemState.Unknown;
            }
            else
            {
                if (movementController.MotorDrivePowerOn)
                {
                    MotorDrivePowerState = SystemState.OK;
                }
                else
                {
                    MotorDrivePowerState = SystemState.Warning;
                }
            }
        }
        private void UpdateEmergencyStopState()
        {
            if (RespondingState != SystemState.OK)
            {
                EmergencyStopState = SystemState.Unknown;
            }
            else
            {
                if (movementController.Warnings.HasFlag(MovementControllerWarnings.EmergencyStopActivatedHasOccurred))
                {
                    EmergencyStopState = SystemState.Warning;
                }
                else
                {
                    EmergencyStopState = SystemState.OK;
                }
            }
        }

        #endregion

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }

        #region IDisposable Support
        private bool disposedValue = false; // To detect redundant calls

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    movementControllerLock.Dispose();
                }
                disposedValue = true;
            }
        }

        // This code added to correctly implement the disposable pattern.
        public void Dispose()
        {
            Dispose(true);
        }
        #endregion
    }
}
