using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Nps;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Nps;
using LI.Resources.Localization;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Placeholder = LI.Core.Common.Constants.Placeholder;

namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// nps feedback campaign manager class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="INpsFeedbackCampaignManager" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsFeedbackCampaignManager : BusinessBase, INpsFeedbackCampaignManager
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The NPS campaign data processor
        /// </summary>
        private readonly INpsCampaignDataProcessor _npsCampaignDataProcessor;

        /// <summary>
        /// The NPS feedback campaign unit of work
        /// </summary>
        private readonly INpsFeedbackCampaignUnitOfWork _npsFeedbackCampaignUnitOfWork;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The NPS campaign duration
        /// </summary>
        private const int NpsCampaignDuration = 6;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsFeedbackCampaignManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="npsCampaignDataProcessor">The NPS campaign data processor.</param>
        /// <param name="npsFeedbackCampaignUnitOfWork">The NPS feedback campaign unit of work.</param>
        /// <param name="mailManager">The mail manager.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        public NpsFeedbackCampaignManager(string subSiteCode, ISolrSearcher solrSearcher, INpsCampaignDataProcessor npsCampaignDataProcessor, INpsFeedbackCampaignUnitOfWork npsFeedbackCampaignUnitOfWork, IMailManager mailManager)
        {
            _solrSearcher = solrSearcher;
            _npsCampaignDataProcessor = npsCampaignDataProcessor;
            _npsFeedbackCampaignUnitOfWork = npsFeedbackCampaignUnitOfWork;
            _mailManager = mailManager;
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
            _npsCampaignDataProcessor.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _npsCampaignDataProcessor.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Determines whether the user is eligible for nps feedback campaign.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if the user eligible for nps feedback campaign.; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEligibleForNpsFeedbackCampaign(int userId)
        {
            _npsFeedbackCampaignUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var userRoles = _npsFeedbackCampaignUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(userId);
            return !_npsFeedbackCampaignUnitOfWork.UserPreferencesRepository.IsNpsDisabled(userId) && _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignRepository.GetZeroNpsScoredFeedbackCampaignCount(userId) < 2 && IsLastNpsEvaluationOk(userId) && _npsFeedbackCampaignUnitOfWork.AppUserRepository.IsEligibleForNpsFeedbackCampaignSelectionCriteria(userId, ConfigurationParameter.SelectionCriteriaDays, ConfigurationParameter.FirstLogOnSelectionCriteriaDays) && !_npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignLogRepository.IsFeedbackAlreadySent(userId, FeedbackCampaignCode.NPS, DateTime.Now.AddMonths(-1 * NpsCampaignDuration)) && !userRoles.Contains(UserRole.CompanyAdministrator);
        }

        /// <summary>
        /// Logs for nps feedback campaign triggered.
        /// </summary>
        /// <param name="request">The request.</param>
        public void LogForNpsFeedbackCampaignTriggered(NpsFeedbackCampaignLogRequest request)
        {
            if (request == null) return;
            var npsFeedbackCampaignLog = Mapper.Map<NpsFeedbackCampaignLogRequest, NpsFeedbackCampaignLog>(request);
            npsFeedbackCampaignLog.DateAdded = DateTime.Now;
            _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignLogRepository.Add(npsFeedbackCampaignLog);
        }

        /// <summary>
        /// Determines whether the user is eligible under usage criteria.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        /// <param name="triggeredFrom">The triggered from.</param>
        /// <returns>
        /// True if the user is eligible under usage criteria; otherwise, false.
        /// </returns>
        public bool IsEligibleUnderUsageCriteria(int userId, string feedbackCampaignCode, string triggeredFrom)
        {
            if (userId > 0 && !string.IsNullOrWhiteSpace(feedbackCampaignCode) && !string.IsNullOrWhiteSpace(triggeredFrom))
            {
                DateTime? fromDate = null;
                if (string.Equals(feedbackCampaignCode, FeedbackCampaignCode.NPS, StringComparison.OrdinalIgnoreCase))
                {
                    fromDate = DateTime.Now.AddMonths(-1 * NpsCampaignDuration);
                }
                if (_npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignLogRepository.IsFeedbackAlreadySent(userId, feedbackCampaignCode, fromDate))
                {
                    return false;
                }
                switch (triggeredFrom)
                {
                    case NpsTriggerType.Search:
                        return GetSolrEventLogCount(userId, EventType.SearchSessionSearchQuery, DateTime.Today.AddDays(-6)) > 1;
                    case NpsTriggerType.Alert:
                        return _npsFeedbackCampaignUnitOfWork.AlertRepository.GetAlertCount(userId) > 2;
                    case NpsTriggerType.Dossier:
                        var rootDossierCount = _npsFeedbackCampaignUnitOfWork.DossierRepository.GetCountOfDossiersByUserId(userId);
                        return rootDossierCount > 2 || rootDossierCount + _npsFeedbackCampaignUnitOfWork.DossierDocRepository.GetTotalSubDossierCount(userId) > 2;
                    case FeedbackTriggerType.QueryAssistant:
                        return IsEligibleForSurvey(userId, LoggingSearchType.QueryAssistantSearch);
                    case FeedbackTriggerType.ParallelPrecedents:
                        return IsEligibleForSurvey(userId, LoggingSearchType.ParallelPrecedentsSearch);
                    default:
                        return false;
                }
            }
            return false;
        }

        /// <summary>
        /// Saves the feedback campaign if eligible under usage criteria or logs warning.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SaveFeedbackCampaign(NpsFeedbackRequest request)
        {
            if (request != null && request.UserId > 0)
            {
                DateTime? fromDate = string.Equals(request.FeedbackCampaignCode, FeedbackCampaignCode.NPS, StringComparison.OrdinalIgnoreCase) ? (DateTime?)DateTime.Now.AddMonths(-1 * NpsCampaignDuration) : null;
                if (request.IsTriggeredManually || !_npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignRepository.IsFeedbackAlreadyExist(request.UserId.Value, fromDate, request.FeedbackCampaignCode))
                {
                    if (request.IsNpsDisabled)
                    {
                        _npsFeedbackCampaignUnitOfWork.UserPreferencesRepository.UpdateIsNpsDisabledPreference(request.UserId ?? 0, request.IsNpsDisabled);
                    }
                    else
                    {
                        var telephoneNumber = GetTelephoneNumber(request.UserId ?? 0);
                        if (!string.IsNullOrWhiteSpace(request.Telephone) && !string.Equals(telephoneNumber, request.Telephone, StringComparison.OrdinalIgnoreCase))
                        {
                            _npsFeedbackCampaignUnitOfWork.AppUserRepository.UpdateTelephoneNumber(request.UserId ?? 0, request.Telephone);
                        }
                        if (string.IsNullOrWhiteSpace(request.UsageType))
                        {
                            request.UsageType = GetUsageType(request.UserId ?? 0);
                        }
                    }
                    _npsCampaignDataProcessor.SaveFeedbackCampaign(request);
                }
                else
                {
                    ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "NPS feedback re-attempted and hence ignored. UserId = {0}, Score = {1}", request.UserId, request.Score));
                }
            }
        }

        /// <summary>
        /// Gets the telephone number.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns telephone number.
        /// </returns>
        public string GetTelephoneNumber(int userId)
        {
            var telephoneNumber = string.Empty;
            if (userId > 0)
            {
                telephoneNumber = _npsFeedbackCampaignUnitOfWork.AppUserRepository.GetTelephoneNumber(userId);
            }

            return telephoneNumber;
        }

        /// <summary>
        /// Gets the type of the usage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns usage type.
        /// </returns>
        public string GetUsageType(int userId)
        {
            var usageType = NpsUsageType.First;
            var firstLogOnOfUser = _npsFeedbackCampaignUnitOfWork.AppUserRepository.GetFirstLogOnOfUser(userId);
            if (firstLogOnOfUser != null)
            {
                var currentDate = DateTime.Now;
                var date = currentDate - firstLogOnOfUser.Value;
                var days = date.Days;
                if (days > 90 && days <= 270)
                {
                    usageType = NpsUsageType.Intermediate;
                }
                else if (days > 270)
                {
                    usageType = NpsUsageType.Mature;
                }
            }
            return usageType;
        }

        /// <summary>
        /// Sends the NPS feedback mail.
        /// </summary>
        /// <returns>
        /// Returns status
        /// </returns>
        public string SendNpsFeedbackMail()
        {
            var timestamp = DateTime.Now.Date;
            var npsFeedbackCampaigns = _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignRepository.GetUserIdsToSendNpsFeedback(timestamp);
            if (npsFeedbackCampaigns.HasItem())
            {
                foreach (var npsFeedbackCampaign in npsFeedbackCampaigns)
                {
                    var userDetail = _npsFeedbackCampaignUnitOfWork.AppUserRepository.GetUserDetail(npsFeedbackCampaign.UserId.Value);
                    if (userDetail != null)
                    {
                        var isMailSent = SendMail(npsFeedbackCampaign.Id, npsFeedbackCampaign.CampaignDate.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture), userDetail);
                        if (isMailSent)
                        {
                            _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignRepository.UpdateFeedbackMailSentOnByCampaignId(npsFeedbackCampaign.Id);
                        }
                    }
                }
                ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "NPS feedback prior than {0} has been sent.", timestamp));
                return ResponseStatus.Success;
            }
            ApplicationLogManager.Logger.Info("No pending feedback to sent.");
            return ResponseStatus.NoDataFound;
        }

        /// <summary>
        /// Gets the solr event log counts.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="fromDate">From date.</param>
        /// <param name="toDate">To date.</param>
        /// <returns>
        /// Returns count of event logs from solr
        /// </returns>
        private int GetSolrEventLogCount(int userId, int eventId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(AppUsageIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)))
            {
                Rows = 0,
                Fields = new[] { AppUsageIndex.EventId },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AppUsageIndex.EventId, eventId.ToString(CultureInfo.InvariantCulture)),
                }
            };
            if (fromDate.HasValue)
            {
                toDate = toDate ?? DateTime.Today;
                queryBuilder.FilterQueries.Add(new SolrRangeQuery<int>(AppUsageIndex.ShortTimestamp, Convert.ToInt32(fromDate.Value.Date.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture), Convert.ToInt32(toDate.Value.Date.ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture))
                );
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result?.NumberFound ?? 0;
        }

        /// <summary>
        /// Determines whether the specified user identifier is last NPS evaluation ok.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if the specified user identifier is last NPS evaluation ok; otherwise, false.
        /// </returns>
        private bool IsLastNpsEvaluationOk(int userId)
        {
            var npsDetail = _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignRepository.GetLastNpsFeedbackCampaign(userId);
            return npsDetail == null || npsDetail.Score != 0 || npsDetail.CampaignDate.Date.AddYears(1) < DateTime.Now.Date;
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="campaignId">The campaign identifier.</param>
        /// <param name="campaignDate">The campaign date.</param>
        /// <param name="userDetail">The user detail.</param>
        /// <returns>
        /// Returns true if mail send successfully otherwise false
        /// </returns>
        private bool SendMail(long campaignId, string campaignDate, AppUserDTO userDetail)
        {
            if (!string.IsNullOrWhiteSpace(userDetail.Email))
            {
                var npsDrivers = _npsFeedbackCampaignUnitOfWork.NpsFeedbackCampaignDriversRepository.GetFeedbackCampaignDriversByNpsFeedbackCampaignIds(new List<long> { campaignId });
                var userDefaultLanguage = _npsFeedbackCampaignUnitOfWork.UserPreferencesRepository.GetUserLanguagePreference(userDetail.UserID);
                var userIdHashCode = DataValidator.GetHash(userDetail.UserID.ToString(CultureInfo.InvariantCulture));
                var url = string.Format(CultureInfo.InvariantCulture, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()) + "/userprofile/npsunsubscribe?code={0}", userIdHashCode);
                var templatePlaceholder = new Dictionary<string, string>
                {
                    {Placeholder.UserName, userDetail.FullName},
                    {Placeholder.NpsFeedbackCampaignDate, campaignDate},
                    {Placeholder.NpsDrivers, GetNpsDrivers(npsDrivers.OrderBy(x=>x.Id).ToList(), userDefaultLanguage)},
                    {Placeholder.NpsEmailUnsubscribeLink, url}
                };
                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InfoFromEmailAddress, SubSiteCode),
                    IsHtmlBody = true,
                    ToEmail = userDetail.Email,
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
                };
                _mailManager.UiCultureCode = userDefaultLanguage;
                _mailManager.TemplateKey = Core.Common.Constants.Template.NpsFeedbackCampaignUserFeedbackRequest;
                _mailManager.TemplatePlaceholders = templatePlaceholder;
                _mailManager.SetTemplate();
                return _mailManager.SendMail(mailData);
            }
            return false;
        }

        /// <summary>
        /// Gets the NPS drivers.
        /// </summary>
        /// <param name="npsDrivers">The NPS drivers.</param>
        /// <param name="userDefaultLanguage">The user default language.</param>
        /// <returns>
        /// Returns NPS drivers.
        /// </returns>
        private static string GetNpsDrivers(ICollection<NpsFeedbackCampaignDriver> npsDrivers, string userDefaultLanguage)
        {
            var campaignDrivers = new StringBuilder();
            if (npsDrivers.HasItem())
            {
                campaignDrivers.Append("<ul>");
                foreach (var npsDriver in npsDrivers)
                {
                    if (string.Equals(npsDriver.Code, NpsFeedbackCampaignDriverPrefix.Activation, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(npsDriver.Code, NpsFeedbackCampaignDriverPrefix.Help, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(npsDriver.Code, NpsFeedbackCampaignDriverPrefix.Content, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(npsDriver.Code, NpsFeedbackCampaignDriverPrefix.Support, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(npsDriver.Code, NpsFeedbackCampaignDriverPrefix.OverallExperience, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(npsDriver.Code, NpsFeedbackCampaignDriverPrefix.ProductExperience, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(npsDriver.Code, NpsFeedbackCampaignDriverPrefix.Product, StringComparison.OrdinalIgnoreCase))
                    {
                        campaignDrivers.Append("<li>");
                        campaignDrivers.Append(TextResourceManager.GetResource(string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, npsDriver.Code), userDefaultLanguage));
                        campaignDrivers.Append("</li>");
                    }
                    else if (npsDriver.Code.Contains(NpsFeedbackCampaignDriverPrefix.Activation) ||
                        npsDriver.Code.Contains(NpsFeedbackCampaignDriverPrefix.Help) ||
                        npsDriver.Code.Contains(NpsFeedbackCampaignDriverPrefix.Content) ||
                        npsDriver.Code.Contains(NpsFeedbackCampaignDriverPrefix.Support) ||
                        npsDriver.Code.Contains(NpsFeedbackCampaignDriverPrefix.OverallExperience) ||
                        npsDriver.Code.StartsWith(NpsFeedbackCampaignDriverPrefix.ProductExperience, StringComparison.OrdinalIgnoreCase) ||
                        npsDriver.Code.Contains(NpsFeedbackCampaignDriverPrefix.Product))
                    {
                        campaignDrivers.Append("<ul><li>");
                        if (npsDriver.Code.Contains(NpsFeedbackCampaignDriverPrefix.Others))
                        {
                            campaignDrivers.Append(string.Concat(TextResourceManager.GetResource(string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, npsDriver.Code), userDefaultLanguage), ": ", npsDriver.Remarks));
                        }
                        else
                        {
                            campaignDrivers.Append(TextResourceManager.GetResource(string.Format(CultureInfo.InvariantCulture, "{0}{1}", NpsFeedbackCampaignDriverPrefix.NpsFeedbackDriverRoot, npsDriver.Code), userDefaultLanguage));
                        }
                        campaignDrivers.Append("</li></ul>");
                    }

                }
                campaignDrivers.Append("</ul>");
            }
            return campaignDrivers.ToString();
        }

        /// <summary>
        /// Determines whether it is eligible for survey for the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchTypeId">The search type identifier.</param>
        /// <returns>
        /// True, if it is eligible for survey for the specified user identifier; otherwise false.
        /// </returns>
        private bool IsEligibleForSurvey(int userId, long searchTypeId)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(AppUsageIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)))
            {
                Rows = 0,
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AppUsageIndex.EventId, EventType.SearchData.ToString(CultureInfo.InvariantCulture)),
                    new SolrFieldQuery(AppUsageIndex.SearchTypeId, searchTypeId.ToString(CultureInfo.InvariantCulture)),
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return (result?.NumberFound ?? 0) > 3;
        }

        #endregion
    }
}