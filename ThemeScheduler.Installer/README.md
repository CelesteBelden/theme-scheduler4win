# ThemeScheduler Installer

WiX Toolset installer for Theme Scheduler for Windows.

## Overview

This project builds a professional Windows Installer (.msi) package with:
- ✅ Windows version validation (requires Windows 10 Build 17763+)
- ✅ Per-user installation (no admin rights needed)
- ✅ Launch checkbox on completion
- ✅ Windows startup integration option
- ✅ Clean uninstallation
- ✅ Add/Remove Programs integration

## Installer Features

### Installation Modes

**Per-User Installation** (Default):
- **Location**: `%LOCALAPPDATA%\Programs\ThemeScheduler\`
- **Registry**: `HKEY_CURRENT_USER`
- **Requirements**: Standard user permissions (no UAC prompt)
- **Settings**: Stored per-user in `%APPDATA%\ThemeScheduler\`

**Per-Machine Installation** (Optional):
- **Location**: `C:\Program Files\ThemeScheduler\`
- **Registry**: `HKEY_LOCAL_MACHINE`
- **Requirements**: Administrator privileges
- **Settings**: Still stored per-user

> **Recommendation**: Use per-user installation for theme preference applications, as each user has unique preferences.

### Launch Options

The installer completion screen includes:

1. **"Launch Theme Scheduler and begin personalizing"** (checked by default)
   - Immediately opens the application
   - Shows Settings window for first-run setup
   - Minimizes to tray after configuration

2. **"Add to Windows startup"** (optional)
   - Creates registry entry: `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`
   - Application launches automatically at login
   - Can be disabled later in Settings

### OS Version Check

The installer validates Windows compatibility before installation:

```xml
<Launch Condition="VersionNT >= 603" 
        Message="This application requires Windows 10 version 1809 (Build 17763) or later." />
```

**Supported Windows Versions**:
- ✅ Windows 10 version 1809+ (Build 17763)
- ✅ Windows 11 (all versions)
- ❌ Windows 8.1 and earlier (dark mode not available)

## Project Structure

```
ThemeScheduler.Installer/
├── Product.wxs                   # Main installer definition
├── Bundle.wxs                    # (Optional) Bootstrapper with .NET runtime
├── License.rtf                   # End-User License Agreement
└── Resources/
    └── Banner.png                # Installer UI banner (493×58 px)
```

## Building the Installer

### Prerequisites

1. **WiX Toolset v4 or v5**:
   ```powershell
   dotnet tool install --global wix
   ```

2. **Visual Studio 2022** with:
   - .NET 8.0 SDK
   - WiX Toolset Extension

3. **ThemeScheduler Application** built in Release mode

### Build Commands

#### Using Visual Studio

1. Set Solution Configuration to **Release**
2. Right-click `ThemeScheduler.Installer` project → **Build**
3. Output: `ThemeScheduler.Installer\bin\Release\ThemeSchedulerSetup.msi`

#### Using Command Line

```powershell
# Build the application first
dotnet build ThemeScheduler\ThemeScheduler.csproj -c Release

# Build the installer
dotnet build ThemeScheduler.Installer\ThemeScheduler.Installer.wixproj -c Release
```

#### Build Output

- **MSI File**: `ThemeSchedulerSetup.msi` (~5-10 MB)
- **PDB File**: `ThemeSchedulerSetup.wixpdb` (for debugging)

## WiX Source (Product.wxs)

### Key Components

#### Product Definition

```xml
<Product Id="*" 
         Name="Theme Scheduler for Windows" 
         Language="1033" 
         Version="1.0.0.0" 
         Manufacturer="Your Company" 
         UpgradeCode="PUT-GUID-HERE">
```

**Important**: Generate a stable `UpgradeCode` GUID and never change it. This enables proper upgrades.

```powershell
# Generate UpgradeCode (run once, save the result)
[guid]::NewGuid().ToString().ToUpper()
```

#### Package Configuration

```xml
<Package InstallerVersion="500" 
         Compressed="yes" 
         InstallScope="perUser"
         Description="Automatic Windows theme scheduler"
         Comments="Switch between light and dark themes automatically" />
