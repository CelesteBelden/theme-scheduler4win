using System;
using Windows.Devices.Sensors;

namespace ThemeScheduler.Services
{
    /// <summary>
    /// Light sensor service using Windows.Devices.Sensors
    /// </summary>
    public class LightSensorService : ILightSensorService, IDisposable
    {
        private LightSensor? _sensor;
        private double _threshold;
        private bool _wasAboveThreshold;
        private readonly object _lock = new object();

        public bool IsSensorAvailable => _sensor != null;

        public event EventHandler<LightLevelChangedEventArgs>? LightLevelChanged;

        public LightSensorService()
        {
            try
            {
                // Attempt to get the default light sensor
                _sensor = LightSensor.GetDefault();
                
                if (_sensor != null)
                {
                    // Initialize with current reading
                    var reading = _sensor.GetCurrentReading();
                    if (reading != null)
                    {
                        _wasAboveThreshold = reading.IlluminanceInLux > 50; // Default threshold
                    }
                }
            }
            catch (Exception ex)
            {
                // Sensor not available or access denied
                Console.WriteLine($"Light sensor initialization failed: {ex.Message}");
                _sensor = null;
            }
        }

        public double? GetCurrentLightLevel()
        {
            if (_sensor == null)
                return null;

            try
            {
                var reading = _sensor.GetCurrentReading();
                return reading?.IlluminanceInLux;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading light sensor: {ex.Message}");
                return null;
            }
        }

        public void StartMonitoring(double threshold, uint minInterval = 1000)
        {
            if (_sensor == null)
            {
                throw new InvalidOperationException("No light sensor available on this device.");
            }

            lock (_lock)
            {
                _threshold = threshold;

                // Set the report interval
                var interval = Math.Max(minInterval, _sensor.MinimumReportInterval);
                _sensor.ReportInterval = interval;

                // Subscribe to reading changed event
                _sensor.ReadingChanged += OnSensorReadingChanged;

                // Get initial state
                var currentReading = _sensor.GetCurrentReading();
                if (currentReading != null)
                {
                    _wasAboveThreshold = currentReading.IlluminanceInLux >= _threshold;
                }
            }
        }

        public void StopMonitoring()
        {
            if (_sensor == null)
                return;

            lock (_lock)
            {
                _sensor.ReadingChanged -= OnSensorReadingChanged;
                _sensor.ReportInterval = 0; // Stop reporting
            }
        }

        private void OnSensorReadingChanged(LightSensor sender, LightSensorReadingChangedEventArgs args)
        {
            try
            {
                var lux = args.Reading.IlluminanceInLux;
                var isAboveThreshold = lux >= _threshold;

                // Only fire event when crossing the threshold
                if (isAboveThreshold != _wasAboveThreshold)
                {
                    _wasAboveThreshold = isAboveThreshold;

                    LightLevelChanged?.Invoke(this, new LightLevelChangedEventArgs
                    {
                        Lux = lux,
                        IsDark = !isAboveThreshold
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing sensor reading: {ex.Message}");
            }
        }

        public void Dispose()
        {
            StopMonitoring();
            _sensor = null;
        }
    }
}
