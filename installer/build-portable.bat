@echo off
setlocal

echo ========================================
echo Cadence Portable Builder
echo ========================================
echo.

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
echo Creating portable version...

REM Create portable directory
if exist "Portable" rmdir /s /q Portable
mkdir Portable

REM Copy application files
xcopy /s /y /i "..\src\Cadence.App\bin\Release\net9.0-windows\*" "Portable\" >nul
xcopy /y "..\src\Cadence.Cli\bin\Release\net9.0\cadence.exe" "Portable\" >nul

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