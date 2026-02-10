# Data Flow

## Overview

This document describes how data flows through the AdapaHMI-G2 system, from hardware devices through managers to the user interface, and back.

## Data Flow Patterns

### 1. Hardware State Updates (Bottom-Up)

This is the primary pattern for real-time monitoring.

```
┌─────────────────────────────────────────────────┐
│  Physical Hardware                               │
│  (Motor moves, temperature changes, etc.)        │
└────────────────┬────────────────────────────────┘
                 │
                 ▼ Serial/Network Communication
┌─────────────────────────────────────────────────┐
│  Device (Adapa.Mould)                           │
│  - Background update thread                      │
│  - Reads hardware state                          │
│  - Updates properties                            │
└────────────────┬────────────────────────────────┘
                 │
                 ▼ Updated Event (async)
┌─────────────────────────────────────────────────┐
│  State Manager (AdapaHMI/Managers)              │
│  - Monitors device properties                    │
│  - Aggregates status                             │
│  - Applies business rules                        │
└────────────────┬────────────────────────────────┘
                 │
                 ▼ PropertyChanged Event
┌─────────────────────────────────────────────────┐
│  UI Controls (AdapaHMI/Pages)                   │
│  - Updates display                               │
│  - Enables/disables controls                     │
│  - Shows notifications                           │
└─────────────────────────────────────────────────┘
```

**Example: Motor Position Update**

```
1. Motor reaches target position
2. Motor device updates Position property (background thread)
3. Motor raises Updated event
4. MotorsStateManager handles event
5. MotorsStateManager updates MotorsPosition property
6. MotorsStateManager raises PropertyChanged event
7. UI page handles event and updates display
```

### 2. User Commands (Top-Down)

User actions flow down through the layers.

```
┌─────────────────────────────────────────────────┐
│  User Action                                     │
│  (Button click, input, etc.)                     │
└────────────────┬────────────────────────────────┘
                 │
                 ▼ Event Handler
┌─────────────────────────────────────────────────┐
│  UI Controls                                     │
│  - Validates input                               │
│  - Calls manager method                          │
└────────────────┬────────────────────────────────┘
                 │
                 ▼ Method Call
┌─────────────────────────────────────────────────┐
│  Control Manager                                 │
│  - Validates preconditions                       │
│  - Coordinates operations                        │
│  - Updates state                                 │
└────────────────┬────────────────────────────────┘
                 │
                 ▼ Command Methods
┌─────────────────────────────────────────────────┐
│  Device                                          │
│  - Formats command                               │
│  - Sends to hardware                             │
│  - Waits for acknowledgement                     │
└────────────────┬────────────────────────────────┘
                 │
                 ▼ Serial/Network Protocol
┌─────────────────────────────────────────────────┐
│  Physical Hardware                               │
│  (Executes command)                              │
└─────────────────────────────────────────────────┘
```

**Example: User Initiates Shape**

```
1. User clicks "Shape" button
2. UI validates (button enabled check)
3. UI calls shapeManager.ShapeAsync()
4. ShapeManager validates preconditions (CanShape)
5. ShapeManager calls movementControllerStateManager.MoveAsync()
6. MovementControllerStateManager calls movementController.MoveAsync()
7. MovementController sends packets over Bus
8. Hardware executes movement
9. Status updates flow back up (see pattern 1)
```

### 3. Configuration Loading (File → Memory)

Application startup and configuration changes.

```
┌─────────────────────────────────────────────────┐
│  Configuration Files                             │
│  (XML, Settings.settings)                        │
└────────────────┬────────────────────────────────┘
                 │
                 ▼ File I/O
┌─────────────────────────────────────────────────┐
│  Configuration Objects                           │
│  (MovementControllerConfiguration, etc.)         │
└────────────────┬────────────────────────────────┘
                 │
                 ▼ Initialization
┌─────────────────────────────────────────────────┐
│  Devices & Managers                              │
│  (Apply configuration)                           │
└────────────────┬────────────────────────────────┘
                 │
                 ▼ Commands
┌─────────────────────────────────────────────────┐
│  Hardware                                        │
│  (Configured and ready)                          │
└─────────────────────────────────────────────────┘
```

