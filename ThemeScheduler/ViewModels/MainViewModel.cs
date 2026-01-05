using System;
using System.Windows;
using System.Windows.Input;
using Microsoft.Extensions.DependencyInjection;
using ThemeScheduler.Helpers;
using ThemeScheduler.Models;
using ThemeScheduler.Services;
using ThemeScheduler.Views;

namespace ThemeScheduler.ViewModels
{
    /// <summary>
    /// ViewModel for the system tray icon and main application logic
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly IThemeService _themeService;
        private readonly ISchedulerService _schedulerService;
        private readonly ISettingsService _settingsService;
        private readonly IServiceProvider _serviceProvider;

        private string _statusText;
        private ThemeMode _currentTheme;

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public ThemeMode CurrentTheme
        {
            get => _currentTheme;
            set => SetProperty(ref _currentTheme, value);
        }

        public ICommand ToggleThemeCommand { get; }
        public ICommand OpenSettingsCommand { get; }
        public ICommand ExitApplicationCommand { get; }
        public ICommand SetModeCommand { get; }

        public MainViewModel(
            IThemeService themeService,
            ISchedulerService schedulerService,
            ISettingsService settingsService,
            IServiceProvider serviceProvider)
        {
            _themeService = themeService;
            _schedulerService = schedulerService;
            _settingsService = settingsService;
            _serviceProvider = serviceProvider;

            _statusText = "Theme Scheduler";
            _currentTheme = _themeService.GetCurrentTheme();

            // Initialize commands
            ToggleThemeCommand = new RelayCommand(ToggleTheme);
            OpenSettingsCommand = new RelayCommand(OpenSettings);
            ExitApplicationCommand = new RelayCommand(ExitApplication);
            SetModeCommand = new RelayCommand(SetMode);
        }

        public void Initialize()
        {
            // Start the scheduler
            _schedulerService.Start();
            UpdateStatus();
        }

        private void ToggleTheme()
        {
            try
            {
                _themeService.ToggleTheme();
                CurrentTheme = _themeService.GetCurrentTheme();
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to toggle theme: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void OpenSettings()
        {
            try
            {
                var settingsWindow = _serviceProvider.GetRequiredService<SettingsWindow>();
                var settingsViewModel = _serviceProvider.GetRequiredService<SettingsViewModel>();
                
                settingsWindow.DataContext = settingsViewModel;
                settingsViewModel.OnSettingsSaved += () =>
                {
                    // Restart scheduler with new settings
                    _schedulerService.Stop();
                    _schedulerService.Start();
                    UpdateStatus();
                };

                settingsWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Failed to open settings: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void ExitApplication()
        {
            _schedulerService.Stop();
            Application.Current.Shutdown();
        }

        private void SetMode(object? parameter)
        {
            if (parameter is string modeString && Enum.TryParse<ScheduleMode>(modeString, out var mode))
            {
                try
                {
                    _schedulerService.SetMode(mode);
                    UpdateStatus();
                    
                    // If switching to a mode that requires configuration, open settings
                    var settings = _settingsService.LoadSettings();
                    
                    if (mode == ScheduleMode.SunriseSunset && !settings.Location.IsValid())
                    {
                        MessageBox.Show(
                            "Sunrise/Sunset mode requires location information.\nPlease configure your location in Settings.",
                            "Location Required",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                        OpenSettings();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Failed to change mode: {ex.Message}",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        private void UpdateStatus()
        {
            CurrentTheme = _themeService.GetCurrentTheme();
            var mode = _schedulerService.CurrentMode;
            
            StatusText = $"Theme Scheduler - {mode} Mode\n" +
                        $"Current Theme: {CurrentTheme}";
        }
    }
}
