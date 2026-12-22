# Cadence Portable (Self-Contained)

**Version:** 1.0.0  
**Build Type:** Self-Contained (includes .NET 9 runtime)  
**File Size:** 108.8 MB (compressed), 248.7 MB (uncompressed)  
**Architecture:** Windows x64

---

## What's Different From the Framework-Dependent Version?

This is a **self-contained** portable package that includes the entire .NET 9 runtime. Unlike the framework-dependent version (15 MB), this package:

✅ **Runs on any Windows 10/11 x64 system** — no .NET installation required  
✅ **Includes 474 .NET runtime DLLs** — complete runtime bundled  
✅ **Truly portable** — extract and run, no dependencies  
❌ **Larger file size** — 108.8 MB vs 15 MB  
❌ **Longer extraction time** — 248.7 MB uncompressed

---

## Quick Start

### 1. Extract the Archive

Extract `Cadence-Portable-1.0.0-SelfContained.zip` to any folder:

```
Cadence-Portable-1.0.0-SelfContained/
├── Cadence.exe              # Main GUI application
├── cli/
│   └── cadence.exe          # Command-line interface
├── *.dll                    # .NET runtime + app dependencies (474 files)
└── *.json                   # Configuration files
```

### 2. Run the Application

**GUI Application:**
```cmd
Cadence.exe
```

**CLI Tool:**
```cmd
cli\cadence.exe today
cli\cadence.exe log "Worked on feature X"
cli\cadence.exe --help
```

---

## System Requirements

- **OS:** Windows 10 or Windows 11 (64-bit)
- **Architecture:** x64 (Intel/AMD 64-bit)
- **Disk Space:** 250 MB free (uncompressed)
- **RAM:** 512 MB minimum, 2 GB recommended
- **.NET Runtime:** ❌ **NOT required** (included in package)

---

## Package Contents

### Main Application (491 files)
- `Cadence.exe` — Main WPF GUI application
- `Cadence.dll` — Core application logic
- `Cadence.Core.dll` — Business logic library
- `Cadence.MCP.dll` — Model Context Protocol server
- **474 .NET runtime DLLs** — Complete .NET 9 runtime
- `Microsoft.Data.Sqlite.dll` — SQLite database provider
- `SQLitePCLRaw.*.dll` — SQLite native libraries
- `e_sqlite3.dll` — SQLite native engine (multiple versions)

### CLI Tool (225 files)
- `cli/cadence.exe` — Command-line interface
- `cli/cadence.dll` — CLI logic
- **Additional .NET runtime DLLs** — Self-contained CLI

### Configuration
- `Cadence.runtimeconfig.json` — Runtime configuration
- `Cadence.deps.json` — Dependency manifest

---

## Comparison: Self-Contained vs Framework-Dependent

| Feature | Self-Contained (This Package) | Framework-Dependent |
|---------|-------------------------------|---------------------|
| **File Size** | 108.8 MB | 15 MB |
| **Uncompressed** | 248.7 MB | 30 MB |
| **.NET Required** | ❌ No | ✅ Yes (.NET 9) |
| **Installation** | Extract and run | Extract + install .NET 9 |
| **Extraction Time** | ~30 seconds | ~5 seconds |
| **First Launch** | ~3 seconds | ~2 seconds |
| **Best For** | Users without .NET, USB drives | Users with .NET 9 installed |

---

## Use Cases

### ✅ Use This Version If:
- You don't have .NET 9 installed and don't want to install it
- You want to run Cadence from a USB drive
- You're deploying to a locked-down system
- You want the simplest possible setup

### ❌ Use Framework-Dependent Version If:
- You already have .NET 9 installed
- You want a smaller download (15 MB vs 108 MB)
- You want faster extraction
- You're comfortable managing .NET versions

---

## Installation Options

### Option 1: Portable (This Package)
```cmd
# Extract to any folder
C:\Tools\Cadence\

# Run directly
C:\Tools\Cadence\Cadence.exe
```

### Option 2: Install .NET 9 + Framework-Dependent Version
```cmd
# Install .NET 9 runtime (one-time)
winget install Microsoft.DotNet.Runtime.9

# Extract framework-dependent version (15 MB)
C:\Tools\Cadence\

# Run
C:\Tools\Cadence\Cadence.exe
```

---

## Data Location

All Cadence data is stored locally:

```
%LOCALAPPDATA%\Cadence\
├── cadence.db          # SQLite database
├── preferences.json    # User preferences
├── backups/            # Automatic backups
└── logs/               # Application logs
```

**Your data stays on your machine.** Nothing is sent over the network.

---

## Troubleshooting

### "The application failed to initialize"

**Cause:** Missing Visual C++ Redistributable

**Solution:**
```cmd
winget install Microsoft.VCRedist.2015+.x64
```

### "Cadence.exe is not a valid Win32 application"

**Cause:** Wrong architecture (32-bit vs 64-bit)

**Solution:** This package is for 64-bit Windows only. Check your system:
```cmd
wmic os get OSArchitecture
```

### Antivirus False Positive

**Cause:** Self-contained .NET apps can trigger false positives

**Solution:** Add an exception for the Cadence folder in your antivirus software.

### Slow First Launch

**Cause:** .NET runtime JIT compilation

**Solution:** This is normal. Subsequent launches will be faster (~2 seconds).

---

## Building This Package

To build the self-contained portable version:

```cmd
cd installer
build-portable.bat
```

This script:
1. Publishes the App with `--self-contained true -r win-x64`
2. Publishes the CLI with `--self-contained true -r win-x64`
3. Copies all files to `Portable/` directory
4. Creates `Output/Cadence-Portable-1.0.0-SelfContained.zip`

---

## File Structure

```
Cadence-Portable-1.0.0-SelfContained/
├── Cadence.exe                    # Main GUI (0.1 MB)
├── Cadence.dll                    # App logic (0.1 MB)
├── Cadence.runtimeconfig.json     # Runtime config
├── Cadence.deps.json              # Dependencies
├── cli/
│   ├── cadence.exe               # CLI tool (0.1 MB)
│   ├── cadence.dll               # CLI logic (0.1 MB)
│   ├── cadence.runtimeconfig.json
│   └── cadence.deps.json
├── System.*.dll                   # .NET runtime (291 files)
├── Microsoft.*.dll                # .NET runtime (183 files)
├── SQLitePCLRaw.*.dll             # SQLite provider (3 files)
├── e_sqlite3.dll                  # SQLite native (4 files)
└── createdump.exe                 # .NET crash dumper (0.1 MB)
```

---

## Version History

### v1.0.0 (Current)
- ✅ Self-contained build with .NET 9 runtime
- ✅ 100% parity with macOS Cadence (74/74 items)
- ✅ 253 passing tests
- ✅ Windows application icon integrated
- ✅ CLI tool included (27 commands)

---

## Support

- **GitHub:** https://github.com/lakshanmodules/cadence-windows
- **Issues:** https://github.com/lakshanmodules/cadence-windows/issues
- **Documentation:** See README.md in the repository

---

## License

MIT License — see LICENSE file in the repository.

---

**Built with:** .NET 9.0, WPF, SQLite  
**Platform:** Windows 10/11 x64  
**Parity:** 100% with macOS Cadence (74/74 items)