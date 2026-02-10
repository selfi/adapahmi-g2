# Development Guide

## Getting Started

This guide helps you extend and modify the AdapaHMI-G2 codebase effectively.

## Prerequisites

- **Visual Studio 2017 or later**
- **.NET Framework 4.8 SDK**
- **.NET Framework 4.5.1 SDK** (for Adapa.Mould library)
- **Understanding of:**
  - C# async/await patterns
  - Windows Forms
  - Serial communication basics
  - Observer pattern (INotifyPropertyChanged)

## Development Environment Setup

1. **Clone Repository**
   ```bash
   git clone https://github.com/selfi/adapahmi-g2
   cd adapahmi-g2
   git submodule update --init --recursive
   ```

2. **Open Solution**
   - Open `AdapaHMI.sln` in Visual Studio

3. **Build**
   - Build → Build Solution (Ctrl+Shift+B)

4. **Configuration**
   - Update `app.config` or `Settings.settings` for your hardware

## Project Structure

```
AdapaHMI/                    # Main application
├── Managers/                # Business logic (START HERE)
├── Pages/                   # UI pages
├── Controls/                # Custom controls
├── MainForm.cs              # Application entry
├── Program.cs               # Main()
└── Settings.settings        # Configuration

ext/adapalib/src/
├── Adapa/                   # Utilities
└── Adapa.Mould/             # Hardware layer (READ-ONLY unless extending hardware)

zlaser_library/              # Third-party SDK
```

## Common Development Tasks

### 1. Adding a New Manager

**When:** You need new business logic or state management.

**Steps:**

1. **Create Manager Class**
   ```csharp
   // File: AdapaHMI/Managers/MyNewManager.cs
   using System.ComponentModel;
   
   namespace AdapaHMI.Managers
   {
       public class MyNewManager : INotifyPropertyChanged
       {
           // Dependencies
           private SomeOtherManager otherManager;
           
           // Constructor
           public MyNewManager(SomeOtherManager otherManager)
           {
               this.otherManager = otherManager;
               
               // Subscribe to dependencies
               otherManager.PropertyChanged += OtherManager_PropertyChanged;
           }
           
           // Properties with change notification
           private bool isReady;
           public bool IsReady
           {
               get { return isReady; }
               private set
               {
                   if (value != isReady)
                   {
                       isReady = value;
                       OnPropertyChanged("IsReady");
                   }
               }
           }
           
           // Methods
           public async Task DoSomethingAsync()
           {
               // Implementation
               IsReady = false;
               await Task.Delay(1000); // Simulate work
               IsReady = true;
           }
           
           // Event handlers
           private void OtherManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
           {
               if (e.PropertyName == "SomeProperty")
               {
                   // React to changes
               }
           }
           
           // INotifyPropertyChanged implementation
           public event PropertyChangedEventHandler PropertyChanged;
           
           protected virtual void OnPropertyChanged(string propertyName)
           {
               PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
           }
       }
   }
   ```

2. **Initialize in MainForm**
   ```csharp
   // In MainForm.InitializeAsync(), after creating dependencies
   MyNewManager myNewManager = new MyNewManager(otherManager);
   ```

3. **Pass to UI**
   ```csharp
   // In MainForm after all managers created
   navigationPage = new NavigationPage(..., myNewManager);
   ```

4. **Use in UI**
   ```csharp
   // In Page constructor
   public MyPage(MyNewManager myNewManager)
   {
       InitializeComponent();
       this.myNewManager = myNewManager;
       
       // Bind to properties
       myNewManager.PropertyChanged += MyNewManager_PropertyChanged;
   }
   ```

### 2. Adding a New UI Page

**When:** You need a new screen for user interaction.

**Steps:**

1. **Create UserControl**
   ```
   Right-click AdapaHMI/Pages → Add → User Control
   Name: MyNewPage.cs
   ```

2. **Design UI**
   - Use the Forms Designer
   - Follow existing UI patterns (see other pages)

