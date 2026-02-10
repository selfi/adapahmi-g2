# Hardware Layer (Adapa.Mould)

## Overview

The **Adapa.Mould** library provides hardware abstraction for the adaptive mould system. It handles low-level device communication, protocol implementation, and real-time state monitoring.

**Location:** `ext/adapalib/src/Adapa.Mould/`

**Target Framework:** .NET Framework 4.8

## Architecture

```
Application Layer (AdapaHMI)
         ↕
Device Classes (Motor, MovementController, etc.)
         ↕
Protocol Layer (Bus, BusPort, Packet, Frame)
         ↕
Physical Communication (Serial Ports, Network)
```

## Core Components

### Base Classes

#### Device

**Purpose:** Abstract base class for all hardware devices.

**Location:** `Adapa.Mould/Device.cs`

**Key Features:**
- Property change notification
- Trace logging support
- Common device interface

**Usage:** Inherit when creating non-updating devices (e.g., `LaserProjector`).

#### BackgroundUpdatableDevice<T>

**Purpose:** Base class for devices that require continuous state monitoring.

**Key Features:**
- Background update thread
- Automatic property synchronization
- Configurable update intervals
- Async property change events

**Pattern:**
```csharp
public class Motor : BackgroundUpdatableDevice<Motor>
{
    protected override async Task UpdateAsync()
    {
        // Read device state
        // Update properties
        // Raise Updated event
    }
}
```

**Update Cycle:**
```
1. Delay (deviceProcessingDelay)
2. Call UpdateAsync()
3. Raise Updated event
4. Repeat
```

**Usage:** Inherit when creating devices that need real-time monitoring.

---

## Serial Communication (AdapaBus Protocol)

### BusPort

**Purpose:** Low-level serial port wrapper with custom framing.

**Location:** `Adapa.Mould/Serial/BusPort.cs`

**Responsibilities:**
- Opens/closes serial ports
- Configures baud rate, parity, stop bits
- Provides buffered read/write operations
- Handles port-level errors

**Configuration:**
```csharp
BusPort port = new BusPort(
    portName: "COM3",
    baudRate: BaudRate.Baud_57600,
    dataBits: 8,
    parity: Parity.None,
    stopBits: StopBits.One
);
port.Open();
```

### Bus

**Purpose:** Implements AdapaBus protocol for packet-based communication.

**Location:** `Adapa.Mould/Serial/Bus.cs`

**Protocol Features:**
- Multi-drop addressing (0-255)
- CRC16 error detection
- Automatic idle time management
- Collision avoidance

**Key Methods:**
```csharp
public async Task<ReplyPacket> SendPacketAsync(Packet packet)
public async Task<ReplyPacket> SendPacketAsync(
    byte address,
    byte command,
    byte[] data
)
```

**Protocol Timing:**
```
[Idle Time] [Packet] [Processing] [Reply] [Idle Time]
     ↑         ↑          ↑          ↑         ↑
  20+ bits   Data    Device waits  Response  20+ bits
```

### Frame Structure

**Location:** `Adapa.Mould/Serial/Frame.cs`

**Frame Format:**
```
[SOF] [Address] [Command] [Data Length] [Data...] [CRC16 Low] [CRC16 High] [EOF]
  1      1         1           1          0-240        1           1         1
```

**Special Characters:**
- SOF (Start of Frame): 0x02
- EOF (End of Frame): 0x03

### Packet

**Purpose:** Higher-level abstraction for commands.

**Location:** `Adapa.Mould/Serial/Packet.cs`

**Structure:**
```csharp
public class Packet
{
    public byte Address { get; }
    public byte Command { get; }
    public byte[] Data { get; }
}
```

### ReplyPacket

**Purpose:** Encapsulates device replies.

**Location:** `Adapa.Mould/Serial/ReplyPacket.cs`

**Structure:**
```csharp
public class ReplyPacket
{
    public byte Address { get; }
    public byte Command { get; }
    public byte[] Data { get; }
    public bool IsAcknowledgement { get; }  // Command accepted
}
```

---

## Device Classes

### MovementController

**Purpose:** Orchestrates coordinated motor movements.

**Location:** `Adapa.Mould/MovementController.cs`

**Key Properties:**
```csharp
public MovementControllerStatus Status { get; }
public MovementControllerWarnings Warnings { get; }
public int MotorsCount { get; }
public int[] Positions { get; }
public int[] TargetPositions { get; }
```

**Status Enumeration:**
```csharp
public enum MovementControllerStatus
{
    Idle,
    WaitingForMovement,
    Moving,
    EmergencyStopButtonPressed,
    // ...
}
```

