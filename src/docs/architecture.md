# System Architecture

## Overview

AdapaHMI-G2 follows a **three-tier architecture** with clear separation of concerns:

```
┌─────────────────────────────────────────────────┐
│          UI Layer (Windows Forms)                │
│  Pages, Controls, MainForm                       │
└─────────────────────────────────────────────────┘
                      ↕ Events & Data Binding
┌─────────────────────────────────────────────────┐
│          Manager Layer (Business Logic)          │
│  State Management, Coordination, Rules           │
└─────────────────────────────────────────────────┘
                      ↕ Commands & Status
┌─────────────────────────────────────────────────┐
│      Hardware Layer (Adapa.Mould Library)        │
│  Device Communication, Protocol Handling         │
└─────────────────────────────────────────────────┘
                      ↕ Serial/Network I/O
┌─────────────────────────────────────────────────┐
│            Physical Hardware                     │
│  Motors, Controllers, Sensors, Projector         │
└─────────────────────────────────────────────────┘
```

## Layer Responsibilities

### UI Layer (AdapaHMI/Pages & Controls)

**Responsibilities:**
- Display information to users
- Capture user input
- Bind to manager properties via `INotifyPropertyChanged`
- Handle navigation between pages

**Key Components:**
- `MainForm` - Application shell and manager initialization
- `NavigationPage` - Main navigation hub
- Page classes - Specific functionality screens
- Custom controls - Reusable UI elements

**Design Principle:** UI components should be thin, delegating all logic to managers.

### Manager Layer (AdapaHMI/Managers)

**Responsibilities:**
- Implement business logic
- Manage system state
- Coordinate between hardware devices
- Handle error conditions
- Provide data transformation and validation

**Key Characteristics:**
- Implement `INotifyPropertyChanged` for UI binding
- Use async/await for non-blocking operations
- Aggregate status from hardware layer
- No direct UI dependencies (testable)

**Manager Types:**
1. **State Managers** - Monitor and report device status
2. **Control Managers** - Execute operations and sequences
3. **Data Managers** - Handle persistence and retrieval

### Hardware Layer (Adapa.Mould Library)

**Responsibilities:**
- Abstract hardware communication protocols
- Provide device-specific functionality
- Handle low-level error detection
- Maintain device state synchronization

**Key Characteristics:**
- Background update threads for real-time monitoring
- Protocol-level error handling
- Device-specific command implementations
- Thread-safe operations

## Component Relationships

### Primary Object Graph

```
MainForm
├── NavigationPage (UI Root)
│
├── Hardware Devices
│   ├── MovementController ────┐
│   ├── Motor[] ────────────────┼─── Connected via Serial Bus
│   ├── TemperatureSensorModule │
│   └── LaserProjector ─────────┘── Network Connection
│
├── State Managers
│   ├── MouldStateManager ───────── Aggregates all states
│   ├── MovementControllerStateManager
│   ├── MotorsStateManager
│   ├── LaserProjectorStateManager
│   └── TemperatureStateManager
│
├── Control Managers
│   ├── ShapeManager ────────────── Shaping operations
│   ├── SequenceManager ─────────── Automated sequences
│   ├── PositionsManager ────────── Motor position coordination
│   ├── EndStopPositionsManager ─── Calibration positions
│   └── PitchCorrectionManager ──── Position adjustments
│
└── Data Managers
    └── ProjectsManager ─────────── Project file management
```

### Initialization Flow

```
1. MainForm.Constructor()
   └── Initialize UI components

2. MainForm.MainForm_Load()
   └── MainForm.InitializeAsync()
       ├── Create XmlLogTraceListener
       ├── Initialize Hardware Layer
       │   ├── Open Serial Ports (BusPort)
       │   ├── Create Bus instances
       │   ├── Initialize MovementController
       │   ├── Initialize Motors
       │   ├── Initialize TemperatureSensorModule (if available)
       │   └── Initialize LaserProjector (if available)
       │
       ├── Initialize Managers
       │   ├── PositionsManager
       │   ├── ProjectsManager
       │   ├── MovementControllerStateManager
       │   ├── MotorsStateManager
       │   ├── LaserProjectorStateManager (if available)
       │   ├── TemperatureStateManager (if available)
       │   ├── MouldStateManager (aggregates all state managers)
       │   ├── EndStopPositionsManager
       │   ├── PitchCorrectionManager
       │   ├── ShapeManager
       │   └── SequenceManager
       │
       └── Create NavigationPage (UI)
```

