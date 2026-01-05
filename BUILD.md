# Building Theme Scheduler for Windows

This guide walks you through building the Theme Scheduler application and installer from source.

## Prerequisites

### Required Software

1. **.NET 8.0 SDK** (or later)
   ```powershell
   # Check if installed
   dotnet --version
   
   # Download from: https://dotnet.microsoft.com/download
   ```

2. **Visual Studio 2022** (recommended) or **JetBrains Rider**
   - Workload: ".NET Desktop Development"
   - Component: "WPF"

3. **WiX Toolset v4 or v5** (for installer)
   ```powershell
   # Install WiX CLI
   dotnet tool install --global wix
   
   # Verify installation
   wix --version
   ```

4. **Git** (for version control)

### Optional Tools

- **IcoFX** or **GIMP** - For creating custom icons
- **Visual Studio Code** - For quick edits
- **PowerShell 7+** - Enhanced scripting

## Initial Setup

### 1. Clone or Download Repository

```powershell
git clone https://github.com/yourusername/theme-scheduler4win.git
cd theme-scheduler4win
```

### 2. Generate GUIDs for Installer

The installer requires stable GUIDs. Generate them once and update `Product.wxs`:

```powershell
# Generate 5 GUIDs
1..5 | ForEach-Object { [guid]::NewGuid().ToString().ToUpper() }
```

Update these locations in [ThemeScheduler.Installer/Product.wxs](ThemeScheduler.Installer/Product.wxs):
- `UpgradeCode` (line ~20) - **NEVER CHANGE AFTER FIRST RELEASE**
- Component GUIDs (search for "PUT-YOUR-GUID-HERE")

### 3. Create Icons

Create .ico files and place them in `ThemeScheduler/Resources/Icons/`:
- `app-icon.ico` - Main application icon
- `tray-light.ico` - Tray icon for light mode
- `tray-dark.ico` - Tray icon for dark mode

See [ThemeScheduler/Resources/Icons/README.md](ThemeScheduler/Resources/Icons/README.md) for specifications.

### 4. Restore NuGet Packages

```powershell
dotnet restore
```

## Building the Application

### Debug Build

```powershell
# Build the application
dotnet build ThemeScheduler\ThemeScheduler.csproj -c Debug

# Run the application
dotnet run --project ThemeScheduler\ThemeScheduler.csproj
```

Or in Visual Studio:
1. Open `ThemeScheduler4Win.sln`
2. Set `ThemeScheduler` as startup project
3. Press `F5` to build and run

### Release Build

```powershell
# Build optimized release version
dotnet build ThemeScheduler\ThemeScheduler.csproj -c Release

# Output location: ThemeScheduler\bin\Release\net8.0-windows\
```

### Platform-Specific Builds

```powershell
# x64 build
dotnet build ThemeScheduler\ThemeScheduler.csproj -c Release -r win-x64

# ARM64 build (for Windows on ARM)
dotnet build ThemeScheduler\ThemeScheduler.csproj -c Release -r win-arm64
```

## Building the Installer

### Prerequisites Check

Ensure the application builds successfully first:

```powershell
dotnet build ThemeScheduler\ThemeScheduler.csproj -c Release
```

### Build MSI Installer

#### Using Command Line

```powershell
# Build the installer
dotnet build ThemeScheduler.Installer\ThemeScheduler.Installer.wixproj -c Release

# Output: ThemeScheduler.Installer\bin\Release\ThemeSchedulerSetup.msi
```

#### Using Visual Studio

1. Right-click `ThemeScheduler.Installer` project
2. Select "Build"
3. Check Output window for build messages
4. Find MSI in `ThemeScheduler.Installer\bin\Release\`

### Testing the Installer

```powershell
# Install with logging
msiexec /i ThemeScheduler.Installer\bin\Release\ThemeSchedulerSetup.msi /l*v install.log

# Uninstall with logging
msiexec /x ThemeScheduler.Installer\bin\Release\ThemeSchedulerSetup.msi /l*v uninstall.log
```

## Build Troubleshooting

### Common Issues

#### Error: "Unable to find referenced project output"

**Cause**: Application not built before installer

**Solution**:
```powershell
dotnet build ThemeScheduler\ThemeScheduler.csproj -c Release
dotnet build ThemeScheduler.Installer\ThemeScheduler.Installer.wixproj -c Release
```

#### Error: "ICE validation errors"

**Cause**: WiX installer validation issues

**Solution**: Review `Product.wxs` for missing GUIDs or invalid paths

#### Error: "Icon file not found"

**Cause**: Missing .ico files in Resources/Icons/

**Solution**: Create placeholder icons or use existing ones

#### Error: "The type 'TaskbarIcon' was not found"

**Cause**: Hardcodet.NotifyIcon.Wpf package not restored

**Solution**:
```powershell
dotnet restore
dotnet build
```

### Build Configuration Issues

If builds fail, check:

1. **.NET SDK version**:
   ```powershell
   dotnet --list-sdks
   # Should show 8.0.x or later
   ```

2. **WiX installation**:
   ```powershell
   wix --version
   ```

3. **Project references**:
   Ensure GUIDs in `.sln` match those in `.csproj` and `.wixproj`

## Packaging for Distribution

### 1. Build Release Version

```powershell
# Clean previous builds
dotnet clean -c Release