### 4. Project Data (File ↔ Manager ↔ Execution)

User project management and execution.

```
┌─────────────────────────────────────────────────┐
│  Project Files                                   │
│  (Panel positions, sequences)                    │
└────────────────┬────────────────────────────────┘
                 │
                 ▼ ProjectsManager.LoadPositions()
┌─────────────────────────────────────────────────┐
│  ProjectsManager                                 │
│  (In-memory project data)                        │
└────────────────┬────────────────────────────────┘
                 │
                 ▼ Data passed to control managers
┌─────────────────────────────────────────────────┐
│  SequenceManager / ShapeManager                  │
│  (Uses project data for operations)              │
└────────────────┬────────────────────────────────┘
                 │
                 ▼ Execution
┌─────────────────────────────────────────────────┐
│  Hardware Devices                                │
│  (Motors move to positions)                      │
└─────────────────────────────────────────────────┘
```

## Detailed Flow Examples

### Complete Shaping Operation

```
USER ACTION: Clicks "Shape" button on UI

1. UI Layer (Button_Click event handler)
   └─ Disables button
   └─ Calls: await shapeManager.ShapeAsync()

2. ShapeManager.ShapeAsync()
   ├─ Checks: CanShape property
   │  ├─ motorsStateManager.State == OK?
   │  ├─ movementControllerStateManager.MovementState == Idle?
   │  └─ ShapePositions != null?
   │
   ├─ Sets: IsShaping = true (triggers PropertyChanged)
   │
   ├─ Calculates: speeds for each motor
   │
   ├─ Calls: await movementControllerStateManager.MoveAsync(
   │            ShapePositions, speeds, excludedMotors)
   │
   └─ Waits for completion

3. MovementControllerStateManager.MoveAsync()
   ├─ Validates: motor count matches
   ├─ Validates: no motors in error state
   │
   ├─ Sets: MovementState = StartingMovement
   │  └─ Raises PropertyChanged → UI updates
   │
   ├─ Sends commands to MovementController:
   │  ├─ await movementController.SetTargetPositionsAsync(positions)
   │  ├─ await movementController.SetSpeedsAsync(speeds)
   │  ├─ await movementController.SetExcludedMotorsAsync(excluded)
   │  └─ await movementController.MoveAsync()
   │
   ├─ Sets: MovementState = Moving
   │  └─ Raises PropertyChanged → UI updates
   │
   ├─ Polls: movementController.Status
   │  └─ Waits until Status == Idle
   │
   ├─ Checks for errors:
   │  ├─ MovementController.Warnings
   │  └─ Individual Motor.Status and Motor.Warnings
   │
   ├─ Sets: MovementState = StoppingMovement
   │
   └─ Returns: MovementError (None if successful)

4. MovementController Device
   ├─ SetTargetPositionsAsync():
   │  └─ Sends packet: [Address, CMD_SET_TARGETS, position_data]
   │     └─ Waits for ACK
   │
   ├─ SetSpeedsAsync():
   │  └─ Sends packet: [Address, CMD_SET_SPEEDS, speed_data]
   │     └─ Waits for ACK
   │
   ├─ SetExcludedMotorsAsync():
   │  └─ Sends packet: [Address, CMD_SET_EXCLUDED, flag_data]
   │     └─ Waits for ACK
   │
   └─ MoveAsync():
      └─ Sends packet: [Address, CMD_MOVE, empty]
         └─ Waits for ACK
         
   Background Thread continuously:
   └─ Reads Status property
      └─ Updates Status property
         └─ Raises Updated event

5. Bus.SendPacketAsync()
   ├─ Waits for minimum idle time
   ├─ Formats Frame with CRC
   ├─ Sends bytes via BusPort
   ├─ Waits for reply Frame
   ├─ Validates CRC
   └─ Returns ReplyPacket

6. HARDWARE EXECUTES
   └─ Motors move to target positions
   └─ Controller status updates

7. Background Updates (in parallel)
   MovementController.UpdateAsync() (background thread):
   ├─ Reads status from hardware
   ├─ Updates Status property
   └─ Raises Updated event
      └─ MovementControllerStateManager handles event
         └─ Updates MovementState
            └─ Raises PropertyChanged
               └─ UI updates movement indicator

   Motor.UpdateAsync() (for each motor, background thread):
   ├─ Reads position, encoder, status, warnings
   ├─ Updates properties
   └─ Raises Updated event
      └─ MotorsStateManager handles event
         └─ Aggregates motor states
            └─ Raises PropertyChanged
               └─ UI updates motor display

8. Movement Completion Detection
   MovementControllerStateManager polling loop:
   ├─ Checks: movementController.Status == Idle
   └─ When true:
      ├─ Validates final state (no errors)
      ├─ Sets: MovementState = Idle
      └─ Returns: MovementError.None

9. ShapeManager completion
   ├─ Receives: MovementError.None
   ├─ Sets: IsShaping = false
   ├─ Sets: IsAtShape = true
   ├─ Raises PropertyChanged events
   └─ Returns: true (success)

10. UI Completion
    ├─ Button_Click async method completes
    ├─ Re-enables button
    └─ Displays success status
```

