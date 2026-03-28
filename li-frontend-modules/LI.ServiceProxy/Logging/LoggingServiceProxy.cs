using LI.Model.BusinessModel.Logging;

namespace LI.ServiceProxy.Logging
{
    /// <summary>
    /// Logging service proxy class
    /// </summary>
    public class LoggingServiceProxy : ServiceProxyBase, ILoggingServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LoggingServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public LoggingServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Logging/Log/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Log user security.
        /// </summary>
        /// <param name="securityLogRequest">The security log request.</param>
        public void LogSecurityEvent(SecurityLogRequest securityLogRequest)
        {
            MakeRequest<object, SecurityLogRequest>("LogSecurityEvent", ServiceRequestType.Post, securityLogRequest);
        }

        /// <summary>
        /// Log application usage.
        /// </summary>
        /// <param name="appUsageLogRequest">The application usage log request.</param>
        public void LogAppUsageEvent(AppUsageLogRequest appUsageLogRequest)
        {
            MakeRequest<object, AppUsageLogRequest>("LogAppUsageEvent", ServiceRequestType.Post, appUsageLogRequest);
        }
        
        #endregion

    }
}