using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert Provider Class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAlertProvider" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class AlertProvider : BusinessBase, IAlertProvider
    {
        #region Member variables

        /// <summary>
        /// The alert authorization
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The awareness widget manager
        /// </summary>
        private readonly IAwarenessWidgetManager _awarenessWidgetManager;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The alert provider unit of work
        /// </summary>
        private readonly IAlertProviderUnitOfWork _alertProviderUnitOfWork;

        /// <summary>
        /// The alert information provider
        /// </summary>
        private readonly IAlertInformationProvider _alertInformationProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="awarenessWidgetManager">The awareness widget manager.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="alertProviderUnitOfWork">The alert provider unit of work.</param>
        /// <param name="alertInformationProvider">The alert information provider.</param>
        public AlertProvider(string subSiteCode, IAlertAuthorization alertAuthorization, IAwarenessWidgetManager awarenessWidgetManager, ISubSiteInformation subSiteInformation, IAlertProviderUnitOfWork alertProviderUnitOfWork, IAlertInformationProvider alertInformationProvider)
        {
            _alertAuthorization = alertAuthorization;
            _awarenessWidgetManager = awarenessWidgetManager;
            _subSiteInformation = subSiteInformation;
            _alertProviderUnitOfWork = alertProviderUnitOfWork;
            _alertInformationProvider = alertInformationProvider;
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
            _alertAuthorization.SubSiteCode = subSiteCode;
            _awarenessWidgetManager.SubSiteCode = subSiteCode;
            _alertInformationProvider.SubSiteCode = SubSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _alertAuthorization.UiCultureCode = uiCultureCode;
            _awarenessWidgetManager.UiCultureCode = uiCultureCode;
            _alertInformationProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the sharing information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// return sharing information
        /// </returns>
        public SharingInformation GetSharingInformation(int alertId, int userId)
        {
            SharingInformation sharingInformation = null;
            if (_alertAuthorization.AuthorizeAlertAccess(userId, new List<int> { alertId }, AlertAuthorizationMode.Access))
            {
                var alertData = _alertProviderUnitOfWork.AlertRepository.GetSharingInformation(alertId);
                if (alertData != null)
                {
                    sharingInformation = new SharingInformation
                    {
                        SharingType = alertData.Type,
                        UserId = alertData.UserID
                    };
                }
            }
            return sharingInformation;
        }

        /// <summary>
        /// Gets the details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alerts information
        /// </returns>
        public AlertDetails GetDetails(int alertId, int userId)
        {
            AlertDetails alertDetail = null;
            if (_alertAuthorization.AuthorizeAlertAccess(userId, new List<int> { alertId }, AlertAuthorizationMode.WriteAccess))
            {
                _alertProviderUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var alert = _alertProviderUnitOfWork.AlertRepository.GetAlertDetailWithAccessData(alertId, userId);
                if (alert.HasData())
                {
                    var alertDetails = AlertDataRowToObjectConvertor.Convert(alert.Tables[0].Rows[0]);
                    if (alertDetails != null)
                    {
                        alertDetail = FillData(alertDetails);
                    }
                }
            }
            return alertDetail;
        }

        /// <summary>
        /// Gets the alert details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Alert details
        /// </returns>
        public AlertDetails GetAlertDetails(int alertId, int userId)
        {
            AlertDetails alertDetails = null;
            if (alertId > 0 && userId > 0 && _alertAuthorization.AuthorizeAlertAccess(userId, new List<int> { alertId }, AlertAuthorizationMode.Access))
            {
                var alert = _alertProviderUnitOfWork.AlertRepository.GetAlertDetails(alertId);
                if (alert != null)
                {
                    var alertInfo = Mapper.Map<XElement, Model.BusinessModel.Awareness.AlertSearchInformation>(XElement.Parse(alert.SearchInfo));
                    alertDetails = new AlertDetails
                    {
                        SearchType = alert.SearchType,
                        SortBy = alertInfo.SortBy
                    };
                }
            }
            return alertDetails;
        }

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Alert response
        /// </returns>
        public AlertResponse GetAlerts(AlertRequest requestData)
        {
            AlertResponse alertsResponse = new AlertResponse();
            if (requestData == null)
            {
                return null;
            }
            if (requestData.UserId > 0)
            {
                _alertProviderUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var alertData = _alertProviderUnitOfWork.AlertRepository.GetAlertsData(requestData.UserId, requestData.Start, requestData.Rows, requestData.SearchText, requestData.Sort, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
                if (alertData?.Tables[0] != null && alertData.Tables[0].Rows.Count > 0)
                {
                    alertsResponse.Alerts.AddRange(ParseAlertData(requestData.UserId, alertData.Tables["Alerts"]));
                    alertsResponse.Count = ParseTotalCount(alertData.Tables["TotalAlerts"]);
                }
            }
            return alertsResponse;
        }

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns the alerts.
        /// </returns>
        public DataSet GetAlerts(ICollection<int> alertIds)
        {
            if (alertIds.HasItem())
            {
                _alertProviderUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                return _alertProviderUnitOfWork.AlertRepository.GetAlerts(alertIds);
            }
            return null;
        }

        /// <summary>
        /// Authorizes the alert access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns true if alert authorize.
        /// </returns>
        public bool AuthorizeAlertAccess(int userId, int alertId)
        {
            return _alertAuthorization.AuthorizeAlertAccess(userId, new List<int> { alertId }, AlertAuthorizationMode.Access);
        }

        /// <summary>
        /// Homepages the maximum limit reached.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if alert reached on maximum limit.
        /// </returns>
        public bool HomepageMaxLimitReached(int userId)
        {
            return _awarenessWidgetManager.GetAwarenessCountOnHomepage(userId) >= ConfigurationParameter.MaxPinnedAwarenessOnHomepage;
        }

        /// <summary>
        /// Determines whether is alert exist the specified alert name.
        /// </summary>
        /// <param name="alertName">Name of the alert.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if is alert exist the specified alert name otherwise, false.
        /// </returns>
        public bool IsAlertExist(string alertName, int userId)
        {
            return _alertProviderUnitOfWork.AlertRepository.IsAlertExist(alertName, userId, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
        }

        /// <summary>
        /// Gets the name of the alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>Returns the name of alert.</returns>
        public string GetAlertName(int alertId)
        {
            return _alertProviderUnitOfWork.AlertRepository.GetAlertName(alertId);
        }

        /// <summary>
        /// Determines whether dossier collection type.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// True, if dossier collection type; otherwise, false.
        /// </returns>
        public bool IsDossierCollectionType(int alertId)
        {
            var isDossierCollectionType = false;
            if (alertId > 0)
            {
                var alert = _alertProviderUnitOfWork.AlertRepository.GetAlertDetails(alertId);
                if (alert != null)
                {
                    var alertInfo = Mapper.Map<XElement, Model.BusinessModel.Awareness.AlertSearchInformation>(XElement.Parse(alert.SearchInfo));
                    if (alertInfo.DossierId > 0)
                    {
                        isDossierCollectionType = _alertProviderUnitOfWork.DossierRepository.IsDossierCollectionType(alertInfo.DossierId);
                    }
                }
            }
            return isDossierCollectionType;
        }

        /// <summary>
        /// Gets all alerts.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="userIds">The user ids.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="isIntradayRun">if set to <c>true</c> is intraday run.</param>
        /// <returns>
        /// Returns all alerts.
        /// </returns>
        public DataSet GetAllAlerts(ICollection<int> alertIds, ICollection<int> userIds, int siteId, bool isIntradayRun)
        {
            _alertProviderUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return _alertProviderUnitOfWork.AlertRepository.GetAllAlerts(alertIds, userIds, siteId, isIntradayRun);
        }

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <param name="orderBy">The order by.</param>
        /// <returns>
        /// Returns the alerts.
        /// </returns>
        public AlertResponse GetLibraryAlert(int userId, string searchText, int startRow, int endRow, string orderBy)
        {
            AlertResponse alertsResponse = new AlertResponse();
            if (userId > 0)
            {
                _alertProviderUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var alertData = _alertProviderUnitOfWork.AlertRepository.GetLibraryAlert(userId, searchText, startRow, endRow, orderBy);
                if (alertData.HasData())
                {
                    alertsResponse.Alerts.AddRange(ParseAlertData(userId, alertData.Tables[0]));
                    alertsResponse.Count = ParseTotalCount(alertData.Tables[0]);
                    alertsResponse.TotalAlertCount = _alertProviderUnitOfWork.AlertRepository.GetLibraryAlertCount(userId);
                }
            }
            return alertsResponse;
        }

        /// <summary>
        /// Gets the shared alert details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Shared alert response
        /// </returns>
        public SharedAlertResponse GetSharedAlertDetails(int alertId, int userId)
        {
            var response = new SharedAlertResponse();
            if (alertId > 0 && userId > 0)
            {
                if (!_alertAuthorization.AuthorizeAlertAccess(userId, new List<int> { alertId }, AlertAuthorizationMode.Owner))
                {
                    response.Status = ResponseStatus.NoAccess;
                    return response;
                }
                var alertInfo = _alertProviderUnitOfWork.AlertRepository.GetAlertDetails(alertId);
                if (alertInfo != null)
                {
                    var companyId = _alertProviderUnitOfWork.AppUserRepository.GetCompanyId(userId);
                    if (companyId.HasValue)
                    {
                        var companyData = _alertProviderUnitOfWork.CompanyRepository.GetCompanyData(companyId.Value);
                        if (companyData != null)
                        {
                            response.IsGovernmentCompany = string.Equals(companyData.CompanyType, CompanyType.Government, StringComparison.OrdinalIgnoreCase);
                            response.IsUniversity = string.Equals(companyData.CompanyType, CompanyType.University, StringComparison.OrdinalIgnoreCase);
                        }
                    }
                    response.AlertName = alertInfo.Name;
                    response.IsLibraryAlert = !string.IsNullOrWhiteSpace(alertInfo.SearchType) && string.Equals(alertInfo.SearchType, SearchType.Library, StringComparison.OrdinalIgnoreCase);
                    if (alertInfo.Type.HasValue)
                    {
                        response.SharingType = alertInfo.Type.Value;
                    }
                    if (alertInfo.SendNotification.HasValue)
                    {
                        response.SendNotificationEmailToUser = alertInfo.SendNotification.Value;
                    }
                    if (alertInfo.NoAlertToOwner.HasValue)
                    {
                        response.IsNoAlertsToOwner = alertInfo.NoAlertToOwner.Value;
                    }
                    response.SendAlertEmail = alertInfo.SendAlertEmail;
                    if (!string.IsNullOrWhiteSpace(alertInfo.CopyTo))
                    {
                        response.CopyToItem = alertInfo.CopyTo.Split(";".ToCharArray()).Select(x => x.Trim()).ToList();
                    }
                    response.Remark = alertInfo.Remarks;
                    if (alertInfo.Type.HasValue && alertInfo.Type.Value == SharingTypes.Company)
                    {
                        response.CompanyAccessType = alertInfo.CompanyAccessRights;
                        return response;
                    }
                    var sharingData = new List<UserSharingData>();
                    FillSharedUsers(alertId, companyId, sharingData);
                    FillSharedDepartment(alertId, companyId, sharingData);
                    if (sharingData.Any())
                    {
                        response.SharingList = sharingData;
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the alert details for document open.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns Document open alert information response
        /// </returns>
        public DocumentOpenAlertInformationResponse GetAlertDetailsForDocumentOpen(int alertId)
        {
            var alertInfo = _alertProviderUnitOfWork.AlertRepository.GetAlertDetails(alertId);
            if (alertInfo == null) return null;
            var response = new DocumentOpenAlertInformationResponse();
            var searchInformation = Mapper.Map<XElement, Model.BusinessModel.Awareness.AlertSearchInformation>(XElement.Parse(alertInfo.SearchInfo));
            response.SearchText = !string.IsNullOrWhiteSpace(searchInformation.SearchText) ? searchInformation.SearchText : string.Empty;
            response.IsBooleanWildcardSearch = string.Equals(searchInformation.IsBooleanWildcard, "true", StringComparison.OrdinalIgnoreCase);
            response.SearchType = alertInfo.SearchType;
            return response;
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="isEdit">The is edit.</param>
        /// <returns>
        /// Returns Alert information response in edit mode
        /// </returns>
        public AlertInformationResponse GetAlertInformation(int userId, int alertId, bool isEdit)
        {
            var alertInformation = new AlertInformationResponse
            {
                MappedAlertDossiers = new List<DossierAlertMappingDetails>()
            };
            if (!_alertAuthorization.AuthorizeAlertAccess(userId, new List<int> { alertId }, AlertAuthorizationMode.WriteAccess))
            {
                alertInformation.Status = ResponseStatus.NoAccess;
                return alertInformation;
            }
            var alertInfo = _alertProviderUnitOfWork.AlertRepository.GetAlertDetailByAlertIdAndUserId(alertId, userId);
            if (alertInfo != null)
            {
                alertInformation.Name = alertInfo.Name;
                alertInformation.Remarks = alertInfo.Remarks;
                if (alertInfo.SendAlertEmail)
                {
                    alertInformation.Frequency = alertInfo.Frequency;
                    alertInformation.Day = alertInfo.Day;
                    alertInformation.IsEmail = alertInfo.SendAlertEmail;
                }
                alertInformation.IsSeparateCc = alertInfo.IsSeparateCC.HasValue && alertInfo.IsSeparateCC.Value;
                if (!string.IsNullOrWhiteSpace(alertInfo.SearchInfo))
                {
                    var parsedSearchInfo = _alertInformationProvider.GetAlertSearchInformation(alertInfo.SearchInfo, alertInfo.SearchType);
                    if (parsedSearchInfo.HasItem() && parsedSearchInfo.ContainsKey(Core.Common.Constants.AlertSearchInformation.Sources) && parsedSearchInfo[Core.Common.Constants.AlertSearchInformation.Sources].Count > 1)
                    {
                        alertInformation.IsMultipleSources = true;
                    }
                }
                var mappedAlertDossiers = _alertInformationProvider.GetDossierAlertMapping(alertId, userId);
                if (mappedAlertDossiers.HasItem())
                {
                    alertInformation.IsMappedWithNewsletterHeader = true;
                    alertInformation.MappedAlertDossiers.AddRange(mappedAlertDossiers);
                }
                alertInformation.Dossiers = _alertProviderUnitOfWork.DossierRepository.GetDossiers(userId);
                alertInformation.IsShowOnHomepage = _alertProviderUnitOfWork.HomepageAwarenessRepository.IsPinnedAwarenessExistOnHomepage(userId, alertId);
                alertInformation.Status = ResponseStatus.Success;
            }
            return alertInformation;
        }

        /// <summary>
        /// Fills the data.
        /// </summary>
        /// <param name="alert">The alert.</param>
        /// <returns>
        /// Returns alert details
        /// </returns>
        private AlertDetails FillData(Alert alert)
        {
            var alertDetails = new AlertDetails
            {
                AlertId = alert.AlertId,
                Name = alert.Name,
                SearchText = alert.SearchInfo.SearchText,
                SearchType = alert.SearchType,
                SortBy = alert.SearchInfo.SortBy,
                Note = alert.Remarks
            };
            alertDetails.FilterQueriesItem.AddRange(alert.FilterQueriesItem);
            alertDetails.ExcludedFilterQueries.AddRange(alert.ExcludedFilterQueries);
            var customfilterIds = _alertProviderUnitOfWork.AlertPreSelectionProfileMappingRepository.GetCustomFilterIds(alert.AlertId);
            if (customfilterIds.HasItem())
            {
                alertDetails.FilterQueriesItem.Add(CustomNavigations.CustomFilters + NavigationSeparator.FieldValueSeparator + string.Join(NavigationSeparator.MultipleFilterValueSeparator, customfilterIds));
            }
            return alertDetails;
        }

        /// <summary>
        /// Parses the alert data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dataTable">The data table.</param>
        /// <returns>
        /// Returns List of alerts
        /// </returns>
        private List<AlertData> ParseAlertData(int userId, DataTable dataTable)
        {
            var alerts = new List<AlertData>();
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                alerts.AddRange(from DataRow dataRow in dataTable.Rows
                                select new AlertData()
                                {
                                    Id = dataRow.Field<int>("Id"),
                                    Name = dataRow.Field<string>("Name"),
                                    SearchType = dataRow.Field<string>("SearchType"),
                                    TotalEmailSent = dataRow.Field<int>("AlertsSent"),
                                    SearchText = GetSearchTextFromSearchInfo(dataRow.Field<string>("SearchInfo")),
                                    Filters = GetFiltersFromSearchInfo(userId, dataRow.Field<string>("SearchInfo")),
                                    Shared = dataRow.Field<int>("Shared"),
                                    DateCreated = dataRow.Field<DateTime>("DateCreated"),
                                    IsSharedLibraryAlert = dataRow.Field<int>("Shared") == 1
                                });
            }
            return alerts;
        }

        /// <summary>
        /// Gets the search text from search information.
        /// </summary>
        /// <param name="searchInfo">The search information.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetSearchTextFromSearchInfo(string searchInfo)
        {
            var alertInfo = Mapper.Map<XElement, Model.BusinessModel.Awareness.AlertSearchInformation>(XElement.Parse(searchInfo));
            return alertInfo != null ? alertInfo.SearchText : "";
        }

        /// <summary>
        /// Gets the filters from search information.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchInfo">The search information.</param>
        /// <returns>
        /// Returns collection of filters.
        /// </returns>
        private ICollection<string> GetFiltersFromSearchInfo(int userId, string searchInfo)
        {
            var alertInfo = Mapper.Map<XElement, Model.BusinessModel.Awareness.AlertSearchInformation>(XElement.Parse(searchInfo));
            ICollection<string> filters = new List<string>();
            if (alertInfo != null && !string.IsNullOrWhiteSpace(alertInfo.Breadcrumb))
            {
                filters.Add(alertInfo.Breadcrumb);
            }
            if (alertInfo != null && !string.IsNullOrWhiteSpace(alertInfo.ComprehensiveSearchBreadcrumb))
            {
                var navFilters = _awarenessWidgetManager.GetFilters(alertInfo.ComprehensiveSearchBreadcrumb, userId);
                if (navFilters != null && navFilters.Count > 0)
                {
                    foreach (var navFilter in navFilters)
                    {
                        filters.Add(TextResourceManager.GetResource(TextResourceKeys.ComprehensiveSearchBreadcrumbAllResultText, UiCultureCode) + " > " + navFilter);
                    }
                }
            }
            return filters;
        }

        /// <summary>
        /// Parses the total count.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        /// <returns>
        /// Returns total alerts count
        /// </returns>
        private static int ParseTotalCount(DataTable dataTable)
        {
            return (dataTable != null && dataTable.Rows.Count > 0) ? Convert.ToInt32(dataTable.Rows[0]["Count"], CultureInfo.InvariantCulture) : 0;
        }

        /// <summary>
        /// Fills the shared department.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sharingData">The sharing data.</param>
        private void FillSharedDepartment(int alertId, int? companyId, ICollection<UserSharingData> sharingData)
        {
            if (companyId.HasValue)
            {
                _alertProviderUnitOfWork.SharedAlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var sharedAlertDepartments = _alertProviderUnitOfWork.SharedAlertRepository.GetSharedAlertDepartments(alertId, companyId.Value);
                if (sharedAlertDepartments.HasData())
                {
                    foreach (DataRow sharedAlertDepartment in sharedAlertDepartments.Tables[0].Rows)
                    {
                        var displayText = sharedAlertDepartment.Field<string>("DepartmentName");
                        if (string.Equals(displayText, DepartmentType.NoDepartmentv2, StringComparison.OrdinalIgnoreCase))
                        {
                            displayText = TextResourceManager.GetResource(TextResourceKeys.NoDepartmentName, UiCultureCode);
                        }
                        var departmentSharing = new UserSharingData
                        {
                            Department = sharedAlertDepartment.Field<string>("DepartmentName"),
                            AccessType = sharedAlertDepartment.Field<string>("AccessRights"),
                            ItemType = SharingTypeFilter.Department,
                            DisplayText = displayText
                        };
                        sharingData.Add(departmentSharing);
                    }
                }
            }
        }

        /// <summary>
        /// Fills the shared users.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sharingData">The sharing data.</param>
        private void FillSharedUsers(int alertId, int? companyId, ICollection<UserSharingData> sharingData)
        {
            if (companyId.HasValue)
            {
                var sharedAlertUsers = _alertProviderUnitOfWork.SharedAlertRepository.GetSharedAlertUsers(alertId, companyId.Value);
                if (sharedAlertUsers.HasItem())
                {
                    foreach (var sharedAlertUser in sharedAlertUsers)
                    {
                        var userSharing = new UserSharingData
                        {
                            UserId = sharedAlertUser.UserID,
                            UserName = sharedAlertUser.FullName,
                            Email = sharedAlertUser.Email,
                            AccessType = sharedAlertUser.AccessRights,
                            ItemType = SharingTypeFilter.User
                        };
                        sharingData.Add(userSharing);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the awareness list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Awareness list response
        /// </returns>
        public AwarenessListResponse GetAwarenessList(AwarenessListRequest request)
        {
            var alertsResponse = new AwarenessListResponse();
            if (request == null)
            {
                return alertsResponse;
            }
            var alertOverviewCriteria = new AlertOverviewCriteria
            {
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                SortBy = request.SortBy,
                UserId = request.UserId,
                CompanyId = request.CompanyId,
                FromRow = ((request.PageNo - 1) * request.PageSize) + 1,
                ToRow = request.PageSize * request.PageNo
            };
            FillWhereClause(request, alertOverviewCriteria);
            _alertProviderUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var alertList = _alertProviderUnitOfWork.AlertRepository.GetAlertListing(alertOverviewCriteria);
            ModifySharingTypeName(alertList);
            var alertNavigationList = new List<AwarenessNavigationGroup>();
            if (string.IsNullOrWhiteSpace(request.SearchText) && (request.NavigationFilters == null || request.NavigationFilters.Count == 0))
            {
                SetAlertNavigationGroups(alertNavigationList);
            }
            if (alertList.HasData())
            {
                alertsResponse.Count = alertList.Tables[1].HasRow() ? alertList.Tables[1].AsEnumerable().Sum(x => x.Field<int>("Total")) : 0;
                if (alertList.Tables[2].HasRow())
                {
                    SetAlertList(alertList.Tables[2], alertsResponse);
                }
                if (alertList.Tables[3].HasRow())
                {
                    SetAlertNavigationTypeEmail(alertList.Tables[3], alertsResponse.Count, alertNavigationList);
                }
                if (alertList.Tables[0].HasRow())
                {
                    SetAlertNavigationSharingType(alertList.Tables[0], alertsResponse.Count, alertNavigationList);
                }
                if (alertList.Tables[5].HasRow())
                {
                    SetAlertNavigationTypeOwner(alertList.Tables[5], alertsResponse.Count, alertNavigationList);
                }
                if (alertList.Tables[1].HasRow())
                {
                    SetAlertNavigationTypeSharedBy(alertList.Tables[1], alertsResponse.Count, alertNavigationList);
                }
                if (alertList.Tables[4].HasRow())
                {
                    SetAlertNavigationTypeTag(alertList.Tables[4], alertsResponse.Count, alertNavigationList);
                }
            }
            alertsResponse.Navigation.AddRange(alertNavigationList);
            return alertsResponse;
        }

        /// <summary>
        /// Fills the where clause.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertOverviewCriteria">The alert overview criteria.</param>
        private static void FillWhereClause(AwarenessListRequest request, AlertOverviewCriteria alertOverviewCriteria)
        {
            foreach (var item in request.NavigationFilters)
            {
                if (!string.IsNullOrWhiteSpace(item.Value))
                {
                    switch (item.NavigationType)
                    {
                        case AlertNavigationType.ShareTo:
                            alertOverviewCriteria.ShareTypes.Add(item.Value.Trim());
                            break;
                        case AlertNavigationType.SharingType:
                            alertOverviewCriteria.Types.Add(item.Value.Trim());
                            break;
                        case AlertNavigationType.Email:
                            alertOverviewCriteria.SendAlertEmail.Add(string.Equals(item.Value.Trim().ToSafeSqlString(), "True", StringComparison.OrdinalIgnoreCase) ? 1 : 0);
                            break;
                        case AlertNavigationType.Tag:
                            alertOverviewCriteria.TagIds.Add(item.Value.Trim());
                            break;
                        case AlertNavigationType.Owner:
                            alertOverviewCriteria.UserIds.Add(item.Value.Trim());
                            break;
                        case AlertNavigationType.FixFilter:
                            if (string.Equals(item.Value, AwarenessFixFilterType.HomepageAlert, StringComparison.OrdinalIgnoreCase))
                            {
                                alertOverviewCriteria.IsApplyPhpAlert = true;
                            }
                            if (string.Equals(item.Value, AwarenessFixFilterType.Newsletter, StringComparison.OrdinalIgnoreCase))
                            {
                                alertOverviewCriteria.IsApplyNewsletterClause = true;
                            }
                            break;
                    }
                }
            }
            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                alertOverviewCriteria.SearchText = request.SearchText.Trim();
            }
        }

        /// <summary>
        /// Sets the alert list.
        /// </summary>
        /// <param name="table">The table.</param>
        /// <param name="alertsResponse">The alerts response.</param>
        private static void SetAlertList(DataTable table, AwarenessListResponse alertsResponse)
        {
            foreach (DataRow item in table.Rows)
            {
                var alertItem = new AwarenessItem
                {
                    Id = item.Field<int>("ID"),
                    SearchType = item.Field<string>("SearchType").Trim(),
                    Name = item.Field<string>("Name").Trim(),
                    ItemType = AwarenessFixFilterType.Alert,
                    SendAlertEmail = item.Field<bool>("SendAlertEmail")
                };
                if (item["LastSearchDate"] != DBNull.Value)
                {
                    alertItem.LastUpdateDate = item.Field<DateTime>("LastSearchDate");
                }
                alertsResponse.AwarenessItems.Add(alertItem);
            }
        }

        /// <summary>
        /// Sets the alert navigation type email.
        /// </summary>
        /// <param name="table">The table.</param>
        /// <param name="count">The count.</param>
        /// <param name="alertNavigationList">The alert navigation list.</param>
        private void SetAlertNavigationTypeEmail(DataTable table, int count, ICollection<AwarenessNavigationGroup> alertNavigationList)
        {
            var awarenessNavigationGroup = new AwarenessNavigationGroup
            {
                Name = TextResourceManager.GetResource(TextResourceKeys.Email, UiCultureCode)
            };
            foreach (DataRow item in table.Rows)
            {
                if (item.Field<int>("Total") != count)
                {
                    awarenessNavigationGroup.AwarenessNavigationItems.Add(SetAlertNavigationItem(GetAlertEmailText(item.Field<bool>("SendAlertEmail")), item.Field<int>("Total"), Convert.ToString(item.Field<bool>("SendAlertEmail"), CultureInfo.InvariantCulture), AlertNavigationType.Email));
                }
            }
            if (awarenessNavigationGroup.AwarenessNavigationItems.Count > 0)
            {
                alertNavigationList.Add(awarenessNavigationGroup);
            }
        }

        /// <summary>
        /// Sets the type of the alert navigation sharing.
        /// </summary>
        /// <param name="table">The table.</param>
        /// <param name="count">The count.</param>
        /// <param name="alertNavigationList">The alert navigation list.</param>
        private void SetAlertNavigationSharingType(DataTable table, int count, ICollection<AwarenessNavigationGroup> alertNavigationList)
        {
            var awarenessNavigationGroup = new AwarenessNavigationGroup
            {
                Name = TextResourceManager.GetResource(TextResourceKeys.Type, UiCultureCode)
            };
            foreach (DataRow item in table.Rows)
            {
                if (item.Field<int>("Total") != count)
                {
                    awarenessNavigationGroup.AwarenessNavigationItems.Add(SetAlertNavigationItem(GetSharingTypeNameText(item.Field<string>("TypeName")), item.Field<int>("Total"), Convert.ToString(item.Field<int>("ItemId"), CultureInfo.InvariantCulture), AlertNavigationType.SharingType));
                }
            }
            if (awarenessNavigationGroup.AwarenessNavigationItems.Count > 0)
            {
                alertNavigationList.Add(awarenessNavigationGroup);
            }
        }

        /// <summary>
        /// Sets the alert navigation type owner.
        /// </summary>
        /// <param name="table">The table.</param>
        /// <param name="count">The count.</param>
        /// <param name="alertNavigationList">The alert navigation list.</param>
        private void SetAlertNavigationTypeOwner(DataTable table, int count, ICollection<AwarenessNavigationGroup> alertNavigationList)
        {
            var awarenessNavigationGroup = new AwarenessNavigationGroup
            {
                Name = TextResourceManager.GetResource(TextResourceKeys.OwnerHeader, UiCultureCode)
            };
            foreach (DataRow item in table.Rows)
            {
                if (item.Field<int>("Total") != count)
                {
                    awarenessNavigationGroup.AwarenessNavigationItems.Add(SetAlertNavigationItem(item.Field<string>("Name"), item.Field<int>("Total"), Convert.ToString(item.Field<int>("ID"), CultureInfo.InvariantCulture), AlertNavigationType.Owner));
                }
            }
            if (awarenessNavigationGroup.AwarenessNavigationItems.Count > 0)
            {
                alertNavigationList.Add(awarenessNavigationGroup);
            }
        }

        /// <summary>
        /// Alerts the navigation type shared by.
        /// </summary>
        /// <param name="table">The table.</param>
        /// <param name="count">The count.</param>
        /// <param name="alertNavigationList">The alert navigation list.</param>
        private void SetAlertNavigationTypeSharedBy(DataTable table, int count, ICollection<AwarenessNavigationGroup> alertNavigationList)
        {
            var awarenessNavigationGroup = new AwarenessNavigationGroup
            {
                Name = TextResourceManager.GetResource(TextResourceKeys.Share, UiCultureCode)
            };
            foreach (DataRow item in table.Rows)
            {
                if (item.Field<int>("Total") != count)
                {
                    awarenessNavigationGroup.AwarenessNavigationItems.Add(SetAlertNavigationItem(SharingTypeHelper.GetSharedByText(item.Field<string>("Share"), UiCultureCode), item.Field<int>("Total"), item.Field<string>("Share"), AlertNavigationType.ShareTo));
                }
            }
            if (awarenessNavigationGroup.AwarenessNavigationItems.Count > 0)
            {
                alertNavigationList.Add(awarenessNavigationGroup);
            }
        }

        /// <summary>
        /// Sets the alert navigation type tag.
        /// </summary>
        /// <param name="table">The table.</param>
        /// <param name="count">The count.</param>
        /// <param name="alertNavigationList">The alert navigation list.</param>
        private void SetAlertNavigationTypeTag(DataTable table, int count, ICollection<AwarenessNavigationGroup> alertNavigationList)
        {
            var awarenessNavigationGroup = new AwarenessNavigationGroup
            {
                Name = TextResourceManager.GetResource(TextResourceKeys.Tag, UiCultureCode)
            };
            foreach (DataRow item in table.Rows)
            {
                if (item.Field<int>("Total") != count || table.Rows.Count != 1)
                {
                    awarenessNavigationGroup.AwarenessNavigationItems.Add(SetAlertNavigationItem(item.Field<string>("Name"), item.Field<int>("Total"), Convert.ToString(item.Field<int>("ID"), CultureInfo.InvariantCulture), AlertNavigationType.Tag));
                }
            }
            if (awarenessNavigationGroup.AwarenessNavigationItems.Count > 0)
            {
                alertNavigationList.Add(awarenessNavigationGroup);
            }
        }

        /// <summary>
        /// Sets the alert navigation groups.
        /// </summary>
        /// <param name="alertNavigationList">The alert navigation list.</param>
        private void SetAlertNavigationGroups(ICollection<AwarenessNavigationGroup> alertNavigationList)
        {
            var alertNavigationGroup = new AwarenessNavigationGroup { Name = TextResourceManager.GetResource(TextResourceKeys.TypesOfAlerting, UiCultureCode) };
            alertNavigationGroup.AwarenessNavigationItems.AddRange(new List<AwarenessNavigationItem>
            {
                new AwarenessNavigationItem
                {
                    Name = AwarenessFixFilterType.CustomFilterDisplayText,
                    Value = AwarenessFixFilterType.CustomFilter,
                    NavigationType = AlertNavigationType.FixFilter
                },
                new AwarenessNavigationItem
                {
                    Name = AwarenessFixFilterType.AlertDisplayText,
                    Value = AwarenessFixFilterType.Alert,
                    NavigationType = AwarenessFixFilterType.Alert
                },
                new AwarenessNavigationItem
                {
                    Name = AwarenessFixFilterType.HomepageAlertDisplayText,
                    Value = AwarenessFixFilterType.HomepageAlert,
                    NavigationType = AlertNavigationType.FixFilter
                },
                new AwarenessNavigationItem
                {
                    Name = AwarenessFixFilterType.NewsletterDisplayText,
                    Value = AwarenessFixFilterType.Newsletter,
                    NavigationType = AlertNavigationType.FixFilter
                }
            });
            alertNavigationList.Add(alertNavigationGroup);
        }

        /// <summary>
        /// Sets the alert navigation item.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="count">The count.</param>
        /// <param name="value">The value.</param>
        /// <param name="navigationType">Type of the navigation.</param>
        /// <returns>
        /// Returns Awareness navigation item
        /// </returns>
        private static AwarenessNavigationItem SetAlertNavigationItem(string name, int count, string value, string navigationType)
        {
            return new AwarenessNavigationItem { Name = name, Count = count, Value = value, NavigationType = navigationType };
        }

        /// <summary>
        /// Modifies the name of the sharing type.
        /// </summary>
        /// <param name="result">The result.</param>
        private static void ModifySharingTypeName(DataSet result)
        {
            if (result.HasData())
            {
                foreach (DataTable table in result.Tables)
                {
                    if (table.HasRow() && table.Columns.Contains("ItemID"))
                    {
                        foreach (DataRow row in table.Rows)
                        {
                            if (row["ItemID"] != DBNull.Value)
                            {
                                row["TypeName"] = GetSharingTypeName(row.Field<int>("ItemID"));
                            }
                        }
                    }
                }
                result.AcceptChanges();
            }
        }

        /// <summary>
        /// Gets the name of the sharing type.
        /// </summary>
        /// <param name="typeId">The type identifier.</param>
        /// <returns>
        /// Returns the name of the sharing type.
        /// </returns>
        private static string GetSharingTypeName(int typeId)
        {
            var sharingType = SharingTypeName.Private;
            if (typeId == SharingTypes.Private)
            {
                sharingType = SharingTypeName.Private;
            }
            else if (typeId == SharingTypes.Company)
            {
                sharingType = SharingTypeName.Company;
            }
            else if (typeId == SharingTypes.Group)
            {
                sharingType = SharingTypeName.Group;
            }
            return sharingType;
        }

        /// <summary>
        /// Gets the sharing type name text.
        /// </summary>
        /// <param name="typeName">Name of the type.</param>
        /// <returns>
        /// Returns the sharing type name text.
        /// </returns>
        private string GetSharingTypeNameText(string typeName)
        {
            var sharingTypeText = TextResourceManager.GetResource(TextResourceKeys.SharingTypePrivateText, UiCultureCode);
            if (string.Equals(typeName, SharingTypeName.Private, StringComparison.OrdinalIgnoreCase))
            {
                sharingTypeText = TextResourceManager.GetResource(TextResourceKeys.SharingTypePrivateText, UiCultureCode);
            }
            else if (string.Equals(typeName, SharingTypeName.Company, StringComparison.OrdinalIgnoreCase))
            {
                sharingTypeText = TextResourceManager.GetResource(TextResourceKeys.SharingTypeCompany, UiCultureCode);
            }
            else if (string.Equals(typeName, SharingTypeName.Group, StringComparison.OrdinalIgnoreCase))
            {
                sharingTypeText = TextResourceManager.GetResource(TextResourceKeys.SharingTypeGroup, UiCultureCode);
            }
            return sharingTypeText;
        }

        /// <summary>
        /// Gets the alert email text.
        /// </summary>
        /// <param name="hasAlertEmailSent">if set to true when alert email has sent.</param>
        /// <returns>
        /// Returns alert email text.
        /// </returns>
        private string GetAlertEmailText(bool hasAlertEmailSent)
        {
            return hasAlertEmailSent
                ? TextResourceManager.GetResource(TextResourceKeys.Yes, UiCultureCode)
                : TextResourceManager.GetResource(TextResourceKeys.No, UiCultureCode);
        }

        /// <summary>
        /// Authenticates the alert replay.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns AuthenticateAlertReplay response</returns>
        public AuthenticateAlertReplayResponse AuthenticateAlertReplay(AuthenticateAlertReplayRequest requestData)
        {
            var alertReplayResponse = new AuthenticateAlertReplayResponse { Status = ResponseStatus.Success };
            if (requestData == null)
            {
                return null;
            }
            int? alertId = _alertInformationProvider.GetAlertIdByViewId(requestData.ViewId);
            if (alertId.HasValue && alertId.Value > 0)
            {
                _alertProviderUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var alertData = _alertProviderUnitOfWork.AlertRepository.GetAlertInformationForAuthenticateAlertReplay(alertId.Value);
                if (alertData.HasData())
                {
                    var dataRow = alertData.Tables[0].Rows[0];
                    if (!UserRoleManagement.IsAccessible(requestData.UserRoles, new List<string>(new[] { UserRole.LegalIntelligenceAdministrator }), null))
                    {
                        if (requestData.CompanyId == 0)
                        {
                            requestData.CompanyId = _alertProviderUnitOfWork.AlertRepository.GetCompanyIdByAlert(alertId.Value);
                        }
                        if (dataRow.IsNull("CompID") || (!dataRow.IsNull("CompID") && dataRow.Field<int>("CompID") != requestData.CompanyId))
                        {
                            alertReplayResponse.Status = ResponseStatus.NoAccess;
                            return alertReplayResponse;
                        }
                    }
                    alertReplayResponse.Status = ResponseStatus.Success;
                    string searchType = dataRow.Field<string>("SearchType");
                    if (string.Equals(searchType, SearchType.Dossier, StringComparison.OrdinalIgnoreCase))
                    {
                        var alertSearchInfo = Mapper.Map<XElement, Model.BusinessModel.Awareness.AlertSearchInformation>(XElement.Parse(dataRow.Field<string>("SearchInfo")));
                        if (alertSearchInfo != null && alertSearchInfo.DossierId > 0 && _alertProviderUnitOfWork.DossierRepository.IsDossierCollectionType(alertSearchInfo.DossierId))
                        {
                            searchType = SearchType.Collection;
                        }
                    }
                    alertReplayResponse.SearchType = searchType;
                }
                else
                {
                    alertReplayResponse.Status = ResponseStatus.NotFound;
                }
            }
            else
            {
                alertReplayResponse.Status = ResponseStatus.NotFound;
            }
            return alertReplayResponse;
        }

        /// <summary>
        /// Gets the alert search profile details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alert search profile details.
        /// </returns>
        public SearchProfileDetail GetAlertSearchProfileDetails(int alertId, int userId)
        {
            if (alertId > 0 && userId > 0 && _alertAuthorization.AuthorizeAlertAccess(userId, new List<int> { alertId }, AlertAuthorizationMode.Access))
            {
                var alertSearchProfileDetails = _alertProviderUnitOfWork.AlertRepository.GetAlertSearchProfileDetails(alertId, userId);
                if (alertSearchProfileDetails != null && !string.IsNullOrWhiteSpace(alertSearchProfileDetails.SearchInfo))
                {
                    var searchProfile = new SearchProfileDetail();
                    var searchInfo = Mapper.Map<XElement, Model.BusinessModel.Awareness.AlertSearchInformation>(XElement.Parse(alertSearchProfileDetails.SearchInfo));
                    if (searchInfo != null)
                    {
                        searchProfile.SearchType = alertSearchProfileDetails.SearchType;
                        searchProfile.SearchText = searchInfo.SearchText;
                        searchProfile.SortBy = searchInfo.SortBy;
                        searchProfile.NotText = searchInfo.NotText;
                        searchProfile.TitleText = searchInfo.TitleText;
                        searchProfile.AuthorText = searchInfo.AuthorText;
                        searchProfile.DateFilterStartValue = searchInfo.FromDate;
                        searchProfile.DateFilterEndValue = searchInfo.ToDate;
                        searchProfile.DateFilterOption = searchInfo.DateFilterOption;
                        searchProfile.ComprehensiveSearchBreadcrumb = searchInfo.ComprehensiveSearchBreadcrumb;
                        searchProfile.IsBooleanWildcardSearch = string.Equals(searchInfo.IsBooleanWildcard, "true", StringComparison.OrdinalIgnoreCase);
                    }

                    return searchProfile;
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the alert names.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns list of alert names for specific user</returns>
        public ICollection<string> GetAlertNames(string searchText, int userId)
        {
            var alertNames = new List<string>();
            if (!string.IsNullOrWhiteSpace(searchText) && userId > 0)
            {
                _alertProviderUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var alerts = _alertProviderUnitOfWork.AlertRepository.GetAlertNames(searchText, userId, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
                if (alerts.HasItem())
                {
                    alertNames.AddRange(alerts);
                }
            }
            return alertNames;
        }

        /// <summary>
        /// Sets the alert details.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="alertSearchInformation">The alert search information.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns></returns>
        public IDictionary<string, ICollection<string>> SetAlertDetails(string searchType, IDictionary<string, ICollection<string>> alertSearchInformation, string uiCultureCode)
        {
            var alertInfo = new Dictionary<string, ICollection<string>>();
            if (alertSearchInformation != null)
            {
                searchType = SearchTypeHelper.GetSearchType(searchType, uiCultureCode);
                if (!string.IsNullOrWhiteSpace(searchType))
                {
                    alertInfo.Add(AlertPreviewInformation.SearchType, new[] { searchType });
                }
                if (alertSearchInformation.ContainsKey(Core.Common.Constants.AlertSearchInformation.SearchFor))
                {
                    alertInfo.Add(AlertPreviewInformation.SearchFor, alertSearchInformation[Core.Common.Constants.AlertSearchInformation.SearchFor]);
                }
                if (alertSearchInformation.ContainsKey(Core.Common.Constants.AlertSearchInformation.Filters))
                {
                    var breadCrumbs = alertSearchInformation[Core.Common.Constants.AlertSearchInformation.Filters];
                    foreach (var breadCrumb in breadCrumbs)
                    {
                        alertInfo.Add(AlertPreviewInformation.Filters, new List<string> { Regex.Replace(breadCrumb, HtmlRegex.ImageTag, replacement: "-", options: RegexOptions.None, TimeSpan.FromSeconds(60)) });
                    }
                }
                if (alertSearchInformation.ContainsKey(Core.Common.Constants.AlertSearchInformation.SearchInTitles))
                {
                    alertInfo.Add(AlertPreviewInformation.SearchInTitles, alertSearchInformation[Core.Common.Constants.AlertSearchInformation.SearchInTitles]);
                }
                if (alertSearchInformation.ContainsKey(Core.Common.Constants.AlertSearchInformation.Author))
                {
                    alertInfo.Add(AlertPreviewInformation.Author, alertSearchInformation[Core.Common.Constants.AlertSearchInformation.Author]);
                }
                if (alertSearchInformation.ContainsKey(Core.Common.Constants.AlertSearchInformation.WithoutWords))
                {
                    alertInfo.Add(AlertPreviewInformation.WithoutWords, alertSearchInformation[Core.Common.Constants.AlertSearchInformation.WithoutWords]);
                }
                if (alertSearchInformation.ContainsKey(Core.Common.Constants.AlertSearchInformation.Dossier))
                {
                    alertInfo.Add(AlertPreviewInformation.Dossier, alertSearchInformation[Core.Common.Constants.AlertSearchInformation.Dossier]);
                }
            }
            return alertInfo;
        }

        #endregion
    }
}
