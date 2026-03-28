using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Campaign logger class
    /// </summary>
    public class CampaignLogger : BusinessBase, ICampaignLogger
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of EmailCampaignLogger class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="log">The log.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public CampaignLogger(string subSiteCode, ILogger log, IAppUserRepository appUserRepository)
        {
            _log = log;
            _appUserRepository = appUserRepository;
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
            _log.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _log.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Logs the campaign event.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void LogCampaignEvent(CampaignLogRequest requestData)
        {
            if (requestData == null)
            {
                return;
            }

            var logRequestData = new ApplicationUsageLog
            {
                Timestamp = DateTime.Now,
                EventId = requestData.EventId,
                UserId = requestData.UserId ?? _appUserRepository.GetUserIdByUniqueId(requestData.UniqueId),
                IpAddress = requestData.IpAddress,
                CampaignTemplate = requestData.CampaignTemplate,
                Channel = requestData.Channel
            };
            _log.LogApplicationUsage(logRequestData);
        }

        #endregion

    }
}