3. **Add Constructor with Dependencies**
   ```csharp
   public partial class MyNewPage : UserControl
   {
       private MyNewManager myNewManager;
       
       public MyNewPage(MyNewManager myNewManager)
       {
           InitializeComponent();
           this.myNewManager = myNewManager;
           
           // Setup data binding
           SetupBindings();
       }
       
       private void SetupBindings()
       {
           myNewManager.PropertyChanged += (s, e) =>
           {
               if (e.PropertyName == "IsReady")
               {
                   UpdateUI();
               }
           };
       }
       
       private void UpdateUI()
       {
           if (InvokeRequired)
           {
               Invoke(new Action(UpdateUI));
               return;
           }
           
           // Update controls
           buttonExecute.Enabled = myNewManager.IsReady;
       }
   }
   ```

4. **Add Navigation**
   ```csharp
   // In NavigationPage or parent page
   private void ButtonMyNewPage_Click(object sender, EventArgs e)
   {
       MyNewPage page = new MyNewPage(myNewManager);
       // Add to Controls or show as dialog
       ShowPage(page);
   }
   ```

### 3. Adding a New Device Type

**When:** You need to support new hardware.

**Steps:**

1. **Create Device Class in Adapa.Mould**
   ```csharp
   // File: ext/adapalib/src/Adapa.Mould/MyNewDevice.cs
   using Adapa.Mould.Serial;
   
   namespace Adapa.Mould
   {
       public class MyNewDevice : BackgroundUpdatableDevice<MyNewDevice>
       {
           // Command constants
           private const byte CMD_READ_STATUS = 0x10;
           private const byte CMD_EXECUTE = 0x20;
           
           // Constructor
           public MyNewDevice(Bus bus, byte address)
               : base(bus, address)
           {
           }
           
           // Properties
           public MyDeviceStatus Status
           {
               get { return status; }
           }
           private async Task SetStatus(MyDeviceStatus value)
           {
               if (value != status)
               {
                   status = value;
                   await OnPropertyChanged("Status");
               }
           }
           private MyDeviceStatus status;
           
           // Commands
           public async Task ExecuteCommandAsync()
           {
               ReplyPacket reply = await Bus.SendPacketAsync(
                   Address,
                   CMD_EXECUTE,
                   new byte[0]
               );
               
               if (!reply.IsAcknowledgement)
               {
                   throw new CommandInvalidException();
               }
           }
           
           // Update loop (runs in background)
           protected override async Task UpdateAsync()
           {
               // Read status from device
               ReplyPacket reply = await Bus.SendPacketAsync(
                   Address,
                   CMD_READ_STATUS,
                   new byte[0]
               );
               
               // Parse and update properties
               await SetStatus(ParseStatus(reply.Data));
               
               // Raise Updated event
               await OnUpdated();
           }
           
           private MyDeviceStatus ParseStatus(byte[] data)
           {
               // Parse device-specific data
               return (MyDeviceStatus)data[0];
           }
       }
       
       public enum MyDeviceStatus
       {
           Idle,
           Busy,
           Error
       }
   }
   ```

2. **Create State Manager**
   ```csharp
   // File: AdapaHMI/Managers/MyDeviceStateManager.cs
   public class MyDeviceStateManager : ISystemState, INotifyPropertyChanged
   {
       private MyNewDevice device;
       
       public MyDeviceStateManager(MyNewDevice device)
       {
           this.device = device;
           device.Updated += Device_Updated;
       }
       
       public SystemState State
       {
           get { return state; }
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
       
       private async Task Device_Updated(object sender, EventArgs e)
       {
           // Update state based on device status
           if (device.Status == MyDeviceStatus.Error)
           {
               State = SystemState.Error;
           }
           else
           {
               State = SystemState.OK;
           }
       }
       
       // INotifyPropertyChanged
       public event PropertyChangedEventHandler PropertyChanged;
       protected virtual void OnPropertyChanged(string propertyName)
       {
           PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
       }
   }
   ```

