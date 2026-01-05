# Quick Reference Guide

Quick commands and tips for common tasks when working with Theme Scheduler for Windows.

## Table of Contents
- [Development](#development)
- [Building](#building)
- [Testing](#testing)
- [Installer](#installer)
- [Troubleshooting](#troubleshooting)
- [File Locations](#file-locations)

---

## Development

### First Time Setup

```powershell
# Clone repository
git clone https://github.com/yourusername/theme-scheduler4win.git
cd theme-scheduler4win

# Restore NuGet packages
dotnet restore

# Open in Visual Studio
start ThemeScheduler4Win.sln

# Or open in VS Code
code .
```

### Run Application

```powershell
# Debug mode
dotnet run --project ThemeScheduler\ThemeScheduler.csproj

# Or press F5 in Visual Studio
```

### Generate New GUIDs

```powershell
# Generate 5 GUIDs for installer
1..5 | ForEach-Object { [guid]::NewGuid().ToString().ToUpper() }
```

---

## Building

### Quick Build

```powershell
# Debug build
dotnet build

# Release build
dotnet build -c Release

# Specific project
dotnet build ThemeScheduler\ThemeScheduler.csproj -c Release
```

### Clean Build

```powershell
# Clean all
dotnet clean

# Clean and rebuild
dotnet clean; dotnet build -c Release
```

### Platform-Specific Build

```powershell
# x64
dotnet build -c Release -r win-x64

# ARM64
dotnet build -c Release -r win-arm64
```

---

## Testing

### Manual Test Scenarios

#### Test Theme Switching
```powershell
# Check current theme (PowerShell)
Get-ItemProperty -Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize" -Name "AppsUseLightTheme"

# 0 = Dark, 1 = Light
```

#### Test Location Calculation
```csharp
// Example coordinates to test
Seattle:     47.6062, -122.3321
London:      51.5074, -0.1278
Tokyo:       35.6762, 139.6503
Sydney:      -33.8688, 151.2093
Reykjavik:   64.1466, -21.9426  // Extreme latitude
```

### Verify Settings File

```powershell
# Open settings in notepad
notepad "$env:APPDATA\ThemeScheduler\settings.json"

# View in PowerShell
Get-Content "$env:APPDATA\ThemeScheduler\settings.json" | ConvertFrom-Json | Format-List
```

---

## Installer

### Build Installer

```powershell
# Build application first
dotnet build ThemeScheduler\ThemeScheduler.csproj -c Release

# Build installer
dotnet build ThemeScheduler.Installer\ThemeScheduler.Installer.wixproj -c Release

# Output location
ls ThemeScheduler.Installer\bin\Release\*.msi
```

### Install/Uninstall

```powershell
# Install with logging
msiexec /i ThemeSchedulerSetup.msi /l*v install.log

# Install silently
msiexec /i ThemeSchedulerSetup.msi /quiet

# Uninstall
msiexec /x ThemeSchedulerSetup.msi /l*v uninstall.log
```

### Sign Installer

```powershell
# Sign MSI (requires certificate)
signtool sign /f "certificate.pfx" /p "password" /t http://timestamp.digicert.com ThemeSchedulerSetup.msi

# Verify signature
signtool verify /pa ThemeSchedulerSetup.msi
```

---

## Troubleshooting

### Common Build Errors

#### "Unable to find project output"
```powershell
# Solution: Build app before installer
dotnet build ThemeScheduler\ThemeScheduler.csproj -c Release
```

#### "TaskbarIcon not found"
```powershell
# Solution: Restore packages
dotnet restore
dotnet build
```

#### "WiX not found"
```powershell
# Solution: Install WiX
dotnet tool install --global wix
wix --version
```

### Runtime Issues

#### Application won't start
```powershell
# Check .NET version
dotnet --version

# Should be 8.0.x or later

# Check Windows version
winver
# Should be 10.0.17763 or later
```

#### Theme not switching
```powershell
# Verify registry access (PowerShell as Admin)
Get-Acl "HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize" | Format-List

# Check if key exists
Test-Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"
```

#### Sensor not detected
```powershell
# Check Device Manager for sensors
Get-PnpDevice -Class Sensor | Format-Table -AutoSize

# List WMI sensors
Get-WmiObject -Namespace root\wmi -Class WmiMonitorBrightness
```

### Reset Application

```powershell
# Delete settings file
Remove-Item "$env:APPDATA\ThemeScheduler\settings.json" -Force

# Delete entire settings folder
Remove-Item "$env:APPDATA\ThemeScheduler" -Recurse -Force

# Remove startup entry
Remove-ItemProperty -Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Run" -Name "ThemeScheduler" -ErrorAction SilentlyContinue
```

---

## File Locations

### Source Files

| Path | Description |
|------|-------------|
| `ThemeScheduler\Models\` | Data models and enums |
| `ThemeScheduler\ViewModels\` | MVVM view models |
| `ThemeScheduler\Views\` | XAML UI files |
| `ThemeScheduler\Services\` | Business logic services |
| `ThemeScheduler\Helpers\` | Utility classes |
| `ThemeScheduler\Resources\` | Icons and styles |

### Build Output

| Configuration | Path |
|---------------|------|
| Debug | `ThemeScheduler\bin\Debug\net8.0-windows\` |
| Release | `ThemeScheduler\bin\Release\net8.0-windows\` |
| Installer | `ThemeScheduler.Installer\bin\Release\` |

### Runtime Locations

| Item | Path |
|------|------|
| Executable | `%LOCALAPPDATA%\Programs\ThemeScheduler\ThemeScheduler.exe` |
| Settings | `%APPDATA%\ThemeScheduler\settings.json` |
| Startup Registry | `HKCU\Software\Microsoft\Windows\CurrentVersion\Run\ThemeScheduler` |
| Theme Registry | `HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize` |

---

## Quick Commands Reference

### PowerShell

```powershell
# Build and run
dotnet build; dotnet run --project ThemeScheduler

# Check if running
Get-Process ThemeScheduler -ErrorAction SilentlyContinue

# Kill if stuck
Stop-Process -Name ThemeScheduler -Force

# View current theme
(Get-ItemProperty -Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize").AppsUseLightTheme

# Set theme manually (0=Dark, 1=Light)
Set-ItemProperty -Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize" -Name "AppsUseLightTheme" -Value 0
Set-ItemProperty -Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize" -Name "SystemUsesLightTheme" -Value 0
```

### Git

```powershell
# Create feature branch
git checkout -b feature/your-feature-name

# Stage changes
git add .

# Commit
git commit -m "Add feature: description"

# Push to remote
git push origin feature/your-feature-name

# Create tag for release
git tag -a v1.0.0 -m "Release version 1.0.0"
git push origin v1.0.0
```

### Visual Studio

| Action | Shortcut |
|--------|----------|
| Build Solution | `Ctrl+Shift+B` |
| Start Debugging | `F5` |
| Start Without Debugging | `Ctrl+F5` |
| Clean Solution | `Ctrl+Shift+Delete` (custom) |
| Go To Definition | `F12` |
| Find All References | `Shift+F12` |
| Quick Find | `Ctrl+F` |
| Find in Files | `Ctrl+Shift+F` |

---

## Useful Tools

### Icon Creation
- **Favicon.io**: https://favicon.io/favicon-converter/
- **ICO Convert**: https://icoconvert.com/
- **Greenfish Icon Editor**: Free Windows icon editor

### Testing
- **VM for Testing**: Windows Sandbox or Hyper-V VM
- **Registry Editor**: `regedit`
- **Event Viewer**: `eventvwr.msc`
- **Process Monitor**: Sysinternals Process Monitor

### Development
- **VS Code Extensions**:
  - C# (Microsoft)
  - NuGet Package Manager
  - GitLens
  - Markdown All in One

---

## Emergency Commands

### Kill All Related Processes
```powershell
Get-Process | Where-Object {$_.Name -like "*Theme*"} | Stop-Process -Force
```

### Full Clean and Rebuild
```powershell
# Delete bin and obj folders
Get-ChildItem -Path . -Include bin,obj -Recurse -Directory | Remove-Item -Recurse -Force

# Restore and rebuild
dotnet restore
dotnet build -c Release
```

### Reset Windows Theme Manually
```powershell
# Force light theme
Set-ItemProperty -Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize" -Name "AppsUseLightTheme" -Value 1
Set-ItemProperty -Path "HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize" -Name "SystemUsesLightTheme" -Value 1

# Restart Windows Explorer
Stop-Process -Name explorer -Force
```

---

## Links

- [Main README](README.md)
- [Build Guide](BUILD.md)
- [Contributing](CONTRIBUTING.md)
- [Project Summary](PROJECT_SUMMARY.md)
- [Changelog](CHANGELOG.md)

**Need help?** Check the [Troubleshooting](#troubleshooting) section or open an issue on GitHub.