### Temperature Warning Flow

```
TRIGGER: Temperature rises above warning threshold

1. Physical Sensor
   └─ Temperature increases

2. TemperatureSensorModule.GetTemperaturesAsync()
   └─ TemperatureStateManager polls periodically
      └─ await temperatureSensorModule.GetTemperaturesAsync(channels)

3. TemperatureStateManager.UpdateTemperatures()
   ├─ Compares readings to thresholds:
   │  ├─ Current: 62°C
   │  ├─ WarningOnLevel: 60°C
   │  ├─ Previous State: OK
   │  └─ New State: Warning
   │
   ├─ Sets: TemperatureStates[i] = SystemState.Warning
   ├─ Sets: State = SystemState.Warning (aggregated)
   └─ Raises PropertyChanged("State")

4. MouldStateManager.OnPropertyChanged()
   ├─ Handles: temperatureStateManager.PropertyChanged
   ├─ Re-evaluates: aggregate state
   ├─ Sets: State = SystemState.Warning (worst case)
   └─ Raises PropertyChanged("State")

5. UI (Multiple listeners)
   ├─ System Status Page:
   │  └─ Displays warning indicator
   │  └─ Shows temperature value in yellow/orange
   │
   ├─ Navigation Page:
   │  └─ Updates system status indicator
   │
   └─ Main Form:
      └─ Updates title bar or status bar

6. Optional: Automated Response
   └─ Custom recovery manager could:
      ├─ Reduce motor speeds (less heat)
      ├─ Trigger cooling system
      └─ Pause operations if needed
```

### Project Selection and Loading

