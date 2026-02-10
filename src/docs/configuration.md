# Configuration

## Overview

AdapaHMI-G2 uses multiple configuration sources to adapt to different hardware setups and user preferences. This document describes all configuration mechanisms.

## Configuration Hierarchy

```
1. Application Settings (Settings.settings)
   ├─ System-wide parameters
   ├─ Hardware addresses and counts
   └─ File paths

2. Device Configuration Files (XML)
   ├─ MovementController parameters
   ├─ Motor parameters
   └─ Temperature sensor configuration

3. Runtime Data (XML)
   ├─ End stop positions
   ├─ Pitch corrections
   └─ Project data

4. User Settings (if applicable)
   └─ UI preferences
```

## Application Settings

### Location
`AdapaHMI/Properties/Settings.settings` (Design time)
`AdapaHMI.exe.config` (Runtime)

### Key Settings

#### Hardware Configuration

```csharp
// Serial port configuration
Settings.Default.ControlBusPortName         // e.g., "COM1"
Settings.Default.ControlBusBaudRate         // e.g., 57600
Settings.Default.MotorBusPortName           // e.g., "COM2"
Settings.Default.MotorBusBaudRate           // e.g., 57600

// Movement controller
Settings.Default.MovementControllerAddress  // 0-255, typically 1
Settings.Default.MotorsCount                // Number of motors (1-2000)
Settings.Default.MotorsStartAddress         // First motor address

// Motor parameters
Settings.Default.ActuatorLead               // Lead screw pitch (mm)
Settings.Default.ActuatorTravel             // Maximum travel (mm)
Settings.Default.MotorStepsPerRevolution    // Microsteps per revolution

// Velocity
Settings.Default.ShapingMinimumVelocityResolution  // Minimum speed step
```

#### Optional Hardware

```csharp
// Temperature sensor module
Settings.Default.TemperatureSensorModuleAvailable  // true/false
Settings.Default.TemperatureSensorModuleConfigurationFilePath

// Laser projector
Settings.Default.LaserProjectorAvailable    // true/false
Settings.Default.LaserProjectorIP           // e.g., "192.168.1.100"
Settings.Default.LaserProjectorFTPUsername  // FTP credentials
Settings.Default.LaserProjectorFTPPassword
```

#### File Paths

```csharp
Settings.Default.MovementControllerConfigurationFilePath
Settings.Default.EndStopPositionsFilePath
Settings.Default.PitchCorrectionFilePath
Settings.Default.ProjectsFolderPath
Settings.Default.LogDirectoryPath
Settings.Default.LogFileSize               // Max log file size (bytes)
Settings.Default.LogSizeLimit              // Total log size limit (bytes)
```

### Accessing Settings

```csharp
// Read
string portName = Settings.Default.ControlBusPortName;
int motorsCount = Settings.Default.MotorsCount;

// Write (for User-scoped settings)
Settings.Default.MyUserSetting = newValue;
Settings.Default.Save();
```

### Setting Scope

- **Application Scope**: Read-only at runtime, set in config file
- **User Scope**: Can be modified and saved per user

### Modifying Settings

**Design Time:**
1. Open `Settings.settings` in Visual Studio
2. Add/modify settings
3. Rebuild application

**Runtime (User scope only):**
1. Modify via Settings.Default
2. Call Settings.Default.Save()

---

## Device Configuration Files

### MovementControllerConfiguration

**Format:** XML

**Location:** Specified in `Settings.Default.MovementControllerConfigurationFilePath`

**Purpose:** Configure movement controller parameters

**Example Structure:**
```xml
<?xml version="1.0" encoding="utf-8"?>
<MovementControllerConfiguration>
  <!-- Number of motors -->
  <MotorsCount>48</MotorsCount>
  
  <!-- Communication timeout (milliseconds) -->
  <Timeout>5000</Timeout>
  
  <!-- Movement parameters -->
  <MaxSpeed>2000</MaxSpeed>
  <Acceleration>1000</Acceleration>
  <Deceleration>1000</Deceleration>
  
  <!-- Homing/calibration -->
  <HomingSpeed>500</HomingSpeed>
  <HomingTimeout>30000</HomingTimeout>
  
  <!-- Additional controller-specific parameters -->
</MovementControllerConfiguration>
```

