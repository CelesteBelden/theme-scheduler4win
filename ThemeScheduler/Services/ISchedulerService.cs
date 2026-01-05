using ThemeScheduler.Models;

namespace ThemeScheduler.Services
{
    /// <summary>
    /// Service for orchestrating theme switching based on schedule mode
    /// </summary>
    public interface ISchedulerService
    {
        /// <summary>
        /// Starts the scheduler with current settings
        /// </summary>
        void Start();

        /// <summary>
        /// Stops the scheduler
        /// </summary>
        void Stop();

        /// <summary>
        /// Applies the current theme based on mode and settings
        /// </summary>
        void ApplyCurrentTheme();

        /// <summary>
        /// Changes the schedule mode and restarts monitoring
        /// </summary>
        void SetMode(ScheduleMode mode);

        /// <summary>
        /// Gets the current schedule mode
        /// </summary>
        ScheduleMode CurrentMode { get; }

        /// <summary>
        /// Whether the scheduler is currently running
        /// </summary>
        bool IsRunning { get; }
    }
}
