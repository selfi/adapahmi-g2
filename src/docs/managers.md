# Manager Components

## Overview

Managers are the **business logic layer** of AdapaHMI-G2. They sit between the UI and hardware layers, coordinating operations, managing state, and implementing application rules.

## Manager Responsibilities

All managers:
- Implement `INotifyPropertyChanged` for UI data binding
- Use async/await patterns for non-blocking operations
- Have no direct UI dependencies (no WinForms references)
- Are initialized in `MainForm.InitializeAsync()`

## Manager Categories

### State Managers
Monitor and report system status. Implement `ISystemState` interface.

### Control Managers
Execute operations and coordinate device actions.

### Data Managers
Handle persistence, file I/O, and data transformation.

---

## State Managers

### MouldStateManager

**Purpose:** Top-level system state aggregator. Monitors all subsystems and reports worst-case state.

**Location:** `AdapaHMI/Managers/MouldStateManager.cs`

**Key Properties:**
```csharp
public SystemState State { get; }  // Aggregated system state
```

**Dependencies:**
- `MovementControllerStateManager`
- `MotorsStateManager`
- `LaserProjectorStateManager` (optional)
- `TemperatureStateManager` (optional)

**State Aggregation Logic:**
```
State = WORST_OF(all_subsystem_states)
Priority: Error > Warning > Unknown > OK
```

**Usage:**
```csharp
// Monitors all subsystems
mouldStateManager.PropertyChanged += (s, e) => {
    if (e.PropertyName == "State") {
        // Update UI based on system state
        if (mouldStateManager.State == SystemState.Error) {
            // Show error indicator
        }
    }
};
```

**When to Modify:**
- Adding new hardware subsystems that affect system state
- Changing state aggregation logic

---

### MovementControllerStateManager

**Purpose:** Monitors the Movement Controller device, handles movement operations, and manages movement-related errors.

**Location:** `AdapaHMI/Managers/MovementControllerStateManager.cs`

**Key Properties:**
```csharp
public SystemState State { get; }
public MovementState MovementState { get; }  // Idle, Moving, Calibrating, etc.
public MovementError MovementError { get; }  // Specific error conditions
```

**Movement States:**
```csharp
public enum MovementState
{
    Idle,                    // Ready for commands
    StartingMovement,        // Movement initiation
    Moving,                  // Motors in motion
    StoppingMovement,        // Movement completion
    StartingCalibration,     // Calibration initiation
    Calibrating,             // Finding end stops
    StoppingCalibration,     // Calibration completion
    Unknown                  // State indeterminate
}
```

**Movement Errors:**
```csharp
public enum MovementError
{
    None,
    MovementControllerRestarted,  // Unexpected restart
    WrongInitialMotorState,       // Motors not ready
    MotorCommunicationError,      // Serial communication failed
    MotorStall,                   // Motor stalled during movement
    MotorError,                   // Motor reported error
    MotorRestart,                 // Motor restarted unexpectedly
    EndStopNotReached,            // Calibration timeout
    EmergencyStopButtonPressed,   // E-stop activated
    Unknown
}
```

**Key Methods:**
```csharp
// Execute movement to target positions
public async Task<MovementError> MoveAsync(
    int[] targetPositions,
    int[] speeds,
    bool[] excludedMotors)

// Calibrate motors (find end stops)
public async Task<MovementError> CalibrateAsync()

// Emergency stop
public async Task StopAsync()
```

**Responsibilities:**
- Monitors `MovementController.Status` and `MovementController.Warnings`
- Coordinates motor movements
- Detects and reports movement errors
- Handles calibration sequences
- Implements safety checks

**Usage Example:**
```csharp
// Execute a movement
MovementError error = await movementControllerStateManager.MoveAsync(
    targetPositions,
    speeds,
    excludedMotors
);

if (error != MovementError.None) {
    // Handle error
}
```

**When to Modify:**
- Adding new movement modes
- Implementing additional safety checks
- Changing error detection logic

---

### MotorsStateManager

**Purpose:** Monitors individual motor states and aggregates motor errors.

**Location:** `AdapaHMI/Managers/MotorsStateManager.cs`

**Key Properties:**
```csharp
public SystemState State { get; }
public MotorsPosition MotorsPosition { get; }  // AtHome, AtPosition, AtAlternateHome
public ObservableCollection<int> ErrorMotors { get; }
public ObservableCollection<int> WarningMotors { get; }
```

**Motor Position Tracking:**
```csharp
public enum MotorsPosition
{
    AtHome,           // All motors at home position
    AtPosition,       // Motors at target positions
    AtAlternateHome   // Motors at alternate home
}
```

**Responsibilities:**
- Monitors each `Motor.Status` and `Motor.Warnings`
- Tracks which motors have errors/warnings
- Updates system state based on motor conditions
- Provides motor-level diagnostics