3. **Initialize in MainForm**
   ```csharp
   // In MainForm.InitializeAsync()
   MyNewDevice myDevice = new MyNewDevice(bus, deviceAddress);
   await myDevice.StartUpdatingAsync();
   
   MyDeviceStateManager myDeviceStateManager = new MyDeviceStateManager(myDevice);
   
   // Add to MouldStateManager aggregation
   // (Requires modifying MouldStateManager constructor)
   ```

4. **Add to MouldStateManager**
   ```csharp
   // In MouldStateManager constructor
   public MouldStateManager(
       MovementControllerStateManager movementControllerStateManager,
       MotorsStateManager motorsStateManager,
       LaserProjectorStateManager laserProjectorStateManager,
       TemperatureStateManager temperatureStateManager,
       MyDeviceStateManager myDeviceStateManager)  // Add parameter
   {
       // ...existing code...
       
       if (myDeviceStateManager != null)
       {
           systemStates.Add(myDeviceStateManager);
       }
       
       // ...rest of constructor...
   }
   ```

### 4. Adding Configuration Settings

**When:** You need user-configurable parameters.

**Steps:**

1. **Add to Settings.settings**
   - Open `AdapaHMI/Properties/Settings.settings` in designer
   - Add new setting with name, type, scope, and default value

2. **Access in Code**
   ```csharp
   // Read
   int myValue = Settings.Default.MyNewSetting;
   
   // Write (if scope is User)
   Settings.Default.MyNewSetting = newValue;
   Settings.Default.Save();
   ```

3. **Use in Configuration**
   ```csharp
   // In InitializeAsync()
   myDevice.SetParameter(Settings.Default.MyNewSetting);
   ```

### 5. Adding a Shaping Sequence Step

**When:** You need custom automation in sequences.

**Steps:**

1. **Modify SequenceManager**
   ```csharp
   // Add new sequence step method
   public async Task<bool> ExecuteCustomStepAsync()
   {
       // 1. Validate preconditions
       if (!shapeManager.CanShape)
           return false;
       
       // 2. Execute step
       bool success = await shapeManager.ShapeAsync();
       
       // 3. Optional: Wait or perform additional actions
       await Task.Delay(TimeSpan.FromSeconds(2));
       
       // 4. Update state
       OnPropertyChanged("CurrentStep");
       
       return success;
   }
   ```

2. **Update Sequence Data Structure**
   ```csharp
   // If needed, extend SequenceStruct
   public struct SequenceStruct
   {
       public string SequenceName { get; }
       public string[] PanelNames { get; }
       public CustomStepData[] CustomSteps { get; }  // Add custom data
   }
   ```

3. **Update UI**
   - Add UI controls for step configuration
   - Update sequence execution page

### 6. Implementing Error Recovery

**When:** You need automatic recovery from errors.

**Pattern:**

```csharp
public class MyRecoveryManager : INotifyPropertyChanged
{
    private MouldStateManager mouldStateManager;
    private int recoveryAttempts = 0;
    private const int MAX_RECOVERY_ATTEMPTS = 3;
    
    public MyRecoveryManager(MouldStateManager mouldStateManager)
    {
        this.mouldStateManager = mouldStateManager;
        mouldStateManager.PropertyChanged += MouldStateManager_PropertyChanged;
    }
    
    private async void MouldStateManager_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == "State")
        {
            if (mouldStateManager.State == SystemState.Error)
            {
                await AttemptRecoveryAsync();
            }
            else if (mouldStateManager.State == SystemState.OK)
            {
                recoveryAttempts = 0; // Reset on success
            }
        }
    }
    
    private async Task AttemptRecoveryAsync()
    {
        if (recoveryAttempts >= MAX_RECOVERY_ATTEMPTS)
        {
            // Give up, notify user
            return;
        }
        
        recoveryAttempts++;
        
        // Attempt recovery steps
        try
        {
            // 1. Stop current operations
            await movementControllerStateManager.StopAsync();
            
            // 2. Wait
            await Task.Delay(TimeSpan.FromSeconds(1));
            
            // 3. Reinitialize
            // ...
            
            // 4. Check if recovered
            if (mouldStateManager.State == SystemState.OK)
            {
                // Recovery successful
            }
        }
        catch (Exception ex)
        {
            // Recovery failed
        }
    }
}
```

