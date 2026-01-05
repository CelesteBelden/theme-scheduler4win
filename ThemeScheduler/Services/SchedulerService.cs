using System;
using System.Threading;
using ThemeScheduler.Models;

namespace ThemeScheduler.Services
{
    /// <summary>
    /// Main scheduler service that orchestrates theme switching
    /// </summary>
    public class SchedulerService : ISchedulerService, IDisposable
    {
        private readonly IThemeService _themeService;
        private readonly ISunCalculatorService _sunCalculator;
        private readonly ILightSensorService _lightSensor;
        private readonly ISettingsService _settingsService;

        private Timer? _timer;
        private AppSettings? _currentSettings;
        private DateTime _lastThemeChange = DateTime.MinValue;
        private readonly TimeSpan _debounceInterval = TimeSpan.FromSeconds(30);

        public ScheduleMode CurrentMode { get; private set; }
        public bool IsRunning { get; private set; }

        public SchedulerService(
            IThemeService themeService,
            ISunCalculatorService sunCalculator,
            ILightSensorService lightSensor,
            ISettingsService settingsService)
        {
            _themeService = themeService;
            _sunCalculator = sunCalculator;
            _lightSensor = lightSensor;
            _settingsService = settingsService;
        }

        public void Start()
        {
            if (IsRunning)
                return;

            _currentSettings = _settingsService.LoadSettings();
            CurrentMode = _currentSettings.ScheduleMode;

            switch (CurrentMode)
            {
                case ScheduleMode.SunriseSunset:
                    StartSunriseSunsetMode();
                    break;

                case ScheduleMode.Manual:
                    StartManualMode();
                    break;

                case ScheduleMode.AmbientSensor:
                    StartAmbientSensorMode();
                    break;
            }

            IsRunning = true;
        }

        public void Stop()
        {
            if (!IsRunning)
                return;

            _timer?.Dispose();
            _timer = null;

            if (CurrentMode == ScheduleMode.AmbientSensor)
            {
                _lightSensor.StopMonitoring();
                _lightSensor.LightLevelChanged -= OnLightLevelChanged;
            }

            IsRunning = false;
        }

        public void ApplyCurrentTheme()
        {
            if (_currentSettings == null)
                _currentSettings = _settingsService.LoadSettings();

            ThemeMode targetTheme;

            switch (CurrentMode)
            {
                case ScheduleMode.SunriseSunset:
                    if (!_currentSettings.Location.IsValid())
                    {
                        Console.WriteLine("Invalid location for sunrise/sunset mode");
                        return;
                    }
                    targetTheme = ((SunCalculatorService)_sunCalculator).GetCurrentThemeForTime(
                        _currentSettings.Location,
                        _currentSettings.SunriseOffset,
                        _currentSettings.SunsetOffset);
                    break;

                case ScheduleMode.Manual:
                    // Manual mode doesn't auto-apply themes
                    return;

                case ScheduleMode.AmbientSensor:
                    var currentLux = _lightSensor.GetCurrentLightLevel();
                    if (!currentLux.HasValue)
                    {
                        Console.WriteLine("Cannot read light sensor");
                        return;
                    }
                    targetTheme = currentLux.Value >= _currentSettings.LightThreshold 
                        ? ThemeMode.Light 
                        : ThemeMode.Dark;
                    break;

                default:
                    return;
            }

            // Apply theme if it's different from current
            var currentTheme = _themeService.GetCurrentTheme();
            if (currentTheme != targetTheme)
            {
                _themeService.SetTheme(targetTheme);
                _lastThemeChange = DateTime.Now;

                // Update last theme in settings
                _currentSettings.LastTheme = targetTheme;
                _settingsService.SaveSettings(_currentSettings);
            }
        }

        public void SetMode(ScheduleMode mode)
        {
            Stop();
            
            _currentSettings = _settingsService.LoadSettings();
            _currentSettings.ScheduleMode = mode;
            _settingsService.SaveSettings(_currentSettings);
            
            Start();
        }

        private void StartSunriseSunsetMode()
        {
            if (_currentSettings == null || !_currentSettings.Location.IsValid())
            {
                Console.WriteLine("Cannot start sunrise/sunset mode: Invalid location");
                return;
            }

            // Apply current theme immediately
            ApplyCurrentTheme();

            // Check every minute for transitions
            _timer = new Timer(_ => CheckSunriseSunset(), null, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1));
        }

        private void CheckSunriseSunset()
        {
            try
            {
                if (_currentSettings == null)
                    return;

                var (nextTransition, targetTheme) = _sunCalculator.GetNextTransition(
                    _currentSettings.Location,
                    _currentSettings.SunriseOffset,
                    _currentSettings.SunsetOffset);

                // If we've passed the next transition time, apply the theme
                if (DateTime.Now >= nextTransition)
                {
                    var currentTheme = _themeService.GetCurrentTheme();
                    if (currentTheme != targetTheme)
                    {
                        _themeService.SetTheme(targetTheme);
                        _lastThemeChange = DateTime.Now;

                        _currentSettings.LastTheme = targetTheme;
                        _settingsService.SaveSettings(_currentSettings);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in sunrise/sunset check: {ex.Message}");
            }
        }

        private void StartManualMode()
        {
            // Manual mode has no automatic scheduling
            // Theme changes only via manual toggle
        }

        private void StartAmbientSensorMode()
        {
            if (!_lightSensor.IsSensorAvailable)
            {
                Console.WriteLine("Cannot start ambient sensor mode: No sensor available");
                return;
            }

            if (_currentSettings == null)
                return;

            // Apply current theme based on sensor reading
            ApplyCurrentTheme();

            // Subscribe to light level changes
            _lightSensor.LightLevelChanged += OnLightLevelChanged;
            _lightSensor.StartMonitoring(_currentSettings.LightThreshold, (uint)_currentSettings.SensorInterval);
        }

        private void OnLightLevelChanged(object? sender, LightLevelChangedEventArgs e)
        {
            // Debounce rapid changes
            if (DateTime.Now - _lastThemeChange < _debounceInterval)
                return;

            try
            {
                var targetTheme = e.IsDark ? ThemeMode.Dark : ThemeMode.Light;
                var currentTheme = _themeService.GetCurrentTheme();

                if (currentTheme != targetTheme)
                {
                    _themeService.SetTheme(targetTheme);
                    _lastThemeChange = DateTime.Now;

                    if (_currentSettings != null)
                    {
                        _currentSettings.LastTheme = targetTheme;
                        _settingsService.SaveSettings(_currentSettings);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling light level change: {ex.Message}");
            }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
