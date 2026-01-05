using System;
using CoordinateSharp;
using ThemeScheduler.Models;

namespace ThemeScheduler.Services
{
    /// <summary>
    /// Sun calculator service using CoordinateSharp library
    /// </summary>
    public class SunCalculatorService : ISunCalculatorService
    {
        public SunTimes CalculateSunTimes(LocationInfo location, DateTime date)
        {
            if (!location.IsValid())
            {
                throw new ArgumentException("Invalid location coordinates", nameof(location));
            }

            try
            {
                // Create coordinate with date
                var coordinate = new Coordinate(location.Latitude, location.Longitude, date);

                // Get celestial information
                var sunrise = coordinate.CelestialInfo.SunRise;
                var sunset = coordinate.CelestialInfo.SunSet;

                if (sunrise == null || sunset == null)
                {
                    throw new InvalidOperationException(
                        "Unable to calculate sunrise/sunset for this location and date. " +
                        "This may occur in polar regions during extreme seasons.");
                }

                return new SunTimes
                {
                    Sunrise = sunrise.Value,
                    Sunset = sunset.Value
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to calculate sun times: {ex.Message}", ex);
            }
        }

        public (DateTime NextTransition, ThemeMode TargetTheme) GetNextTransition(
            LocationInfo location, 
            int sunriseOffset, 
            int sunsetOffset)
        {
            var now = DateTime.Now;
            var today = CalculateSunTimes(location, now);

            // Apply offsets
            var adjustedSunrise = today.Sunrise.AddMinutes(sunriseOffset);
            var adjustedSunset = today.Sunset.AddMinutes(sunsetOffset);

            // Determine next transition
            if (now < adjustedSunrise)
            {
                // Before sunrise - next transition is sunrise (to light theme)
                return (adjustedSunrise, ThemeMode.Light);
            }
            else if (now < adjustedSunset)
            {
                // Between sunrise and sunset - next transition is sunset (to dark theme)
                return (adjustedSunset, ThemeMode.Dark);
            }
            else
            {
                // After sunset - next transition is tomorrow's sunrise (to light theme)
                var tomorrow = CalculateSunTimes(location, now.AddDays(1));
                var tomorrowSunrise = tomorrow.Sunrise.AddMinutes(sunriseOffset);
                return (tomorrowSunrise, ThemeMode.Light);
            }
        }

        /// <summary>
        /// Determines the theme that should be active right now
        /// </summary>
        public ThemeMode GetCurrentThemeForTime(LocationInfo location, int sunriseOffset, int sunsetOffset)
        {
            var now = DateTime.Now;
            var today = CalculateSunTimes(location, now);

            var adjustedSunrise = today.Sunrise.AddMinutes(sunriseOffset);
            var adjustedSunset = today.Sunset.AddMinutes(sunsetOffset);

            // Between sunrise and sunset = light theme
            // Before sunrise or after sunset = dark theme
            if (now >= adjustedSunrise && now < adjustedSunset)
            {
                return ThemeMode.Light;
            }
            else
            {
                return ThemeMode.Dark;
            }
        }
    }
}
