using LI.BusinessLayer.Logging.Data;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Logger interface.
    /// </summary>
    public interface ILogger : IBusinessBase
    {
        /// <summary>
        /// Applications the usage log.
        /// </summary>
        /// <param name="logData">The log data.</param>
        void ApplicationUsageLog(ApplicationUsageLog logData);
        
    }
}
