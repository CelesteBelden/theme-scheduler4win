# Changelog

All notable changes to Theme Scheduler for Windows will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Planned
- City name lookup for location configuration
- Statistics dashboard showing theme usage
- Custom schedule rules (weekdays vs weekends)
- Multi-monitor support
- Cloud settings synchronization
- Wallpaper switching integration

## [1.0.0] - 2026-01-04

### Added
- **Initial Release** of Theme Scheduler for Windows
- Three scheduling modes:
  - **Sunrise/Sunset Mode** - Automatic switching based on geographic location
  - **Manual Mode** - Toggle themes on demand via tray icon
  - **Ambient Sensor Mode** - Switch based on device light sensor readings
- System tray integration with context menu
- Settings window for configuration:
  - Location input (latitude/longitude)
  - Sunrise/sunset time offsets
  - Light sensor threshold adjustment
  - Startup integration toggle
  - Notification preferences
- Windows startup integration (optional)
- Per-user installation (no admin rights required)
- Settings persistence in JSON format
- Windows 10 Build 17763+ compatibility check
- Professional MSI installer with:
  - OS version validation
  - Launch on completion option
  - Clean uninstallation
- MVVM architecture with dependency injection
- Services layer for:
  - Theme switching via Windows registry
  - Sunrise/sunset calculations using CoordinateSharp
  - Ambient light sensor access via UWP APIs
  - Settings management
  - Scheduler orchestration
- First-run experience with settings window
- Theme change notifications (optional)

### Technical Details
- Built with .NET 8.0 and WPF
- Uses Hardcodet.NotifyIcon.Wpf for system tray
- CoordinateSharp for astronomical calculations
- Microsoft.Windows.SDK.Contracts for sensor access
- CommunityToolkit.Mvvm for MVVM helpers
- WiX Toolset v4 for professional installer

## Release Notes Format

### Added
New features and functionality

### Changed
Changes to existing functionality

### Deprecated
Features that will be removed in future versions

### Removed
Features that have been removed

### Fixed
Bug fixes

### Security
Security vulnerability fixes

---

## Version History Quick Reference

| Version | Date | Key Features |
|---------|------|--------------|
| 1.0.0 | 2026-01-04 | Initial release with three scheduling modes |

## Upgrading

### From Pre-Release to 1.0.0
- No action required for new installations
- Settings from beta versions will be preserved

### Future Upgrades
- Backup your settings from `%APPDATA%\ThemeScheduler\settings.json`
- Run the new installer (old version will be uninstalled automatically)
- Settings should be preserved, but backups recommended

## Breaking Changes

### 1.0.0
- None (initial release)

## Known Issues

### 1.0.0
- Sensor mode requires compatible hardware (not available on all devices)
- Polar regions may have calculation issues during extreme seasons
- Some legacy applications may not respond to theme changes without restart
- First theme change after installation requires Windows Explorer refresh

See [GitHub Issues](https://github.com/yourusername/theme-scheduler4win/issues) for full list of known issues and workarounds.
