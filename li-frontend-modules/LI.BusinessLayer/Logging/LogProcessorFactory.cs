using LI.Core.Common.Constants;
using System.Collections.Generic;

namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Log processor factory class
    /// </summary>
    public class LogProcessorFactory : BusinessBase, ILogProcessorFactory
    {
        #region Member variables

        /// <summary>
        /// The mapping
        /// </summary>
        private readonly Dictionary<string, ILogProcessor> _mapping;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LogProcessorFactory" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="applicationUsageLogProcessor">The application usage log processor.</param>
        /// <param name="securityLogProcessor">The security log processor.</param>
        public LogProcessorFactory(string subSiteCode, ILogProcessor applicationUsageLogProcessor, ILogProcessor securityLogProcessor)
        {
            if (applicationUsageLogProcessor != null && securityLogProcessor != null)
            {
                applicationUsageLogProcessor.SubSiteCode = subSiteCode;
                securityLogProcessor.SubSiteCode = subSiteCode;
                _mapping = new Dictionary<string, ILogProcessor>
                {
                    {MessageQueueType.ApplicationUsageLog, applicationUsageLogProcessor},
                    {MessageQueueType.SecurityLog, securityLogProcessor}
                };
            }
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the processor.
        /// </summary>
        /// <param name="messageType">Type of the message.</param>
        /// <returns>
        /// Returns log processor
        /// </returns>
        public ILogProcessor GetProcessor(string messageType)
        {
            return _mapping.ContainsKey(messageType) ? _mapping[messageType] : null;
        }

        #endregion
    }
}
