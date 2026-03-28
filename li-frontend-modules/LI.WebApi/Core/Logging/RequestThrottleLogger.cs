using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using WebApiThrottle;

namespace LI.WebApi.Core.Logging
{
    /// <summary>
    /// Request throttle logger class
    /// </summary>
    /// <seealso cref="IThrottleLogger" />
    [ExcludeFromCodeCoverage]
    public class RequestThrottleLogger : IThrottleLogger
    {
        /// <summary>
        /// Logs the specified entry.
        /// </summary>
        /// <param name="entry">The entry.</param>
        public void Log(ThrottleLogEntry entry)
        {
            var logMessage = string.Format(CultureInfo.InvariantCulture, "{0} Request {1} from {2} has been throttled (blocked), quota {3}/{4} exceeded by {5} - {6}",
                entry.LogDate, entry.RequestId, entry.ClientIp, entry.RateLimit, entry.RateLimitPeriod, entry.TotalRequests, entry.Endpoint);

            LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Warn(logMessage);
        }
    }
}