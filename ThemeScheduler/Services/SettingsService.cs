using System;
using System.IO;
using System.Text.Json;
using ThemeScheduler.Models;

namespace ThemeScheduler.Services
{
    /// <summary>
    /// JSON-based settings service
    /// </summary>
    public class SettingsService : ISettingsService
    {
        private const string SettingsFileName = "settings.json";
        private readonly string _settingsDirectory;
        private readonly string _settingsPath;

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public SettingsService()
        {
            // Store settings in %APPDATA%\ThemeScheduler\
            _settingsDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ThemeScheduler");

            _settingsPath = Path.Combine(_settingsDirectory, SettingsFileName);
        }

        public string GetSettingsPath() => _settingsPath;

        public AppSettings LoadSettings()
        {
            try
            {
                // Create directory if it doesn't exist
                if (!Directory.Exists(_settingsDirectory))
                {
                    Directory.CreateDirectory(_settingsDirectory);
                }

                // Return default settings if file doesn't exist
                if (!File.Exists(_settingsPath))
                {
                    return new AppSettings();
                }

                // Read and deserialize
                var json = File.ReadAllText(_settingsPath);
                var settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);

                return settings ?? new AppSettings();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading settings: {ex.Message}");
                // Return default settings on error
                return new AppSettings();
            }
        }

        public void SaveSettings(AppSettings settings)
        {
            try
            {
                // Ensure directory exists
                if (!Directory.Exists(_settingsDirectory))
                {
                    Directory.CreateDirectory(_settingsDirectory);
                }

                // Serialize and write
                var json = JsonSerializer.Serialize(settings, JsonOptions);
                File.WriteAllText(_settingsPath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving settings: {ex.Message}");
                throw;
            }
        }
    }
}
