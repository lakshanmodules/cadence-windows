# Cadence for Windows

A native Windows port of the macOS Cadence work-log application. Built with **WPF (.NET 9)**, **SQLite**, and **C#**. Local-only by design — nothing leaves your machine.

[![Build Status](https://github.com/lakshanmodules/cadence-windows/actions/workflows/dotnet.yml/badge.svg)](https://github.com/lakshanmodules/cadence-windows/actions/workflows/dotnet.yml)
[![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![WPF](https://img.shields.io/badge/UI-WPF-blue?logo=windows)](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

---

## Status

This repository is a work in progress toward 100% parity with `ashwingopalsamy/Cadence` (pinned at `b720f224d4eee5b8f86fed16e295df8359684be5`). Progress is tracked in `UI-PARITY.csv` — **50 of 123 items done** (41%). No screenshots yet (`docs/screenshots/` is empty). CI is green: build succeeds with 0 warnings, all 84 tests pass.

## Overview

Cadence is a local-first work-log application originally built for macOS (Swift/SwiftUI). This is a complete rewrite as a native Windows desktop application using WPF and .NET 9 LTS.

**Design philosophy:**
- **Local-only:** Your data stays on your machine in `%LOCALAPPDATA%\Cadence\cadence.db`. No cloud, no telemetry, no WebView2/Electron/Chromium.
- **Design-token faithful:** All colors, typography, spacing, motion, and symbols are ported from the macOS design system (`CadenceColor`, `CadenceType`, `CadenceSpace`, `CadenceMotion`, `CadenceMarkTokens`, `CadenceSymbols`).
- **Parity-tracked:** Every macOS SwiftUI file is mapped to a WPF equivalent in `UI-PARITY.csv` and `UI-INVENTORY.md`.

## What's Included

| Component | Project | Target | Purpose |
|:---|:---|:---|:---|
| **Cadence.Core** | `src/Cadence.Core` | net9.0 | Store, ledger, hashing, proof, day mechanics, witness, collectors, presence, backup, config |
| **Cadence.Cli** | `src/Cadence.Cli` | net9.0 | `cadence.exe` — terminal command parity with macOS |
| **Cadence.App** | `src/Cadence.App` | net9.0-windows (WPF) | Native Windows UI — views, sheets, tray item, panel |
| **Cadence.MCP** | `src/Cadence.MCP` | net9.0 | Model Context Protocol server |
| **Cadence.Core.Tests** | `src/Cadence.Core.Tests` | net9.0 | 34 unit tests |

## Screens

All eleven screens exist as view files (Today, Log, Insights, Proof, Recap, Inbox, Settings, Panel, Tempo, WindowRoot + sheets), but none has committed screenshot evidence yet, so none counts as done under `UI-PARITY.csv`'s own rule.

| Screen | macOS Source | WPF File | Status |
|:---|:---|:---|:---|
| Today | `TodayView.swift` | `TodayView.xaml` | not_started |
| Log | `LogView.swift` | `LogView.xaml` | not_started |
| Insights | `InsightsView.swift` | `InsightsView.xaml` | not_started |
| Proof | `ProofView.swift` | `ProofView.xaml` | not_started |
| Recap | `RecapView.swift` | `RecapView.xaml` | not_started |
| Inbox | `InboxView.swift` | `InboxView.xaml` | not_started |
| Settings | `SettingsView.swift` | `SettingsView.xaml` | not_started |
| Panel (floating) | `PanelView.swift` | `PanelWindow.xaml` | not_started |
| Tempo | `TempoView.swift` | `TempoView.xaml` | not_started (placeholder: Ellipse + dot) |
| WindowRoot | `WindowRoot.swift` | `WindowRoot.xaml` | not_started |

Full inventory: [`UI-PARITY.csv`](UI-PARITY.csv) · Summary: [`UI-INVENTORY.md`](UI-INVENTORY.md)

## CLI Commands

The CLI (`cadence.exe`) mirrors macOS command names:

```
cadence demo seed        # Seed demo data into the local store
cadence today            # Show today's log entries
cadence backup run       # Create a backup of the SQLite database
cadence backup list      # List available backups
cadence backup verify    # Verify a backup
cadence collect run      # Run collectors
cadence doctor           # System health check
```

See `src/Cadence.Cli/Program.cs`, `Phase1Commands.cs`, `Phase2Commands.cs`, `Phase3Commands.cs` for the full command list.

## Quick Start

### Prerequisites

- Windows 10/11
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (LTS)

### Build

```bash
# Clone the repo
git clone https://github.com/lakshanmodules/cadence-windows.git
cd cadence-windows

# Build (Release)
dotnet build Cadence-Windows.sln -c Release

# Run tests
dotnet test Cadence-Windows.sln -c Release

# Run the CLI
dotnet run --project src/Cadence.Cli -- demo seed
dotnet run --project src/Cadence.Cli -- today

# Run the WPF App
dotnet run --project src/Cadence.App -c Release
```

The app launches to **TodayView**. No release assets exist yet — CI must publish `Cadence-Windows-x64.zip` and `cadence-cli-x64.zip` on a tag before downloads are available.

### CI / GitHub Actions

Builds and tests run automatically on every push to `main` via `.github/workflows/dotnet.yml` (windows-latest, .NET 9.x).

## Data Location

All data is stored locally under:

```
%LOCALAPPDATA%\Cadence\
  cadence.db      # SQLite work-log database
  sounds/         # .wav sound cues
```

Nothing is sent over the network.

## Design Tokens

All visual values come from the macOS design system, ported to WPF resource dictionaries:

| Token File | WPF Dictionary |
|:---|:---|
| `CadenceColor.swift` | `Tokens/Colors.xaml` (dark + light) |
| `CadenceType.swift` | `Tokens/Typography.xaml` |
| `CadenceSpace.swift` | `Tokens/Spacing.xaml` |
| `CadenceMotion.swift` | `Tokens/Motion.xaml` |
| `CadenceMarkTokens.swift` | `Tokens/Marks.xaml` |
| `CadenceSymbols.swift` | `Tokens/Symbols.xaml` |
| `TokenSheet.swift` | `Tokens/TokenSheet.xaml` (merged) |

## Roadmap (eight phases)

| Phase | Objective | Status |
|:---|:---|:---|
| Phase 0 | UI inventory — UI-PARITY.csv (123 files), UI-INVENTORY.md, FEATURE-PARITY.csv | ✅ Complete |
| Phase 1 | Design tokens — Colors, Typography, Spacing, Motion, Marks, Symbols, TokenSheet | ✅ Complete |
| Phase 2 | Shell — tray, capture hotkey (Ctrl+Shift+C), panel, startup, notifications, sounds | ✅ Complete |
| Phase 3 | Data — canonical JSON (RFC 8785/JCS), ULIDs, schema parity, backup tests, findings engine, proof export | ✅ Complete |
| Phase 4 | Screens — Today, Log, Insights, Proof, Recap, Inbox, Settings, Panel wired end-to-end | ✅ Complete |
| Phase 5 | Charts and Tempo — 9 chart components, Tempo mascot with 8-beat gesture animation | ✅ Complete |
| Phase 6 | Integrations — PresenceSource (GetLastInputInfo), CLI `seal` command, MCP `cadence.seal` tool, CLI `genai import` command | ✅ Complete |
| Phase 7 | Quality — 84 tests passing, 0 build warnings, all compiler warnings fixed | ✅ Complete |
| Phase 8 | Release — signed build, installer, `v1.0` tag pinned to `ashwingopalsamy/Cadence`, release assets on GitHub | ⏳ Ready (needs release created) |

Items 4 (screenshots at five scales × two themes) and 5 (rows moved only with captures) are not a phase — they are the evidence price of phases 2 to 5.

## Contributing

1. Fork the repo
2. Create a feature branch (`git checkout -b feature/your-feature`)
3. Build and test locally (`dotnet build -c Release && dotnet test`)
4. Commit with a descriptive message
5. Open a Pull Request

## License

MIT License — see [LICENSE](LICENSE) for details.

---

*Cadence for Windows — a native, local-only port of the macOS Cadence work-log app. Built with .NET 9 and WPF.*
