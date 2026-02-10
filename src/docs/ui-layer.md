# UI Layer

## Overview

The UI layer of AdapaHMI-G2 is built using **Windows Forms** and provides the human-machine interface for controlling the adaptive mould system. The UI is designed for touch-screen operation in an industrial environment.

**Location:** `AdapaHMI/Pages` and `AdapaHMI/Controls`

## Architecture

```
MainForm (Application Shell)
    └── NavigationPage (Root UI)
        ├── SystemStatusPage
        │   ├── GeneralPage
        │   ├── MotorsPage
        │   ├── LaserProjectorPage
        │   └── TemperaturePage
        │
        ├── ProjectsPage
        │   ├── PanelSelectPage
        │   ├── PanelPage
        │   └── SequencePanelPage
        │
        ├── LaserProjectorPage
        ├── PowerPage
        └── InitializationPage
```

## Key Principles

### 1. Thin UI Layer
- UI components contain minimal logic
- Delegate operations to managers
- Focus on presentation and user interaction

### 2. Data Binding via Events
```csharp
// Subscribe to manager property changes
manager.PropertyChanged += (s, e) => {
    if (e.PropertyName == "IsReady")
        UpdateUI();
};
```

### 3. Thread-Safe Updates
```csharp
private void UpdateUI()
{
    if (InvokeRequired)
    {
        Invoke(new Action(UpdateUI));
        return;
    }
    // Update controls on UI thread
}
```

### 4. Touch-Optimized
- Large buttons and controls
- Clear visual feedback
- Minimal text input
- Custom on-screen keyboards

---

## Core Components

### MainForm

**Purpose:** Application shell and initialization.

**Location:** `AdapaHMI/MainForm.cs`

**Responsibilities:**
- Creates and initializes all managers
- Initializes hardware devices
- Creates NavigationPage
- Handles application-level events

**Lifecycle:**
```
Constructor → InitializeComponent
    ↓
Load Event → InitializeAsync()
    ↓
Initialize Hardware → Initialize Managers
    ↓
Create NavigationPage → Application Ready
```

**Key Methods:**
```csharp
private async Task<bool> InitializeAsync()
// Initializes all hardware and managers

public void DisableForm() / EnableForm()
// Modal dialog support

private void ShowErrorMessage(string message)
// Display error popup
```

---

### NavigationPage

**Purpose:** Main navigation hub and page container.

**Location:** `AdapaHMI/Pages/NavigationPage.cs`

**Responsibilities:**
- Navigation between major sections
- Displays system status indicators
- Hosts child pages
- Provides back navigation

**Layout:**
```
┌─────────────────────────────────────────────┐
│  [Logo]  System Status: OK  [Navigation]    │
├─────────────────────────────────────────────┤
│                                             │
│                                             │
│            Active Page Content              │
│                                             │
│                                             │
├─────────────────────────────────────────────┤
│  [System] [Projects] [Laser] [Power] [Exit] │
└─────────────────────────────────────────────┘
```

**Navigation Pattern:**
```csharp
private void ShowPage(UserControl page)
{
    // Clear current page
    contentPanel.Controls.Clear();
    
    // Add new page
    page.Dock = DockStyle.Fill;
    contentPanel.Controls.Add(page);
}
```

---

## System Status Pages

### SystemStatusPage

**Purpose:** Overview of all subsystems.

**Displays:**
- Movement controller status
- Motor status summary
- Temperature status
- Laser projector status
- System state indicator

**Navigation to Detail Pages:**
- General → GeneralPage
- Motors → MotorsPage
- Temperature → TemperaturePage
- Laser → LaserProjectorPage

### GeneralPage

**Purpose:** Movement controller detailed status.

**Displays:**
- Movement state (Idle, Moving, Calibrating, etc.)
- Current positions
- Target positions
- Warnings and errors

**Actions:**
- View detailed diagnostics
- Clear warnings (if applicable)

### MotorsPage