**Key Commands:**
```csharp
// Movement control
public async Task MoveAsync(
    int[] targetPositions,
    int[] speeds,
    bool[] excludedMotors
)
public async Task StopAsync()
public async Task CalibrateAsync()

// Position reading
public async Task<int[]> GetPositionsAsync()
public async Task<int[]> GetTargetPositionsAsync()

// Configuration
public async Task SetMotorsCountAsync(int count)
```

**Movement Process:**
```
1. Set target positions
2. Set speeds for each motor
3. Set excluded motor flags (if any)
4. Issue movement command
5. Wait for status to become Idle
6. Read final positions
```

**Configuration Loading:**
```csharp
MovementControllerConfiguration config = 
    MovementControllerConfiguration.Load("config.xml");

await movementController.ApplyConfigurationAsync(config);
```

### Motor

**Purpose:** Individual stepper motor control and monitoring.

**Location:** `Adapa.Mould/Motor.cs`

**Key Properties:**
```csharp
public int Position { get; }           // Target position
public int EncoderPosition { get; }    // Actual encoder reading
public MotorStatus Status { get; }
public MotorWarnings Warnings { get; }
public int Address { get; }            // Bus address
```

**Status Enumeration:**
```csharp
public enum MotorStatus
{
    Disabled,
    Enabled,
    Homing,
    EncoderHoming,
    Moving,
    Stalled,
    // ...
}
```

**Warnings:**
```csharp
[Flags]
public enum MotorWarnings
{
    None = 0,
    EncoderError = 1 << 0,
    OverTemperature = 1 << 1,
    PositionError = 1 << 2,
    // ...
}
```

**Key Commands:**
```csharp
// Motion control
public async Task EnableAsync()
public async Task DisableAsync()
public async Task SetPositionAsync(int position)
public async Task SetSpeedAsync(int speed)
public async Task MoveAsync()
public async Task HomeAsync()  // Find end stop

// Position management
public async Task<int> GetPositionAsync()
public async Task<int> GetEncoderPositionAsync()
public async Task SetEncoderPositionAsync(int position)
```

**Configuration:**
```csharp
MotorConfiguration config = MotorConfiguration.Load("motor.xml");
await motor.ApplyConfigurationAsync(config);
```

**Update Behavior:**
- Background thread continuously reads:
  - Status
  - Position
  - Encoder position (if changed by > `MinimumEncoderPositionChange`)
  - Warnings

### TemperatureSensorModule

**Purpose:** Multi-channel temperature monitoring.

**Location:** `Adapa.Mould/TemperatureSensorModule.cs`

**Key Properties:**
```csharp
public int Address { get; }
public TemperatureSensorModuleStatus Status { get; }
```

**Key Commands:**
```csharp
public async Task<float> GetTemperatureAsync(int channel)
public async Task<float[]> GetTemperaturesAsync(int[] channels)
```

**Channel Range:** Typically 0-15 (device-dependent)

**Temperature Precision:** Device-dependent (typically 0.1°C)

**Serial Port:**
Uses `TemperatureSensorModulePort` (specialized serial port handler).

### LaserProjector

**Purpose:** Z-LASER projector control via network.

**Location:** `Adapa.Mould/LaserProjector.cs`

**Communication:**
- **Telnet (Port 23):** Commands
- **FTP:** File uploads

**Key Methods:**
```csharp
public void EnableProjection()         // Turn laser on
public void DisableProjection()        // Turn laser off
public void CalibrateProjector()       // Trigger calibration
public async Task SendProjectionFileAsync(string filePath)  // Upload pattern
```

**Telnet Commands:**
- `ZN;` - Enable projection
- `ZF;` - Disable projection
- `ZD;` - Calibrate

**Projection File Format:** `.zlp` (Z-LASER proprietary)

**Configuration:**
```csharp
LaserProjector projector = new LaserProjector(
    projectorIP: IPAddress.Parse("192.168.1.100"),
    ftpUserName: "admin",
    ftpPassword: "password",
    connectionTimeout: TimeSpan.FromSeconds(5),
    socketLingerTime: TimeSpan.FromSeconds(1)
);
```

---

## Exception Handling

### Protocol Exceptions

All located in `Adapa.Mould/Serial/`:

#### TransmissionTimeoutException
- Thrown when packet send times out
- Indicates bus communication failure

#### ReceptionTimeoutException
- Thrown when reply not received within timeout
- Device may be unresponsive or disconnected

#### ReceivedDataInvalidException
- Thrown when CRC check fails
- Indicates data corruption on bus

#### CommandUnavailableException
- Thrown when device doesn't support command
- Check firmware version compatibility

