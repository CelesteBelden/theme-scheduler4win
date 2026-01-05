# ThemeScheduler Application

The main WPF application for Theme Scheduler for Windows.

## Architecture

This application follows the **MVVM (Model-View-ViewModel)** pattern with **Dependency Injection** for loose coupling and testability.

### Project Structure

```
ThemeScheduler/
├── App.xaml                      # Application entry point and resources
├── App.xaml.cs                   # DI container setup and app lifecycle
│
├── Models/                       # Data models and enums
│   ├── ThemeMode.cs              # Enum: Light, Dark, Auto
│   ├── ScheduleMode.cs           # Enum: SunriseSunset, Manual, AmbientSensor
│   ├── AppSettings.cs            # Application settings model
│   └── LocationInfo.cs           # Geographic location data
│
├── ViewModels/                   # MVVM ViewModels
│   ├── ViewModelBase.cs          # Base class with INotifyPropertyChanged
│   ├── MainViewModel.cs          # System tray logic
│   └── SettingsViewModel.cs      # Settings window logic
│
├── Views/                        # XAML UI
│   └── SettingsWindow.xaml       # Settings configuration window
│
├── Services/                     # Business logic and system integration
│   ├── IThemeService.cs          # Theme switching interface
│   ├── WindowsThemeService.cs    # Registry-based theme implementation
│   ├── ISunCalculatorService.cs  # Sunrise/sunset interface
│   ├── SunCalculatorService.cs   # CoordinateSharp implementation
│   ├── ILightSensorService.cs    # Sensor interface
│   ├── LightSensorService.cs     # Windows.Devices.Sensors implementation
│   ├── ISchedulerService.cs      # Orchestration interface
│   ├── SchedulerService.cs       # Main scheduling logic
│   └── SettingsService.cs        # Settings persistence (JSON)
│
├── Helpers/                      # Utility classes
│   ├── RelayCommand.cs           # ICommand implementation
│   └── RegistryHelper.cs         # Registry access utilities
│
└── Resources/                    # Assets
    ├── Icons/                    # System tray and app icons
    │   ├── app-icon.ico          # Main application icon
    │   ├── tray-light.ico        # Tray icon for light mode
    │   └── tray-dark.ico         # Tray icon for dark mode
    └── Styles.xaml               # Shared XAML styles
```

## Dependency Injection Setup

Services are registered in [App.xaml.cs](App.xaml.cs):

```csharp
services.AddSingleton<IThemeService, WindowsThemeService>();
services.AddSingleton<ISunCalculatorService, SunCalculatorService>();
services.AddSingleton<ILightSensorService, LightSensorService>();
services.AddSingleton<ISchedulerService, SchedulerService>();
services.AddSingleton<ISettingsService, SettingsService>();

services.AddSingleton<MainViewModel>();
services.AddTransient<SettingsViewModel>();
```

## Key Services

### WindowsThemeService

**Responsibility**: Change Windows system theme via registry modifications.

**Key Methods**:
- `SetTheme(ThemeMode mode)` - Applies light or dark theme
- `GetCurrentTheme()` - Reads current system theme
- `BroadcastThemeChange()` - Notifies applications via WM_SETTINGCHANGE

**Registry Keys**:
```
HKCU\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize
├── AppsUseLightTheme
└── SystemUsesLightTheme
```

### SunCalculatorService

**Responsibility**: Calculate sunrise/sunset times for a given location.

**Dependencies**: CoordinateSharp NuGet package

**Key Methods**:
- `CalculateSunTimes(double lat, double lon, DateTime date)` - Returns sunrise/sunset
- `GetNextTransition()` - Determines next theme change time

**Caching**: Results cached daily, recalculated at midnight.

### LightSensorService

**Responsibility**: Monitor ambient light sensor and trigger theme changes.

**Dependencies**: Microsoft.Windows.SDK.Contracts (UWP APIs)

**Key Methods**:
- `InitializeSensor()` - Detects and initializes hardware sensor
- `StartMonitoring(double threshold)` - Begins light level monitoring
- `StopMonitoring()` - Releases sensor resources

**Events**: `LightLevelChanged` - Fired when light crosses threshold

**Fallback**: Returns `null` if no sensor detected (graceful degradation).

### SchedulerService

**Responsibility**: Orchestrate theme switching based on selected mode.

**Key Methods**:
- `Start()` - Begins monitoring based on current mode
- `Stop()` - Halts all scheduling
- `SwitchMode(ScheduleMode mode)` - Changes scheduling strategy

**Scheduling Logic**:

1. **Sunrise/Sunset Mode**:
   - Calculates today's sunrise/sunset times
   - Sets timers for transitions
   - Recalculates daily at midnight

2. **Manual Mode**:
   - No automatic switching
   - Responds only to user toggle commands

3. **Ambient Sensor Mode**:
   - Subscribes to sensor events
   - Applies threshold-based switching
   - Debounces rapid changes (30-second cooldown)

### SettingsService

**Responsibility**: Persist and load user settings.

**Storage Location**: `%APPDATA%\ThemeScheduler\settings.json`

**Format**:
```json
{
  "ScheduleMode": "SunriseSunset",
  "Location": {
    "Latitude": 47.6062,
    "Longitude": -122.3321,
    "CityName": "Seattle, WA"
  },
  "LightThreshold": 50,
  "SunriseOffset": 0,
  "SunsetOffset": 0,
  "StartWithWindows": true,
  "ShowNotifications": true,
  "IsFirstRun": false
}
```

## ViewModels

### MainViewModel

**Bound to**: System tray icon (TaskbarIcon)

**Responsibilities**:
- Display current theme state in tray icon
- Handle tray icon clicks and context menu
- Coordinate with SchedulerService

