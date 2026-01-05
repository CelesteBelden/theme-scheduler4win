namespace ThemeScheduler.Models
{
    /// <summary>
    /// Represents geographic location information
    /// </summary>
    public class LocationInfo
    {
        /// <summary>
        /// Latitude in decimal degrees (-90 to 90)
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// Longitude in decimal degrees (-180 to 180)
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// Optional city name for display purposes
        /// </summary>
        public string? CityName { get; set; }

        /// <summary>
        /// Creates a new LocationInfo instance
        /// </summary>
        public LocationInfo()
        {
            Latitude = 0;
            Longitude = 0;
        }

        /// <summary>
        /// Creates a new LocationInfo with specified coordinates
        /// </summary>
        public LocationInfo(double latitude, double longitude, string? cityName = null)
        {
            Latitude = latitude;
            Longitude = longitude;
            CityName = cityName;
        }

        /// <summary>
        /// Validates if the coordinates are within valid ranges
        /// </summary>
        public bool IsValid()
        {
            return Latitude >= -90 && Latitude <= 90 &&
                   Longitude >= -180 && Longitude <= 180;
        }

        public override string ToString()
        {
            if (!string.IsNullOrEmpty(CityName))
                return $"{CityName} ({Latitude:F4}, {Longitude:F4})";
            
            return $"{Latitude:F4}, {Longitude:F4}";
        }
    }
}