**Loading:**
```csharp
MovementControllerConfiguration config = 
    MovementControllerConfiguration.Load(
        Settings.Default.MovementControllerConfigurationFilePath
    );

await movementController.ApplyConfigurationAsync(config);
```

**Creating/Editing:**
- Edit XML file directly
- Ensure valid XML structure
- Restart application to apply changes

---

### MotorConfiguration

**Format:** XML

**Location:** Specified per motor (typically in motor config folder)

**Purpose:** Configure individual motor parameters

**Example Structure:**
```xml
<?xml version="1.0" encoding="utf-8"?>
<MotorConfiguration>
  <!-- Bus address -->
  <Address>10</Address>
  
  <!-- Motion parameters -->
  <MaxSpeed>1500</MaxSpeed>
  <Acceleration>800</Acceleration>
  <Deceleration>800</Deceleration>
  
  <!-- Homing -->
  <HomeSpeed>300</HomeSpeed>
  <HomeDirection>Negative</HomeDirection>  <!-- or Positive -->
  
  <!-- Current/torque -->
  <RunCurrent>500</RunCurrent>      <!-- mA -->
  <HoldCurrent>200</HoldCurrent>    <!-- mA -->
  
  <!-- Encoder settings -->
  <EncoderResolution>4096</EncoderResolution>
  <EncoderEnabled>true</EncoderEnabled>
  
  <!-- Limits -->
  <PositionMin>0</PositionMin>
  <PositionMax>100000</PositionMax>
</MotorConfiguration>
```

**Loading:**
```csharp
MotorConfiguration config = MotorConfiguration.Load("motor_10.xml");
await motor.ApplyConfigurationAsync(config);
```

**Typical Usage:**
- One configuration file per motor
- Named by address: `motor_{address}.xml`
- Loaded during initialization

---

### TemperatureSensorModuleConfiguration

**Format:** XML

**Location:** Specified in `Settings.Default.TemperatureSensorModuleConfigurationFilePath`

**Purpose:** Configure temperature monitoring

**Example Structure:**
```xml
<?xml version="1.0" encoding="utf-8"?>
<TemperatureSensorModuleConfiguration>
  <!-- Communication -->
  <PortName>COM4</PortName>
  <Address>1</Address>
  
  <!-- Update frequency (milliseconds) -->
  <UpdatePeriod>1000</UpdatePeriod>
  
  <!-- Sensor channels (comma-separated) -->
  <TemperatureChannels>0,1,2,3,4,5</TemperatureChannels>
  
  <!-- Sensor names (same count as channels) -->
  <TemperatureSensorNames>
    Front Left,Front Right,Back Left,Back Right,Controller,Ambient
  </TemperatureSensorNames>
  
  <!-- Warning thresholds (°C, same count as channels) -->
  <TemperatureWarningOnLevels>60,60,60,60,70,50</TemperatureWarningOnLevels>
  <TemperatureWarningOffLevels>55,55,55,55,65,45</TemperatureWarningOffLevels>
  
  <!-- Error thresholds (°C, same count as channels) -->
  <TemperatureErrorOnLevels>80,80,80,80,90,70</TemperatureErrorOnLevels>
  <TemperatureErrorOffLevels>75,75,75,75,85,65</TemperatureErrorOffLevels>
</TemperatureSensorModuleConfiguration>
```

**Threshold Logic:**
- **WarningOnLevel**: Enters warning state when exceeded
- **WarningOffLevel**: Exits warning state when below (hysteresis)
- **ErrorOnLevel**: Enters error state when exceeded
- **ErrorOffLevel**: Exits error state when below (hysteresis)

