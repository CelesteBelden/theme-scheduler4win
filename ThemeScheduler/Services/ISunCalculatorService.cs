using System;
using ThemeScheduler.Models;

namespace ThemeScheduler.Services
{
    /// <summary>
    /// Represents sunrise and sunset times
    /// </summary>
    public class SunTimes
    {
        public DateTime Sunrise { get; set; }
        public DateTime Sunset { get; set; }
    }

    /// <summary>
    /// Service for calculating sunrise and sunset times
    /// </summary>
    public interface ISunCalculatorService
    {
        /// <summary>
        /// Calculates sunrise and sunset times for a given location and date
        /// </summary>
        /// <param name="location">Geographic location</param>
        /// <param name="date">Date to calculate for</param>
        /// <returns>Sunrise and sunset times</returns>
        SunTimes CalculateSunTimes(LocationInfo location, DateTime date);

        /// <summary>
        /// Calculates the next theme transition time
        /// </summary>
        /// <param name="location">Geographic location</param>
        /// <param name="sunriseOffset">Minutes to offset sunrise</param>
        /// <param name="sunsetOffset">Minutes to offset sunset</param>
        /// <returns>Next transition time and target theme</returns>
        (DateTime NextTransition, ThemeMode TargetTheme) GetNextTransition(
            LocationInfo location, 
            int sunriseOffset, 
            int sunsetOffset);
    }
}
