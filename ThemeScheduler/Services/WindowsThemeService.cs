using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using ThemeScheduler.Models;

namespace ThemeScheduler.Services
{
    /// <summary>
    /// Windows registry-based theme service implementation
    /// </summary>
    public class WindowsThemeService : IThemeService
    {
        private const string RegistryKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
        private const string AppsUseLightThemeKey = "AppsUseLightTheme";
        private const string SystemUsesLightThemeKey = "SystemUsesLightTheme";

        // P/Invoke for broadcasting theme change
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessageTimeout(
            IntPtr hWnd,
            uint Msg,
            UIntPtr wParam,
            string lParam,
            uint fuFlags,
            uint uTimeout,
            out UIntPtr lpdwResult);

        private const int HWND_BROADCAST = 0xffff;
        private const uint WM_SETTINGCHANGE = 0x001A;
        private const uint SMTO_ABORTIFHUNG = 0x0002;

        public ThemeMode GetCurrentTheme()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath);
                if (key == null)
                    return ThemeMode.Light; // Default to light if key doesn't exist

                var value = key.GetValue(AppsUseLightThemeKey);
                if (value is int themeValue)
                {
                    return themeValue == 0 ? ThemeMode.Dark : ThemeMode.Light;
                }

                return ThemeMode.Light;
            }
            catch (Exception ex)
            {
                // Log error (in production, use proper logging)
                Console.WriteLine($"Error reading theme: {ex.Message}");
                return ThemeMode.Light;
            }
        }

        public void SetTheme(ThemeMode mode)
        {
            if (mode == ThemeMode.Auto)
            {
                // Auto mode should be resolved by the caller
                throw new ArgumentException("Cannot set theme to Auto mode. Use Light or Dark.", nameof(mode));
            }

            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath, writable: true);
                if (key == null)
                {
                    throw new InvalidOperationException("Cannot access theme registry key. This may indicate an incompatible Windows version.");
                }

                int themeValue = mode == ThemeMode.Light ? 1 : 0;

                // Set both app and system theme
                key.SetValue(AppsUseLightThemeKey, themeValue, RegistryValueKind.DWord);
                key.SetValue(SystemUsesLightThemeKey, themeValue, RegistryValueKind.DWord);

                // Broadcast the change to all windows
                BroadcastThemeChange();
            }
            catch (Exception ex)
            {
                // Log error (in production, use proper logging)
                Console.WriteLine($"Error setting theme: {ex.Message}");
                throw;
            }
        }

        public void ToggleTheme()
        {
            var currentTheme = GetCurrentTheme();
            var newTheme = currentTheme == ThemeMode.Light ? ThemeMode.Dark : ThemeMode.Light;
            SetTheme(newTheme);
        }

        private void BroadcastThemeChange()
        {
            try
            {
                // Notify all windows that settings have changed
                SendMessageTimeout(
                    (IntPtr)HWND_BROADCAST,
                    WM_SETTINGCHANGE,
                    UIntPtr.Zero,
                    "ImmersiveColorSet",
                    SMTO_ABORTIFHUNG,
                    5000,
                    out _);
            }
            catch (Exception ex)
            {
                // Non-critical error - theme is set even if broadcast fails
                Console.WriteLine($"Error broadcasting theme change: {ex.Message}");
            }
        }
    }
}
