using System;

namespace ThemeScheduler.Services
{
    /// <summary>
    /// Event args for light level changes
    /// </summary>
    public class LightLevelChangedEventArgs : EventArgs
    {
        public double Lux { get; set; }
        public bool IsDark { get; set; }
    }

    /// <summary>
    /// Service for monitoring ambient light sensor
    /// </summary>
    public interface ILightSensorService
    {
        /// <summary>
        /// Checks if an ambient light sensor is available
        /// </summary>
        bool IsSensorAvailable { get; }

        /// <summary>
        /// Gets the current light level in lux
        /// </summary>
        double? GetCurrentLightLevel();

        /// <summary>
        /// Starts monitoring the light sensor
        /// </summary>
        /// <param name="threshold">Light threshold in lux</param>
        /// <param name="minInterval">Minimum reporting interval in milliseconds</param>
        void StartMonitoring(double threshold, uint minInterval = 1000);

        /// <summary>
        /// Stops monitoring the light sensor
        /// </summary>
        void StopMonitoring();

        /// <summary>
        /// Event fired when light level crosses the threshold
        /// </summary>
        event EventHandler<LightLevelChangedEventArgs>? LightLevelChanged;
    }
}
