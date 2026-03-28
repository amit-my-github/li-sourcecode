using System.Messaging;
using System.Globalization;

namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// MSMQ message handler class
    /// </summary>
    public class MsmqMessageHandler : BusinessBase, IMsmqMessageHandler
    {
        #region Member variables

        /// <summary>
        /// The log processor factory
        /// </summary>
        private readonly ILogProcessorFactory _logProcessorFactory;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MsmqMessageHandler" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="logProcessorFactory">The log processor factory.</param>
        public MsmqMessageHandler(string subSiteCode, ILogProcessorFactory logProcessorFactory)
        {
            _logProcessorFactory = logProcessorFactory;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _logProcessorFactory.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logProcessorFactory.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the specified message.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <returns>
        /// Returns true if message processed successfully; otherwise false.
        /// </returns>
        public bool Process(Message message)
        {
            if (message != null)
            {
                var messageType = message.Label;
                var processor = _logProcessorFactory.GetProcessor(messageType);
                if (processor != null)
                {
                    processor.Process(message.Body);
                    return true;
                }
                LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "Unknown message type: {0}, Body: {1}", messageType, message.Body?.ToString() ?? string.Empty));
            }
            return false;
        }

        #endregion
    }
}
