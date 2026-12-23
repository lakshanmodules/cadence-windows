# Cadence for Windows — Portable Package v1.0.0

## What's Included

- `Cadence.exe` — Main WPF GUI application (double-click to launch)
- `cli/cadence.exe` — Command-line interface (27 commands)
- All app DLLs and dependencies included
- **Requires .NET 9 runtime** (see below)

## Quick Start

### 1. Extract the ZIP

Extract `Cadence-Windows-1.0.0-Portable.zip` to any folder (e.g., `C:\Tools\Cadence\`).

```
Cadence-Windows-1.0.0-Portable/
├── Cadence.exe              # Main GUI application
├── cli/
│   └── cadence.exe          # Command-line tool
├── *.dll                    # App dependencies
├── *.json                   # Configuration files
└── Resources/               # Sounds, fonts, icons
```

### 2. Install .NET 9 Runtime (Required)

This package does NOT include the .NET runtime. You must install it first:

```cmd
winget install Microsoft.DotNet.Runtime.9
```

Or download from: https://dotnet.microsoft.com/download/dotnet/9.0

### 3. Run the Application

**GUI:** Double-click `Cadence.exe`  
**CLI:** Open a terminal in the folder and run:
```
cli\cadence.exe today
cli\cadence.exe --help
```

### 4. First Launch

The app should launch in ~1-2 seconds.

### 5. Data Location

All Cadence data is stored locally on your machine:
```
%LOCALAPPDATA%\Cadence\
├── cadence.db          # SQLite database
└── backups/            # Automatic backups
```

Nothing is sent over the network.

## System Requirements

- **OS:** Windows 10 or Windows 11 (64-bit)
- **Architecture:** x64 (Intel/AMD 64-bit)
- **Disk Space:** 50 MB free
- **.NET Runtime:** .NET 9.0 (install via `winget install Microsoft.DotNet.Runtime.9`)

## CLI Commands

```
cli\cadence.exe today       # Show today's view
cli\cadence.exe log "msg"   # Log an entry
cli\cadence.exe plan add X  # Add a plan task
cli\cadence.exe seal        # Seal the day
cli\cadence.exe recap       # Show daily recap
cli\cadence.exe insights    # Show insights
cli\cadence.exe settings    # Open settings
cli\cadence.exe --help      # Show all 27 commands
```

## Version

v1.0.0 — 100% parity with macOS Cadence (123/123 UI-PARITY items)  
Built with .NET 9, WPF, SQLite  
Repository: https://github.com/lakshanmodules/cadence-windows
