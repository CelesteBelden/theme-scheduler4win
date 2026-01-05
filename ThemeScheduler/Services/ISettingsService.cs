using ThemeScheduler.Models;

namespace ThemeScheduler.Services
{
    /// <summary>
    /// Service for persisting and loading application settings
    /// </summary>
    public interface ISettingsService
    {
        /// <summary>
        /// Loads settings from storage
        /// </summary>
        AppSettings LoadSettings();

        /// <summary>
        /// Saves settings to storage
        /// </summary>
        void SaveSettings(AppSettings settings);

        /// <summary>
        /// Gets the path where settings are stored
        /// </summary>
        string GetSettingsPath();
    }
}
