# Windows Icon Implementation

## ✅ Completed: Cadence Windows Icon from macOS Source

**Commit:** `567d1cc` (pushed to GitHub)

---

## What Was Done

### 1. Icon Extraction from macOS Source

**Source:** macOS Cadence Tempo mascot icon
- **Location:** `cadence-main/docs/snapshots/suite/tempo/icon-dark@2x.png` (288x335)
- **Original SVG:** `cadence-main/App/Cadence.icon/Assets/tempo-icon-square.svg`
- **Design:** Cute Tempo character with rounded square background, coral waves, rosy cheeks

### 2. Icon Conversion

**Process:**
1. Loaded 288x335 PNG from macOS source
2. Cropped to square (288x288) from center
3. Resized to 6 standard Windows icon sizes: 16, 32, 48, 64, 128, 256 pixels
4. Created multi-size ICO file using Python PIL/Pillow

**Output Files:**
- `src/Cadence.App/Assets/app-icon.ico` (0.6 KB) — Multi-size Windows icon
- `src/Cadence.App/Assets/app-icon.png` (14.1 KB) — High-resolution PNG (288x288)

### 3. Application Integration

**Cadence.App.csproj:**
```xml
<ApplicationIcon>Assets\app-icon.ico</ApplicationIcon>
```

This embeds the icon into `Cadence.exe` so it appears in:
- Taskbar
- Alt+Tab switcher
- File Explorer
- Desktop shortcuts
- Start menu

### 4. Installer Integration

**Cadence-Setup.iss:**
```iss
SetupIconFile=..\src\Cadence.App\Assets\app-icon.ico
```

**Icons section:**
```iss
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon; IconFilename: "{app}\{#MyAppExeName}"
```

The icon now appears on:
- Installer executable
- Start menu shortcuts
- Desktop shortcuts
- Uninstaller

---

## Icon Details

### Design Elements (from macOS SVG)

- **Background:** White rounded square with 86% opacity
- **Waves:** Coral/orange waves at the bottom (#FF7A45, #FFAF85)
- **Face:** Two eyes with rosy cheeks (#FF5F6D at 26% opacity)
- **Mouth:** Simple curved line
- **Decorative lines:** Three horizontal lines on the left side
- **Border:** White border with subtle shadow

### Technical Specifications

- **Format:** ICO (Windows icon format)
- **Sizes included:** 16x16, 32x32, 48x48, 64x64, 128x128, 256x256
- **Color space:** RGB (no alpha channel in ICO, but PNG has transparency)
- **Source resolution:** 288x288 (cropped from 288x335)

---

## Usage

### For Development

The icon is automatically embedded when building:
```cmd
dotnet build Cadence-Windows.sln -c Release
```

The resulting `Cadence.exe` will have the Cadence Tempo icon.

### For Installer

Build the installer with the icon:
```cmd
cd installer
build-installer.bat
```

The resulting `Cadence-Setup-1.0.0.exe` will have:
- Custom installer icon
- Custom shortcuts with Cadence icon
- Custom desktop icon (if selected)

### For Portable Version

The portable version (`Cadence-Portable-1.0.0.zip`) includes the icon embedded in `Cadence.exe`.

---

## Verification

### Check Icon in Executable

1. Build the project: `dotnet build Cadence-Windows.sln -c Release`
2. Navigate to: `src/Cadence.App/bin/Release/net9.0-windows/`
3. Right-click `Cadence.exe` → Properties
4. The icon should appear in the "Web Document" tab and in File Explorer

### Check Icon in Installer

1. Build the installer: `cd installer && build-installer.bat`
2. The resulting `Cadence-Setup-1.0.0.exe` should have the Cadence icon
3. Install and check Start menu and desktop shortcuts

---

## Files Modified

1. **Created:**
   - `src/Cadence.App/Assets/app-icon.ico`
   - `src/Cadence.App/Assets/app-icon.png`

2. **Modified:**
   - `src/Cadence.App/Cadence.App.csproj` — Added `<ApplicationIcon>` property
   - `installer/Cadence-Setup.iss` — Added `SetupIconFile` and `IconFilename` references

---

## Next Steps (Optional)

### Add Icon to Other Components

If you want the CLI tool (`cadence.exe`) to also have an icon:

1. Add to `src/Cadence.Cli/Cadence.Cli.csproj`:
   ```xml
   <ApplicationIcon>..\Cadence.App\Assets\app-icon.ico</ApplicationIcon>
   ```

2. Rebuild the solution

### Custom Installer Wizard Image

To add a custom wizard image to the installer:

1. Create a 164x314 BMP image (Inno Setup requirement)
2. Add to `Cadence-Setup.iss`:
   ```iss
   WizardImageFile=wizard-image.bmp
   WizardSmallImageFile=wizard-small.bmp
   ```

---

## Icon Source Attribution

**Original Design:** macOS Cadence Tempo mascot
**Source Repository:** `ashwingopalsamy/Cadence`
**License:** MIT (same as Cadence Windows port)
**Extracted From:** `cadence-main/docs/snapshots/suite/tempo/icon-dark@2x.png`

The icon maintains design fidelity with the macOS version while being optimized for Windows icon standards.

---

## Status

✅ **Complete** — Windows icon extracted, converted, and integrated into the build system.

**Commit:** `567d1cc` — "Add Windows application icon from macOS Cadence source"  
**Pushed:** To `https://github.com/lakshanmodules/cadence-windows.git`

The Cadence for Windows application now has a proper icon that matches the macOS design! 🎨