```
USER ACTION: Selects project from dropdown

1. UI (Dropdown selection changed)
   └─ Sets: projectsManager.SelectedProject = "Project1"

2. ProjectsManager.SelectedProject setter
   ├─ Updates backing field
   ├─ Scans project directory for panels
   ├─ Updates: Panels property (string array)
   ├─ Raises: PropertyChanged("SelectedProject")
   └─ Raises: PropertyChanged("Panels")

3. UI Updates (multiple subscribers)
   ├─ Panel list box:
   │  └─ Populates with available panels
   │
   └─ Sequence list box:
      └─ Populates with available sequences

USER ACTION: Selects sequence "Sequence1"

4. UI (Sequence selection changed)
   └─ Sets: projectsManager.SelectedSequence = "Sequence1"

5. ProjectsManager.SelectedSequence setter
   ├─ Loads sequence definition file
   ├─ Parses XML
   ├─ Creates SequenceStruct
   └─ Raises: PropertyChanged("SelectedSequence")

6. SequenceManager.PropertyChanged handler
   ├─ Loads sequence from ProjectsManager:
   │  └─ panelSequence = projectsManager.GetSequence(...)
   │
   ├─ Sets: PanelCount = panelSequence.PanelNames.Length
   ├─ Sets: PanelProjections = array of projection files
   └─ Raises: PropertyChanged("PanelCount")

7. UI Updates
   └─ Displays sequence info (panel count, etc.)

USER ACTION: Clicks "Start Sequence"

8. UI → SequenceManager
   └─ Sets: sequenceManager.PanelName = panelSequence.PanelNames[0]

9. SequenceManager.PanelName setter
   ├─ Sets backing field
   ├─ Calls: getPanelPositions()
   │  └─ Loads: positions = projectsManager.LoadPositions(project, panel)
   │
   ├─ Calls: SetPanelPositions()
   │  └─ Sets: shapeManager.ShapePositions = positions
   │
   └─ Raises: PropertyChanged("PanelName")

10. Ready for Shaping
    └─ shapeManager.CanShape is now true
    └─ User can execute shape
```

## State Synchronization

### Multi-Level State Aggregation

```
Motor[0]          Motor[1]          Motor[N]
  State: OK        State: Warning    State: OK
        ↓                ↓               ↓
        └────────────────┴───────────────┘
                        ↓
              MotorsStateManager
              State: Warning (worst case)
                        ↓
        ┌───────────────┴───────────────┬─────────────────────┐
        ↓                               ↓                     ↓
MovementController          LaserProjector          TemperatureSensor
StateManager                StateManager            StateManager
State: OK                   State: OK               State: OK
        └───────────────────┴─────────────────────────────────┘
                                    ↓
                            MouldStateManager
                            State: Warning (worst case)
                                    ↓
                                   UI
                            (Shows warning indicator)
```

### Property Change Cascading

```
CHANGE: motor.Position = 1000 (device background thread)

motor.Position property setter:
└─ Raises: motor.Updated event

PositionsManager.Motor_Updated handler:
├─ Reads all motor positions
├─ Updates: Positions property
└─ Raises: PropertyChanged("Positions")

ShapeManager.PositionsManager_PropertyChanged:
├─ Compares Positions to ShapePositions
├─ Updates: IsAtShape property
└─ Raises: PropertyChanged("IsAtShape")

UI.ShapeManager_PropertyChanged:
└─ Updates button state: btnHome.Enabled = !shapeManager.IsAtShape
```

## Data Persistence

### Saving Project Data

```
USER ACTION: Saves current positions

1. UI
   └─ Calls: projectsManager.SavePositions(project, panel, positions)

2. ProjectsManager.SavePositions()
   ├─ Creates: XmlSerializableActuatorPositions object
   ├─ Sets: positions array
   ├─ Serializes to XML
   └─ Writes to file: {ProjectFolder}/{PanelName}.xml

3. File System
   └─ File created/updated

FILE FORMAT EXAMPLE:
<?xml version="1.0"?>
<ActuatorPositions>
  <Position>1000</Position>
  <Position>1500</Position>
  <Position>2000</Position>
  ...
</ActuatorPositions>
```

### Loading Configuration on Startup

```
STARTUP: MainForm.InitializeAsync()

1. Settings.Default (app.config / Settings.settings)
   ├─ Loaded automatically by .NET
   └─ Available via Settings.Default.PropertyName

2. Device Configuration Files
   ├─ MovementControllerConfiguration.Load(path)
   ├─ MotorConfiguration.Load(path)
   └─ TemperatureSensorModuleConfiguration.Load(path)
   
3. Apply to Devices
   ├─ await movementController.ApplyConfigurationAsync(config)
   └─ await motor.ApplyConfigurationAsync(config)

4. Managers Initialize
   └─ Use configured devices

5. UI Ready
   └─ Display application
```

