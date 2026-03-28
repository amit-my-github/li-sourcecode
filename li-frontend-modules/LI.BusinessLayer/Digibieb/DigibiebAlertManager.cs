using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Language;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Logging;
using System;
using System.Globalization;
using static System.FormattableString;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    ///  Digibieb alert manager class
    /// </summary>
    public class DigibiebAlertManager : BusinessBase, IDigibiebAlertManager
    {
        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The alert filter generator
        /// </summary>
        private readonly IAlertFilterGenerator _alertFilterGenerator;

        /// <summary>
        /// The alert authorization 
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The search information XML generator
        /// </summary>
        private readonly ISearchInfoXmlGenerator _searchInfoXmlGenerator;

        /// <summary>
        /// The language repository
        /// </summary>
        private readonly ILanguageRepository _languageRepository;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly Logging.ILogger _logger;

        /// <summary>
        /// The breadcrumb text generator
        /// </summary>
        private readonly IBreadcrumbTextGenerator _breadcrumbTextGenerator;

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebAlertManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="alertFilterGenerator">The alert filter generator.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="searchInfoXmlGenerator">The search information XML generator.</param>
        /// <param name="languageRepository">The language repository.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="breadcrumbTextGenerator">The breadcrumb text generator.</param>
        public DigibiebAlertManager(string subSiteCode, IAlertRepository alertRepository, ISubSiteInformation subSiteInformation, IAlertFilterGenerator alertFilterGenerator, IAlertAuthorization alertAuthorization, ISearchInfoXmlGenerator searchInfoXmlGenerator, ILanguageRepository languageRepository, Logging.ILogger logger, IBreadcrumbTextGenerator breadcrumbTextGenerator)
        {
            _alertRepository = alertRepository;
            _subSiteInformation = subSiteInformation;
            _alertFilterGenerator = alertFilterGenerator;
            _alertAuthorization = alertAuthorization;
            _searchInfoXmlGenerator = searchInfoXmlGenerator;
            _breadcrumbTextGenerator = breadcrumbTextGenerator;
            _languageRepository = languageRepository;
            _logger = logger;
            SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _alertAuthorization.SubSiteCode = subSiteCode;
            _alertFilterGenerator.SubSiteCode = subSiteCode;
            _breadcrumbTextGenerator.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _alertAuthorization.UiCultureCode = uiCultureCode;
            _alertFilterGenerator.UiCultureCode = uiCultureCode;
            _breadcrumbTextGenerator.UiCultureCode = uiCultureCode;
        }


        /// <summary>
        /// Saves the library alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status
        /// </returns>
        public string SaveLibraryAlert(SaveAlertRequest request)
        {
            if (request != null)
            {
                _searchInfoXmlGenerator.Reset();
                if (request.SearchInformation != null)
                {
                    _searchInfoXmlGenerator.SearchText = request.SearchInformation.SearchText;
                    _searchInfoXmlGenerator.SortBy = request.SearchInformation.SortBy;
                }
                if (request.Filters != null)
                {
                    _breadcrumbTextGenerator.UserId = request.UserId;
                    _breadcrumbTextGenerator.Filters.AddRange(request.Filters);
                    _searchInfoXmlGenerator.Breadcrumb = _breadcrumbTextGenerator.GetBreadcrumbText();
                }
                var alertData = new Data.Entity.Alert
                {
                    Name = request.Name,
                    Remarks = request.Remarks,
                    SendAlertEmail = request.IsEmail,
                    Frequency = request.Frequency,
                    Day = request.Day,
                    SiteID = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                    SearchType = SearchType.Library,
                    UserID = request.UserId,
                    IsSeparateCC = false,
                    DateCreated = DateTime.Now,
                    SearchInfo = _searchInfoXmlGenerator.Generate(SearchType.Library),
                    FilterQueries = _alertFilterGenerator.GenerateAlertFilter(request.Filters, null)
                };
                if (!request.IsEdit)
                {
                    alertData.LanguageId = _languageRepository.GetLanguageId(UiCultureCode);
                }

                if (request.IsEdit && request.Id.HasValue && request.Id.Value > 0)
                {
                    var alertIds = new System.Collections.Generic.List<int> { request.Id.Value };
                    if (!_alertAuthorization.AuthorizeAlertAccess(request.UserId, alertIds, AlertAuthorizationMode.Owner))
                    {
                        return ResponseStatus.NoAccess;
                    }
                    alertData.ID = request.Id.Value;
                    alertData.DateModified = DateTime.Now;
                }
                else if (_alertRepository.GetAlertsCountByUserId(request.UserId) >= ConfigurationParameter.MaxAllowedAlerts)
                {
                    return ResponseStatus.MaxLimitReached;
                }
                AlertDTO alertDetail = null;
                if (alertData.ID > 0)
                {
                    alertDetail = _alertRepository.GetAlertDetails(alertData.ID);
                }
                _alertRepository.SaveLibraryAlert(alertData, request.IsEdit);
                if (!request.IsEdit)
                {
                    LogAlertCreated(request, alertData.ID);
                }
                if (alertDetail != null)
                {
                    LogAlertModified(alertData, request.UserId, alertDetail);
                }
            }
            return ResponseStatus.Success;
        }


        /// <summary>
        /// Removes the library alerts.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status
        /// </returns>
        public string RemoveLibraryAlerts(DeleteDigibiebAlertRequest request)
        {
            if (request == null)
            {
                return ResponseStatus.NotFound;
            }
            if (!_alertAuthorization.AuthorizeAlertAccess(request.UserId, request.AlertIds, AlertAuthorizationMode.WriteAccess))
            {
                return ResponseStatus.NoAccess;
            }
            _alertRepository.RemoveLibraryAlerts(request.AlertIds, request.UserId);
            return ResponseStatus.Success;
        }

        private void LogAlertCreated(SaveAlertRequest request, int alertId)
        {
            var appUsageLog = new AppUsageLogRequest
            {
                EventId = EventType.AlertCreated,
                UserId = request.UserId,
                CompanyId = request.CompanyId,
                ChangesMade = "AlertId:" + alertId.ToString(CultureInfo.InvariantCulture),
                LanguageCode = UiCultureCode
            };
            _logger.LogApplicationUsage(appUsageLog);
        }

        /// <summary>
        /// Logs the alert modified.
        /// </summary>
        /// <param name="alert">The alert.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertDetail">The alert detail.</param>
        private void LogAlertModified(Data.Entity.Alert alert, int userId, AlertDTO alertDetail)
        {
            if (alert.SendAlertEmail != alertDetail.SendAlertEmail || alert.IsSeparateCC != alertDetail.IsSeparateCC || !string.Equals(alert.Frequency, alertDetail.Frequency, StringComparison.OrdinalIgnoreCase) || !string.Equals(alert.Day, alertDetail.Day, StringComparison.OrdinalIgnoreCase))
            {
                var appUsageLog = new AppUsageLogRequest
                {
                    EventId = EventType.ModifyAlert,
                    UserId = userId,
                    ChangesMade = Invariant($"[AlertId]: {alert.ID}, [IsSeparateCC]: {alert.IsSeparateCC}, [Frequency]: {alert.Frequency}, [SendAlertEmail]: {alert.SendAlertEmail}, [CopyTo]: {alertDetail.CopyTo}, [NoAlertToOwner]: {alertDetail.NoAlertToOwner}, [Day]: {alert.Day}"),
                    LanguageCode = UiCultureCode
                };
                _logger.LogApplicationUsage(appUsageLog);
            }
        }

    }
}