**Purpose:** Individual motor status monitoring.

**Displays:**
```
Motor # | Status   | Position | Encoder | Warnings
--------|----------|----------|---------|----------
0       | Enabled  | 10000    | 10003   | None
1       | Enabled  | 15000    | 14998   | None
2       | Error    | 5000     | 4950    | Stall
...
```

**Features:**
- Scrollable list of all motors
- Color-coded status (green/yellow/red)
- Filters (show only errors/warnings)
- Individual motor selection for details

### TemperaturePage

**Purpose:** Temperature monitoring display.

**Displays:**
```
Sensor Name     | Temperature | Status
----------------|-------------|--------
Front Left      | 45.2°C      | OK
Front Right     | 48.7°C      | OK
Controller      | 72.3°C      | Warning
Ambient         | 23.1°C      | OK
```

**Features:**
- Real-time temperature updates
- Visual indicators for thresholds
- Historical trend (if implemented)

### LaserProjectorPage (Status)

**Purpose:** Laser projector connectivity and status.

**Displays:**
- Connection status
- Power state
- Calibration accuracy
- Last projection file

---

## Project Management Pages

### ProjectsPage

**Purpose:** Project selection and management.

**Layout:**
```
┌─────────────────────────────────┐
│  Projects:                      │
│  ┌─────────────────────────┐   │
│  │ Project1                │   │
│  │ Project2                │   │
│  │ Project3 [Selected]     │   │
│  └─────────────────────────┘   │
│                                 │
│  Panels:                        │
│  ┌─────────────────────────┐   │
│  │ Panel_001               │   │
│  │ Panel_002               │   │
│  │ Panel_003               │   │
│  └─────────────────────────┘   │
│                                 │
│  [Open Panel] [New Panel]       │
└─────────────────────────────────┘
```

**Actions:**
- Select project
- Select panel
- Open panel editor
- Create new panel

### PanelSelectPage

**Purpose:** Select panel within project.

**Features:**
- List of available panels
- Preview (if available)
- Open for editing
- Delete panel

### PanelPage

**Purpose:** Edit/execute individual panel shape.

**Layout:**
```
┌───────────────────────────────────────────┐
│  Panel: Panel_001                         │
│  Project: MyProject                       │
├───────────────────────────────────────────┤
│  Motor Positions:                         │
│  ┌─────────────────────────────────────┐ │
│  │ Motor 0:  10000  [+] [-]            │ │
│  │ Motor 1:  15000  [+] [-]            │ │
│  │ Motor 2:  20000  [+] [-]            │ │
│  │ ...                                 │ │
│  └─────────────────────────────────────┘ │
│                                           │
│  [ Load Current ] [ Save ]                │
│  [ Shape ] [ Home ]                       │
└───────────────────────────────────────────┘
```

**Actions:**
- View/edit motor positions
- Load current positions from hardware
- Save positions to file
- Execute shape
- Return to home

### SequencePanelPage

**Purpose:** Execute automated sequence.

**Layout:**
```
┌───────────────────────────────────────────┐
│  Sequence: ProductionRun                  │
│  Panel: 5 / 20                            │
├───────────────────────────────────────────┤
│  Current Panel: Panel_005                 │
│                                           │
│  Progress: ████████░░░░░░░░░░  40%      │
│                                           │
│  Status: Shaping...                       │
│                                           │
│  [ Start/Resume ] [ Pause ] [ Stop ]      │
│  [ Next Panel ] [ Previous Panel ]        │
└───────────────────────────────────────────┘
```

**Features:**
- Sequence progress display
- Current panel indicator
- Start/pause/stop controls
- Manual panel navigation
- Automatic projection file loading

---

## Operation Pages

### LaserProjectorPage (Control)

**Purpose:** Laser projector operation.