```

**InstallScope Options**:
- `perUser` - No admin required, `%LOCALAPPDATA%` install
- `perMachine` - Requires admin, `Program Files` install

#### Installation Directory

```xml
<Property Id="INSTALLFOLDER">
    <DirectoryRef Id="LocalAppDataFolder">
        <Directory Id="INSTALLFOLDER" Name="Programs">
            <Directory Id="APPFOLDER" Name="ThemeScheduler" />
        </Directory>
    </DirectoryRef>
</Property>
```

**Per-User**: `LocalAppDataFolder` = `%LOCALAPPDATA%`  
**Per-Machine**: Use `ProgramFilesFolder` instead

#### File Components

```xml
<ComponentGroup Id="ProductComponents" Directory="APPFOLDER">
    <Component Id="ThemeSchedulerExe">
        <File Id="ThemeSchedulerExe" 
              Source="$(var.ThemeScheduler.TargetPath)" 
              KeyPath="yes" />
    </Component>
    <Component Id="Dependencies">
        <File Source="$(var.ThemeScheduler.TargetDir)*.dll" />
        <File Source="$(var.ThemeScheduler.TargetDir)*.json" />
    </Component>
</ComponentGroup>
```

#### Shortcuts

```xml
<DirectoryRef Id="StartMenuFolder">
    <Component Id="StartMenuShortcut">
        <Shortcut Id="StartMenuShortcut" 
                  Name="Theme Scheduler" 
                  Target="[APPFOLDER]ThemeScheduler.exe"
                  WorkingDirectory="APPFOLDER" 
                  Icon="AppIcon.ico" />
        <RemoveFolder Id="RemoveStartMenuFolder" On="uninstall" />
        <RegistryValue Root="HKCU" 
                       Key="Software\ThemeScheduler" 
                       Name="Installed" 
                       Type="integer" 
                       Value="1" 
                       KeyPath="yes" />
    </Component>
</DirectoryRef>
```

#### Launch Checkbox

```xml
<Property Id="WIXUI_EXITDIALOGOPTIONALCHECKBOXTEXT" 
          Value="Launch Theme Scheduler and begin personalizing" />
<Property Id="WIXUI_EXITDIALOGOPTIONALCHECKBOX" Value="1" />

<CustomAction Id="LaunchApplication" 
              FileKey="ThemeSchedulerExe"
              ExeCommand="" 
              Execute="immediate" 
              Impersonate="yes" 
              Return="asyncNoWait" />

<InstallExecuteSequence>
    <Custom Action="LaunchApplication" After="InstallFinalize">
        WIXUI_EXITDIALOGOPTIONALCHECKBOX = 1 and NOT Installed
    </Custom>
</InstallExecuteSequence>
```

#### Startup Integration

Option 1: **Installer checkbox** (adds registry key during install):

```xml
<Property Id="ADDTOSTARTU" Value="0" />

<Component Id="StartupRegistryKey">
    <Condition>ADDTOSTARTUP = 1</Condition>
    <RegistryValue Root="HKCU"
                   Key="Software\Microsoft\Windows\CurrentVersion\Run"
                   Name="ThemeScheduler"
                   Value="[APPFOLDER]ThemeScheduler.exe"
                   Type="string" />
</Component>
```

Option 2: **Application manages** (preferred - more flexibility):
- User enables in Settings window
- Application adds/removes registry key directly
- Better user experience

#### Upgrade Logic

```xml
<MajorUpgrade DowngradeErrorMessage="A newer version is already installed."
              AllowSameVersionUpgrades="yes" />
```

Enables:
- Automatic detection of previous versions
- Clean upgrade (uninstall old, install new)
- Preserve user settings

### UI Dialogs

Use WiX standard dialog sets:

```xml
<UIRef Id="WixUI_Minimal" />
<!-- or -->
<UIRef Id="WixUI_InstallDir" />
```

**WixUI_Minimal**: Simple welcome → install → complete flow  
**WixUI_InstallDir**: Adds folder selection dialog

Customize the completion dialog:

```xml
<UI>
    <Publish Dialog="ExitDialog" Control="Finish" Event="DoAction" Value="LaunchApplication">
        WIXUI_EXITDIALOGOPTIONALCHECKBOX = 1 and NOT Installed
    </Publish>
