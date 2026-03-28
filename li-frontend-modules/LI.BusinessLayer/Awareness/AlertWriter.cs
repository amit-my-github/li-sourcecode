using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using static System.FormattableString;
using SearchType = LI.Core.Common.Constants.SearchType;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert Writer class
    /// </summary>
    public class AlertWriter : BusinessBase, IAlertWriter
    {
        #region Member variables

        /// <summary>
        /// The save alert unit of work
        /// </summary>
        private readonly ISaveAlertUnitOfWork _saveAlertUnitOfWork;

        /// <summary>
        /// The alert filter generator
        /// </summary>
        private readonly IAlertFilterGenerator _alertFilterGenerator;

        /// <summary>
        /// The awareness widget manager
        /// </summary>
        private readonly IAwarenessWidgetManager _awarenessWidgetManager;

        /// <summary>
        /// The dossier tag navigation provider
        /// </summary>
        private readonly IDossierTagNavigationProvider _dossierTagNavigationProvider;

        /// <summary>
        /// The search information XML generator
        /// </summary>
        private readonly ISearchInfoXmlGenerator _searchInfoXmlGenerator;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The custom filter manager
        /// </summary>
        private readonly ICustomFilterManager _customFilterManager;

        /// <summary>
        /// The source information provider
        /// </summary>
        private readonly ISourceInformationProvider _sourceInformationProvider;

        /// <summary>
        /// The custom filter authorization
        /// </summary>
        private readonly ICustomFilterAuthorization _customFilterAuthorization;

        /// <summary>
        /// The alert writer request authorization
        /// </summary>
        private readonly IAlertWriterRequestAuthorization _alertWriterRequestAuthorization;

        /// <summary>
        /// The alert writer dossier mapper
        /// </summary>
        private readonly IAlertWriterDossierMapper _alertWriterDossierMapper;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly Logging.ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the Alert Writer class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="saveAlertUnitOfWork">The save alert unit of work.</param>
        /// <param name="alertFilterGenerator">The alert filter generator.</param>
        /// <param name="awarenessWidgetManager">The awareness widget manager.</param>
        /// <param name="dossierTagNavigationProvider">The dossier tag navigation provider.</param>
        /// <param name="searchInfoXmlGenerator">The search information XML generator.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="customFilterManager">The custom filter manager.</param>
        /// <param name="sourceInformationProvider">The source information provider.</param>
        /// <param name="customFilterAuthorization">The custom filter authorization.</param>
        /// <param name="alertWriterRequestAuthorization">The alert writer request authorization.</param>
        /// <param name="alertWriterDossierMapper">The alert writer dossier mapper.</param>
        /// <param name="logger">The logger.</param>
        public AlertWriter(string subSiteCode, ISaveAlertUnitOfWork saveAlertUnitOfWork, IAlertFilterGenerator alertFilterGenerator, IAwarenessWidgetManager awarenessWidgetManager, IDossierTagNavigationProvider dossierTagNavigationProvider, ISearchInfoXmlGenerator searchInfoXmlGenerator, ISubSiteInformation subSiteInformation, ICustomFilterManager customFilterManager, ISourceInformationProvider sourceInformationProvider, ICustomFilterAuthorization customFilterAuthorization, IAlertWriterRequestAuthorization alertWriterRequestAuthorization, IAlertWriterDossierMapper alertWriterDossierMapper, Logging.ILogger logger)
        {
            _saveAlertUnitOfWork = saveAlertUnitOfWork;
            _alertFilterGenerator = alertFilterGenerator;
            _awarenessWidgetManager = awarenessWidgetManager;
            _dossierTagNavigationProvider = dossierTagNavigationProvider;
            _searchInfoXmlGenerator = searchInfoXmlGenerator;
            _subSiteInformation = subSiteInformation;
            _customFilterManager = customFilterManager;
            _sourceInformationProvider = sourceInformationProvider;
            _customFilterAuthorization = customFilterAuthorization;
            _alertWriterRequestAuthorization = alertWriterRequestAuthorization;
            _alertWriterDossierMapper = alertWriterDossierMapper;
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
            _alertFilterGenerator.SubSiteCode = subSiteCode;
            _awarenessWidgetManager.SubSiteCode = subSiteCode;
            _dossierTagNavigationProvider.SubSiteCode = subSiteCode;
            _customFilterManager.SubSiteCode = subSiteCode;
            _sourceInformationProvider.SubSiteCode = subSiteCode;
            _customFilterAuthorization.SubSiteCode = subSiteCode;
            _alertWriterRequestAuthorization.SubSiteCode = subSiteCode;
            _alertWriterDossierMapper.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _alertFilterGenerator.UiCultureCode = uiCultureCode;
            _awarenessWidgetManager.UiCultureCode = uiCultureCode;
            _dossierTagNavigationProvider.UiCultureCode = uiCultureCode;
            _customFilterManager.UiCultureCode = uiCultureCode;
            _sourceInformationProvider.UiCultureCode = uiCultureCode;
            _customFilterAuthorization.UiCultureCode = uiCultureCode;
            _alertWriterRequestAuthorization.UiCultureCode = uiCultureCode;
            _alertWriterDossierMapper.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the save request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Response status
        /// </returns>
        public string ProcessRequest(SaveAlertRequest request)
        {
            InitializeDatabaseConnection();
            var subSiteInfo = _subSiteInformation.GetSiteByCode(SubSiteCode);
            var preSelectionFilter = new List<int>();
            if (request != null && subSiteInfo != null)
            {
                var status = _alertWriterRequestAuthorization.AuthorizeRequest(request);
                if (!string.Equals(ResponseStatus.Valid, status, StringComparison.OrdinalIgnoreCase))
                {
                    return status;
                }
                var alertData = new LI.Data.Entity.Alert
                {
                    Name = request.Name,
                    Remarks = request.Remarks,
                    SendAlertEmail = request.IsEmail,
                    Frequency = request.IsEmail && !string.IsNullOrWhiteSpace(request.Frequency) ? request.Frequency : AlertFrequency.Daily,
                    Day = request.Day,
                    IsSeparateCC = request.IsSeparateCc
                };
                if (!request.IsEdit)
                {
                    alertData.SiteID = subSiteInfo.ID;
                    alertData.SearchType = request.SearchType;
                    alertData.UserID = request.UserId;
                    alertData.DateCreated = DateTime.Now;
                    alertData.LanguageId = _saveAlertUnitOfWork.LanguageRepository.GetLanguageId(UiCultureCode);
                    alertData.SearchInfo = GetSearchInfo(request);
                    alertData.FilterQueries = _alertFilterGenerator.GenerateAlertFilter(request.Filters, request.ExcludedFilters);
                    preSelectionFilter.AddRange(GetPreSelectionFilterIdentifier(request, subSiteInfo));
                }

                if (request.IsEdit)
                {
                    alertData.ID = request.Id ?? 0;
                    alertData.DateModified = DateTime.Now;
                }
                else if (request.IsEditSearchProfile)
                {
                    alertData.ID = request.Id.HasValue && request.Id.Value > 0 ? request.Id.Value : 0;
                    var alertDetails = _saveAlertUnitOfWork.AlertRepository.GetAlertInformation(request.Id ?? 0, subSiteInfo.ID);
                    if (alertDetails != null)
                    {
                        if (!string.Equals(alertDetails.Name, request.Name, StringComparison.OrdinalIgnoreCase))
                        {
                            alertData.ID = 0;
                            alertData.DateCreated = DateTime.Now;
                        }
                        else
                        {
                            alertData.DateModified = DateTime.Now;
                            alertData.CriteriaModifiedOn = DateTime.Now;
                        }
                    }
                }
                var dossierResponse = ProcessAlertDossierMapping(request);
                if (!string.Equals(ResponseStatus.Valid, dossierResponse, StringComparison.OrdinalIgnoreCase))
                {
                    return dossierResponse;
                }

                AlertDTO alertDetail = null;
                var isAlertExists = alertData.ID > 0;
                if (isAlertExists)
                {
                    alertDetail = _saveAlertUnitOfWork.AlertRepository.GetAlertDetails(alertData.ID);
                }
                var alertId = _saveAlertUnitOfWork.AlertRepository.SaveAlert(alertData, request.IsEdit);
                if (isAlertExists)
                {
                    LogAlertModified(alertData, request.UserId, alertDetail);
                }
                else
                {
                    LogAlertCreated(request, alertId);
                }
                if (alertId > 0)
                {
                    _customFilterManager.SaveAlertCustomFilterMapping(request, preSelectionFilter, alertId);
                    SaveDossierAlertHeaderMapping(request, alertId);
                    status = AddAlertOnHomepageWidget(request, alertId);
                    if (string.Equals(ResponseStatus.MaxAwarenessForHomepageLimitReached, status, StringComparison.OrdinalIgnoreCase))
                    {
                        return ResponseStatus.Success + "_" + ResponseStatus.MaxAwarenessForHomepageLimitReached;
                    }
                }
                else
                {
                    return ResponseStatus.Failure;
                }
            }
            else
            {
                return ResponseStatus.Failure;
            }
            return ResponseStatus.Success;
        }


        /// <summary>
        /// Gets the search information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// return xml document  
        /// </returns>
        private string GetSearchInfo(SaveAlertRequest request)
        {
            var xml = string.Empty;
            _searchInfoXmlGenerator.Reset();
            if (request?.SearchInformation != null)
            {
                switch (request.SearchType)
                {
                    case SearchType.Comprehensive:
                        _searchInfoXmlGenerator.SearchText = request.SearchInformation.SearchText;
                        _searchInfoXmlGenerator.PublicationDate = request.SearchInformation.DatumPublication;
                        _searchInfoXmlGenerator.ComprehensiveSearchFromDate = request.SearchInformation.ComprehensiveSearchFromDate;
                        _searchInfoXmlGenerator.ComprehensiveSearchToDate = request.SearchInformation.ComprehensiveSearchToDate;
                        _searchInfoXmlGenerator.NotSearchText = request.SearchInformation.NotSearchText;
                        _searchInfoXmlGenerator.ComprehensiveSearchTitleText = request.SearchInformation.ComprehensiveSearchTitleText;
                        _searchInfoXmlGenerator.ComprehensiveSearchAuthorText = request.SearchInformation.ComprehensiveSearchAuthorText;
                        _searchInfoXmlGenerator.IsBooleanWildcard = request.SearchInformation.IsBooleanWildcardSearch;
                        _searchInfoXmlGenerator.Breadcrumb = request.SearchInformation.BreadCrumb;
                        _searchInfoXmlGenerator.IsExtended = request.SearchInformation.IsExtended;
                        _searchInfoXmlGenerator.SortBy = request.SearchInformation.SortBy;
                        _searchInfoXmlGenerator.ComprehensiveSearchToDateChecked = request.SearchInformation.ComprehensiveSearchToDateChecked;
                        _searchInfoXmlGenerator.ComprehensiveSearchBreadcrumb = request.SearchInformation.ComprehensiveSearchBreadcrumb;
                        break;
                    case SearchType.Basic:
                    case SearchType.SourceAndCatalog:
                    case SearchType.Library:
                        _searchInfoXmlGenerator.Breadcrumb = request.SearchInformation.BreadCrumb;
                        _searchInfoXmlGenerator.SortBy = request.SearchInformation.SortBy;
                        _searchInfoXmlGenerator.SearchText = request.SearchInformation.SearchText;
                        break;
                    case SearchType.Dossier:
                        _searchInfoXmlGenerator.DossierId = request.SearchInformation.DossierId;
                        _searchInfoXmlGenerator.SearchText = request.SearchInformation.SearchText;
                        AddTagFilters(request);
                        _searchInfoXmlGenerator.Breadcrumb = request.SearchInformation.BreadCrumb;
                        _searchInfoXmlGenerator.SubDossierId = request.SubDossierId;
                        break;
                    case SearchType.ParliamentHistory:
                        _searchInfoXmlGenerator.SearchText = request.SearchInformation.SearchText;
                        _searchInfoXmlGenerator.ParliamentHistorySearch = request.SearchInformation.ParliamentHistorySearch;
                        _searchInfoXmlGenerator.DocumentId = request.SearchInformation.DocumentId;
                        _searchInfoXmlGenerator.SpecialFeatureName = request.SearchInformation.SpecialFeatureName;
                        _searchInfoXmlGenerator.Breadcrumb = request.SearchInformation.BreadCrumb;
                        break;
                    case SearchType.DocumentBrowserWithBron:
                        _sourceInformationProvider.UserId = request.UserId;
                        _sourceInformationProvider.Sources.Clear();
                        _sourceInformationProvider.Sources.AddRange(request.Sources);
                        GetSourceInformation();
                        var displayCode = string.Join("ñ", request.Sources.Select(x => x));
                        _searchInfoXmlGenerator.DisplayCode = "ñ" + displayCode + "ñ";
                        _searchInfoXmlGenerator.Breadcrumb = request.SearchInformation.BreadCrumb;
                        break;
                }
                xml = _searchInfoXmlGenerator.Generate(request.SearchType);
            }
            return xml;
        }

        /// <summary>
        /// Gets the source information.
        /// </summary>
        private void GetSourceInformation()
        {
            var solrResult = _sourceInformationProvider.GetSourceInformation();
            if (solrResult.HasItem())
            {
                var identifiers = solrResult.Select(x => x.Id.ToString(CultureInfo.CurrentCulture)).ToList();
                if (identifiers.HasItem())
                {
                    _searchInfoXmlGenerator.PublicationTitleIds = string.Join(",", identifiers.Select(x => x));
                }
            }
        }

        /// <summary>
        /// Adds the tag filters.
        /// </summary>
        /// <param name="request">The request.</param>
        private void AddTagFilters(SaveAlertRequest request)
        {
            if (request.Filters.HasItem())
            {
                var tagFilters = _dossierTagNavigationProvider.ParseTagsSelectionFilter(request.Filters);
                if (tagFilters != null && tagFilters.IncludedTags.HasItem())
                {
                    var filters = new List<string>();
                    foreach (var includedTag in tagFilters.IncludedTags)
                    {
                        filters.Add(string.Join(",", includedTag));
                    }
                    _searchInfoXmlGenerator.IncludedTags = string.Join("|", filters);
                }

                if (tagFilters != null && tagFilters.ExcludedTags.HasItem())
                {
                    _searchInfoXmlGenerator.ExcludedTags = string.Join(",", tagFilters.ExcludedTags);
                }
            }
        }

        /// <summary>
        /// Gets the custom filters identifier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="subSite">The sub site.</param>
        /// <returns>
        /// return Pre selection filters Identifiers
        /// </returns>
        private List<int> GetPreSelectionFilterIdentifier(SaveAlertRequest request, SiteInformationDTO subSite)
        {
            var customFilterIds = new List<int>();
            if (request.Filters.HasItem())
            {
                var filterNavigation = request.Filters.FirstOrDefault(x => x.Contains(CustomNavigations.CustomFilters + ":"));
                if (!string.IsNullOrWhiteSpace(filterNavigation))
                {
                    var customFilter = NavigationUtility.ParseFilter(filterNavigation);
                    if (customFilter.Item2.HasItem())
                    {
                        var selectedFilterIds = customFilter.Item2.Select(x => Convert.ToInt32(x, CultureInfo.InvariantCulture)).ToList();
                        var filterDetails = _saveAlertUnitOfWork.PreSelectionProfilesRepository.GetUserCustomFilters(request.UserId, selectedFilterIds, subSite.ID);
                        if (filterDetails.HasData())
                        {
                            customFilterIds.AddRange(filterDetails.Tables[0].AsEnumerable().Select(x => x.Field<int>("ID")).ToList());
                        }
                    }
                }
            }
            return customFilterIds;
        }

        /// <summary>
        /// Initializes the database connection.
        /// </summary>
        private void InitializeDatabaseConnection()
        {
            var connectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _saveAlertUnitOfWork.AlertRepository.ConnectionString = connectionString;
            _saveAlertUnitOfWork.PreSelectionProfilesRepository.ConnectionString = connectionString;
            _saveAlertUnitOfWork.AlertPreSelectionProfileMappingRepository.ConnectionString = connectionString;
            _saveAlertUnitOfWork.DossierHeaderAlertMappingRepository.ConnectionString = connectionString;
            _saveAlertUnitOfWork.HomepageAwarenessRepository.ConnectionString = connectionString;
            _saveAlertUnitOfWork.DossierRepository.ConnectionString = connectionString;
        }

        /// <summary>
        /// Processes the alert dossier mapping.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// return response status
        /// </returns>
        private string ProcessAlertDossierMapping(SaveAlertRequest request)
        {
            return _alertWriterDossierMapper.ProcessDossierMapping(request);
        }

        /// <summary>
        /// Saves the dossier alert header mapping.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertId">The alert identifier.</param>
        private void SaveDossierAlertHeaderMapping(SaveAlertRequest request, int alertId)
        {
            if (_saveAlertUnitOfWork.DossierHeaderAlertMappingRepository.GetDossierHeaderAlertMappingId(alertId) > 0)
            {
                var dossierHeaderAlertMappings = _saveAlertUnitOfWork.DossierHeaderAlertMappingRepository.DeleteDossierAlertMapping(alertId, request.UserId);
                _alertWriterDossierMapper.LogDeleteDossierAlertMapping(dossierHeaderAlertMappings, alertId, request.UserId);
            }
            if (request.IsNewsletter)
            {
                _alertWriterDossierMapper.SaveDossierHeaderAlertMapping(request.MappedAlertDossiers, request.UserId, alertId);
            }
        }

        /// <summary>
        /// Adds the alert to homepage widget.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertId">The alert identifier.</param>
        private string AddAlertOnHomepageWidget(SaveAlertRequest request, int alertId)
        {
            var status = string.Empty;
            if (!request.IsShowOnHomepage)
            {
                _awarenessWidgetManager.AddUnpinnedAwareness(new HomepageAwareness
                {
                    UserId = request.UserId,
                    AwarenessId = alertId,
                    AwarenessType = AwarenessFixFilterType.Alert,
                    IsPinned = false,
                    ModifiedDate = DateTime.Now
                }, _saveAlertUnitOfWork.HomepageAwarenessRepository.IsPinnedAwarenessExistOnHomepage(request.UserId, alertId));
            }
            else if (request.IsShowOnHomepage && _saveAlertUnitOfWork.HomepageAwarenessRepository.IsPinnedAwarenessExistOnHomepage(request.UserId, alertId))
            {
                return ResponseStatus.Success;
            }
            else
            {
                var req = new AddAwarenessOnHomepageRequest
                {
                    CompanyId = request.CompanyId,
                    UserId = request.UserId,
                    Department = request.Department,
                    FunctionArea = request.FunctionArea,
                    IsPinned = true,
                    IsHomepageAwareness = true,
                    AwarenessItems = new List<int> { alertId }
                };
                status = _awarenessWidgetManager.AddAwarenessOnPersonalHomepage(req);
            }
            return status;
        }

        /// <summary>
        /// Logs the dossier created.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertId">The alert identifier.</param>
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
        private void LogAlertModified(LI.Data.Entity.Alert alert, int userId, AlertDTO alertDetail)
        {
            if (alertDetail != null && alert != null && (alert.SendAlertEmail != alertDetail.SendAlertEmail || alert.IsSeparateCC != alertDetail.IsSeparateCC || !string.Equals(alert.Frequency, alertDetail.Frequency, StringComparison.OrdinalIgnoreCase) || !string.Equals(alert.Day, alertDetail.Day, StringComparison.OrdinalIgnoreCase)))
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

        #endregion
    }
}