# Build application
dotnet build ThemeScheduler\ThemeScheduler.csproj -c Release

# Build installer
dotnet build ThemeScheduler.Installer\ThemeScheduler.Installer.wixproj -c Release
```

### 2. Code Signing (Recommended)

Sign the executable and installer to avoid security warnings:

```powershell
# Sign the .exe
signtool sign /f "certificate.pfx" /p "password" /t http://timestamp.digicert.com `
    ThemeScheduler\bin\Release\net8.0-windows\ThemeScheduler.exe

# Rebuild installer with signed .exe
dotnet build ThemeScheduler.Installer\ThemeScheduler.Installer.wixproj -c Release

# Sign the .msi
signtool sign /f "certificate.pfx" /p "password" /t http://timestamp.digicert.com `
    ThemeScheduler.Installer\bin\Release\ThemeSchedulerSetup.msi
```

### 3. Create Release Package

```powershell
# Create distribution folder
New-Item -ItemType Directory -Force -Path ".\dist"

# Copy installer
Copy-Item "ThemeScheduler.Installer\bin\Release\ThemeSchedulerSetup.msi" ".\dist\"

# Copy README and LICENSE
Copy-Item "README.md" ".\dist\"
Copy-Item "LICENSE" ".\dist\" -ErrorAction SilentlyContinue

# Create ZIP archive
Compress-Archive -Path ".\dist\*" -DestinationPath ".\ThemeScheduler-v1.0.0.zip"
```

### 4. Verify Package

Test the installer on a clean machine or VM:
- Windows 10 version 1809 (minimum)
- Windows 11 (recommended)
- Without .NET 8.0 pre-installed (to verify runtime dependencies)

## Continuous Integration (Optional)

### GitHub Actions Example

Create `.github/workflows/build.yml`:

```yaml
name: Build and Package

on:
  push:
    branches: [ main ]
    tags: [ 'v*' ]

jobs:
  build:
    runs-on: windows-latest
    
    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: 8.0.x
    
    - name: Install WiX
      run: dotnet tool install --global wix
    
    - name: Restore dependencies
      run: dotnet restore
    
    - name: Build Application
      run: dotnet build ThemeScheduler\ThemeScheduler.csproj -c Release
    
    - name: Build Installer
      run: dotnet build ThemeScheduler.Installer\ThemeScheduler.Installer.wixproj -c Release
    
    - name: Upload Installer
      uses: actions/upload-artifact@v3
      with:
        name: installer
        path: ThemeScheduler.Installer\bin\Release\*.msi
```

## Version Management

Update version numbers in these files before building a release:

1. **ThemeScheduler.csproj**: `<Version>1.0.0</Version>`
2. **Product.wxs**: `Version="1.0.0.0"`
3. **README.md**: Update version references
4. **Git tag**: `git tag -a v1.0.0 -m "Release v1.0.0"`

## Performance Optimization

### For Smaller Executable

```powershell
# Publish as self-contained with trimming
dotnet publish ThemeScheduler\ThemeScheduler.csproj -c Release -r win-x64 --self-contained true /p:PublishTrimmed=true /p:PublishSingleFile=true
```

**Note**: Test thoroughly after trimming, as it may remove required dependencies.

## Next Steps

After successful build:

1. **Test thoroughly** on target Windows versions
2. **Create GitHub release** with installer and changelog
3. **Document known issues** in GitHub Issues
4. **Set up auto-updates** (future enhancement)

## Resources

- [.NET Build Documentation](https://docs.microsoft.com/dotnet/core/tools/dotnet-build)
- [WiX Toolset Documentation](https://wixtoolset.org/docs/)
- [Code Signing Guide](https://docs.microsoft.com/windows/win32/seccrypto/signtool)
- [Windows Installer Best Practices](https://docs.microsoft.com/windows/win32/msi/windows-installer-best-practices)

## Getting Help

- **Issues**: [GitHub Issues](https://github.com/yourusername/theme-scheduler4win/issues)
- **Discussions**: [GitHub Discussions](https://github.com/yourusername/theme-scheduler4win/discussions)
- **Documentation**: [Wiki](https://github.com/yourusername/theme-scheduler4win/wiki)
