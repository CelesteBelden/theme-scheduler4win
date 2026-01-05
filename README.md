# Theme Scheduler for Windows

[![.NET 8.0](https://img.shields.io/badge/.NET-8.0-512BD4)](https://dotnet.microsoft.com/)
[![Windows 10+](https://img.shields.io/badge/Windows-10%2B%20(1809)-0078D4)](https://www.microsoft.com/windows)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

A lightweight Windows application that automatically switches your system theme between light and dark modes based on time of day, ambient light conditions, or manual control.

## Features

🌅 **Sunrise/Sunset Mode** - Automatically switch themes based on your location's daylight hours

🌓 **Manual Mode** - Toggle between light and dark themes with a single click

💡 **Ambient Light Sensor** - Use your device's light sensor to adapt to your environment (if available)

🎯 **System Tray Integration** - Runs quietly in the background with easy access

🚀 **Startup Integration** - Launch automatically when Windows starts

⚙️ **Per-User Settings** - Each user can have their own preferences and location settings

## System Requirements

- **Operating System**: Windows 10 version 1809 (Build 17763) or later
- **Framework**: .NET 8.0 Runtime (bundled with installer)
- **Architecture**: x64 or ARM64
- **Permissions**: Standard user (no administrator rights required)

## Installation

1. Download the latest `ThemeSchedulerSetup.msi` from the [Releases](https://github.com/yourusername/theme-scheduler4win/releases) page
2. Run the installer
3. The installer will verify your Windows version compatibility
4. Choose installation options:
   - ✅ Launch and begin personalizing your theme
   - Add to Windows startup (optional)
5. Configure your preferences on first launch

### Installation Locations

- **Per-User** (default): `%LOCALAPPDATA%\Programs\ThemeScheduler\`
- **Settings**: `%APPDATA%\ThemeScheduler\settings.json`

## Quick Start

### First Launch

After installation, the Settings window will open automatically to guide you through setup:

1. **Choose Your Mode**:
   - **Sunrise/Sunset**: Enter your location (latitude/longitude or city)
   - **Manual**: Click the tray icon to toggle themes anytime
   - **Ambient Sensor**: Let your device adapt automatically (requires compatible hardware)

2. **Configure Options**:
   - Start with Windows (recommended)
   - Show notifications on theme change
   - Custom sunrise/sunset offsets

3. **Save and Start**: Your preferences are saved and theme scheduling begins immediately

### Using the System Tray

Right-click the tray icon for options:
- **Toggle Theme** - Switch between light and dark instantly
- **Mode** - Change between Sunrise/Sunset, Manual, or Sensor
- **Settings** - Open the configuration window
- **Exit** - Close the application

## Configuration

### Sunrise/Sunset Mode

Configure location-based theme switching:

```json
{
  "Mode": "SunriseSunset",
  "Location": {
    "Latitude": 47.6062,
    "Longitude": -122.3321,
    "CityName": "Seattle, WA"
  },
  "SunriseOffset": 0,
  "SunsetOffset": 0
}
```

**Offsets**: Adjust switching times (in minutes):
- Positive values = switch later
- Negative values = switch earlier
- Example: `SunriseOffset: 30` switches to light theme 30 minutes after actual sunrise

### Manual Mode

Simple toggle control - no automatic switching. Perfect for users who prefer full control.

### Ambient Light Sensor Mode

Requires a compatible ambient light sensor:

```json
{
  "Mode": "AmbientSensor",
  "LightThreshold": 50,
  "SensorInterval": 5000
}
```

**Light Threshold**: Lux value that triggers theme switch (default: 50 lux)
- Below threshold: Dark theme
- Above threshold: Light theme

**Sensor Interval**: How often to check sensor (milliseconds)

## Architecture

This application is built with:

- **WPF** - Modern Windows desktop UI framework
- **MVVM Pattern** - Clean separation of concerns
- **Dependency Injection** - Testable, maintainable code
- **WiX Toolset** - Professional Windows Installer

### Project Structure

```
theme-scheduler4win/
├── ThemeScheduler/              # Main WPF application
│   ├── Models/                  # Data models and enums
│   ├── ViewModels/              # MVVM view models
│   ├── Views/                   # XAML windows and controls
│   ├── Services/                # Business logic and system integration
│   └── Resources/               # Icons, styles, assets
└── ThemeScheduler.Installer/    # WiX installer project
```

See [ThemeScheduler/README.md](ThemeScheduler/README.md) for detailed application architecture.

## Development

### Prerequisites

- Visual Studio 2022 (17.8+) or JetBrains Rider
- .NET 8.0 SDK
- WiX Toolset v4 or v5
- Windows 10 SDK (10.0.22621.0 or later)

### Building from Source

```powershell
# Clone the repository
git clone https://github.com/yourusername/theme-scheduler4win.git
cd theme-scheduler4win

# Restore NuGet packages
dotnet restore

# Build the solution
dotnet build -c Release

# Run the application
dotnet run --project ThemeScheduler
```

### Building the Installer

```powershell
# Build the installer (requires WiX Toolset)
dotnet build ThemeScheduler.Installer\ThemeScheduler.Installer.wixproj -c Release

# Output: ThemeScheduler.Installer\bin\Release\ThemeSchedulerSetup.msi
```

See [ThemeScheduler.Installer/README.md](ThemeScheduler.Installer/README.md) for installer customization details.

## How It Works

### Theme Switching Mechanism

The application modifies Windows registry keys to change the system theme:

```
HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize
├── AppsUseLightTheme (DWORD)   → 0 = Dark, 1 = Light
└── SystemUsesLightTheme (DWORD) → 0 = Dark, 1 = Light
```

After updating the registry, it broadcasts a `WM_SETTINGCHANGE` message to notify all running applications.

### Sunrise/Sunset Calculation

Uses the **CoordinateSharp** library with astronomical algorithms to calculate precise sunrise/sunset times based on:
- Latitude/Longitude coordinates
- Current date
- Timezone information

Calculations are cached daily and recalculated at midnight.

### Ambient Light Sensor

Leverages Windows Runtime APIs (`Windows.Devices.Sensors.LightSensor`) to access hardware sensors. Falls back gracefully on devices without sensors.

## Troubleshooting

### Application won't start

**Check Windows version**: Run `winver` and ensure you're on Build 17763 or later.

### Theme doesn't switch

1. Verify Windows theme permissions (shouldn't require admin)
2. Check Settings → Personalization → Colors is set to "Choose your mode"
3. Review application logs in `%APPDATA%\ThemeScheduler\logs\`

### Location not working

- Verify latitude/longitude values are valid (-90 to 90, -180 to 180)
- Check internet connectivity if using city lookup
- Try entering coordinates manually

### Sensor not detected

- Many desktop PCs don't have ambient light sensors
- Check Device Manager → Sensors for available hardware
- Fall back to Sunrise/Sunset or Manual mode

## Privacy & Permissions

**This application does NOT**:
- Send data to external servers
- Track usage or analytics
- Require administrator privileges
- Access personal files or data

**This application DOES**:
- Modify registry keys for theme settings (user-level only)
- Store preferences locally in AppData
- Request location permission (optional, for sunrise/sunset calculations)
- Access ambient light sensor (optional, if available)

All data stays on your device.

## Contributing

Contributions are welcome! Please feel free to submit issues or pull requests.

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Acknowledgments

- **Hardcodet.NotifyIcon.Wpf** - System tray functionality
- **CoordinateSharp** - Sunrise/sunset calculations
- **CommunityToolkit.Mvvm** - MVVM helpers
- **WiX Toolset** - Professional installers

## Support

- 📖 [Documentation](https://github.com/yourusername/theme-scheduler4win/wiki)
- 🐛 [Report Bug](https://github.com/yourusername/theme-scheduler4win/issues)
- 💡 [Request Feature](https://github.com/yourusername/theme-scheduler4win/issues)

---

**Made with ❤️ for Windows users who love both light and dark themes**
