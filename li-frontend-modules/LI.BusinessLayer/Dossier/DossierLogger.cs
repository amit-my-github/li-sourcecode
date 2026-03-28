using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.User;
using System.Globalization;
using System.Text;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.Dossier
{

    /// <summary>
    /// Dossier logger class
    /// </summary>
    public class DossierLogger : BusinessBase, IDossierLogger
    {

        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The campaign logger
        /// </summary>
        private readonly ICampaignLogger _campaignLogger;

        #endregion

        #region Constructors and Finalizers   

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierLogger" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="campaignLogger">The campaign logger.</param>
        public DossierLogger(string subSiteCode, ILogger logger, ICampaignLogger campaignLogger)
        {
            _logger = logger;
            _campaignLogger = campaignLogger;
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
            _campaignLogger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
            _campaignLogger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Logs the dossier created.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierType">Type of the dossier.</param>
        public void LogDossierCreated(long dossierId, int companyId, int userId, string dossierType)
        {
            var appUsageLog = new AppUsageLogRequest()
            {
                EventId = EventType.DossierCreated,
                UserId = userId,
                CompanyId = companyId,
                ChangesMade = "DossierId:" + dossierId.ToString(CultureInfo.InvariantCulture) + ", DossierType: " + dossierType,
                ChangeByUserId = userId,
                LanguageCode = UiCultureCode
            };
            _logger.LogApplicationUsage(appUsageLog);
        }

        /// <summary>
        /// Logs the dossier alert mapping.
        /// </summary>
        /// <param name="dossierHeaderAlertMappingLog">The dossier header alert mapping log.</param>
        public void LogDossierAlertMapping(DossierHeaderAlertMappingLog dossierHeaderAlertMappingLog)
        {
            var appUsageLog = new AppUsageLogRequest
            {
                EventId = dossierHeaderAlertMappingLog.EventId,
                LanguageCode = UiCultureCode
            };
            var changeMade = new StringBuilder();
            if (dossierHeaderAlertMappingLog.DossierId.HasValue)
            {
                changeMade.Append("[DossierID]: " + dossierHeaderAlertMappingLog.DossierId.Value.ToString(CultureInfo.InvariantCulture) + ", ");
            }
            if (dossierHeaderAlertMappingLog.DossierHeaderId.HasValue)
            {
                changeMade.Append("[HeaderID]: " + dossierHeaderAlertMappingLog.DossierHeaderId.Value.ToString(CultureInfo.InvariantCulture) + ", ");
            }
            if (dossierHeaderAlertMappingLog.AlertId.HasValue)
            {
                changeMade.Append("[AlertID]: " + dossierHeaderAlertMappingLog.AlertId.Value.ToString(CultureInfo.InvariantCulture) + ", ");
            }
            if (!string.IsNullOrWhiteSpace(dossierHeaderAlertMappingLog.Reason))
            {
                changeMade.Append("[Reason]: " + dossierHeaderAlertMappingLog.Reason + " ");
            }
            if (dossierHeaderAlertMappingLog.UserId.HasValue)
            {
                appUsageLog.UserId = dossierHeaderAlertMappingLog.UserId.Value;
                appUsageLog.ChangeByUserId = dossierHeaderAlertMappingLog.UserId.Value;
            }
            if (changeMade.Length > 0)
            {
                var message = dossierHeaderAlertMappingLog.EventId == EventType.LinkAlertToDossier ? "Link alert to dossier: " : "Unlink alert from dossier: ";
                var changeMadeMessage = string.Concat(message, changeMade);
                appUsageLog.ChangesMade = changeMadeMessage;
                _logger.LogApplicationUsage(appUsageLog);
            }
        }

        /// <summary>
        /// Logs the campaign event.
        /// </summary>
        /// <param name="shareViaLinkRequest">The share via link request.</param>
        public void LogCampaignEvent(ShareViaLinkRequest shareViaLinkRequest)
        {
            if (shareViaLinkRequest != null)
            {
                var campaignLog = new CampaignLogRequest { UserId = shareViaLinkRequest.UserId, IpAddress = shareViaLinkRequest.IpAddress, CampaignTemplate = string.IsNullOrWhiteSpace(shareViaLinkRequest.Campaign) ? DefaultCampaignTemplate.ShareViaLink : shareViaLinkRequest.Campaign, EventId = EventType.ShareViaLinkRequest, Channel = shareViaLinkRequest.Channel };
                _campaignLogger.LogCampaignEvent(campaignLog);
            }
        }

        #endregion
    }
}