**Commands**:
- `ToggleThemeCommand` - Manual theme switch
- `OpenSettingsCommand` - Show settings window
- `ExitApplicationCommand` - Gracefully shut down

### SettingsViewModel

**Bound to**: [SettingsWindow.xaml](Views/SettingsWindow.xaml)

**Responsibilities**:
- Present configuration UI
- Validate user input (location, thresholds)
- Save settings and restart scheduler

**Properties**:
- `ScheduleMode` - Selected mode (bound to radio buttons)
- `Latitude` / `Longitude` - Location coordinates
- `LightThreshold` - Sensor threshold (lux)
- `StartWithWindows` - Startup checkbox

**Validation**:
- Latitude: -90 to 90
- Longitude: -180 to 180
- Light threshold: 1 to 10000 lux

## Windows Integration

### Startup Registry Key

To launch at Windows startup:

```
HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run
Name: ThemeScheduler
Value: C:\Users\<user>\AppData\Local\Programs\ThemeScheduler\ThemeScheduler.exe
```

Managed by `StartupHelper.cs`.

### System Tray Implementation

Uses **Hardcodet.NotifyIcon.Wpf** library:

```xaml
<tb:TaskbarIcon x:Name="TrayIcon"
                IconSource="Resources/Icons/tray-light.ico"
                ToolTipText="Theme Scheduler"
                MenuActivation="RightClick"
                LeftClickCommand="{Binding ToggleThemeCommand}">
    <tb:TaskbarIcon.ContextMenu>
        <ContextMenu>
            <MenuItem Header="Settings" Command="{Binding OpenSettingsCommand}" />
            <Separator />
            <MenuItem Header="Exit" Command="{Binding ExitApplicationCommand}" />
        </ContextMenu>
    </tb:TaskbarIcon.ContextMenu>
</tb:TaskbarIcon>
```

## Building

### Debug Build

```powershell
dotnet build ThemeScheduler.csproj -c Debug
```

### Release Build

```powershell
dotnet build ThemeScheduler.csproj -c Release
```

Output: `bin\Release\net8.0-windows\ThemeScheduler.exe`

### Running

```powershell
dotnet run --project ThemeScheduler.csproj
```

Or directly: `.\bin\Debug\net8.0-windows\ThemeScheduler.exe`

## Testing

### Manual Testing Checklist

**Theme Switching**:
- [ ] Light to Dark transition works
- [ ] Dark to Light transition works
- [ ] Theme persists across applications
- [ ] Windows explorer reflects change

**Sunrise/Sunset Mode**:
- [ ] Valid coordinates calculate times correctly
- [ ] Times update daily at midnight
- [ ] Offset settings adjust transitions
- [ ] Invalid coordinates show error

**Manual Mode**:
- [ ] Tray icon click toggles theme
- [ ] No automatic switching occurs
- [ ] Theme state preserved on restart

**Ambient Sensor Mode**:
- [ ] Sensor detected on compatible hardware
- [ ] Threshold triggers theme change
- [ ] "No sensor" message on incompatible devices
- [ ] Rapid changes debounced

**Settings Window**:
- [ ] All controls bound correctly
- [ ] Validation prevents invalid input
- [ ] Changes saved to settings.json
- [ ] Scheduler restarts with new settings

**Startup Integration**:
- [ ] Registry key created when enabled
- [ ] Application launches at Windows startup
- [ ] First-run experience shows settings
- [ ] Subsequent launches minimize to tray

### Unit Testing

Consider adding:
- `ThemeScheduler.Tests` project with xUnit or NUnit
- Mock services for isolated testing
- Test sunrise/sunset calculations
- Test settings serialization

## Troubleshooting

### Application crashes on startup

Check event logs: `Event Viewer → Windows Logs → Application`

Common causes:
- Missing .NET 8.0 runtime
- Corrupted settings.json (delete and restart)
- Insufficient permissions (should not require admin)

### Theme doesn't switch

1. Verify registry permissions: Run `regedit` and navigate to theme key
2. Check if another app is controlling theme
3. Review logs (if logging implemented)

### Sensor not working

1. Check Device Manager → Sensors
2. Verify `Microsoft.Windows.SDK.Contracts` NuGet installed
3. Ensure Windows 10/11 (sensors not available on Windows 7/8)

## Performance Considerations

**Memory Footprint**: Target < 50 MB RAM usage
**CPU Usage**: Idle < 0.1%, peak < 1% during transitions
**Startup Time**: < 2 seconds to tray icon

**Optimization Tips**:
- Use `System.Threading.Timer` over `DispatcherTimer` for background work
- Cache sunrise/sunset calculations
- Throttle sensor readings (don't poll faster than 1 Hz)
- Dispose resources properly (sensors, timers)

## Future Enhancements

- [ ] Multiple monitor support (per-monitor themes)
- [ ] Custom color accent settings
- [ ] Integration with wallpaper switching
- [ ] Statistics dashboard (theme usage hours)
- [ ] Auto-update mechanism
- [ ] Localization (multi-language support)
- [ ] Cloud sync for settings across devices

## Resources

- [WPF Documentation](https://docs.microsoft.com/wpf/)
- [MVVM Pattern](https://docs.microsoft.com/archive/msdn-magazine/2009/february/patterns-wpf-apps-with-the-model-view-viewmodel-design-pattern)
- [Hardcodet NotifyIcon](http://www.hardcodet.net/wpf-notifyicon)
- [CoordinateSharp Documentation](https://coordinatesharp.com/)

---

For installer details, see [../ThemeScheduler.Installer/README.md](../ThemeScheduler.Installer/README.md)