#### CommandInvalidException
- Thrown when command parameters are invalid
- Verify command data format

#### CommandDataInvalidException
- Thrown when device rejects command data
- Check parameter ranges and device state

### Exception Handling Pattern

```csharp
try
{
    ReplyPacket reply = await bus.SendPacketAsync(packet);
    if (!reply.IsAcknowledgement)
    {
        // Command rejected
    }
}
catch (TransmissionTimeoutException)
{
    // Bus communication failed
}
catch (ReceptionTimeoutException)
{
    // Device not responding
}
catch (ReceivedDataInvalidException)
{
    // Data corruption
}
catch (CommandUnavailableException)
{
    // Command not supported
}
```

---

## Configuration Files

### MovementControllerConfiguration

**Format:** XML

**Key Settings:**
```xml
<MovementControllerConfiguration>
    <MotorsCount>48</MotorsCount>
    <Timeout>5000</Timeout>  <!-- milliseconds -->
    <!-- Additional parameters -->
</MovementControllerConfiguration>
```

**Loading:**
```csharp
var config = MovementControllerConfiguration.Load("path/to/config.xml");
```

### MotorConfiguration

**Format:** XML

**Key Settings:**
```xml
<MotorConfiguration>
    <Address>10</Address>
    <MaxSpeed>1000</MaxSpeed>
    <Acceleration>500</Acceleration>
    <HomeSpeed>200</HomeSpeed>
    <!-- Additional parameters -->
</MotorConfiguration>
```

### TemperatureSensorModuleConfiguration

**Format:** XML (AdapaHMI side)

**Key Settings:**
```xml
<TemperatureSensorModuleConfiguration>
    <PortName>COM4</PortName>
    <Address>1</Address>
    <UpdatePeriod>1000</UpdatePeriod>
    <TemperatureChannels>0,1,2,3</TemperatureChannels>
    <TemperatureSensorNames>Sensor1,Sensor2,...</TemperatureSensorNames>
    <TemperatureWarningOnLevels>60,60,...</TemperatureWarningOnLevels>
    <TemperatureWarningOffLevels>55,55,...</TemperatureWarningOffLevels>
    <TemperatureErrorOnLevels>80,80,...</TemperatureErrorOnLevels>
    <TemperatureErrorOffLevels>75,75,...</TemperatureErrorOffLevels>
</TemperatureSensorModuleConfiguration>
```

---

## Threading Model

### Background Update Thread

Each `BackgroundUpdatableDevice<T>` has its own update thread:

```
Background Thread Loop:
1. Sleep(deviceProcessingDelay)
2. Lock device
3. Call UpdateAsync()
4. Update properties
5. Unlock device
6. Raise Updated event (on thread pool)
7. Repeat
```

### Thread Safety

- **Device properties:** Thread-safe (internal locking)
- **Bus operations:** Synchronized (one operation at a time)
- **Serial port access:** Thread-safe via `BusPort`

### Synchronization Context

Device updates raise events on thread pool threads. UI code must marshal to UI thread:

```csharp
motor.Updated += async (sender, e) =>
{
    // This runs on thread pool thread
    
    if (control.InvokeRequired)
    {
        control.Invoke(new Action(() => {
            // Update UI on UI thread
        }));
    }
};
```

---

## Diagnostic Features

### Tracing

All device classes support diagnostic tracing:

```csharp
Device.TraceSource.Switch.Level = SourceLevels.All;
Device.TraceSource.Listeners.Add(traceListener);
```

**Trace Events:**
- Command transmission
- Reply reception
- Property changes
- Errors and warnings

### Common Trace Patterns

```csharp
TraceSource.TraceEvent(
    TraceEventType.Information,
    0,
    "Motor {0}: Position = {1}",
    motor.Address,
    motor.Position
);
```

---

## Programming Firmware

### ProgrammableDevice

**Purpose:** Base class for devices that support firmware updates.

**Location:** `Adapa.Mould/ProgrammableDevice.cs`

**Key Methods:**
```csharp
public async Task ProgramAsync(IntelHexDocument hexDocument)
```

**Firmware Format:** Intel HEX

### IntelHexDocument

**Location:** `Adapa.Mould/IntelHex/IntelHexDocument.cs`

**Purpose:** Parses and represents Intel HEX files.

**Usage:**
```csharp
IntelHexDocument hex = IntelHexDocument.Load("firmware.hex");
await programmableDevice.ProgramAsync(hex);
```

---

## Best Practices

### Device Initialization