</UI>
```

## Testing the Installer

### Installation Test

```powershell
# Install
msiexec /i ThemeSchedulerSetup.msi /l*v install.log

# Install with logging and UI
msiexec /i ThemeSchedulerSetup.msi /l*v install.log /qf

# Quiet install (no UI)
msiexec /i ThemeSchedulerSetup.msi /quiet /l*v install.log
```

### Uninstallation Test

```powershell
# Uninstall via MSI
msiexec /x ThemeSchedulerSetup.msi /l*v uninstall.log

# Uninstall via Product Code
msiexec /x {PRODUCT-GUID} /l*v uninstall.log
```

### Validation Checklist

- [ ] Installer runs on Windows 10 1809+
- [ ] Installer blocks on older Windows versions
- [ ] Files installed to correct location
- [ ] Start menu shortcut created
- [ ] Launch checkbox launches application
- [ ] Application shows Settings on first run
- [ ] Add/Remove Programs entry appears
- [ ] Uninstaller removes all files
- [ ] Settings preserved during upgrade
- [ ] Registry cleanup on uninstall

## Advanced: Bundled .NET Runtime

To avoid requiring users to install .NET separately, create a bootstrapper:

### Bundle.wxs

```xml
<Bundle Name="Theme Scheduler" 
        Version="1.0.0.0" 
        Manufacturer="Your Company"
        UpgradeCode="PUT-DIFFERENT-GUID-HERE">
    
    <BootstrapperApplicationRef Id="WixStandardBootstrapperApplication.RtfLicense">
        <bal:WixStandardBootstrapperApplication 
            LicenseFile="License.rtf"
            LogoFile="Logo.png" />
    </BootstrapperApplicationRef>

    <Chain>
        <!-- Install .NET 8.0 Desktop Runtime if missing -->
        <PackageGroupRef Id="NetFx80Runtime" />
        
        <!-- Install the application -->
        <MsiPackage SourceFile="$(var.ThemeScheduler.Installer.TargetPath)" />
    </Chain>
</Bundle>
```

**Considerations**:
- Larger download size (~150 MB with runtime)
- Simpler user experience (one-click install)
- Requires WiX Burn bootstrapper

## Signing the Installer

### Why Sign?

- Removes "Unknown Publisher" warnings
- Builds user trust
- Required for some enterprise deployments
- Prevents tampering

### How to Sign

```powershell
# Sign the MSI
signtool sign /f "certificate.pfx" /p "password" /t http://timestamp.digicert.com ThemeSchedulerSetup.msi

# Verify signature
signtool verify /pa ThemeSchedulerSetup.msi
```

**Certificate Options**:
- **Self-signed** (testing only)
- **Commercial CA** ($100-400/year) - DigiCert, Sectigo, etc.
- **EV Certificate** (best) - No SmartScreen warnings

## Troubleshooting

### Build Errors

**Error: Unable to find referenced file**
- Ensure ThemeScheduler project builds successfully first
- Check `$(var.ThemeScheduler.TargetPath)` resolves correctly

**Error: Multiple components installing to same file**
- Review file harvest patterns
- Use unique Component IDs

### Installation Errors

**Error 2762: Cannot write registry value**
- Check HKCU vs HKLM scope matches InstallScope
- Verify user has permission

**Installation succeeds but app won't launch**
- Check .NET 8.0 Runtime is installed
- Review Windows Event Viewer logs

### Upgrade Issues

**Side-by-side installations instead of upgrade**
- Verify `UpgradeCode` is consistent across versions
- Ensure `MajorUpgrade` element is present

## Resources

- [WiX Toolset Documentation](https://wixtoolset.org/docs/)
- [WiX Tutorial](https://www.firegiant.com/wix/tutorial/)
- [Windows Installer Best Practices](https://docs.microsoft.com/windows/win32/msi/windows-installer-best-practices)
- [Code Signing Guide](https://docs.microsoft.com/windows/win32/seccrypto/signtool)

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0.0   | 2026-01-04 | Initial release |

---

For application details, see [../ThemeScheduler/README.md](../ThemeScheduler/README.md)
