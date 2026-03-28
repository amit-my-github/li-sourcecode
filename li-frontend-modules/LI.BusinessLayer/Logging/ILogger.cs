using LI.BusinessLayer.Logging.Data;
using LI.Model.BusinessModel.Logging;

namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Interface for the logger.
    /// </summary>
    public interface ILogger : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Logs the applications usage.
        /// </summary>
        /// <param name="logData">The log data.</param>
        void LogApplicationUsage(ApplicationUsageLog logData);

        /// <summary>
        /// Logs the application usage.
        /// </summary>
        /// <param name="logData">The log data.</param>
        void LogApplicationUsage(AppUsageLogRequest logData);

        /// <summary>
        /// Logs the security.
        /// </summary>
        /// <param name="logData">The log data.</param>
        void LogSecurity(SecurityLog logData);
        
        /// <summary>
        /// Logs the security.
        /// </summary>
        /// <param name="logData">The log data.</param>
        void LogSecurity(SecurityLogRequest logData);

        #endregion
    }
}
