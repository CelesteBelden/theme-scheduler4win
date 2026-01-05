# Setup Checklist - Theme Scheduler for Windows

Before building and deploying your Theme Scheduler application, complete these setup tasks.

## ✅ Pre-Build Checklist

### 1. Generate Installer GUIDs ⚠️ CRITICAL

The WiX installer requires unique GUIDs. Generate them **once** and never change the UpgradeCode.

```powershell
# Run this to generate 5 GUIDs
1..5 | ForEach-Object { 
    Write-Host "GUID $_`: " -NoNewline -ForegroundColor Cyan
    [guid]::NewGuid().ToString().ToUpper() 
}
```

**Update these locations in** `ThemeScheduler.Installer\Product.wxs`:

- [ ] Line ~20: `UpgradeCode="PUT-YOUR-GUID-HERE"` → Replace with GUID #1 **[SAVE THIS - NEVER CHANGE]**
- [ ] Line ~70: Component `ThemeSchedulerExe` → Replace with GUID #2
- [ ] Line ~90: Component `ApplicationFiles` → Replace with GUID #3
- [ ] Line ~100: Component `IconFiles` → Replace with GUID #4
- [ ] Line ~110: Component `StartMenuShortcut` → Replace with GUID #5

Example:
```xml
<Product Id="*"
         ...
         UpgradeCode="A1B2C3D4-E5F6-7890-ABCD-EF1234567890">
```

### 2. Create Application Icons

Create three .ico files and place in `ThemeScheduler\Resources\Icons\`:

- [ ] **app-icon.ico** - Main application icon
  - Sizes: 16x16, 32x32, 48x48, 256x256
  - Design: Day/night or theme-related imagery
  
- [ ] **tray-light.ico** - System tray icon (light theme)
  - Sizes: 16x16, 32x32
  - Design: Simple, visible on light backgrounds
  
- [ ] **tray-dark.ico** - System tray icon (dark theme)
  - Sizes: 16x16, 32x32
  - Design: Simple, visible on dark backgrounds

**Tool recommendations**:
- Online: https://favicon.io/favicon-converter/
- Software: IcoFX, GIMP with ICO plugin

**If you don't have icons yet**, you can:
- Use placeholder icons temporarily (build will fail without any icons)
- Find free icons: https://www.flaticon.com, https://icons8.com
- Hire a designer on Fiverr ($5-20)

### 3. Customize Branding

Update these files with your information:

#### `ThemeScheduler\ThemeScheduler.csproj`
- [ ] Line 10: `<Authors>Your Name</Authors>`
- [ ] Line 11: `<Company>Your Company</Company>`
- [ ] Line 13: `<Copyright>Copyright © 2026</Copyright>`

#### `ThemeScheduler.Installer\Product.wxs`
- [ ] Line 18: `Manufacturer="Your Company Name"`
- [ ] Line 29: `Manufacturer="Your Company Name"`

#### `README.md`
- [ ] Line 4: Update badge links with your GitHub username
- [ ] Line 41: Installation download URL
- [ ] All occurrences: `yourusername` → your actual username

#### `LICENSE`
- [ ] Line 3: `Copyright (c) 2026 Your Name/Company`

### 4. Update Links and URLs

Replace placeholder URLs with your actual links:

- [ ] `README.md`: GitHub repository URL
- [ ] `ThemeScheduler.Installer\Product.wxs`: Help and info URLs (lines ~32-33)
- [ ] `CONTRIBUTING.md`: GitHub Issues and Discussions links
- [ ] `BUILD.md`: Repository clone URL

Example:
```markdown
https://github.com/your-github-username/theme-scheduler4win
```

### 5. Verify Prerequisites

Ensure you have all required tools installed:

```powershell
# Check .NET SDK
dotnet --version
# Should output: 8.0.x or later

# Check WiX Toolset
wix --version
# Should output: 4.x.x or 5.x.x