## Communication Patterns

### Event-Driven Updates

The system uses an event-driven architecture for state synchronization:

```
Hardware Device State Changes
         ↓
    (Background Thread)
         ↓
    Device.Updated Event
         ↓
    Manager Property Update
         ↓
    PropertyChanged Event
         ↓
    UI Control Update
    (on UI thread)
```

### Command Flow

User actions flow down through the layers:

```
User Interaction
         ↓
    UI Event Handler
         ↓
    Manager Method Call
         ↓
    Hardware Device Command
         ↓
    Serial/Network Protocol
         ↓
    Physical Hardware
```

## Threading Model

### Thread Types

1. **UI Thread** - Windows Forms message pump
2. **Background Update Threads** - Device state monitoring (one per device)
3. **Async Task Threads** - Command execution and I/O operations

### Thread Safety

- **Hardware Devices**: Internal locking for thread-safe property access
- **Managers**: Property updates marshalled to UI thread when needed
- **Serial Communication**: Synchronized access to bus resources

### Async/Await Pattern

The codebase extensively uses async/await for:
- Device command execution
- File I/O operations
- Network communication
- Initialization sequences

## Error Handling Strategy

### Hierarchical Error Propagation

```
Hardware Layer
    ↓ (Exceptions for protocol errors)
Manager Layer
    ↓ (State transitions: OK → Warning → Error)
UI Layer
    ↓ (Visual feedback and user notifications)
```

### System State Hierarchy

```csharp
public enum SystemState
{
    OK,       // Normal operation
    Warning,  // Non-critical issue
    Error,    // Critical issue requiring attention
    Unknown   // State cannot be determined
}
```

The `MouldStateManager` aggregates states from all subsystems using worst-case logic.

## Configuration Management

Configuration is stored in multiple locations:

1. **Application Settings** (Settings.Default) - System parameters
2. **XML Configuration Files** - Device-specific settings
3. **Project Files** - User data (positions, sequences)

## Design Patterns

### Patterns Used

1. **Manager Pattern** - Encapsulates business logic
2. **Observer Pattern** - `INotifyPropertyChanged` for UI binding
3. **State Pattern** - `ISystemState` hierarchy
4. **Repository Pattern** - `ProjectsManager` for data access
5. **Background Worker Pattern** - `BackgroundUpdatableDevice<T>`

### Dependency Flow

Dependencies flow downward:
- UI depends on Managers
- Managers depend on Hardware Layer
- No upward dependencies (loose coupling)

This allows:
- Unit testing of managers without hardware
- UI replacement without changing business logic
- Hardware layer updates without affecting managers

## Extensibility Points

To extend the system:

1. **New Hardware Device**
   - Inherit from `Device` or `BackgroundUpdatableDevice<T>`
   - Add to Adapa.Mould library
   - Create corresponding StateManager in AdapaHMI

2. **New Manager**
   - Implement `INotifyPropertyChanged`
   - Initialize in `MainForm.InitializeAsync()`
   - Optionally implement `ISystemState` for status monitoring

3. **New UI Page**
   - Inherit from `UserControl`
   - Accept manager references via constructor
   - Add navigation from `NavigationPage`

## Key Architectural Principles

1. **Separation of Concerns** - Each layer has distinct responsibilities
2. **Dependency Inversion** - Depend on abstractions (interfaces)
3. **Single Responsibility** - Each class has one clear purpose
4. **Asynchronous by Design** - Non-blocking I/O operations
5. **Observable State** - UI updates automatically via events
