using LI.BusinessLayer.Logging.Data;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Logger class.
    /// </summary>
    public class Logger : BusinessBase, ILogger
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly Logging.ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Logger" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="logger">The logger.</param>
        public Logger(string subSiteCode, Logging.ILogger logger)
        {
            _logger = logger;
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
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Applications the usage log.
        /// </summary>
        /// <param name="logData">The log data.</param>
        public void ApplicationUsageLog(ApplicationUsageLog logData)
        {
            _logger.LogApplicationUsage(logData);
        }

        #endregion
    }
}
