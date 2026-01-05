namespace ThemeScheduler.Models
{
    /// <summary>
    /// Represents the scheduling mode for theme switching
    /// </summary>
    public enum ScheduleMode
    {
        /// <summary>
        /// Switch based on sunrise and sunset times
        /// </summary>
        SunriseSunset,

        /// <summary>
        /// Manual control only (no automatic switching)
        /// </summary>
        Manual,

        /// <summary>
        /// Switch based on ambient light sensor readings
        /// </summary>
        AmbientSensor
    }
}