**Loading:**
```csharp
TemperatureSensorModuleConfiguration config = 
    TemperatureSensorModuleConfiguration.Load(
        Settings.Default.TemperatureSensorModuleConfigurationFilePath
    );

// Used by TemperatureStateManager
temperatureStateManager = new TemperatureStateManager(
    temperatureSensorModule,
    config
);
```

---

## Runtime Data Files

### EndStopPositionsFile

**Format:** XML

**Location:** Specified in `Settings.Default.EndStopPositionsFilePath`

**Purpose:** Store calibrated end stop positions for each motor

**Structure:**
```xml
<?xml version="1.0" encoding="utf-8"?>
<EndStopPositions>
  <Position>-50000</Position>  <!-- Motor 0 end stop -->
  <Position>-50100</Position>  <!-- Motor 1 end stop -->
  <Position>-49900</Position>  <!-- Motor 2 end stop -->
  <!-- ... one entry per motor ... -->
</EndStopPositions>
```

**Usage:**
```csharp
// Load on startup
endStopPositionsManager.Load();
int[] endStops = endStopPositionsManager.EndStopPositions;

// Save after calibration
endStopPositionsManager.EndStopPositions = calibratedPositions;
endStopPositionsManager.Save();
```

**When Modified:**
- After running calibration routine
- Manually if recalibration needed

---

### PitchCorrectionFile

**Format:** XML

**Location:** Specified in `Settings.Default.PitchCorrectionFilePath`

**Purpose:** Store per-motor position correction offsets

**Structure:**
```xml
<?xml version="1.0" encoding="utf-8"?>
<PitchCorrections>
  <Correction>0</Correction>      <!-- Motor 0 -->
  <Correction>15</Correction>     <!-- Motor 1: +15 offset -->
  <Correction>-10</Correction>    <!-- Motor 2: -10 offset -->
  <!-- ... one entry per motor ... -->
</PitchCorrections>
```

**Usage:**
```csharp
// Load on startup
pitchCorrectionManager.Load();

// Apply corrections to target positions
int[] correctedPositions = 
    pitchCorrectionManager.ApplyCorrection(targetPositions);

// Update and save
pitchCorrectionManager.PitchCorrections = newCorrections;
pitchCorrectionManager.Save();
```

**When Modified:**
- After precision calibration
- When compensating for mechanical variations

---

## Project Data

### Project Structure

```
ProjectsFolderPath/
├── Project1/
│   ├── Panel1.xml                   # Position data
│   ├── Panel1_projection.zlp        # Laser projection file
│   ├── Panel2.xml
│   ├── Panel2_projection.zlp
│   └── Sequences/
│       ├── Sequence1.xml
│       └── Sequence2.xml
│
├── Project2/
│   └── ...
```

### Panel Position File

**Format:** XML (XmlSerializableActuatorPositions)

**Example:**
```xml
<?xml version="1.0" encoding="utf-8"?>
<ActuatorPositions xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" 
                   xmlns:xsd="http://www.w3.org/2001/XMLSchema">
  <Position>1000</Position>
  <Position>1500</Position>
  <Position>2000</Position>
  <Position>2500</Position>
  <!-- ... one per motor ... -->
</ActuatorPositions>
```

**Loading:**
```csharp
int[] positions = projectsManager.LoadPositions("Project1", "Panel1");
```

**Saving:**
```csharp
projectsManager.SavePositions("Project1", "Panel1", positions);
```

### Sequence Definition File

**Format:** XML

**Location:** `{ProjectFolder}/Sequences/{SequenceName}.xml`

**Example:**
```xml
<?xml version="1.0" encoding="utf-8"?>
<Sequence>
  <Name>ProductionRun</Name>
  <Panels>
    <Panel>Panel1</Panel>
    <Panel>Panel2</Panel>
    <Panel>Panel3</Panel>
  </Panels>
</Sequence>
```

**Loading:**
```csharp
SequenceStruct sequence = 
    projectsManager.GetSequence("Project1", "ProductionRun");

// Access panels
string[] panels = sequence.PanelNames;
```

