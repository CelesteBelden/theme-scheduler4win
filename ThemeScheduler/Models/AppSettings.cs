namespace ThemeScheduler.Models
{
    /// <summary>
    /// Application settings and user preferences
    /// </summary>
    public class AppSettings
    {
        /// <summary>
        /// Current schedule mode
        /// </summary>
        public ScheduleMode ScheduleMode { get; set; } = ScheduleMode.Manual;

        /// <summary>
        /// User's geographic location for sunrise/sunset calculations
        /// </summary>
        public LocationInfo Location { get; set; } = new LocationInfo();

        /// <summary>
        /// Light threshold in lux for ambient sensor mode
        /// Below this value triggers dark theme, above triggers light theme
        /// </summary>
        public double LightThreshold { get; set; } = 50;

        /// <summary>
        /// Sensor polling interval in milliseconds
        /// </summary>
        public int SensorInterval { get; set; } = 5000;

        /// <summary>
        /// Offset in minutes to add to sunrise time (can be negative)
        /// Positive = switch to light theme later, Negative = earlier
        /// </summary>
        public int SunriseOffset { get; set; } = 0;

        /// <summary>
        /// Offset in minutes to add to sunset time (can be negative)
        /// Positive = switch to dark theme later, Negative = earlier
        /// </summary>
        public int SunsetOffset { get; set; } = 0;

        /// <summary>
        /// Whether to start the application when Windows starts
        /// </summary>
        public bool StartWithWindows { get; set; } = false;

        /// <summary>
        /// Whether to show notifications when theme changes
        /// </summary>
        public bool ShowNotifications { get; set; } = true;

        /// <summary>
        /// Whether this is the first run of the application
        /// </summary>
        public bool IsFirstRun { get; set; } = true;

        /// <summary>
        /// Last known theme mode (for state tracking)
        /// </summary>
        public ThemeMode LastTheme { get; set; } = ThemeMode.Light;

        /// <summary>
        /// Application version (for upgrade detection)
        /// </summary>
        public string Version { get; set; } = "1.0.0";

        /// <summary>
        /// Creates a new AppSettings instance with default values
        /// </summary>
        public AppSettings()
        {
        }

        /// <summary>
        /// Validates the settings
        /// </summary>
        public bool IsValid()
        {
            // Validate location if using sunrise/sunset mode
            if (ScheduleMode == ScheduleMode.SunriseSunset)
            {
                if (!Location.IsValid())
                    return false;
            }

            // Validate light threshold
            if (ScheduleMode == ScheduleMode.AmbientSensor)
            {
                if (LightThreshold < 1 || LightThreshold > 10000)
                    return false;
            }

            return true;
        }
    }
}
