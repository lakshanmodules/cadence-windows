@echo off
setlocal

echo ========================================
echo Cadence Windows Installer Builder
echo ========================================
echo.

REM Check if Inno Setup is installed
set "INNO_PATH=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not exist "%INNO_PATH%" (
    set "INNO_PATH=%ProgramFiles%\Inno Setup 6\ISCC.exe"
)

if not exist "%INNO_PATH%" (
    echo Inno Setup not found.
    echo.
    echo Options:
    echo 1. Install Inno Setup from: https://jrsoftware.org/isdl.php
    echo 2. Or use winget: winget install -e --id JRSoftware.InnoSetup
    echo 3. Or build portable version: build-portable.bat
    echo.
    pause
    exit /b 1
)

echo Building .NET application...
cd ..
dotnet build Cadence-Windows.sln -c Release
if errorlevel 1 (
    echo.
    echo Build failed!
    pause
    exit /b 1
)

cd installer

echo.
echo Compiling installer...
"%INNO_PATH%" Cadence-Setup.iss
if errorlevel 1 (
    echo.
    echo Installer compilation failed!
    pause
    exit /b 1
)

echo.
echo ========================================
echo Installer built successfully!
echo ========================================
echo.
echo Output: Output\Cadence-Setup-1.0.0.exe
echo.
pause