# Check Git
git --version
# Should output: 2.x.x or later
```

- [ ] .NET 8.0 SDK installed
- [ ] WiX Toolset installed (`dotnet tool install --global wix`)
- [ ] Visual Studio 2022 or Rider (optional)
- [ ] Git installed

---

## ✅ Build Checklist

### First Build

```powershell
# Navigate to project folder
cd c:\Users\celes\repos\theme-scheduler4win

# Restore NuGet packages
dotnet restore

# Build application (Debug)
dotnet build ThemeScheduler\ThemeScheduler.csproj

# Run to test
dotnet run --project ThemeScheduler\ThemeScheduler.csproj
```

**Verify**:
- [ ] Application builds without errors
- [ ] System tray icon appears
- [ ] Settings window opens
- [ ] Application closes cleanly

### Release Build

```powershell
# Build application (Release)
dotnet build ThemeScheduler\ThemeScheduler.csproj -c Release

# Build installer
dotnet build ThemeScheduler.Installer\ThemeScheduler.Installer.wixproj -c Release
```

**Check output**:
- [ ] `ThemeScheduler\bin\Release\net8.0-windows\ThemeScheduler.exe` exists
- [ ] `ThemeScheduler.Installer\bin\Release\ThemeSchedulerSetup.msi` exists

---

## ✅ Testing Checklist

### Manual Testing

Test the **executable** before creating installer:

- [ ] Run `ThemeScheduler.exe` from Release folder
- [ ] System tray icon appears and responds to clicks
- [ ] Context menu shows all options
- [ ] Settings window opens via context menu
- [ ] All three modes available (Manual, Sunrise/Sunset, Sensor)
- [ ] Manual toggle works (theme switches)
- [ ] Sunrise/Sunset mode accepts location input
- [ ] Sensor mode shows availability status
- [ ] Save button in settings works
- [ ] Application survives restart (settings persist)
- [ ] Startup checkbox adds/removes registry key

### Installer Testing

Test the **MSI installer**:

```powershell
# Install
msiexec /i ThemeSchedulerSetup.msi /l*v install.log

# Verify installation
Test-Path "$env:LOCALAPPDATA\Programs\ThemeScheduler\ThemeScheduler.exe"

# Uninstall
msiexec /x ThemeSchedulerSetup.msi /l*v uninstall.log
```

- [ ] Installer runs without errors
- [ ] License agreement displays
- [ ] Installation completes successfully
- [ ] Application appears in Start Menu
- [ ] Launch checkbox works (app opens after install)
- [ ] Application runs from installed location
- [ ] Add/Remove Programs shows correct entry
- [ ] Uninstaller removes all files
- [ ] Settings preserved during upgrade

### Windows Version Testing

Test on different Windows versions if possible:

- [ ] Windows 10 version 1809 (Build 17763) - Minimum
- [ ] Windows 10 version 22H2 - Latest Win10
- [ ] Windows 11 21H2 - Latest Win11
- [ ] Installer **blocks** on Windows 8.1 or earlier

---

## ✅ Pre-Release Checklist

Before publishing your first release:

### Documentation

- [ ] README.md is complete and accurate
- [ ] BUILD.md build instructions verified
- [ ] CONTRIBUTING.md guidelines finalized
- [ ] CHANGELOG.md has v1.0.0 entry
- [ ] All placeholder URLs replaced
- [ ] LICENSE is correct

### Code Quality

- [ ] No compiler warnings in Release build
- [ ] No TODO or HACK comments in code
- [ ] All public APIs have XML documentation
- [ ] Code follows C# conventions

### Legal

- [ ] License file included (MIT or your choice)
- [ ] Copyright notices updated with current year
- [ ] EULA in installer is appropriate
- [ ] No proprietary code or assets included

### Optional Enhancements

These are optional but recommended:

- [ ] Code signing certificate acquired
- [ ] Executable and MSI signed
- [ ] Custom app icons created (not placeholders)
- [ ] Version number finalized (1.0.0)
- [ ] GitHub repository created
- [ ] README badges configured

---

## ✅ Deployment Checklist

### GitHub Repository Setup

```powershell
# Initialize Git (if not done)
cd c:\Users\celes\repos\theme-scheduler4win
git init
git add .
git commit -m "Initial commit - Theme Scheduler v1.0.0"

