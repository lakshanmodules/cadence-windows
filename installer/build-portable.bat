@echo off
setlocal

echo ========================================
echo Cadence Portable Builder
echo ========================================
echo.

echo Publishing .NET application (self-contained)...
cd ..
dotnet publish src/Cadence.App/Cadence.App.csproj -c Release -r win-x64 --self-contained true -o installer/Publish/App
if errorlevel 1 (
    echo.
    echo Build failed!
    pause
    exit /b 1
)

dotnet publish src/Cadence.Cli/Cadence.Cli.csproj -c Release -r win-x64 --self-contained true -o installer/Publish/Cli
if errorlevel 1 (
    echo.
    echo CLI build failed!
    pause
    exit /b 1
)

cd installer

echo.
echo Creating portable version...

REM Create portable directory
if exist "Portable" rmdir /s /q Portable
mkdir Portable

REM Copy self-contained application files (includes .NET runtime)
xcopy /s /y /i "Publish\App\*" "Portable\" >nul

REM Copy CLI executable and dependencies
xcopy /s /y /i "Publish\Cli\*" "Portable\Cli\" >nul

REM Rename CLI executable for convenience
if exist "Portable\Cli\cadence.exe" (
    move /y "Portable\Cli\cadence.exe" "Portable\cadence.exe" >nul
)

REM Create zip file
if not exist "Output" mkdir Output
if exist "Output\Cadence-Portable-1.0.0.zip" del "Output\Cadence-Portable-1.0.0.zip"

echo Compressing files...
powershell.exe -Command "Compress-Archive -Path 'Portable\*' -DestinationPath 'Output\Cadence-Portable-1.0.0.zip' -CompressionLevel Optimal"

if errorlevel 1 (
    echo.
    echo Compression failed!
    pause
    exit /b 1
)

echo.
echo ========================================
echo Portable version built successfully!
echo ========================================
echo.
echo Output: Output\Cadence-Portable-1.0.0.zip
echo.
echo To use:
echo 1. Extract the zip file to any folder
echo 2. Run Cadence.exe to start the application
echo 3. Run cadence.exe for CLI commands
echo.
pause