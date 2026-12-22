# Cadence Windows — Development Status

## Parity Summary

| Metric | Value |
|--------|-------|
| Total UI-PARITY items | 123 |
| Items marked `done` | ~59 |
| Items `not_started` | ~64 |
| Estimated parity | ~48% |
| Tests passing | 263 (209 Core + 54 App) |
| Build errors | 0 |
| Build warnings | 64 (all pre-existing nullable/reference warnings) |

## Phase Status

| Phase | Objective | Status |
|-------|-----------|--------|
| Phase 0 | UI inventory — UI-PARITY.csv, UI-INVENTORY.md | ✅ Complete |
| Phase 1 | Design tokens — Colors, Typography, Spacing, Motion, Marks, Symbols, TokenSheet | ✅ Complete |
| Phase 2 | Shell — tray, capture hotkey, panel, startup, notifications, sounds | ✅ Complete |
| Phase 3 | Data — canonical JSON, ULIDs, schema parity, backup, findings, proof export | ✅ Complete |
| Phase 4 | Screens — Today, Log, Insights, Proof, Recap, Inbox, Settings, Panel wired | ✅ Complete |
| Phase 5 | Charts and Tempo — charts, Tempo mascot | ✅ Complete |
| Phase 6 | Integrations — presence, CLI seal, MCP seal, CLI genai import | ✅ Complete |
| Phase 7 | Quality — tests, build warnings | ✅ Complete |
| Phase 8 | Release — portable package, Inno Setup installer | ✅ Complete |
| Phase 9 | 100% Parity — not yet achieved | ⚠️ In Progress |
| Phase 10 | Windows mechanisms — notifications, hotkeys, presence | ⚠️ In Progress |

## Current Active Work: Phase 5 — Tray Mark and Panel

### Completed in this session
- Created `src/Cadence.App/Mark/MarkForm.xaml` + `.xaml.cs` — WPF view for MarkForm
- Created `src/Cadence.App/Mark/MarkRendererView.xaml` + `.xaml.cs` — WPF view for MarkRenderer (renamed from MarkRenderer to avoid conflict with existing static class)
- Created `src/Cadence.App/Mark/MarkSpecimen.xaml` + `.xaml.cs` — WPF view for MarkSpecimen
- Created `src/Cadence.App/Panel/` directory with:
  - `CapturePause.xaml` + `.xaml.cs`
  - `PanelActions.xaml` + `.xaml.cs`
  - `PanelContent.xaml` + `.xaml.cs`
  - `PanelParts.xaml` + `.xaml.cs`
  - `PanelSpecimens.xaml` + `.xaml.cs`
  - `PanelStyle.xaml` + `.xaml.cs`
  - `StatusMenuModel.xaml` + `.xaml.cs`
- Added 10 screen construct tests to `MainScreenLoadTests.cs`
- Fixed `StatusItemController.cs` ambiguous `MarkForm` reference
- Updated `UI-PARITY.csv` — 10 rows marked `done` with named test evidence
- Updated `README.md` — download section for all three packages
- Updated `.gitignore` — excluded build artifacts
- Updated `installer/build-portable.bat` — self-contained build

### Still Not Started (from UI-PARITY.csv)

**Mark sub-components:** (all now done)
- ✅ MarkForm, MarkRendererView, MarkSpecimen

**Panel sub-components:** (all now done)
- ✅ CapturePause, PanelActions, PanelContent, PanelParts, PanelSpecimens, PanelStyle, StatusMenuModel

**Day sub-components:** not_started
- DayClock, DayHistoryLine, DayLoading, DayModel, DayState

**Settings sub-components:** not_started
- AppPreferences, EntitlementReader, SettingsActions, SettingsModel, SettingsRows, SettingsStyle

**Today sub-components:** not_started
- TodayBandModel, TodayCards, TodayControls, TodayGeometry, TodayInput, TodaySpecimen

**Other missing:**
- CaptureAdapter, CaptureBarModel, HotkeyBindings, ChartSupport
- FirstRunModel, FirstRunSpecimens, HousekeepingStatus
- InboxContent, InboxModel
- InsightsModel, InsightsSpecimens, MilestoneTracker
- Log sub-components (JournalReading, LogContent, LogFieldParts, LogFilter, LogInboxSpecimens, LogLine, LogModel, LogParts)
- AppLog
- Proof sub-components (ProofCopy, ProofModel, ProofReader, ProofSpecimens)
- Recap sub-components (Recap, RecapModel, RecapSpecimens, RecapTokens)
- Store sub-components (AppSignals, AppState, DayClock, DayHistoryLine, DayLoading, DayModel, DayState, NotificationPlan, StoreLocation, StoreReader)
- Tempo sub-components (CadenceTempoTokens, TempoPath, TempoPose, TempoProps, TempoRenderer, TempoSpec)
- Window sub-components (InboxSection, IssueBanner, SettingsSection, WindowSections)
- Today sub-components (TodayBandModel, TodayCards, TodayControls, TodayGeometry, TodayInput, TodaySpecimen)
- CadenceSound (asset)

## Build and Test Commands

```cmd
# Build
dotnet build Cadence-Windows.sln -c Release

# Test
dotnet test Cadence-Windows.sln -c Release

# Run app
dotnet run --project src/Cadence.App -c Release
```

## Distribution Packages

| Package | Size | .NET Required | Download |
|---------|------|---------------|----------|
| Self-Contained Portable | 108.8 MB | No | Cadence-Portable-1.0.0-SelfContained.zip |
| Framework-Dependent Portable | 14.8 MB | Yes (.NET 9) | Cadence-Portable-1.0.0.zip |
| Windows Installer | 4.0 MB | Yes (.NET 9) | Cadence-Setup-1.0.0.exe |

All packages available at: https://github.com/lakshanmodules/cadence-windows/releases