**Usage Example:**
```csharp
// Check for motor errors
if (motorsStateManager.ErrorMotors.Count > 0) {
    string message = $"Motors with errors: {string.Join(", ", motorsStateManager.ErrorMotors)}";
}

// Monitor position status
motorsStateManager.PropertyChanged += (s, e) => {
    if (e.PropertyName == "MotorsPosition") {
        if (motorsStateManager.MotorsPosition == MotorsPosition.AtHome) {
            // All motors homed
        }
    }
};
```

**When to Modify:**
- Changing motor error handling logic
- Adding motor-specific diagnostics
- Implementing additional position states

---

### LaserProjectorStateManager

**Purpose:** Monitors laser projector connectivity and manages projection operations.

**Location:** `AdapaHMI/Managers/LaserProjectorStateManager.cs`

**Key Properties:**
```csharp
public SystemState State { get; }
public SystemState PowerState { get; }
public string CalibrationAccuracy { get; }
```

**Key Methods:**
```csharp
public async Task EnableProjectionAsync()
public async Task DisableProjectionAsync()
public async Task SendProjectionFileAsync(string filePath)
public void CalibrateProjector()
```

**Responsibilities:**
- Monitors laser projector network connectivity
- Handles FTP file uploads for projection patterns
- Controls projection on/off state
- Triggers projector calibration
- Reports projector power state

**Usage Example:**
```csharp
// Send projection file and enable
await laserProjectorStateManager.SendProjectionFileAsync("C:\\Projections\\pattern.zlp");
await laserProjectorStateManager.EnableProjectionAsync();

// Later disable
await laserProjectorStateManager.DisableProjectionAsync();
```

**When to Modify:**
- Integrating different projector models
- Adding projection features (brightness, focus, etc.)
- Implementing projection validation

---

### TemperatureStateManager

**Purpose:** Monitors temperature sensors and implements thermal warning/error thresholds.

**Location:** `AdapaHMI/Managers/TemperatureStateManager.cs`

**Key Properties:**
```csharp
public SystemState State { get; }
public float[] Temperatures { get; }
public SystemState[] TemperatureStates { get; }  // Per-sensor states
```

**Responsibilities:**
- Polls temperature sensor module
- Compares readings against warning/error thresholds
- Implements hysteresis (separate on/off thresholds)
- Aggregates sensor states

**Threshold Logic:**
```
OK → Warning:  Temperature > WarningOnLevel
Warning → OK:  Temperature < WarningOffLevel
Warning → Error: Temperature > ErrorOnLevel
Error → Warning: Temperature < ErrorOffLevel
```

**Configuration:**
Temperature thresholds are loaded from XML configuration file specified in settings.

**Usage Example:**
```csharp
// Check individual sensor states
for (int i = 0; i < temperatureStateManager.TemperatureStates.Length; i++) {
    if (temperatureStateManager.TemperatureStates[i] == SystemState.Warning) {
        float temp = temperatureStateManager.Temperatures[i];
        // Warn user about elevated temperature
    }
}
```

**When to Modify:**
- Changing temperature threshold logic
- Adding temperature-based automation
- Implementing cooling system control

---

## Control Managers

### ShapeManager

**Purpose:** Coordinates shaping operations, manages home positions, and controls movement execution.

**Location:** `AdapaHMI/Managers/ShapeManager.cs`

**Key Properties:**
```csharp
public bool IsAtShape { get; }      // Motors at target shape positions
public bool IsAtHome { get; }       // Motors at home positions
public bool CanShape { get; }       // System ready for shaping
public bool IsShaping { get; }      // Shaping operation in progress
public int[] ShapePositions { get; set; }  // Target positions for shape
```

**Key Methods:**
```csharp
public async Task<bool> ShapeAsync()     // Execute shaping movement
public async Task<bool> HomeAsync()      // Return to home positions
public void SetShapePositions(int[] positions)
```

**Shaping Workflow:**
```
1. Load shape positions (ShapePositions)
2. Check CanShape (motors ready, no errors)
3. Call ShapeAsync()
   ├── Calculate speeds
   ├── Execute movement via MovementControllerStateManager
   ├── Wait for completion
   └── Update IsAtShape
```

**Responsibilities:**
- Validates shaping preconditions
- Calculates motor speeds
- Coordinates movement execution
- Tracks current position state
- Handles shape vs. home positions

**Usage Example:**
```csharp
// Load shape and execute
shapeManager.ShapePositions = targetPositions;
if (shapeManager.CanShape) {
    bool success = await shapeManager.ShapeAsync();
    if (success) {
        // Shape achieved
    }
}

// Return home
await shapeManager.HomeAsync();
```

**When to Modify:**
- Adding new shaping modes (e.g., gradual shaping)
- Implementing multi-step shaping sequences
- Changing speed calculation algorithms

