using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ThemeScheduler.Services;
using ThemeScheduler.ViewModels;
using ThemeScheduler.Views;
using Hardcodet.Wpf.TaskbarNotification;

namespace ThemeScheduler
{
    public partial class App : Application
    {
        private IHost? _host;
        private TaskbarIcon? _trayIcon;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Build dependency injection host
            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Register services
                    services.AddSingleton<IThemeService, WindowsThemeService>();
                    services.AddSingleton<ISunCalculatorService, SunCalculatorService>();
                    services.AddSingleton<ILightSensorService, LightSensorService>();
                    services.AddSingleton<ISettingsService, SettingsService>();
                    services.AddSingleton<ISchedulerService, SchedulerService>();

                    // Register ViewModels
                    services.AddSingleton<MainViewModel>();
                    services.AddTransient<SettingsViewModel>();

                    // Register Views
                    services.AddTransient<SettingsWindow>();
                })
                .Build();

            // Check Windows version compatibility
            if (!IsWindowsVersionSupported())
            {
                MessageBox.Show(
                    "Theme Scheduler requires Windows 10 version 1809 (Build 17763) or later.\n\n" +
                    "Dark mode is not available on your version of Windows.",
                    "Incompatible Windows Version",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Shutdown(1);
                return;
            }

            // Initialize system tray icon
            var mainViewModel = _host.Services.GetRequiredService<MainViewModel>();
            _trayIcon = new TaskbarIcon
            {
                Icon = new System.Drawing.Icon("Resources/Icons/app-icon.ico"),
                ToolTipText = "Theme Scheduler",
                DataContext = mainViewModel
            };

            // Set up context menu
            _trayIcon.ContextMenu = new System.Windows.Controls.ContextMenu();
            
            var toggleMenuItem = new System.Windows.Controls.MenuItem { Header = "Toggle Theme" };
            toggleMenuItem.Click += (s, args) => mainViewModel.ToggleThemeCommand.Execute(null);
            _trayIcon.ContextMenu.Items.Add(toggleMenuItem);

            _trayIcon.ContextMenu.Items.Add(new System.Windows.Controls.Separator());

            var modeMenu = new System.Windows.Controls.MenuItem { Header = "Mode" };
            
            var sunriseMenuItem = new System.Windows.Controls.MenuItem { Header = "Sunrise/Sunset" };
            sunriseMenuItem.Click += (s, args) => mainViewModel.SetModeCommand.Execute("SunriseSunset");
            modeMenu.Items.Add(sunriseMenuItem);

            var manualMenuItem = new System.Windows.Controls.MenuItem { Header = "Manual" };
            manualMenuItem.Click += (s, args) => mainViewModel.SetModeCommand.Execute("Manual");
            modeMenu.Items.Add(manualMenuItem);

            var sensorMenuItem = new System.Windows.Controls.MenuItem { Header = "Ambient Sensor" };
            sensorMenuItem.Click += (s, args) => mainViewModel.SetModeCommand.Execute("AmbientSensor");
            modeMenu.Items.Add(sensorMenuItem);

            _trayIcon.ContextMenu.Items.Add(modeMenu);
            _trayIcon.ContextMenu.Items.Add(new System.Windows.Controls.Separator());

            var settingsMenuItem = new System.Windows.Controls.MenuItem { Header = "Settings..." };
            settingsMenuItem.Click += (s, args) => mainViewModel.OpenSettingsCommand.Execute(null);
            _trayIcon.ContextMenu.Items.Add(settingsMenuItem);

            _trayIcon.ContextMenu.Items.Add(new System.Windows.Controls.Separator());

            var exitMenuItem = new System.Windows.Controls.MenuItem { Header = "Exit" };
            exitMenuItem.Click += (s, args) => mainViewModel.ExitApplicationCommand.Execute(null);
            _trayIcon.ContextMenu.Items.Add(exitMenuItem);

            // Initialize the application
            mainViewModel.Initialize();

            // Check if first run - show settings window
            var settingsService = _host.Services.GetRequiredService<ISettingsService>();
            var settings = settingsService.LoadSettings();
            
            if (settings.IsFirstRun)
            {
                mainViewModel.OpenSettingsCommand.Execute(null);
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _trayIcon?.Dispose();
            _host?.Dispose();
            base.OnExit(e);
        }

        private bool IsWindowsVersionSupported()
        {
            // Windows 10 Build 17763 (version 1809) is the minimum for dark mode
            var osVersion = Environment.OSVersion;
            
            if (osVersion.Platform != PlatformID.Win32NT)
                return false;

            // Windows 10 is version 10.0, Build 17763+
            if (osVersion.Version.Major >= 10 && osVersion.Version.Build >= 17763)
                return true;

            return false;
        }
    }
}