**Layout:**
```
┌───────────────────────────────────────────┐
│  Laser Projector Control                  │
├───────────────────────────────────────────┤
│  Status: Connected                        │
│  Power: On                                │
│  Calibration: 0.5mm                       │
│                                           │
│  Projection File:                         │
│  [ Panel_001_projection.zlp ]  [Browse]  │
│                                           │
│  [ Upload File ]                          │
│  [ Enable Projection ]                    │
│  [ Disable Projection ]                   │
│  [ Calibrate ]                            │
└───────────────────────────────────────────┘
```

**Actions:**
- Upload projection files
- Enable/disable projection
- Trigger calibration
- Monitor status

### PowerPage

**Purpose:** System power and shutdown.

**Layout:**
```
┌───────────────────────────────────────────┐
│  Power Management                         │
├───────────────────────────────────────────┤
│  System Status: OK                        │
│                                           │
│  ⚠ Warning: Shutting down will stop      │
│     all operations and require            │
│     recalibration on restart.             │
│                                           │
│  [ Shutdown System ]                      │
│  [ Restart Application ]                  │
│  [ Emergency Stop ]                       │
│  [ Cancel ]                               │
└───────────────────────────────────────────┘
```

**Actions:**
- Graceful shutdown
- Emergency stop
- Application restart

### InitializationPage

**Purpose:** Display startup progress.

**Layout:**
```
┌───────────────────────────────────────────┐
│             AdapaHMI                      │
│             [Logo]                        │
│                                           │
│  Initializing...                          │
│  Status: Loading motor configurations    │
│                                           │
│  █████████████░░░░░░░  65%               │
│                                           │
└───────────────────────────────────────────┘
```

**Features:**
- Progress bar
- Status text updates
- Non-interactive during initialization

---

## Custom Controls

### TouchNumericKeypad

**Purpose:** On-screen numeric input for touch screens.

**Location:** `AdapaHMI/Controls/TouchNumericKeypad.cs`

**Features:**
- Large buttons
- Numeric input only
- Decimal point support
- Backspace/clear
- OK/Cancel buttons

**Usage:**
```csharp
TouchNumericKeypad keypad = new TouchNumericKeypad();
if (keypad.ShowDialog() == DialogResult.OK)
{
    int value = keypad.Value;
}
```

### TouchMessageBox

**Purpose:** Touch-optimized message box.

**Location:** `AdapaHMI/Controls/TouchMessageBox.cs`

**Features:**
- Large, clear text
- Large buttons
- Icon support (info, warning, error)
- OK, Yes/No, OK/Cancel button sets

**Usage:**
```csharp
TouchMessageBox.Show("Operation Complete", "Success!");

DialogResult result = TouchMessageBox.Show(
    "Confirm Action",
    "Are you sure?",
    MessageBoxButtons.YesNo
);
```

### MovementPopup

**Purpose:** Manual motor movement controls.

**Features:**
- Jog controls (up/down)
- Speed selection
- Position display
- Apply/Cancel

### MessagePopup

**Purpose:** Non-modal status messages.

**Features:**
- Auto-dismiss after timeout
- Semi-transparent overlay
- Non-blocking

### ShapeSettingsBox

**Purpose:** Configure shaping parameters.

**Features:**
- Speed settings
- Excluded motors selection
- Save/load presets

### TitleLabel

**Purpose:** Consistent page titles.

**Features:**
- Large, bold text
- Consistent styling
- Optional subtitle

### TemperatureDisplayItem

**Purpose:** Individual temperature sensor display.

**Features:**
- Sensor name
- Current temperature
- Status indicator (color)
- Min/max display

### ProjectorResultsControl

**Purpose:** Display laser projector calibration results.

**Features:**
- Accuracy display
- Status indicator
- Result details

### MenuListBox

**Purpose:** Touch-optimized list box.

**Features:**
- Large items
- Single selection
- Scrollable
- Visual selection feedback

### TouchListBox

**Purpose:** General-purpose touch list box.

**Features:**
- Similar to MenuListBox
- Customizable item rendering

