# Cadence Windows Installer Build Script
# This script builds the Inno Setup installer for Cadence

param(
    [switch]$InstallInnoSetup,
    [switch]$BuildPortable
)

$ErrorActionPreference = "Stop"

# Check if Inno Setup is installed
$InnoSetupPath = ${env:ProgramFiles(x86)} + "\Inno Setup 6\ISCC.exe"
if (-not (Test-Path $InnoSetupPath)) {
    $InnoSetupPath = ${env:ProgramFiles} + "\Inno Setup 6\ISCC.exe"
    if (-not (Test-Path $InnoSetupPath)) {
        Write-Host "Inno Setup not found." -ForegroundColor Yellow
        
        if ($InstallInnoSetup) {
            Write-Host "Attempting to install Inno Setup via winget..." -ForegroundColor Cyan
            winget install -e --id JRSoftware.InnoSetup --accept-package-agreements --accept-source-agreements
            
            # Refresh PATH
            $env:Path = [System.Environment]::GetEnvironmentVariable("Path","Machine") + ";" + [System.Environment]::GetEnvironmentVariable("Path","User")
            
            # Check again
            if (-not (Test-Path $InnoSetupPath)) {
                Write-Host "Inno Setup installation may have failed. Please install manually from https://jrsoftware.org/isdl.php" -ForegroundColor Red
                exit 1
            }
        } else {
            Write-Host "Please install Inno Setup from https://jrsoftware.org/isdl.php or run with -InstallInnoSetup flag" -ForegroundColor Yellow
            exit 1
        }
    }
}

Write-Host "Building Cadence installer..." -ForegroundColor Green

# Build the .NET application first
Write-Host "Building .NET application..." -ForegroundColor Cyan
dotnet build ..\Cadence-Windows.sln -c Release

if ($LASTEXITCODE -ne 0) {
    Write-Host "Build failed!" -ForegroundColor Red
    exit 1
}

# Build the installer
Write-Host "Compiling installer..." -ForegroundColor Cyan
& $InnoSetupPath Cadence-Setup.iss

if ($LASTEXITCODE -ne 0) {
    Write-Host "Installer compilation failed!" -ForegroundColor Red
    exit 1
}

Write-Host "Installer built successfully!" -ForegroundColor Green
Write-Host "Output: Output\Cadence-Setup-1.0.0.exe" -ForegroundColor Green

# Build portable version if requested
if ($BuildPortable) {
    Write-Host "Building portable version..." -ForegroundColor Cyan
    
    $PortableDir = "Portable"
    $ZipFile = "Output\Cadence-Portable-1.0.0.zip"
    
    # Create portable directory
    if (Test-Path $PortableDir) {
        Remove-Item $PortableDir -Recurse -Force
    }
    New-Item -ItemType Directory -Path $PortableDir | Out-Null
    
    # Copy files
    Copy-Item "..\src\Cadence.App\bin\Release\net9.0-windows\*" $PortableDir -Recurse
    Copy-Item "..\src\Cadence.Cli\bin\Release\net9.0\cadence.exe" $PortableDir
    
    # Create zip
    if (Test-Path $ZipFile) {
        Remove-Item $ZipFile -Force
    }
    Compress-Archive -Path "$PortableDir\*" -DestinationPath $ZipFile
    
    Write-Host "Portable version built successfully!" -ForegroundColor Green
    Write-Host "Output: $ZipFile" -ForegroundColor Green
}

Write-Host "Done!" -ForegroundColor Green