# Add remote and push
git remote add origin https://github.com/yourusername/theme-scheduler4win.git
git branch -M main
git push -u origin main

# Create release tag
git tag -a v1.0.0 -m "Release version 1.0.0"
git push origin v1.0.0
```

- [ ] Repository created on GitHub
- [ ] Code pushed to main branch
- [ ] README displays correctly
- [ ] .gitignore working (no bin/obj folders)
- [ ] Release tag created (v1.0.0)

### GitHub Release

1. Go to: `https://github.com/yourusername/theme-scheduler4win/releases/new`
2. Select tag: `v1.0.0`
3. Title: `Theme Scheduler v1.0.0`
4. Description: Copy from CHANGELOG.md
5. Attach files:
   - [ ] `ThemeSchedulerSetup.msi`
   - [ ] `ThemeScheduler-v1.0.0.zip` (optional source archive)
6. [ ] Mark as "Latest release"
7. [ ] Publish release

### Post-Release

- [ ] Test download link from GitHub
- [ ] Install from downloaded MSI
- [ ] Update README with actual download link
- [ ] Announce on social media / forums (optional)
- [ ] Monitor GitHub Issues for bug reports

---

## ⚠️ Common Mistakes to Avoid

1. **Forgetting to replace GUIDs** - Installer will fail or behave unpredictably
2. **Changing UpgradeCode after release** - Breaks upgrade path for users
3. **Missing icon files** - Build will fail
4. **Not testing on clean machine** - May work on dev machine but fail elsewhere
5. **Hardcoding paths** - Use environment variables (`%APPDATA%`, etc.)
6. **Not signing code** - Users will see security warnings
7. **Forgetting to update version numbers** - Confusing for users and upgrade logic

---

## 📋 Final Pre-Build Command

Run this to check if you're ready:

```powershell
# Check all prerequisites
$checks = @{
    "GUIDs in Product.wxs" = (Select-String -Path "ThemeScheduler.Installer\Product.wxs" -Pattern "PUT-YOUR-GUID-HERE").Matches.Count -eq 0
    "app-icon.ico exists" = Test-Path "ThemeScheduler\Resources\Icons\app-icon.ico"
    "tray-light.ico exists" = Test-Path "ThemeScheduler\Resources\Icons\tray-light.ico"
    "tray-dark.ico exists" = Test-Path "ThemeScheduler\Resources\Icons\tray-dark.ico"
    ".NET SDK installed" = (dotnet --version) -match "^8\."
    "WiX installed" = (wix --version) -ne $null
}

$checks.GetEnumerator() | ForEach-Object {
    $status = if ($_.Value) { "✅" } else { "❌" }
    Write-Host "$status $($_.Key)"
}

$allGood = $checks.Values | Where-Object { $_ -eq $false } | Measure-Object | Select-Object -ExpandProperty Count
if ($allGood -eq 0) {
    Write-Host "`n✅ All checks passed! Ready to build." -ForegroundColor Green
} else {
    Write-Host "`n⚠️ Some checks failed. Review the list above." -ForegroundColor Yellow
}
```

---

## 🎯 Quick Start Build

Once all checklist items are complete:

```powershell
# Full build process
dotnet clean -c Release
dotnet restore
dotnet build ThemeScheduler\ThemeScheduler.csproj -c Release
dotnet build ThemeScheduler.Installer\ThemeScheduler.Installer.wixproj -c Release

# Test install
msiexec /i ThemeScheduler.Installer\bin\Release\ThemeSchedulerSetup.msi
```

**Success!** 🎉 Your Theme Scheduler installer is ready for distribution.

---

## Need Help?

- See [BUILD.md](BUILD.md) for detailed build instructions
- See [QUICKREF.md](QUICKREF.md) for command reference
- See [CONTRIBUTING.md](CONTRIBUTING.md) for development guidelines

**Questions?** Open an issue on GitHub or check the documentation.