---

## UI Design Patterns

### Page Lifecycle

```csharp
public partial class MyPage : UserControl
{
    private MyManager manager;
    
    // 1. Constructor - Receive dependencies
    public MyPage(MyManager manager)
    {
        InitializeComponent();
        this.manager = manager;
    }
    
    // 2. Load - Setup bindings
    private void MyPage_Load(object sender, EventArgs e)
    {
        SetupBindings();
        UpdateUI();
    }
    
    // 3. Bindings - Subscribe to changes
    private void SetupBindings()
    {
        manager.PropertyChanged += Manager_PropertyChanged;
    }
    
    // 4. Handler - React to changes
    private void Manager_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == "Status")
            UpdateStatus();
    }
    
    // 5. Update - Refresh UI (thread-safe)
    private void UpdateStatus()
    {
        if (InvokeRequired)
        {
            Invoke(new Action(UpdateStatus));
            return;
        }
        labelStatus.Text = manager.Status.ToString();
    }
    
    // 6. Dispose - Cleanup
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            manager.PropertyChanged -= Manager_PropertyChanged;
            components?.Dispose();
        }
        base.Dispose(disposing);
    }
}
```

### Async Button Click

```csharp
private async void ButtonExecute_Click(object sender, EventArgs e)
{
    // 1. Disable UI
    buttonExecute.Enabled = false;
    progressBar.Visible = true;
    
    try
    {
        // 2. Execute async operation
        bool success = await manager.ExecuteAsync();
        
        // 3. Handle result
        if (success)
        {
            TouchMessageBox.Show("Success", "Operation completed");
        }
        else
        {
            TouchMessageBox.Show("Error", "Operation failed");
        }
    }
    catch (Exception ex)
    {
        TouchMessageBox.Show("Error", $"Exception: {ex.Message}");
    }
    finally
    {
        // 4. Re-enable UI
        buttonExecute.Enabled = true;
        progressBar.Visible = false;
    }
}
```

### Property-Based Button State

```csharp
private void Manager_PropertyChanged(object sender, PropertyChangedEventArgs e)
{
    if (e.PropertyName == "CanExecute")
    {
        UpdateButtonState();
    }
}

private void UpdateButtonState()
{
    if (InvokeRequired)
    {
        Invoke(new Action(UpdateButtonState));
        return;
    }
    
    buttonExecute.Enabled = manager.CanExecute;
    buttonExecute.BackColor = manager.CanExecute 
        ? Color.Green 
        : Color.Gray;
}
```

### Error Display

```csharp
private void DisplayError(string title, string message)
{
    if (InvokeRequired)
    {
        Invoke(new Action(() => DisplayError(title, message)));
        return;
    }
    
    DisableForm();
    TouchMessageBox.Show(title, message, MessageBoxIcon.Error);
    EnableForm();
}
```

---

## UI Styling

### Color Scheme

```csharp
// Status colors
Color OK = Color.Green;
Color Warning = Color.Orange;
Color Error = Color.Red;
Color Unknown = Color.Gray;

// Background
Color Background = Color.FromArgb(240, 240, 240);
Color Panel = Color.White;

// Text
Color TextPrimary = Color.Black;
Color TextSecondary = Color.FromArgb(100, 100, 100);
```

### Font Sizes

```csharp
// Touch-optimized sizes
Font TitleFont = new Font("Arial", 20, FontStyle.Bold);
Font ButtonFont = new Font("Arial", 14, FontStyle.Regular);
Font LabelFont = new Font("Arial", 12, FontStyle.Regular);
Font StatusFont = new Font("Arial", 10, FontStyle.Regular);
```

### Control Sizes

```csharp
// Minimum touch target: 44x44 pixels
Size MinimumButtonSize = new Size(100, 50);
Size LargeButtonSize = new Size(150, 60);
Size KeypadButtonSize = new Size(80, 80);
```

---

## Accessibility