```csharp
// 1. Open communication
busPort.Open();
bus = new Bus(busPort);

// 2. Create device
motor = new Motor(bus, address);

// 3. Load and apply configuration
var config = MotorConfiguration.Load("config.xml");
await motor.ApplyConfigurationAsync(config);

// 4. Start background updates
await motor.StartUpdatingAsync();

// 5. Subscribe to updates
motor.Updated += Motor_Updated;
```

### Device Cleanup

```csharp
// 1. Unsubscribe from events
motor.Updated -= Motor_Updated;

// 2. Stop background updates
await motor.StopUpdatingAsync();

// 3. Dispose device
motor.Dispose();

// 4. Close communication
bus.Dispose();
busPort.Dispose();
```

### Command Execution

```csharp
// Always check device state before commanding
if (motor.Status == MotorStatus.Enabled)
{
    await motor.SetPositionAsync(targetPosition);
    await motor.MoveAsync();
}
```

### Error Recovery

```csharp
// Detect errors via status/warnings
motor.Updated += async (s, e) =>
{
    if (motor.Warnings.HasFlag(MotorWarnings.PositionError))
    {
        // Attempt recovery
        await motor.DisableAsync();
        await Task.Delay(100);
        await motor.EnableAsync();
    }
};
```

---

## Extending the Hardware Layer

### Adding a New Device Type

1. **Choose Base Class**
   - Use `Device` for command-only devices
   - Use `BackgroundUpdatableDevice<T>` for monitoring devices

2. **Define Commands**
   ```csharp
   private const byte CMD_MY_COMMAND = 0x42;
   
   public async Task MyCommandAsync()
   {
       await Bus.SendPacketAsync(Address, CMD_MY_COMMAND, new byte[0]);
   }
   ```

3. **Implement Update Logic** (if using `BackgroundUpdatableDevice`)
   ```csharp
   protected override async Task UpdateAsync()
   {
       // Read device state
       ReplyPacket reply = await Bus.SendPacketAsync(
           Address,
           CMD_READ_STATUS,
           new byte[0]
       );
       
       // Update properties
       await SetStatus(ParseStatus(reply.Data));
   }
   ```

4. **Add Configuration Support**
   ```csharp
   public async Task ApplyConfigurationAsync(MyDeviceConfiguration config)
   {
       // Send configuration to device
   }
   ```

### Adding a New Protocol

1. Create specialized `BusPort` (if needed)
2. Implement packet framing
3. Handle protocol-specific timing
4. Implement error detection

### Performance Optimization

- Adjust `ProcessingDelay` for update frequency
- Batch commands when possible
- Use `excludedMotors` to skip unnecessary operations
- Implement property change thresholds (like `MinimumEncoderPositionChange`)

---

## Debugging Tips

### Serial Communication Issues

```csharp
// Enable verbose tracing
Bus.TraceSource.Switch.Level = SourceLevels.Verbose;

// Check bus idle time
// Increase if communication errors occur
```

### Device Not Responding

1. Verify bus address
2. Check physical connections
3. Verify baud rate configuration
4. Check power supply
5. Verify firmware version

### Position Drift

- Check encoder warnings
- Verify mechanical alignment
- Check for stalling (Status == Stalled)
- Review speed/acceleration settings

### Update Performance

```csharp
// Reduce update frequency if needed
Motor.ProcessingDelay = TimeSpan.FromMilliseconds(100);

// Or stop updates when not needed
await motor.StopUpdatingAsync();
```

---

## API Reference Summary

### Core Devices

| Class | Purpose | Update Thread | Bus Type |
|-------|---------|---------------|----------|
| `MovementController` | Coordinate motor movements | Yes | Serial |
| `Motor` | Individual motor control | Yes | Serial |
| `TemperatureSensorModule` | Temperature monitoring | No | Serial (custom) |
| `LaserProjector` | Projection control | No | Network |

### Communication Classes

| Class | Purpose |
|-------|---------|
| `BusPort` | Serial port wrapper |
| `Bus` | AdapaBus protocol |
| `Packet` | Command packet |
| `ReplyPacket` | Reply packet |
| `Frame` | Low-level frame |

### Configuration Classes

| Class | File Format |
|-------|-------------|
| `MovementControllerConfiguration` | XML |
| `MotorConfiguration` | XML |
| `TemperatureSensorModuleConfiguration` | XML |

### Exceptions

| Exception | Meaning |
|-----------|---------|
| `TransmissionTimeoutException` | Send timeout |
| `ReceptionTimeoutException` | Reply timeout |
| `ReceivedDataInvalidException` | CRC error |
| `CommandUnavailableException` | Unsupported command |
| `CommandInvalidException` | Invalid parameters |
| `CommandDataInvalidException` | Data rejected |
