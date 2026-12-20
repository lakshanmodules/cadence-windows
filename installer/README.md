# Cadence Windows Installer

This directory contains scripts and configuration for building the Cadence Windows installer and portable version.

## Quick Start

### Option 1: Build Installer (Recommended)

**Prerequisites:**
- Inno Setup 6 (free, open-source installer tool)
- .NET 9 SDK
- Windows 10/11

**Install Inno Setup:**
```cmd
winget install -e --id JRSoftware.InnoSetup
```

Or download from: https://jrsoftware.org/isdl.php

**Build the installer:**
```cmd
build-installer.bat
```

The installer will be created at: `Output\Cadence-Setup-1.0.0.exe`

### Option 2: Build Portable Version

No additional tools required beyond .NET SDK.

**Build the portable version:**
```cmd
build-portable.bat
```

The portable zip will be created at: `Output\Cadence-Portable-1.0.0.zip`

**To use:**
1. Extract the zip file to any folder
2. Run `Cadence.exe` to start the application
3. Run `cadence.exe` for CLI commands

## What's Included

### Installer Version
- Full Windows installer with wizard
- Creates Start Menu shortcuts
- Optional desktop icon
- Registers for startup (optional)
- Creates data directory in `%LOCALAPPDATA%\Cadence`
- Uninstaller included

### Portable Version
- Single zip file
- No installation required
- Runs from any folder
- Includes both GUI app and CLI tool
- Perfect for USB drives or portable use

## Files

- `Cadence-Setup.iss` - Inno Setup script for building the installer
- `build-installer.bat` - Batch script to build the installer
- `build-portable.bat` - Batch script to build the portable version
- `build-installer.ps1` - PowerShell script (alternative to batch)
- `Output\` - Build output directory (created during build)
- `Portable\` - Temporary directory for portable build (created during build)

## Build Process

1. **Build .NET Application**
   - Compiles `Cadence-Windows.sln` in Release mode
   - Outputs to `src\Cadence.App\bin\Release\net9.0-windows\`
   - Outputs to `src\Cadence.Cli\bin\Release\net9.0\`

2. **Package Files**
   - Main application: `Cadence.exe`, `Cadence.dll`
   - Core library: `Cadence.Core.dll`
   - MCP server: `Cadence.MCP.dll`
   - CLI tool: `cadence.exe`
   - Dependencies: SQLite libraries, runtime files

3. **Create Installer/Portable**
   - Installer: Uses Inno Setup to create Windows installer
   - Portable: Zips all files into a portable package

## Installation Location

The installer installs to:
- Default: `C:\Program Files\Cadence\`
- User-only: `C:\Users\<username>\AppData\Local\Programs\Cadence\`

Data directory:
- `%LOCALAPPDATA%\Cadence\` (created automatically)
- Contains: `cadence.db`, `backups\`, `preferences.json`

## Uninstalling

### Installer Version
- Use Windows Settings → Apps → Cadence → Uninstall
- Or use Start Menu → Cadence → Uninstall Cadence

### Portable Version
- Delete the folder containing the extracted files
- Optionally delete `%LOCALAPPDATA%\Cadence\` to remove data

## Troubleshooting

**"Inno Setup not found"**
- Install Inno Setup from https://jrsoftware.org/isdl.php
- Or run: `winget install -e --id JRSoftware.InnoSetup`

**"Build failed"**
- Ensure .NET 9 SDK is installed: `dotnet --version`
- Ensure the solution builds: `dotnet build ..\Cadence-Windows.sln -c Release`

**"Permission denied"**
- Run Command Prompt as Administrator (for installer version only)
- Or use portable version (no admin required)

## Development

To modify the installer:
1. Edit `Cadence-Setup.iss`
2. Run `build-installer.bat`
3. Test the generated installer

To modify the portable build:
1. Edit `build-portable.bat`
2. Run `build-portable.bat`
3. Test the generated zip

## License

See the main Cadence project LICENSE file.