## Coding Standards

### Naming Conventions

```csharp
// Classes: PascalCase
public class ShapeManager { }

// Methods: PascalCase
public async Task MoveAsync() { }

// Properties: PascalCase
public bool IsReady { get; set; }

// Private fields: camelCase
private bool isReady;

// Constants: UPPER_CASE or PascalCase
private const int MAX_MOTORS = 2000;

// Events: PascalCase
public event PropertyChangedEventHandler PropertyChanged;
```

### Async Patterns

```csharp
// Always suffix async methods with "Async"
public async Task DoSomethingAsync()
{
    await Task.Delay(100);
}

// Use ConfigureAwait(false) in library code
await Task.Delay(100).ConfigureAwait(false);

// Don't use async void except for event handlers
private async void Button_Click(object sender, EventArgs e)
{
    await DoSomethingAsync();
}
```

### Error Handling

```csharp
// Catch specific exceptions
try
{
    await device.CommandAsync();
}
catch (TransmissionTimeoutException)
{
    // Handle specific error
}
catch (Exception ex)
{
    // Log and handle unexpected errors
    TraceSource.TraceEvent(TraceEventType.Error, 0, $"Unexpected error: {ex}");
}
```

### UI Thread Marshalling

```csharp
// Always check InvokeRequired
private void UpdateUI()
{
    if (InvokeRequired)
    {
        Invoke(new Action(UpdateUI));
        return;
    }
    
    // Update UI controls
    label.Text = "Updated";
}
```

### Property Change Notification

```csharp
// Always check for change before notifying
public bool IsReady
{
    get { return isReady; }
    set
    {
        if (value != isReady)  // Check for change
        {
            isReady = value;
            OnPropertyChanged("IsReady");  // Notify
        }
    }
}
```

## Testing

### Manual Testing

1. **Build in Debug mode**
2. **Configure for test hardware** (or simulator)
3. **Run and monitor trace logs**
   - Logs written to: `Settings.Default.LogDirectoryPath`
   - Format: XML

### Debugging Tips

```csharp
// Enable verbose tracing
TraceSource.Switch.Level = SourceLevels.All;

// Add temporary trace statements
TraceSource.TraceEvent(TraceEventType.Information, 0, $"Value: {value}");

// Use conditional breakpoints
// Right-click breakpoint → Condition → value > 100
```

### Testing Without Hardware

```csharp
// Use simulation mode
#if SIMULATION
    // Mock hardware behavior
    motor = new SimulatedMotor();
#else
    // Real hardware
    motor = new Motor(bus, address);
#endif
```

## Performance Considerations

### Background Updates

```csharp
// Adjust update frequency based on needs
Motor.ProcessingDelay = TimeSpan.FromMilliseconds(50);  // Faster updates
Motor.ProcessingDelay = TimeSpan.FromMilliseconds(500); // Slower updates

// Stop updates when not needed
await motor.StopUpdatingAsync();
```

### UI Responsiveness

```csharp
// Use async for long operations
private async void Button_Click(object sender, EventArgs e)
{
    // Disable button
    button.Enabled = false;
    
    // Execute long operation
    await LongOperationAsync();
    
    // Re-enable button
    button.Enabled = true;
}

// Use Application.DoEvents() sparingly (only in initialization)
Application.DoEvents();  // OK during startup
```

### Memory Management

```csharp
// Unsubscribe from events
manager.PropertyChanged -= Handler;

// Dispose devices
motor.Dispose();
bus.Dispose();
busPort.Dispose();
```

## Common Pitfalls

### 1. Deadlocks

**Problem:** Blocking on async code from UI thread.

```csharp
// WRONG
var result = SomeAsyncMethod().Result;  // Can deadlock

// CORRECT
var result = await SomeAsyncMethod();
```

### 2. Forgetting UI Thread

**Problem:** Updating UI from background thread.