---

### SequenceManager

**Purpose:** Manages automated panel sequences for production workflows.

**Location:** `AdapaHMI/Managers/SequenceManager.cs`

**Key Properties:**
```csharp
public string PanelName { get; set; }       // Current panel being processed
public int PanelCount { get; }              // Number of panels in sequence
public string[] PanelProjections { get; }   // Projection files for each panel
public bool BetweenShapes { get; }          // Waiting between panels
```

**Sequence Structure:**
```
Sequence
└── Panel 1
    ├── Position Data (shape)
    └── Projection File
└── Panel 2
    ├── Position Data
    └── Projection File
└── Panel N...
```

**Key Methods:**
```csharp
public void SetPanelPositions()  // Load positions for current panel
```

**Responsibilities:**
- Loads sequence data from `ProjectsManager`
- Manages current panel in sequence
- Provides panel-specific positions to `ShapeManager`
- Tracks sequence progress

**Dependencies:**
- `ShapeManager` - For executing panel shapes
- `ProjectsManager` - For loading sequence data

**Usage Example:**
```csharp
// Start a sequence
sequenceManager.PanelName = "Panel_001";
sequenceManager.SetPanelPositions();
await shapeManager.ShapeAsync();

// Move to next panel
sequenceManager.PanelName = "Panel_002";
sequenceManager.SetPanelPositions();
// ...
```

**When to Modify:**
- Adding sequence validation
- Implementing sequence interruption/resume
- Adding per-panel timing or delay
- Supporting complex multi-stage sequences

---

### PositionsManager

**Purpose:** Synchronizes motor positions between hardware and application state.

**Location:** `AdapaHMI/Managers/PositionsManager.cs`

**Key Properties:**
```csharp
public int[] Positions { get; }      // Current motor positions
public bool Synchronized { get; }    // Positions are up-to-date
```

**Key Methods:**
```csharp
public async Task SynchronizeAsync()  // Read positions from hardware
```

**Responsibilities:**
- Reads current positions from all motors
- Provides thread-safe access to position array
- Tracks synchronization state
- Updates on position changes

**Usage Example:**
```csharp
// Get current positions
await positionsManager.SynchronizeAsync();
if (positionsManager.Synchronized) {
    int[] currentPositions = positionsManager.Positions;
}
```

**When to Modify:**
- Changing position update frequency
- Adding position validation
- Implementing position history tracking

---

### EndStopPositionsManager

**Purpose:** Manages calibration end-stop positions for each motor.

**Location:** `AdapaHMI/Managers/EndStopPositionsManager.cs`

**Key Properties:**
```csharp
public int[] EndStopPositions { get; set; }  // End stop positions per motor
```

**Key Methods:**
```csharp
public void Load()   // Load from file
public void Save()   // Save to file
```

**Responsibilities:**
- Persists end-stop positions to disk
- Provides end-stop positions for calibration
- Validates position data

**File Format:**
End stop positions are stored in XML format.

**Usage Example:**
```csharp
// After calibration
endStopPositionsManager.EndStopPositions = calibratedPositions;
endStopPositionsManager.Save();

// On startup
endStopPositionsManager.Load();
int[] endStops = endStopPositionsManager.EndStopPositions;
```

**When to Modify:**
- Changing file format
- Adding position validation
- Implementing multiple calibration profiles

---

### PitchCorrectionManager

**Purpose:** Applies pitch correction adjustments to motor positions for fine-tuning.

**Location:** `AdapaHMI/Managers/PitchCorrectionManager.cs`

**Key Properties:**
```csharp
public int[] PitchCorrections { get; set; }  // Correction values per motor
```

**Key Methods:**
```csharp
public int[] ApplyCorrection(int[] positions)  // Apply corrections
public void Load()
public void Save()
```

**Responsibilities:**
- Stores per-motor correction offsets
- Applies corrections to target positions
- Persists corrections to disk

**Usage Example:**
```csharp
// Load corrections
pitchCorrectionManager.Load();

// Apply to target positions
int[] correctedPositions = pitchCorrectionManager.ApplyCorrection(targetPositions);
```

**When to Modify:**
- Implementing auto-calibration algorithms
- Adding position-dependent corrections
- Supporting multiple correction profiles

---

## Data Managers

### ProjectsManager

**Purpose:** Manages project files, panels, sequences, and position data.

**Location:** `AdapaHMI/Managers/ProjectsManager.cs`

**Key Properties:**
```csharp
public string[] Projects { get; }           // Available project names
public string[] Panels { get; }             // Panels in selected project
public string[] Sequences { get; }          // Sequences in selected project
public string SelectedProject { get; set; }
public string SelectedSequence { get; set; }
```

**Data Structure:**
```csharp
public struct SequenceStruct
{
    public string SequenceName { get; }
    public string[] PanelNames { get; }
}
```

