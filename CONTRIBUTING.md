# Contributing to Theme Scheduler for Windows

Thank you for your interest in contributing to Theme Scheduler! This document provides guidelines and instructions for contributing to the project.

## Code of Conduct

By participating in this project, you agree to maintain a respectful and inclusive environment for all contributors.

## How Can I Contribute?

### Reporting Bugs

Before creating bug reports, please check the [existing issues](https://github.com/yourusername/theme-scheduler4win/issues) to avoid duplicates.

**When submitting a bug report, include:**

- **Description**: Clear description of the issue
- **Steps to reproduce**: Numbered steps to reproduce the behavior
- **Expected behavior**: What you expected to happen
- **Actual behavior**: What actually happened
- **Screenshots**: If applicable
- **Environment**:
  - Windows version (run `winver`)
  - Application version
  - .NET version (run `dotnet --version`)
- **Logs**: Check `%APPDATA%\ThemeScheduler\logs\` if available

### Suggesting Enhancements

Enhancement suggestions are tracked as GitHub issues. When creating an enhancement suggestion:

- **Use a clear title** describing the enhancement
- **Provide detailed description** of the suggested functionality
- **Explain why this would be useful** to most users
- **List any alternatives** you've considered

### Pull Requests

1. **Fork the repository** and create your branch from `main`
2. **Make your changes** following the coding standards below
3. **Test your changes** thoroughly
4. **Update documentation** if needed
5. **Ensure builds pass** (`dotnet build`)
6. **Submit a pull request**

## Development Setup

See [BUILD.md](BUILD.md) for detailed build instructions.

Quick start:

```powershell
# Clone your fork
git clone https://github.com/your-username/theme-scheduler4win.git
cd theme-scheduler4win

# Create a branch
git checkout -b feature/your-feature-name

# Restore packages
dotnet restore

# Build and test
dotnet build
dotnet run --project ThemeScheduler
```

## Coding Standards

### C# Style Guide

Follow Microsoft's [C# Coding Conventions](https://docs.microsoft.com/dotnet/csharp/fundamentals/coding-style/coding-conventions):

- **Indentation**: 4 spaces (no tabs)
- **Braces**: Opening brace on same line for methods/classes
- **Naming**:
  - `PascalCase` for class names, method names, properties
  - `camelCase` for local variables, parameters
  - `_camelCase` for private fields
- **Access modifiers**: Always explicit (e.g., `public`, `private`)

### Code Organization

- **One class per file** (with matching filename)
- **Namespace** matches folder structure
- **Using directives** at top, sorted alphabetically
- **XML documentation** for public APIs

Example:

```csharp
using System;
using System.Windows;
using ThemeScheduler.Models;

namespace ThemeScheduler.Services
{
    /// <summary>
    /// Service for managing theme switching
    /// </summary>
    public class ThemeService : IThemeService
    {
        private readonly ISettingsService _settingsService;

        public ThemeService(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public void SetTheme(ThemeMode mode)
        {
            // Implementation
        }
    }
}
```

### XAML Style Guide

- **Indentation**: 4 spaces
- **Element order**: Properties, then child elements
- **Binding**: Use `{Binding}` syntax, not code-behind
- **Resources**: Define in appropriate ResourceDictionary

### Git Commit Messages

- **Use present tense**: "Add feature" not "Added feature"
- **Use imperative mood**: "Move cursor to..." not "Moves cursor to..."
- **Limit first line to 72 characters**
- **Reference issues**: "Fix #123: Theme not switching at sunset"

Examples:
```
Add ambient light sensor support

Implement ILightSensorService using Windows.Devices.Sensors API.
Includes threshold configuration and debouncing logic.

Fixes #45
```

## Project Structure

```
ThemeScheduler/
├── Models/          # Data models and enums
├── ViewModels/      # MVVM view models
├── Views/           # XAML windows and controls
├── Services/        # Business logic (interfaces + implementations)
├── Helpers/         # Utility classes (commands, converters)
└── Resources/       # Icons, styles, assets
```

**Design Principles**:
- **MVVM pattern**: Separate UI from logic
- **Dependency Injection**: Use constructor injection
- **Interface-based**: Define interfaces for services
- **Single Responsibility**: One purpose per class

## Testing Guidelines

### Manual Testing Checklist

Before submitting a PR, test:

- [ ] Application starts without errors
- [ ] All three modes work (Manual, Sunrise/Sunset, Sensor)
- [ ] Settings window opens and saves correctly
- [ ] Theme switching works on your Windows version
- [ ] Tray icon appears and context menu works
- [ ] Application closes gracefully
- [ ] Settings persist after restart

### Unit Testing (Future Enhancement)

We welcome contributions that add unit tests:

- Use **xUnit** or **NUnit**
- Mock dependencies using **Moq** or **NSubstitute**
- Test business logic in Services
- Aim for >70% code coverage

## Documentation

### Code Documentation

- **XML comments** for all public APIs
- **Inline comments** for complex logic
- **README updates** for new features
- **Wiki pages** for architectural decisions

### User Documentation

Update these files when adding user-facing features:

- `README.md` - Main user guide
- `ThemeScheduler/README.md` - Technical details
- `BUILD.md` - Build instructions
- `ThemeScheduler.Installer/README.md` - Installer details

## Review Process

1. **Automated checks**: Build must pass
2. **Code review**: Maintainer reviews code quality
3. **Testing**: Changes tested on Windows 10/11
4. **Documentation**: Relevant docs updated
5. **Approval**: Maintainer approves and merges

**Timeline**: Expect review within 3-5 business days

## Licensing

By contributing, you agree that your contributions will be licensed under the same license as the project (MIT License).

## Recognition

Contributors are recognized in:
- GitHub contributors page
- Release notes (for significant contributions)
- README.md (for major features)

## Questions?

- **General questions**: [GitHub Discussions](https://github.com/yourusername/theme-scheduler4win/discussions)
- **Bug reports**: [GitHub Issues](https://github.com/yourusername/theme-scheduler4win/issues)
- **Security issues**: Email security@yourcompany.com

## Areas Needing Help

We especially welcome contributions in these areas:

### High Priority
- [ ] Unit tests for Services layer
- [ ] Integration tests for theme switching
- [ ] Localization (multi-language support)
- [ ] Accessibility improvements (screen reader support)

### Medium Priority
- [ ] City name lookup (geocoding API)
- [ ] Custom color accent configuration
- [ ] Statistics/analytics dashboard
- [ ] Multiple monitor support

### Low Priority
- [ ] Wallpaper switching integration
- [ ] Custom schedule rules (e.g., weekdays vs weekends)
- [ ] Cloud settings sync
- [ ] Theme transition animations

## Getting Started

Ready to contribute? Here's how:

1. **Pick an issue** labeled `good first issue` or `help wanted`
2. **Comment on the issue** to let others know you're working on it
3. **Fork and create a branch**
4. **Make your changes** and test thoroughly
5. **Submit a PR** with a clear description

Thank you for contributing to Theme Scheduler! 🎨✨