---

## Configuration Workflow

### Initial Setup

1. **Edit Application Settings**
   - Open `app.config` or `Settings.settings`
   - Set COM ports, addresses, motor count
   - Set file paths

2. **Create Device Configuration Files**
   - Create MovementControllerConfiguration.xml
   - Create MotorConfiguration files (one per motor)
   - Create TemperatureSensorModuleConfiguration.xml (if used)

3. **Create Folder Structure**
   ```
   C:\AdapaHMI\
   ├── Config\
   │   ├── MovementController.xml
   │   ├── TemperatureSensor.xml
   │   └── Motors\
   │       ├── motor_10.xml
   │       ├── motor_11.xml
   │       └── ...
   ├── Data\
   │   ├── EndStopPositions.xml
   │   └── PitchCorrection.xml
   ├── Projects\
   │   └── (user projects)
   └── Logs\
       └── (application logs)
   ```

4. **Update File Paths in Settings**
   ```
   MovementControllerConfigurationFilePath: C:\AdapaHMI\Config\MovementController.xml
   EndStopPositionsFilePath: C:\AdapaHMI\Data\EndStopPositions.xml
   PitchCorrectionFilePath: C:\AdapaHMI\Data\PitchCorrection.xml
   ProjectsFolderPath: C:\AdapaHMI\Projects
   LogDirectoryPath: C:\AdapaHMI\Logs
   ```

5. **First Run**
   - Application loads configuration
   - Initializes hardware
   - Ready for calibration

### Calibration Workflow

1. **Run Calibration**
   - User initiates calibration from UI
   - System moves motors to end stops
   - End stop positions recorded

2. **Save Calibration Data**
   ```csharp
   endStopPositionsManager.Save();
   ```

3. **Optional: Pitch Correction**
   - Use measurement tools to verify positions
   - Calculate correction offsets
   - Update and save pitch corrections

### Project Creation Workflow

1. **Create Project Folder**
   ```
   Projects/MyNewProject/
   ```

2. **Define Panels**
   - Move motors to desired positions
   - Save positions with panel name
   ```csharp
   projectsManager.SavePositions("MyNewProject", "Panel_001", currentPositions);
   ```

3. **Add Projection Files** (if using laser)
   - Copy `.zlp` files to project folder
   - Name matching panel: `Panel_001_projection.zlp`

4. **Create Sequences**
   - Define panel order in XML
   - Save to `Sequences/` folder

---

## Configuration Best Practices

### Hardware Configuration

```csharp
// Use consistent units throughout
ActuatorLead: 5.0                    // mm
ActuatorTravel: 100000               // steps (not mm)
MotorStepsPerRevolution: 3200        // microsteps

// Calculate conversion
// 1 mm = MotorStepsPerRevolution / ActuatorLead
// 1 mm = 3200 / 5.0 = 640 steps/mm
```

### File Organization

```
- Use absolute paths in Settings
- Keep configuration files in version control (except user data)
- Document configuration changes
- Back up calibration data before recalibrating
```

### Temperature Thresholds

```
- Use hysteresis (on/off levels) to prevent oscillation
- Set warning thresholds with margin for action
- Set error thresholds to prevent damage
- Example:
  Warning: 60°C on, 55°C off
  Error: 80°C on, 75°C off
```

### Motor Configuration

```
- Start with conservative speeds/accelerations
- Increase gradually based on testing
- Document maximum safe values
- Consider load variations
```

---

## Configuration Troubleshooting

### Application Won't Start

**Check:**
1. COM port names are correct and available
2. Configuration file paths exist
3. XML files are well-formed
4. Settings values are in valid ranges

**Common Issues:**
```
- COM port in use by another application
- Missing configuration files
- Invalid XML syntax
- Motor count mismatch
```

### Motors Not Responding

**Check:**
1. Correct bus address configuration
2. Baud rate matches hardware
3. Motor addresses don't conflict
4. Power supply connected

