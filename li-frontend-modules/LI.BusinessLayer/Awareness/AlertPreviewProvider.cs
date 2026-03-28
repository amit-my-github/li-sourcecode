using AutoMapper;
using LI.BusinessLayer.Awareness.Data;
using LI.BusinessLayer.Awareness.SearchInfoParser;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace LI.BusinessLayer.Awareness
{

    /// <summary>
    /// Alert Preview Provider Class 
    /// </summary>
    public class AlertPreviewProvider : BusinessBase, IAlertPreviewProvider
    {
        #region Member variables

        /// <summary>
        /// The awareness sent provider
        /// </summary>
        private readonly IAwarenessSentProvider _awarenessSentProvider;

        /// <summary>
        /// The alert preview unit of work
        /// </summary>
        private readonly IAlertPreviewUnitOfWork _alertPreviewUnitOfWork;

        /// <summary>
        /// The alert authorization
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The alert tag management
        /// </summary>
        private readonly IAlertTagManagement _alertTagManagement;

        /// <summary>
        /// The custom filter provider
        /// </summary>
        private readonly ICustomFilterProvider _customFilterProvider;

        /// <summary>
        /// The search information parser factory
        /// </summary>
        private readonly ISearchInfoParserFactory _searchInfoParserFactory;

        /// <summary>
        /// The awareness last send date provider
        /// </summary>
        private readonly IAwarenessLastSendDateProvider _awarenessLastSendDateProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="awarenessSentProvider">The awareness sent provider.</param>
        /// <param name="alertPreviewUnitOfWork">The alert preview unit of work.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="alertTagManagement">The alert tag management.</param>
        /// <param name="customFilterProvider">The custom filter provider.</param>
        /// <param name="searchInfoParserFactory">The search information parser factory.</param>
        /// <param name="awarenessLastSendDateProvider">The awareness last send date provider.</param>
        public AlertPreviewProvider(string subSiteCode, IAwarenessSentProvider awarenessSentProvider, IAlertPreviewUnitOfWork alertPreviewUnitOfWork, IAlertAuthorization alertAuthorization, IAlertTagManagement alertTagManagement, ICustomFilterProvider customFilterProvider, ISearchInfoParserFactory searchInfoParserFactory, IAwarenessLastSendDateProvider awarenessLastSendDateProvider)
        {
            _awarenessSentProvider = awarenessSentProvider;
            _alertPreviewUnitOfWork = alertPreviewUnitOfWork;
            _alertAuthorization = alertAuthorization;
            _alertTagManagement = alertTagManagement;
            _customFilterProvider = customFilterProvider;
            _searchInfoParserFactory = searchInfoParserFactory;
            _awarenessLastSendDateProvider = awarenessLastSendDateProvider;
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
            _awarenessSentProvider.SubSiteCode = subSiteCode;
            _alertAuthorization.SubSiteCode = subSiteCode;
            _alertTagManagement.SubSiteCode = subSiteCode;
            _customFilterProvider.SubSiteCode = subSiteCode;
            _searchInfoParserFactory.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _awarenessSentProvider.UiCultureCode = uiCultureCode;
            _alertAuthorization.UiCultureCode = uiCultureCode;
            _alertTagManagement.UiCultureCode = uiCultureCode;
            _customFilterProvider.UiCultureCode = uiCultureCode;
            _searchInfoParserFactory.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the alert preview.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns alert preview information
        /// </returns>
        public AlertPreviewResponse GetAlertPreview(AlertPreviewRequest request)
        {
            var alertPreviewResponse = new AlertPreviewResponse();
            if (request != null)
            {
                _alertPreviewUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                if (AuthorizeAlertRequest(request))
                {
                    alertPreviewResponse.Status = ResponseStatus.NoAccess;
                    return alertPreviewResponse;
                }
                var alertPreview = GetAlertInformation(request.AlertId, request.UserId);
                if (alertPreview != null)
                {
                    alertPreviewResponse = Mapper.Map<AlertDataRowToObjectModel, AlertPreviewResponse>(alertPreview);
                    var alertSearchInfo = Mapper.Map<XElement, Model.BusinessModel.Awareness.AlertSearchInformation>(XElement.Parse(alertPreview.SearchInfoXml));
                    if (!alertPreview.LastAlertSendDate.HasValue)
                    {
                        var timeSent = _awarenessLastSendDateProvider.GetLastSendDateFromSolr(new List<int>() { request.AlertId }, request.UserId);
                        if (timeSent != null && timeSent.Count > 0)
                        {
                            alertPreview.LastAlertSendDate = timeSent.ElementAt(0).LastSendDate;
                        }
                    }
                    Parse(alertPreview.SearchType, request.UserId, alertSearchInfo, alertPreview, alertPreviewResponse);
                    AddAlertSharedInformation(alertPreview.SharingTypeId, request, alertPreviewResponse);
                    AddAlertsSentInformation(request, alertPreviewResponse);
                    if (request.IsReportPreview)
                    {
                        AddAlertTagInformation(request.AlertId, alertPreview.OwnerUserId, alertPreviewResponse);
                    }
                    AddOthersInformation(alertPreview, request, alertPreviewResponse);
                }
                alertPreviewResponse.Status = ResponseStatus.Success;
            }
            return alertPreviewResponse;
        }

        /// <summary>
        /// Adds the others information.
        /// </summary>
        /// <param name="alertPreview">The alert preview.</param>
        /// <param name="request">The request.</param>
        /// <param name="alertPreviewResponse">The alert preview response.</param>
        private void AddOthersInformation(AlertDataRowToObjectModel alertPreview, AlertPreviewRequest request, AlertPreviewResponse alertPreviewResponse)
        {
            bool isHasWriteAccess = false;
            alertPreviewResponse.ShowChangeSearchLink = true;
            if (!request.IsReportPreview)
            {
                alertPreviewResponse.LastViewId = _awarenessSentProvider.GetLatestViewIdForAlert(request.AlertId, request.UserId);
            }
            if (request.UserId == alertPreview.OwnerUserId)
            {
                alertPreviewResponse.ShowEmailOnOff = true;
                alertPreviewResponse.ShowEditTag = true;
                alertPreviewResponse.IsEditableNote = true;
                isHasWriteAccess = true;
            }
            if (request.UserId != alertPreview.OwnerUserId)
            {
                if ((!string.IsNullOrWhiteSpace(alertPreview.ToMeSharedAsUser) && string.Equals(alertPreview.ToMeSharedAsUser, SharingAccessType.Write, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrWhiteSpace(alertPreview.ToMeSharedAsDepartment) && string.Equals(alertPreview.ToMeSharedAsDepartment, SharingAccessType.Write, StringComparison.OrdinalIgnoreCase)))
                {
                    alertPreviewResponse.IsEditableNote = true;
                    alertPreviewResponse.ShowEditTag = true;
                    isHasWriteAccess = true;
                }
                alertPreviewResponse.IsSubscribedForEmail = _alertPreviewUnitOfWork.SharedAlertRepository.CheckIsSharedUserSubscribedForEmail(request.AlertId, request.UserId);
                alertPreviewResponse.IsSharedAlert = true;
                if (!isHasWriteAccess)
                {
                    alertPreviewResponse.ShowChangeSearchLink = false;
                }
            }
            alertPreviewResponse.SharingType = SharingTypeHelper.GetSharingTypeName(alertPreview.SharingTypeId, UiCultureCode);
            alertPreviewResponse.ShowDeleteAlertLink = true;
            alertPreviewResponse.ShowAlertOnHomepage = true;
            alertPreviewResponse.ShowAllResults = true;

            if (!string.Equals(alertPreview.SearchType, SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(alertPreview.SearchType, SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase) || string.Equals(alertPreview.SearchType, SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase) || string.Equals(alertPreview.SearchType, SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase))
            {
                alertPreviewResponse.ShowChangeSearchLink = false;
            }
            if (!alertPreviewResponse.IsSendAlertEmail)
            {
                alertPreviewResponse.ShowNewResults = true;
            }
        }

        /// <summary>
        /// Adds the alert tag information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertPreviewResponse">The alert preview response.</param>
        private void AddAlertTagInformation(int alertId, int userId, AlertPreviewResponse alertPreviewResponse)
        {
            var alertTagResponse = _alertTagManagement.GetAlertTags(alertId, userId);
            if (alertTagResponse != null && !string.Equals(alertTagResponse.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase) && alertTagResponse.Tags.Count > 0)
            {
                alertPreviewResponse.Tags = alertTagResponse.Tags.Where(x => x.IsSelected != null).Select(x => x.Name).ToArray().ToSeparateString(", ");
            }
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns strongly type alert information object
        /// </returns>
        private AlertDataRowToObjectModel GetAlertInformation(int alertId, int userId)
        {
            AlertDataRowToObjectModel alertPreview = null;
            var alertPreviewInformation = _alertPreviewUnitOfWork.AlertRepository.GetAlertPreviewInformation(alertId, userId);
            if (alertPreviewInformation != null && alertPreviewInformation.Tables.Count > 0 && alertPreviewInformation.Tables[0].Rows.Count > 0)
            {
                alertPreview = Mapper.Map<DataRow, AlertDataRowToObjectModel>(alertPreviewInformation.Tables[0].Rows[0]);
            }
            return alertPreview;
        }

        /// <summary>
        /// Adds the alert shared information.
        /// </summary>
        /// <param name="sharingTypeId">The sharing type identifier.</param>
        /// <param name="request">The request.</param>
        /// <param name="alertPreviewResponse">The alert preview response.</param>
        private void AddAlertSharedInformation(int sharingTypeId, AlertPreviewRequest request, AlertPreviewResponse alertPreviewResponse)
        {
            if (sharingTypeId == SharingTypes.Group)
            {
                var sharedDepartments = _alertPreviewUnitOfWork.AppUserRepository.GetDepartment(request.CompanyId);
                var sharedAlertDepartments = _alertPreviewUnitOfWork.ShareAlertDeptRepository.GetSharedAlertDepartments(request.AlertId);
                if (sharedAlertDepartments != null && sharedAlertDepartments.Count > 0)
                {
                    foreach (var item in sharedAlertDepartments)
                    {
                        if (item.CompanyId == request.CompanyId || request.IsReportPreview)
                        {
                            if (string.Equals(item.SharingType, AlertSharingType.Departments, StringComparison.OrdinalIgnoreCase))
                            {
                                if (sharedDepartments.Count > 0 && sharedDepartments.ContainsWithoutCase(item.DepartmentName))
                                {
                                    alertPreviewResponse.SharedUsers.Add(string.Equals(item.DepartmentName, DepartmentType.NoDepartmentv2, StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(TextResourceKeys.NoDepartmentName, UiCultureCode) : item.DepartmentName);
                                }
                                else
                                {
                                    alertPreviewResponse.SharedUserCountWithAnotherCompany = alertPreviewResponse.SharedUserCountWithAnotherCompany++;
                                    alertPreviewResponse.ShowMoreLink = true;
                                }
                            }
                            else
                            {
                                alertPreviewResponse.SharedUsers.Add(item.DepartmentName);
                            }
                        }
                        else
                        {
                            alertPreviewResponse.SharedUserCountWithAnotherCompany = alertPreviewResponse.SharedUserCountWithAnotherCompany++;
                            alertPreviewResponse.ShowMoreLink = true;
                        }
                    }
                }
            }

        }

        /// <summary>
        /// Adds the alerts sent information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertPreviewResponse">The alert preview response.</param>
        private void AddAlertsSentInformation(AlertPreviewRequest request, AlertPreviewResponse alertPreviewResponse)
        {
            if (request.PreviewRequestedBy.HasValue)
            {
                var awarenessSentResponse = _awarenessSentProvider.GetAlertsSentDetails(request.AlertId, request.UserId, 1, request.PageSize);
                if (awarenessSentResponse != null)
                {
                    alertPreviewResponse.SentAlertsInfo.AddRange(awarenessSentResponse.SentAlerts);
                    alertPreviewResponse.TotalAwarenessSent = awarenessSentResponse.TotalAwarenessSent;
                }
            }
        }

        /// <summary>
        /// Parses the specified search type.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchInfo">The search information.</param>
        /// <param name="alertPreview">The alert preview.</param>
        /// <param name="alertPreviewResponse">The alert preview response.</param>
        private void Parse(string searchType, int userId, Model.BusinessModel.Awareness.AlertSearchInformation searchInfo, AlertDataRowToObjectModel alertPreview, AlertPreviewResponse alertPreviewResponse)
        {
            var alertMetaData = ParseSearchInfo(searchType, userId, searchInfo, alertPreview);
            if (alertMetaData != null)
            {
                alertPreviewResponse.ShowSeparateCcMessage = alertMetaData.ShowSeparateCcMessage;
                alertPreviewResponse.AlertInfo.AddRange(GetAlertMetaInformation(alertMetaData));
                if (alertMetaData.AdvanceFilters.Count > 0)
                {
                    alertPreviewResponse.AdvanceFilters.AddRange(alertMetaData.AdvanceFilters);
                }
            }
        }

        /// <summary>
        /// Parses the specified alert search information.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchInfo">The search information.</param>
        /// <param name="alertPreview">The alert preview.</param>
        /// <returns>
        /// Returns Search Info Meta Data Information
        /// </returns>
        private AlertMetadata ParseSearchInfo(string searchType, int userId, Model.BusinessModel.Awareness.AlertSearchInformation searchInfo, AlertDataRowToObjectModel alertPreview)
        {
            AlertMetadata alertPreviewMetaData = null;
            if (!string.IsNullOrWhiteSpace(searchType))
            {
                var searchInfoParser = _searchInfoParserFactory.GetSearchInfoParser(searchType);
                if (searchInfoParser != null)
                {
                    searchInfoParser.UserId = userId;
                    alertPreviewMetaData = searchInfoParser.Parse(searchInfo, alertPreview);
                }
            }
            return alertPreviewMetaData;
        }

        /// <summary>
        /// Authorizes the alert request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        private bool AuthorizeAlertRequest(AlertPreviewRequest request)
        {
            var isUnAuthorize = false;
            if (request.IsReportPreview && request.PreviewRequestedBy.HasValue)
            {
                var roles = _alertPreviewUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(request.PreviewRequestedBy.Value);
                if (roles != null && roles.Count > 0 && roles.Contains(UserRole.CompanyAdministrator))
                {
                    var companyId = _alertPreviewUnitOfWork.AlertRepository.GetCompanyIdByAlert(request.AlertId);
                    if (request.CompanyId != companyId)
                    {
                        isUnAuthorize = true;
                    }
                }
                request.UserId = _alertPreviewUnitOfWork.AlertRepository.GetAlertOwnerId(request.AlertId);
            }
            if (!request.IsReportPreview && !_alertAuthorization.AuthorizeAlertAccess(request.UserId, new List<int> { request.AlertId }, AlertAuthorizationMode.Access))
            {
                isUnAuthorize = true;
            }
            return isUnAuthorize;
        }

        /// <summary>
        /// Gets the alert meta information.
        /// </summary>
        /// <param name="alertMetaData">The alert meta data.</param>
        /// <returns>Returns search meta data information</returns>
        private IDictionary<string, ICollection<string>> GetAlertMetaInformation(AlertMetadata alertMetaData)
        {
            var metaInfo = new Dictionary<string, ICollection<string>>();
            if (alertMetaData != null)
            {
                if (!string.IsNullOrWhiteSpace(alertMetaData.SearchType))
                {
                    metaInfo.Add(AlertPreviewInformation.SearchType, new List<string> { SearchTypeHelper.GetSearchType(alertMetaData.SearchType, UiCultureCode) });
                }
                if (!string.IsNullOrWhiteSpace(alertMetaData.SearchText))
                {
                    metaInfo.Add(AlertPreviewInformation.SearchFor, new List<string> { alertMetaData.SearchText });
                }
                if (!string.IsNullOrWhiteSpace(alertMetaData.Breadcrumb))
                {
                    metaInfo.Add(AlertPreviewInformation.Filters, new List<string> { Regex.Replace(alertMetaData.Breadcrumb, HtmlRegex.ImageTag, "-", RegexOptions.None, TimeSpan.FromSeconds(60)) });
                }
                if (!string.IsNullOrWhiteSpace(alertMetaData.TitleText))
                {
                    metaInfo.Add(AlertPreviewInformation.SearchInTitles, new List<string> { alertMetaData.TitleText });
                }
                if (!string.IsNullOrWhiteSpace(alertMetaData.Author))
                {
                    metaInfo.Add(AlertPreviewInformation.Author, new List<string> { alertMetaData.Author });
                }
                if (!string.IsNullOrWhiteSpace(alertMetaData.NotText))
                {
                    metaInfo.Add(AlertPreviewInformation.WithoutWords, new List<string> { alertMetaData.NotText });
                }
                if (!string.IsNullOrWhiteSpace(alertMetaData.DossierName))
                {
                    metaInfo.Add(AlertPreviewInformation.Dossier, new List<string> { alertMetaData.DossierName });
                }
                if (!string.IsNullOrWhiteSpace(alertMetaData.SearchType) && string.Equals(alertMetaData.SearchType, SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase) && alertMetaData.IsShowMessage.HasValue && alertMetaData.IsShowMessage.Value)
                {
                    metaInfo.Add(AlertPreviewInformation.Criteria, new List<string> { TextResourceManager.GetResource(TextResourceKeys.AdvanceSearchCriteriaMessage, UiCultureCode) });
                }
                if (alertMetaData.Sources.Count > 0)
                {
                    metaInfo.Add(AlertPreviewInformation.Sources, alertMetaData.Sources);
                }
            }
            return metaInfo;
        }

        #endregion
    }
}
