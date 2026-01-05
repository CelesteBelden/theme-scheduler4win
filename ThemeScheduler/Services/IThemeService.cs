using ThemeScheduler.Models;

namespace ThemeScheduler.Services
{
    /// <summary>
    /// Service for switching Windows system theme
    /// </summary>
    public interface IThemeService
    {
        /// <summary>
        /// Sets the Windows system theme
        /// </summary>
        /// <param name="mode">The theme mode to apply</param>
        void SetTheme(ThemeMode mode);

        /// <summary>
        /// Gets the current Windows system theme
        /// </summary>
        /// <returns>Current theme mode</returns>
        ThemeMode GetCurrentTheme();

        /// <summary>
        /// Toggles between light and dark theme
        /// </summary>
        void ToggleTheme();
    }
}