### Temperature Warnings

**Check:**
1. Channel numbers match physical wiring
2. Thresholds appropriate for system
3. UpdatePeriod not too short (CPU usage)

### Project Not Loading

**Check:**
1. Project folder exists
2. Panel XML files present
3. XML format matches expected structure
4. Motor count matches system configuration

---

## Configuration Reference

### Common Settings Values

| Setting | Typical Value | Notes |
|---------|---------------|-------|
| ControlBusBaudRate | 57600 | Match hardware |
| MotorsCount | 24-96 | System-dependent |
| ActuatorLead | 2.0-10.0 mm | Mechanical |
| MotorStepsPerRevolution | 1600-6400 | Microstepping |
| ShapingMinimumVelocityResolution | 1-10 | Speed granularity |
| UpdatePeriod (Temp) | 1000-5000 ms | Balance responsiveness/CPU |

### File Path Conventions

```
Configuration:  C:\AdapaHMI\Config\*.xml
Runtime Data:   C:\AdapaHMI\Data\*.xml
Projects:       C:\AdapaHMI\Projects\*\*.xml
Logs:           C:\AdapaHMI\Logs\*.xml
```

### XML Encoding

All configuration files use:
```xml
<?xml version="1.0" encoding="utf-8"?>
```

---

## Advanced Configuration

### Custom Settings

To add application-specific settings:

1. **Add to Settings.settings**
2. **Access in code:**
   ```csharp
   var myValue = Settings.Default.MyCustomSetting;
   ```
3. **Use in initialization:**
   ```csharp
   // In MainForm.InitializeAsync()
   customManager.Initialize(Settings.Default.MyCustomSetting);
   ```

### Environment-Specific Configurations

**Development:**
```xml
<setting name="LogDirectoryPath" serializeAs="String">
  <value>C:\Dev\AdapaHMI\Logs</value>
</setting>
```

**Production:**
```xml
<setting name="LogDirectoryPath" serializeAs="String">
  <value>C:\AdapaHMI\Logs</value>
</setting>
```

### Configuration Validation

```csharp
// In MainForm.InitializeAsync()
private void ValidateConfiguration()
{
    if (Settings.Default.MotorsCount < 1 || 
        Settings.Default.MotorsCount > 2000)
    {
        throw new InvalidOperationException("Invalid motor count");
    }
    
    if (!Directory.Exists(Settings.Default.LogDirectoryPath))
    {
        Directory.CreateDirectory(Settings.Default.LogDirectoryPath);
    }
    
    // ... additional validation
}
```

---

## Configuration Backup

### What to Back Up

**Essential:**
- EndStopPositions.xml
- PitchCorrection.xml
- Project files

**Important:**
- Device configuration files
- Application settings (app.config)

**Optional:**
- Log files (for diagnostics)

### Backup Strategy

```powershell
# PowerShell backup script
$backupPath = "C:\Backups\AdapaHMI_$(Get-Date -Format 'yyyy-MM-dd')"
New-Item -ItemType Directory -Path $backupPath

Copy-Item "C:\AdapaHMI\Data\*.xml" -Destination $backupPath
Copy-Item "C:\AdapaHMI\Config\*.xml" -Destination $backupPath -Recurse
Copy-Item "C:\AdapaHMI\Projects" -Destination $backupPath -Recurse
```

---

## Configuration Migration

When moving to new hardware or updating:

1. **Export current configuration**
2. **Modify for new setup**
3. **Test with simulation/limited motors**
4. **Run calibration**
5. **Verify all functions**
6. **Document changes**

## Summary

The configuration system provides flexibility for different hardware setups while maintaining a consistent structure. Key points:

- **Layered**: Application settings → Device config → Runtime data
- **Typed**: XML schemas provide validation
- **Persistent**: Changes saved between runs
- **Hierarchical**: System → Device → Component
- **Validated**: Multiple validation points
- **Documented**: All settings have clear purposes

For extending configuration, see [Development Guide](development-guide.md).
