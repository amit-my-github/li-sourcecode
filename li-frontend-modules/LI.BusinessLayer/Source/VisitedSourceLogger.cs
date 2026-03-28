using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Source;
using System;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Visited source logger class
    /// </summary>
    public class VisitedSourceLogger : BusinessBase, IVisitedSourceLogger
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="VisitedSourceLogger" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="logger">The logger.</param>
        public VisitedSourceLogger(string subSiteCode, ILogger logger)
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
        /// Logs the usage for visited source.
        /// </summary>
        /// <param name="request">The request.</param>
        public void LogUsageForVisitedSource(VisitedSourceLoggerRequest request)
        {
            if (request?.UserId != null && request.UserId.Value > 0 && request.Sources.HasItem())
            {
                foreach (var source in request.Sources)
                {
                    var logData = new ApplicationUsageLog
                    {
                        UserId = request.UserId.Value,
                        EventId = EventType.VisitedSource,
                        Timestamp = DateTime.Now,
                        VisitedSource = source,
                        LanguageCode = UiCultureCode
                    };
                    _logger.LogApplicationUsage(logData);
                }

            }
        }

        #endregion
    }
}
