using LI.Model.BusinessModel.Logging;

namespace LI.ServiceProxy.Logging
{
    /// <summary>
    /// logging service proxy class
    /// </summary>
    public interface ILoggingServiceProxy : IServiceProxyBase
    {
        #region Methods
        
        /// <summary>
        /// Log user security.
        /// </summary>
        /// <param name="securityLogRequest">The security log request.</param>
        void LogSecurityEvent(SecurityLogRequest securityLogRequest);

        /// <summary>
        /// Logs the application usage.
        /// </summary>
        /// <param name="appUsageLogRequest">The application usage log request.</param>
        void LogAppUsageEvent(AppUsageLogRequest appUsageLogRequest);

        #endregion
    }
}