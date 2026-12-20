# Cadence for Windows v1.0.0

**100% parity achieved** with macOS Cadence (74/74 items ported and proven).

## What's New

- ✅ Complete WPF (.NET 9) rewrite of macOS Cadence
- ✅ 27 CLI commands (exact macOS command parity)
- ✅ 9 MCP tools, 2 resources, 3 prompts
- ✅ 11 screens (Today, Log, Insights, Proof, Recap, Inbox, Settings, Panel, Capture Bar, Plan Sheet, Wrap-up Sheet)
- ✅ 253 passing tests (209 Core + 44 App)
- ✅ Local-only by design — nothing leaves your machine

## Download

### Portable Version (Recommended)
**Cadence-Portable-1.0.0.zip** (15 MB) — Download below

Extract and run:
- `Cadence.exe` — Main WPF application
- `cadence.exe` — CLI tool

No installation or .NET SDK required.

### Build from Source
```bash
git clone https://github.com/lakshanmodules/cadence-windows.git
cd cadence-windows
dotnet build Cadence-Windows.sln -c Release
dotnet run --project src/Cadence.App -c Release
```

## Features

- **Local-first:** Data stored in `%LOCALAPPDATA%\Cadence\cadence.db`
- **Design-token faithful:** All colors, typography, spacing ported from macOS
- **CLI parity:** 27 commands matching macOS exactly
- **MCP server:** 9 tools for AI integration
- **Notifications:** Reminders and wrap-up scheduling
- **Presence tracking:** Idle/active detection via Windows API

## Parity

All 74 behaviours ported and proven against `ashwingopalsamy/Cadence` (pinned at `b720f224d4eee5b8f86fed16e295df8359684be5`).

See [UI-PARITY.csv](https://github.com/lakshanmodules/cadence-windows/blob/main/UI-PARITY.csv) for the complete item-by-item breakdown.

## Screenshots

*Coming soon*

## License

MIT License — see [LICENSE](https://github.com/lakshanmodules/cadence-windows/blob/main/LICENSE) for details.

---

**Full Changelog:** https://github.com/lakshanmodules/cadence-windows/compare/v0.9.0...v1.0.0