```csharp
// WRONG
device.Updated += (s, e) => {
    label.Text = device.Status.ToString();  // May throw
};

// CORRECT
device.Updated += (s, e) => {
    if (InvokeRequired)
        Invoke(new Action(() => label.Text = device.Status.ToString()));
    else
        label.Text = device.Status.ToString();
};
```

### 3. Not Checking PropertyChanged Name

**Problem:** Handling all property changes the same.

```csharp
// WRONG
manager.PropertyChanged += (s, e) => {
    UpdateUI();  // Called for every property
};

// CORRECT
manager.PropertyChanged += (s, e) => {
    if (e.PropertyName == "IsReady")
        UpdateUI();  // Only when IsReady changes
};
```

### 4. Ignoring Exceptions

```csharp
// WRONG
try {
    await device.CommandAsync();
} catch { }  // Silently ignored

// CORRECT
try {
    await device.CommandAsync();
} catch (Exception ex) {
    TraceSource.TraceEvent(TraceEventType.Error, 0, $"Command failed: {ex}");
    // Handle appropriately
}
```

## Documentation

### Code Comments

```csharp
/// <summary>
/// Executes a shaping operation to the specified positions.
/// </summary>
/// <param name="positions">Target positions for each motor.</param>
/// <returns>True if successful, false otherwise.</returns>
public async Task<bool> ShapeAsync(int[] positions)
{
    // Validate input
    if (positions == null || positions.Length != motorsCount)
        return false;
    
    // Execute movement
    var result = await movementController.MoveAsync(positions);
    
    return result == MovementError.None;
}
```

### Updating Documentation

When making significant changes:
1. Update relevant markdown files in `docs/`
2. Add examples if introducing new patterns
3. Document breaking changes

## Git Workflow

```bash
# Create feature branch
git checkout -b feature/my-new-feature

# Make changes and commit
git add .
git commit -m "Add new feature"

# Push to remote
git push origin feature/my-new-feature

# Create pull request on GitHub
```

## Build Configuration

### Debug vs Release

- **Debug:** Full symbols, no optimization, detailed tracing
- **Release:** Optimized, minimal tracing

### Build Configurations

```
Debug - Development and testing
Release - Production deployment
```

## Deployment

1. **Build in Release mode**
2. **Copy output folder:**
   - `AdapaHMI/bin/Release/`
3. **Include configuration files:**
   - `*.xml` configuration files
   - `Settings.settings` or `app.config`
4. **Test on target hardware**

## Getting Help

### Internal Resources
- **Architecture:** `docs/architecture.md`
- **Managers:** `docs/managers.md`
- **Hardware Layer:** `docs/hardware-layer.md`

### Code Navigation
- Use F12 (Go to Definition) extensively
- Use Ctrl+, (Navigate To) for quick file/symbol search
- Review existing similar code before implementing new features

### Debugging Serial Communication
1. Enable verbose tracing
2. Use serial port monitor tool
3. Verify baud rate and protocol settings
4. Check CRC calculations

## Quick Reference

### Manager Checklist
- [ ] Implements `INotifyPropertyChanged`
- [ ] Properties check for changes before notifying
- [ ] Uses async/await for long operations
- [ ] Initialized in `MainForm.InitializeAsync()`
- [ ] No direct UI dependencies

### Device Checklist
- [ ] Inherits from `Device` or `BackgroundUpdatableDevice<T>`
- [ ] Implements command methods
- [ ] Handles exceptions appropriately
- [ ] Properties use thread-safe updates
- [ ] Raises `Updated` event

### UI Page Checklist
- [ ] Inherits from `UserControl`
- [ ] Accepts managers via constructor
- [ ] Subscribes to `PropertyChanged` events
- [ ] Uses `InvokeRequired` for UI updates
- [ ] Unsubscribes from events on disposal

### Async Method Checklist
- [ ] Name ends with "Async"
- [ ] Returns `Task` or `Task<T>`
- [ ] Uses `await` keyword
- [ ] Handles exceptions
- [ ] Doesn't use `.Result` or `.Wait()`
