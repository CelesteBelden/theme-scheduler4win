using System;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using ThemeScheduler.Helpers;
using ThemeScheduler.Models;
using ThemeScheduler.Services;

namespace ThemeScheduler.ViewModels
{
    /// <summary>
    /// ViewModel for the Settings window
    /// </summary>
    public class SettingsViewModel : ViewModelBase
    {
        private readonly ISettingsService _settingsService;
        private readonly ILightSensorService _lightSensorService;
        
        private AppSettings _settings;
        private ScheduleMode _selectedMode;
        private double _latitude;
        private double _longitude;
        private string _cityName;
        private double _lightThreshold;
        private int _sunriseOffset;
        private int _sunsetOffset;
        private bool _startWithWindows;
        private bool _showNotifications;
        private bool _isSensorAvailable;

        public event Action? OnSettingsSaved;

        // Properties
        public ScheduleMode SelectedMode
        {
            get => _selectedMode;
            set
            {
                if (SetProperty(ref _selectedMode, value))
                {
                    OnPropertyChanged(nameof(IsSunriseSunsetMode));
                    OnPropertyChanged(nameof(IsSensorMode));
                }
            }
        }

        public double Latitude
        {
            get => _latitude;
            set => SetProperty(ref _latitude, value);
        }

        public double Longitude
        {
            get => _longitude;
            set => SetProperty(ref _longitude, value);
        }

        public string CityName
        {
            get => _cityName;
            set => SetProperty(ref _cityName, value);
        }

        public double LightThreshold
        {
            get => _lightThreshold;
            set => SetProperty(ref _lightThreshold, value);
        }

        public int SunriseOffset
        {
            get => _sunriseOffset;
            set => SetProperty(ref _sunriseOffset, value);
        }

        public int SunsetOffset
        {
            get => _sunsetOffset;
            set => SetProperty(ref _sunsetOffset, value);
        }

        public bool StartWithWindows
        {
            get => _startWithWindows;
            set => SetProperty(ref _startWithWindows, value);
        }

        public bool ShowNotifications
        {
            get => _showNotifications;
            set => SetProperty(ref _showNotifications, value);
        }

        public bool IsSensorAvailable
        {
            get => _isSensorAvailable;
            private set => SetProperty(ref _isSensorAvailable, value);
        }

        public bool IsSunriseSunsetMode => SelectedMode == ScheduleMode.SunriseSunset;
        public bool IsSensorMode => SelectedMode == ScheduleMode.AmbientSensor;

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public SettingsViewModel(ISettingsService settingsService, ILightSensorService lightSensorService)
        {
            _settingsService = settingsService;
            _lightSensorService = lightSensorService;
            
            _settings = new AppSettings();
            _cityName = string.Empty;

            IsSensorAvailable = _lightSensorService.IsSensorAvailable;

            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);

            LoadSettings();
        }

        private void LoadSettings()
        {
            _settings = _settingsService.LoadSettings();

            SelectedMode = _settings.ScheduleMode;
            Latitude = _settings.Location.Latitude;
            Longitude = _settings.Location.Longitude;
            CityName = _settings.Location.CityName ?? string.Empty;
            LightThreshold = _settings.LightThreshold;
            SunriseOffset = _settings.SunriseOffset;
            SunsetOffset = _settings.SunsetOffset;
            StartWithWindows = _settings.StartWithWindows;
            ShowNotifications = _settings.ShowNotifications;
        }

        private bool CanSave()
        {
            // Validate based on selected mode
            if (SelectedMode == ScheduleMode.SunriseSunset)
            {
                if (Latitude < -90 || Latitude > 90)
                    return false;
                if (Longitude < -180 || Longitude > 180)
                    return false;
            }

            if (SelectedMode == ScheduleMode.AmbientSensor)
            {
                if (LightThreshold < 1 || LightThreshold > 10000)
                    return false;
                
                if (!IsSensorAvailable)
                    return false;
            }

            return true;
        }

        private void Save()
        {
            try
            {
                // Update settings object
                _settings.ScheduleMode = SelectedMode;
                _settings.Location = new LocationInfo(Latitude, Longitude, CityName);
                _settings.LightThreshold = LightThreshold;
                _settings.SunriseOffset = SunriseOffset;
                _settings.SunsetOffset = SunsetOffset;
                _settings.StartWithWindows = StartWithWindows;
                _settings.ShowNotifications = ShowNotifications;
                _settings.IsFirstRun = false;

                // Validate
                if (!_settings.IsValid())
                {
                    MessageBox.Show(
                        "Invalid settings. Please check your input values.",
                        "Validation Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                // Save to file
                _settingsService.SaveSettings(_settings);

                // Update Windows startup registry
                UpdateStartupRegistry(StartWithWindows);

                // Notify that settings were saved
                OnSettingsSaved?.Invoke();

                // Close window
                CloseWindow();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to save settings: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Cancel()
        {
            CloseWindow();
        }

        private void CloseWindow()
        {
            // Find and close the settings window
            foreach (Window window in Application.Current.Windows)
            {
                if (window.DataContext == this)
                {
                    window.Close();
                    break;
                }
            }
        }

        private void UpdateStartupRegistry(bool enable)
        {
            const string registryKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
            const string appName = "ThemeScheduler";

            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(registryKey, writable: true);
                if (key == null)
                    return;

                if (enable)
                {
                    var exePath = System.Diagnostics.Process.GetCurrentProcess().MainModule?.FileName;
                    if (!string.IsNullOrEmpty(exePath))
                    {
                        key.SetValue(appName, exePath);
                    }
                }
                else
                {
                    key.DeleteValue(appName, throwOnMissingValue: false);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to update startup registry: {ex.Message}");
                // Non-critical error, don't show to user
            }
        }
    }
}