## Threading and Synchronization

### Thread Boundaries

```
BACKGROUND THREAD (Device Update)
    ↓
    device.Position = newValue
    ↓
    device.Updated event raised
    ↓
THREAD POOL THREAD (Event Handler)
    ↓
    manager.PropertyChanged event raised
    ↓
UI THREAD (Marshalled)
    ↓
    UI controls updated
```

### Cross-Thread Communication

```csharp
// Device update (background thread)
protected override async Task UpdateAsync()
{
    // Read from hardware
    int newPosition = await ReadPositionFromHardware();
    
    // Update property (thread-safe)
    await SetPosition(newPosition);
    
    // Raise event (on thread pool)
    await OnUpdated();
}

// Manager handler (thread pool thread)
private async Task Device_Updated(object sender, EventArgs e)
{
    // Process on current thread (OK for managers)
    UpdateState();
    
    // Raise PropertyChanged (no marshalling needed yet)
    OnPropertyChanged("State");
}

// UI handler (may be thread pool thread)
private void Manager_PropertyChanged(object sender, PropertyChangedEventArgs e)
{
    // Marshal to UI thread if needed
    if (InvokeRequired)
    {
        Invoke(new Action(() => Manager_PropertyChanged(sender, e)));
        return;
    }
    
    // Now on UI thread - safe to update controls
    label.Text = manager.State.ToString();
}
```

## Performance Characteristics

### Update Frequencies

| Component | Update Rate | Trigger |
|-----------|-------------|---------|
| Motor.Position | ~50-500ms | Background thread |
| Motor.EncoderPosition | On change >3 | Background thread |
| MovementController.Status | ~50-500ms | Background thread |
| Temperature | 1000ms (configurable) | Periodic poll |
| UI Refresh | As needed | PropertyChanged events |

### Latency Examples

**User Command to Hardware Response:**
- UI Event → Manager → Device → Hardware: ~10-50ms

**Hardware State to UI Display:**
- Hardware → Device → Manager → UI: ~50-500ms (next update cycle)

**Critical Path (Emergency Stop):**
- Button Click → Stop Command → Hardware: <50ms

## Data Validation

### Validation Points

```
USER INPUT
    ↓ (UI validation)
    Basic format checking
    ↓
MANAGER
    ↓ (Business logic validation)
    Preconditions, ranges, state checks
    ↓
DEVICE
    ↓ (Protocol validation)
    Command format, parameter ranges
    ↓
HARDWARE
    ↓ (Execution validation)
    Physical limits, sensor checks
    ↓ (Error reporting)
    Status updates flow back up
```

### Example: Position Command Validation

```csharp
// 1. UI validation
if (textBox.Text == "" || !int.TryParse(textBox.Text, out int position))
{
    MessageBox.Show("Invalid position");
    return;
}

// 2. Manager validation
if (position < 0 || position > Settings.Default.ActuatorTravel)
{
    // Out of range
    return;
}

if (motorsStateManager.State != SystemState.OK)
{
    // System not ready
    return;
}

// 3. Device validation
if (!Motor.PositionRange.Contains(position))
{
    throw new ArgumentOutOfRangeException(nameof(position));
}

// 4. Hardware validation
// Device firmware checks physical limits and rejects if needed
```

## Summary

The AdapaHMI-G2 data flow follows these principles:

1. **Layered Architecture** - Clear separation between UI, business logic, and hardware
2. **Event-Driven** - State changes propagate via events
3. **Asynchronous** - Non-blocking I/O operations
4. **Hierarchical State** - Aggregation from device level to system level
5. **Bidirectional** - Commands flow down, status flows up
6. **Validated** - Multiple validation points throughout the stack
7. **Thread-Safe** - Proper synchronization at thread boundaries

Understanding these patterns helps when:
- Adding new features
- Debugging issues
- Optimizing performance
- Maintaining the codebase