**Key Methods:**
```csharp
public int[] LoadPositions(string projectName, string panelName)
public string[] LoadProjections(string projectName, string panelName)
public void SavePositions(string projectName, string panelName, int[] positions)
public SequenceStruct GetSequence(string projectName, string sequenceName)
```

**Responsibilities:**
- Scans project directory for available projects
- Loads/saves position data from XML files
- Manages projection file associations
- Provides sequence definitions

**File Organization:**
```
ProjectsFolder/
├── Project1/
│   ├── Panel1.xml           (positions)
│   ├── Panel1_projection.zlp
│   ├── Panel2.xml
│   └── Sequences/
│       └── Sequence1.xml
├── Project2/
│   └── ...
```

**Usage Example:**
```csharp
// Load available projects
projectsManager.PropertyChanged += (s, e) => {
    if (e.PropertyName == "Projects") {
        // Update UI with project list
    }
};

// Select and load project data
projectsManager.SelectedProject = "MyProject";
projectsManager.SelectedSequence = "ProductionRun";
int[] positions = projectsManager.LoadPositions("MyProject", "Panel_001");
```

**When to Modify:**
- Adding new file formats
- Implementing project templates
- Adding version control integration
- Supporting remote project storage

---

## Manager Interaction Patterns

### State Manager Chain
```
Hardware Device
    ↓ (Updated event)
Device State Manager (e.g., MotorsStateManager)
    ↓ (PropertyChanged)
Aggregate State Manager (MouldStateManager)
    ↓ (PropertyChanged)
UI Components
```

### Control Flow
```
UI Event
    ↓
Control Manager (e.g., ShapeManager)
    ↓
State Manager (MovementControllerStateManager)
    ↓
Hardware Device (MovementController)
```

### Data Flow
```
User Action
    ↓
Data Manager (ProjectsManager)
    ↓
File System (XML)
    ↓
Control Manager (SequenceManager)
    ↓
Shape Execution
```

## Best Practices for Working with Managers

### Adding a New Manager

1. **Create Manager Class**
   ```csharp
   public class MyNewManager : INotifyPropertyChanged
   {
       public event PropertyChangedEventHandler PropertyChanged;
       
       protected virtual void OnPropertyChanged(string propertyName)
       {
           PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
       }
   }
   ```

2. **Initialize in MainForm**
   ```csharp
   // In MainForm.InitializeAsync()
   MyNewManager myNewManager = new MyNewManager(dependencies...);
   ```

3. **Pass to UI**
   ```csharp
   // In MainForm after initialization
   navigationPage = new NavigationPage(..., myNewManager);
   ```

### Implementing State Monitoring

```csharp
// Implement ISystemState
public class MyStateManager : ISystemState, INotifyPropertyChanged
{
    private SystemState state = SystemState.OK;
    
    public SystemState State
    {
        get => state;
        private set
        {
            if (value != state)
            {
                state = value;
                OnPropertyChanged("State");
            }
        }
    }
    
    private void UpdateState()
    {
        // Determine state from hardware/conditions
        if (criticalError) State = SystemState.Error;
        else if (warning) State = SystemState.Warning;
        else State = SystemState.OK;
    }
}
```

### Async Operation Pattern

```csharp
public async Task<bool> ExecuteOperationAsync()
{
    try
    {
        // 1. Validate preconditions
        if (!CanExecute()) return false;
        
        // 2. Update state
        IsExecuting = true;
        
        // 3. Execute async operation
        await hardwareDevice.CommandAsync();
        
        // 4. Update state
        IsExecuting = false;
        OperationComplete = true;
        
        return true;
    }
    catch (Exception ex)
    {
        // Handle error
        IsExecuting = false;
        LastError = ex.Message;
        return false;
    }
}
```

## Testing Managers

Managers are designed to be testable without hardware:

```csharp
// Mock hardware dependencies
var mockController = new Mock<MovementController>();
mockController.Setup(m => m.Status).Returns(MovementControllerStatus.Idle);

// Create manager with mocks
var manager = new MovementControllerStateManager(mockController.Object, ...);

// Test manager logic
await manager.MoveAsync(positions, speeds, excluded);
Assert.Equal(MovementState.Idle, manager.MovementState);
```

## Common Extension Scenarios

### Adding a New Hardware Device
1. Create state manager implementing `ISystemState`
2. Add to `MouldStateManager` aggregation
3. Initialize in `MainForm.InitializeAsync()`
4. Create UI page for device control

### Adding a New Operation
1. Add method to appropriate control manager
2. Implement precondition checking
3. Use async/await for non-blocking execution
4. Raise `PropertyChanged` for status updates

### Adding Persistence
1. Use `ProjectsManager` pattern
2. Implement Load/Save methods
3. Use XML serialization (existing pattern)
4. Handle file I/O errors gracefully