### Touch Optimization
- Buttons: Minimum 50px height
- Spacing: 10px between interactive elements
- Visual feedback: Color change on press

### Visual Feedback
- Button press: Background color change
- Operation in progress: Progress indicators
- Success/failure: Color-coded messages

### Error Prevention
- Disable buttons when operation invalid
- Confirmation for destructive actions
- Clear state indicators

---

## Performance Considerations

### UI Updates

```csharp
// Throttle rapid updates
private DateTime lastUpdate = DateTime.MinValue;
private const int UPDATE_THROTTLE_MS = 100;

private void Manager_PropertyChanged(object sender, PropertyChangedEventArgs e)
{
    if ((DateTime.Now - lastUpdate).TotalMilliseconds < UPDATE_THROTTLE_MS)
        return;
    
    lastUpdate = DateTime.Now;
    UpdateUI();
}
```

### Background Operations

```csharp
// Keep UI responsive during operations
private async void ButtonLongOperation_Click(object sender, EventArgs e)
{
    await Task.Run(async () =>
    {
        // Long-running work on background thread
        await manager.LongOperationAsync();
    });
    
    // Update UI on completion
    UpdateUI();
}
```

---

## Best Practices

### DO:
✓ Use async/await for all long operations
✓ Check InvokeRequired before updating UI
✓ Unsubscribe from events in Dispose
✓ Disable controls during operations
✓ Provide clear visual feedback
✓ Use custom controls for consistency

### DON'T:
✗ Block UI thread with .Result or .Wait()
✗ Update UI from background threads
✗ Forget to re-enable controls after operations
✗ Ignore exceptions in async methods
✗ Use small touch targets
✗ Provide unclear error messages

---

## Adding a New UI Page

**Step-by-Step:**

1. **Create UserControl**
   ```
   Right-click Pages folder → Add → User Control
   Name: MyNewPage.cs
   ```

2. **Design Layout**
   - Drag controls from toolbox
   - Set anchoring/docking
   - Configure properties

3. **Add Constructor**
   ```csharp
   public MyNewPage(MyManager manager)
   {
       InitializeComponent();
       this.manager = manager;
   }
   ```

4. **Setup Bindings**
   ```csharp
   private void MyNewPage_Load(object sender, EventArgs e)
   {
       manager.PropertyChanged += Manager_PropertyChanged;
       UpdateUI();
   }
   ```

5. **Implement Handlers**
   ```csharp
   private void ButtonAction_Click(object sender, EventArgs e)
   {
       // Handle user action
   }
   ```

6. **Add Navigation**
   ```csharp
   // In NavigationPage or parent
   MyNewPage page = new MyNewPage(manager);
   ShowPage(page);
   ```

---

## Debugging UI Issues

### Common Issues

**UI Not Updating:**
- Check PropertyChanged event subscription
- Verify InvokeRequired logic
- Check for exceptions in event handlers

**Controls Disabled:**
- Verify enable logic
- Check manager state properties
- Ensure finally blocks re-enable controls

**Exceptions on Close:**
- Unsubscribe from events in Dispose
- Check for null references

### Debugging Tools

```csharp
// Add debug output
private void Manager_PropertyChanged(object sender, PropertyChangedEventArgs e)
{
    Debug.WriteLine($"Property changed: {e.PropertyName}");
    // ...
}

// Check thread
private void UpdateUI()
{
    Debug.WriteLine($"Thread: {Thread.CurrentThread.ManagedThreadId}");
    // ...
}
```

---

## Summary

The UI layer provides:
- **Touch-optimized** interface for industrial use
- **Event-driven** updates from managers
- **Thread-safe** UI updates
- **Custom controls** for consistency
- **Clear visual feedback** for operations
- **Error handling** and prevention

Key principles:
- Thin UI layer
- Manager-based logic
- Async operations
- Thread-safe updates
- Touch-friendly design

For extending the UI, see [Development Guide](development-guide.md).
