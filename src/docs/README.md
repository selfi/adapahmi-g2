# AdapaHMI-G2 Documentation

## Overview

AdapaHMI-G2 is a Human-Machine Interface (HMI) application for controlling an adaptive mould system. The system manages motorized actuators, laser projection, temperature monitoring, and automated shaping sequences.

## Purpose

This system provides:
- **Real-time control** of multiple motors for mould shaping
- **Laser projection** guidance for positioning
- **Temperature monitoring** for thermal management
- **Project management** for storing and executing shaping sequences
- **Safety monitoring** with error detection and recovery

## Target Platform

- **.NET Framework 4.8** (Main HMI Application)
- **.NET Framework 4.5.1** (Library Components)
- **Windows Forms** UI Framework

## Documentation Structure

This documentation is organized into the following sections:

1. **[Architecture Overview](architecture.md)** - High-level system design and component relationships
2. **[Managers](managers.md)** - Core business logic and state management components
3. **[Hardware Layer](hardware-layer.md)** - Device communication and control (Adapa.Mould library)
4. **[UI Layer](ui-layer.md)** - Pages, controls, and user interface components
5. **[Data Flow](data-flow.md)** - How data moves through the system
6. **[Configuration](configuration.md)** - Settings and configuration files
7. **[Development Guide](development-guide.md)** - Guidelines for extending the codebase

## Quick Start for Developers

### Understanding the Codebase

1. Start with **[Architecture Overview](architecture.md)** to understand the system structure
2. Read **[Managers](managers.md)** to understand core business logic
3. Review **[Hardware Layer](hardware-layer.md)** for device communication details
4. Check **[Development Guide](development-guide.md)** before making changes

### Key Entry Points

- **Program.cs** - Application entry point
- **MainForm.cs** - Main form initialization and manager setup
- **Managers/** - Core business logic components

## Project Structure

```
adapahmi-g2/
├── AdapaHMI/              # Main HMI application
│   ├── Managers/          # Business logic and state management
│   ├── Pages/             # UI pages
│   ├── Controls/          # Custom UI controls
│   └── MainForm.cs        # Main application form
│
├── ext/adapalib/          # External library (submodule)
│   ├── Adapa/             # Core utilities
│   └── Adapa.Mould/       # Hardware abstraction layer
│       ├── Serial/        # Serial communication protocol
│       └── *.cs           # Device classes
│
└── zlaser_library/        # Z-LASER projector SDK integration
```

## System Components

### Hardware Devices
- **Movement Controller** - Orchestrates motor movements
- **Motors** - Individual actuators for mould shaping (up to 2000 motors)
- **Laser Projector** - Visual guidance system (Z-LASER)
- **Temperature Sensors** - Thermal monitoring modules

### Software Layers
1. **Hardware Layer** (Adapa.Mould) - Device communication
2. **Manager Layer** (AdapaHMI/Managers) - Business logic
3. **UI Layer** (AdapaHMI/Pages & Controls) - User interface

## Communication Architecture

- **Serial Communication** - Custom AdapaBus protocol over RS-485
- **Network Communication** - TCP/IP for laser projector (Telnet + FTP)
- **Real-time Updates** - Background threads with async/await patterns

## State Management

The system uses a hierarchical state management approach:
- **System State** hierarchy (OK → Warning → Error → Unknown)
- **ISystemState** interface for monitoring components
- **PropertyChanged** events for UI updates

## Getting Started

To extend or modify this codebase:

1. Familiarize yourself with the **Manager** pattern used throughout
2. Understand the **ISystemState** hierarchy for status monitoring
3. Review **async/await** patterns for device communication
4. Check **MainForm.InitializeAsync()** to see component initialization order

## Additional Resources

- Review inline code comments for implementation details
- Check trace logs (XML format) for debugging information
- Examine configuration XML files for system parameters
