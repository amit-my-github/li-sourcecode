using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Security;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Awareness;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Dossier;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.PersonalHomepage;
using LI.ServiceProxy.User;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.Extension;
using LI.Web.Core.Filters;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.ViewModel;
using LI.Web.ViewModel.Document;
using LI.Web.ViewModel.Search;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using System.Web.SessionState;
using Alert = LI.Core.Database.Tables.Alert;
using AlertNewsletterViewModel = LI.Web.ViewModel.AlertNewsletterViewModel;
using EmailTemplate = LI.Model.BusinessModel.General.EmailTemplate;
using ICustomFilterServiceProxy = LI.ServiceProxy.Search.ICustomFilterServiceProxy;

namespace LI.Web.Controllers.Awareness
{
    /// <summary>
    /// Awareness Controller Class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class AwarenessController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The alert service proxy
        /// </summary>
        private IAlertServiceProxy _alertServiceProxy;

        /// <summary>
        ///The user setting service proxy
        /// </summary>
        private IUserSettingServiceProxy _userSettingService;

        /// <summary>
        /// The custom filter service proxy
        /// </summary>
        private ICustomFilterServiceProxy _customFilterService;

        /// <summary>
        /// The subdossier service proxy
        /// </summary>
        private ISubDossierServiceProxy _subdossierServiceProxy;

        /// <summary>
        /// The dossier management service proxy
        /// </summary>
        private IDossierManagementServiceProxy _dossierManagementServiceProxy;

        /// <summary>
        /// The Awareness service proxy
        /// </summary>
        private IAwarenessServiceProxy _awarenessService;

        /// <summary>
        /// The custom filter widget manager service
        /// </summary>
        private ICustomFilterWidgetManagerServiceProxy _customFilterWidgetManagerService;

        /// <summary>
        /// The website tour service proxy
        /// </summary>
        private IWebsiteTourServiceProxy _websiteTourServiceProxy;

        /// <summary>
        /// The user preference service proxy
        /// </summary>
        private IUserPreferencesServiceProxy _userPreferenceServiceProxy;

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the alert service.
        /// </summary>
        /// <value>
        /// The alert service.
        /// </value>
        public IAlertServiceProxy AlertService
        {
            get { return _alertServiceProxy ?? (_alertServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlertServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _alertServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the user setting service.
        /// </summary>
        /// <value>
        /// The user setting service.
        /// </value>
        public IUserSettingServiceProxy UserSettingService
        {
            get
            {
                return _userSettingService ?? (_userSettingService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserSettingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userSettingService = value; }
        }

        /// <summary>
        /// Gets or sets the custom filter service.
        /// </summary>
        /// <value>
        /// The custom filter service.
        /// </value>
        public ICustomFilterServiceProxy CustomFilterService
        {
            get
            {
                return _customFilterService ?? (_customFilterService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomFilterServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _customFilterService = value; }
        }

        /// <summary>
        /// Gets or sets the sub dossier service proxy.
        /// </summary>
        /// <value>
        /// The sub dossier service proxy.
        /// </value>
        public ISubDossierServiceProxy SubDossierServiceProxy
        {
            get
            {
                return _subdossierServiceProxy ?? (_subdossierServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISubDossierServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _subdossierServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the dossier management service proxy.
        /// </summary>
        /// <value>
        /// The dossier management service proxy.
        /// </value>
        public IDossierManagementServiceProxy DossierManagementServiceProxy
        {
            get
            {
                return _dossierManagementServiceProxy ?? (_dossierManagementServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _dossierManagementServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the awareness service.
        /// </summary>
        /// <value>
        /// The awareness service.
        /// </value>
        public IAwarenessServiceProxy AwarenessService
        {
            get
            {
                return _awarenessService ?? (_awarenessService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAwarenessServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _awarenessService = value; }
        }

        /// <summary>
        /// Gets or sets the custom filter widget manager service.
        /// </summary>
        /// <value>
        /// The custom filter widget manager service.
        /// </value>
        public ICustomFilterWidgetManagerServiceProxy CustomFilterWidgetManagerService
        {
            get
            {
                return _customFilterWidgetManagerService ??
                       (_customFilterWidgetManagerService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomFilterWidgetManagerServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _customFilterWidgetManagerService = value; }
        }

        /// <summary>
        /// Gets or sets the website tour service.
        /// </summary>
        /// <value>
        /// The website tour service.
        /// </value>
        public IWebsiteTourServiceProxy WebsiteTourService
        {
            get { return _websiteTourServiceProxy ?? (_websiteTourServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWebsiteTourServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _websiteTourServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the user preferences service proxy.
        /// </summary>
        /// <value>
        /// The user preferences service proxy.
        /// </value>
        public IUserPreferencesServiceProxy UserPreferencesServiceProxy
        {
            get
            {
                return _userPreferenceServiceProxy ?? (_userPreferenceServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userPreferenceServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the logging service.
        /// </summary>
        /// <value>
        /// The logging service.
        /// </value>
        public ILoggingServiceProxy LoggingService
        {
            get
            {
                return _loggingServiceProxy ?? (_loggingServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILoggingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _loggingServiceProxy = value; }
        }

        #endregion

        #region Action

        /// <summary>
        /// Awareness overview page default action. This action loads default Awareness list view
        /// </summary>
        /// <param name="subscribedAlertId">The subscribed alert identifier.</param>
        /// <param name="alertListRequest">The alert list request.</param>
        /// <returns>
        /// Returns Awareness overview
        /// </returns>
        [QueryStringChecksumValidator(IncludeKeys = new[] { "subscribedAlertId" }, CheckIfKeyExist = true)]
        public ActionResult Index(int? subscribedAlertId, AlertListRequest alertListRequest)
        {
            var awarenessListViewModel = new AwarenessListViewModel
            {
                SortBy = !string.IsNullOrWhiteSpace(alertListRequest.SortBy) ? alertListRequest.SortBy : SessionManager.AlertSortingPreference
            };
            if (subscribedAlertId.HasValue)
            {
                awarenessListViewModel.SubscribeUnsubscribeAlertViewModel = new SubscribeUnsubscribeAlertViewModel { AlertId = subscribedAlertId.Value, Name = AlertService.GetAlertName(subscribedAlertId.Value) };
            }
            CommonFunction.SetUserEligibleForNpsFeedbackCampaign();
            SetTourSetting(awarenessListViewModel);
            ViewBag.IsNavigateToPersonalFilter = alertListRequest.IsNavigateToPersonalFilter;
            if (UserRoleManagement.IsAccessible(new List<string> { UserRole.LegalIntelligenceAdministrator }))
            {
                awarenessListViewModel.IsTriggeredManually = alertListRequest.IsNpsTriggeredManually;
                awarenessListViewModel.NpsUsageType = CommonFunction.GetNpsUsageTypeSanitized(alertListRequest.NpsUsageType);
                awarenessListViewModel.IsNpsStored = alertListRequest.IsNpsStored;
            }
            return View("Index", awarenessListViewModel);
        }

        /// <summary>
        /// Loads awareness list records
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        /// Returns Json result of awareness list 
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult SearchAwareness(AwarenessListRequestViewModel model)
        {
            if (model != null)
            {
                var isAlertRecords = false;
                var isCustomFilter = false;
                if (!string.IsNullOrWhiteSpace(model.SortBy) && !string.Equals(model.SortBy, SessionManager.AlertSortingPreference, StringComparison.OrdinalIgnoreCase))
                {
                    SaveSortingPreference(model.SortBy);
                }
                var request = new AwarenessListRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    PageNo = model.PageNo,
                    PageSize = Math.Min(model.PageSize, 100),
                    SearchText = model.SearchText,
                    SortBy = model.SortBy
                };
                var hasNavigationFilter = model.NavigationFilters != null && model.NavigationFilters.Any();
                if (model.NavigationFilters == null || (hasNavigationFilter && !string.Equals(model.NavigationFilters[0].Value, AwarenessFixFilterType.CustomFilter, StringComparison.OrdinalIgnoreCase)))
                {
                    isAlertRecords = true;
                }
                if (hasNavigationFilter)
                {
                    request.NavigationFilters.AddRange(model.NavigationFilters);
                    isCustomFilter = string.Equals(model.NavigationFilters[0].Value, AwarenessFixFilterType.CustomFilter, StringComparison.OrdinalIgnoreCase);
                }
                var response = isCustomFilter ? CustomFilterService.GetCustomFilters(request) : AlertService.GetAwarenessList(request);
                if (response != null)
                {
                    SetSharingTypeText(response);
                    SetNavigationLabel(response);
                }
                return Json(new { success = true, response, isAlertRecords });
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Gets the alert preview.
        /// </summary>
        /// <param name="selectedAlertId">The selected alert identifier.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns Json result of alert preview response
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetAlertPreview(int selectedAlertId, string hash)
        {
            ActionResult previewResult;
            if (DataValidator.IsValid(selectedAlertId.ToString(CultureInfo.InvariantCulture), hash))
            {
                var userId = SessionManager.UserId ?? 0;
                var request = new AlertPreviewRequest
                {
                    UserId = userId,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    AlertId = selectedAlertId,
                    PageSize = 12,
                    PreviewRequestedBy = SessionManager.UserId
                };
                string owner = null;
                var showNewSinceLastAlertSent = false;
                var alertPreview = AlertService.GetAlertPreview(request);
                if (string.Equals(alertPreview.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    var frequency = GetFrequencyText(alertPreview);
                    var sharingText = GetAlertSharingText(alertPreview);
                    var alertInfoData = GetAlertInfo(alertPreview);
                    var sharedUsers = GetSharedUsersText(alertPreview);
                    if (alertPreview.IsSendAlertEmail && alertPreview.TotalMailSent != 0 && !string.IsNullOrWhiteSpace(alertPreview.LastViewId))
                    {
                        showNewSinceLastAlertSent = true;
                    }
                    var totalMailSent = alertPreview.IsSendAlertEmail ? alertPreview.TotalMailSent.ToString(CultureInfo.InvariantCulture) : TextResources.AlertPreviewInapplicable;
                    var showSharingLink = false;
                    if (userId != alertPreview.OwnerUserId)
                    {
                        owner = !string.IsNullOrWhiteSpace(alertPreview.Owner) ? alertPreview.Owner + " " + TextResources.Owner : "";
                    }
                    else
                    {
                        showSharingLink = true;
                    }

                    LogAlertPreviewButtonClick(selectedAlertId);
                    previewResult = Json(new
                    {
                        alertPreview.Remarks,
                        SharedUsers = sharedUsers,
                        ShowAlertInfo = alertInfoData.Item2,
                        ShowNewSinceLastAlertSent = showNewSinceLastAlertSent,
                        alertPreview.ShowAllResults,
                        SelectedAlertId = selectedAlertId,
                        alertPreview.ShowChangeOwner,
                        alertPreview.ShowEditTag,
                        alertPreview.ShowEmailOnOff,
                        alertPreview.ShowNewResults,
                        alertPreview.ShowSeparateCcMessage,
                        alertPreview.ShowAlertOnHomepage,
                        alertPreview.ShowChangeSearchLink,
                        alertPreview.ShowDeleteAlertLink,
                        ShowSharingLink = showSharingLink,
                        TotalMailSent = totalMailSent,
                        alertPreview.LastViewId,
                        alertPreview.IsSendAlertEmail,
                        alertPreview.IsSharedAlert,
                        alertPreview.IsSubscribedForEmail,
                        alertPreview.IsEditableNote,
                        AlertInfo = alertInfoData.Item1,
                        alertPreview.SharingType,
                        Sharing = sharingText,
                        alertPreview.AdvanceFilters,
                        Owner = owner,
                        Frequency = frequency,
                        ItemType = AwarenessFixFilterType.Alert,
                        SearchType = SearchHelper.GetSearchTypeAbbreviation(alertPreview.SearchType),
                        IsEditProfileSearchVisible = IsEditProfileSearchLinkVisible(alertPreview.SearchType),
                        alertPreview.SentAlertsInfo,
                        alertPreview.TotalAwarenessSent
                    });
                }
                else
                {
                    previewResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
            }
            else
            {
                previewResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return previewResult;
        }

        /// <summary>
        /// Gets the alert option.
        /// </summary>
        /// <param name="alertOptionViewModel">The alert option view model.</param>
        /// <returns>
        /// Returns Json result of alert preview response
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetAlertOption(AlertOptionViewModel alertOptionViewModel)
        {
            ActionResult alertDocumentResult;
            if (alertOptionViewModel != null && alertOptionViewModel.AlertIds.Count > 0)
            {
                var alertOptionRequest = Mapper.Map<AlertOptionViewModel, AlertOptionRequest>(alertOptionViewModel);
                alertOptionRequest.CompanyId = SessionManager.CompanyId ?? 0;
                alertOptionRequest.UserId = SessionManager.UserId ?? 0;
                var alertPreview = AlertService.GetAlertOption(alertOptionRequest);
                alertDocumentResult = alertPreview != null
                    ? Json(new { alertPreview }, ContentType.ApplicationJson, Encoding.UTF8)
                    : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                alertDocumentResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return alertDocumentResult;
        }

        /// <summary>
        /// Gets the alerts sent details.
        /// </summary>
        /// <param name="selectedAlertId">The selected alert identifier.</param>
        /// <param name="pageIndex">Index of the page.</param>
        /// <param name="hash">The hash.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns Json result of alert preview response
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetAlertsSentDetails(int selectedAlertId, int pageIndex, string hash, int pageSize)
        {
            ActionResult alertSentResult;
            if (DataValidator.IsValid(selectedAlertId.ToString(CultureInfo.InvariantCulture), hash))
            {
                var startRow = pageIndex > 0 ? ((pageIndex - 1) * pageSize) + 1 : 1;
                var alertSentDetails = AlertService.GetAlertsSentDetails(selectedAlertId, SessionManager.UserId ?? 0, startRow, pageSize);
                alertSentResult = alertSentDetails != null && alertSentDetails.SentAlerts != null
                    ? Json(new { SentAlertsInfo = alertSentDetails.SentAlerts })
                    : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                alertSentResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return alertSentResult;
        }

        /// <summary>
        /// Gets the custom filter preview.
        /// </summary>
        /// <param name="selectedCustomFilterId">The selected custom filter identifier.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns Json result of custom filter preview response
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetCustomFilterPreview(int selectedCustomFilterId, string hash)
        {
            ActionResult previewResult;
            if (DataValidator.IsValid(selectedCustomFilterId.ToString(CultureInfo.InvariantCulture), hash))
            {
                var showEditProfile = false;
                var showEditProfileName = false;
                string owner = null;
                var request = new CustomFilterPreviewRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    CustomFilterId = selectedCustomFilterId
                };
                var customFilterPreviewResponse = CustomFilterService.GetCustomFilterPreview(request);
                if (string.Equals(customFilterPreviewResponse.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    previewResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                else
                {
                    var sharingText = GetCustomFilterSharingText(customFilterPreviewResponse);
                    string sharedUsers;
                    sharedUsers = string.Join(", ", customFilterPreviewResponse.MainShareInfoUserList);
                    if (!customFilterPreviewResponse.MainShareInfoUserList.HasItem())
                    {
                        sharedUsers = customFilterPreviewResponse.SharingType == SharingTypes.Private ? string.Empty : TextResources.CustomFilterPreviewSharingTypeCompany;
                    }
                    if (customFilterPreviewResponse.CustomFilterUserId == SessionManager.UserId)
                    {
                        showEditProfile = true;
                        showEditProfileName = true;
                    }
                    if (SessionManager.UserId.ToString() != customFilterPreviewResponse.CustomFilterUserId.ToString(CultureInfo.InvariantCulture))
                    {
                        owner = !string.IsNullOrWhiteSpace(customFilterPreviewResponse.Owner) ? customFilterPreviewResponse.Owner + " " + TextResources.Owner : "";
                    }

                    LogCustomFilterPreviewButtonClick(selectedCustomFilterId);
                    previewResult = Json(new
                    {
                        SharedUsers = sharedUsers,
                        ShowEditProfile = showEditProfile,
                        ShowEditProfileName = showEditProfileName,
                        customFilterPreviewResponse.Remarks,
                        customFilterPreviewResponse.AdvancePreSelectionFilters,
                        customFilterPreviewResponse.MainFilters,
                        Owner = owner,
                        customFilterPreviewResponse.ShowSharingLink,
                        customFilterPreviewResponse.TextFilterData,
                        customFilterPreviewResponse.IsPreSelectionProfileShared,
                        Sharing = sharingText,
                        ItemType = AwarenessFixFilterType.CustomFilter,
                        customFilterPreviewResponse.ShowChangeOwnerLink
                    });
                }
            }
            else
            {
                previewResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return previewResult;
        }

        /// <summary>
        /// Gets the custom filter option.
        /// </summary>
        /// <param name="customFilterOptionViewModel">The custom filter option view model.</param>
        /// <returns>
        /// Returns Json result of custom filter preview response
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetCustomFilterOption(CustomFilterOptionViewModel customFilterOptionViewModel)
        {
            ActionResult customFilterDocumentResult;
            if (customFilterOptionViewModel != null && customFilterOptionViewModel.PreviewIds.Count > 0)
            {
                customFilterOptionViewModel.UserId = SessionManager.UserId ?? 0;
                customFilterOptionViewModel.CompanyId = SessionManager.CompanyId ?? 0;
                var customFilterOptionRequest = Mapper.Map<CustomFilterOptionViewModel, CustomFilterOptionRequest>(customFilterOptionViewModel);
                var customFilterPreview = CustomFilterService.GetCustomFilterOption(customFilterOptionRequest);
                customFilterDocumentResult = customFilterPreview != null
                    ? Json(new { customFilterPreview }, ContentType.ApplicationJson, Encoding.UTF8)
                    : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                customFilterDocumentResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return customFilterDocumentResult;
        }

        /// <summary>
        /// Loads the share alert access light box.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns share alert access partial view
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadShareAlertAccess(int alertId, string hash)
        {
            ActionResult alertAccessResult;
            if (alertId > 0 && DataValidator.IsValid(alertId.ToString(CultureInfo.InvariantCulture), hash) && !string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
            {
                var sharedAlertResponseDetails = AlertService.GetSharedAlertDetails(alertId, SessionManager.CompanyId ?? 0, SessionManager.UserId ?? 0);
                if (sharedAlertResponseDetails != null)
                {
                    if (string.Equals(sharedAlertResponseDetails.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                    {
                        alertAccessResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                    else
                    {
                        var shareAlertAccessViewModel = new ShareAlertAccessViewModel
                        {
                            AlertId = alertId,
                            Hash = hash,
                            AlertName = sharedAlertResponseDetails.AlertName,
                            SharingType = sharedAlertResponseDetails.SharingType,
                            CompanyAccessType = sharedAlertResponseDetails.CompanyAccessType,
                            IsSendNotificationEmailToUser = sharedAlertResponseDetails.SendNotificationEmailToUser,
                            IsNoAlertsToOwner = sharedAlertResponseDetails.IsNoAlertsToOwner,
                            IsUniversity = sharedAlertResponseDetails.IsUniversity,
                            IsGovernmentCompany = sharedAlertResponseDetails.IsGovernmentCompany,
                            SendAlertEmail = sharedAlertResponseDetails.SendAlertEmail,
                            IsLibraryAlert = sharedAlertResponseDetails.IsLibraryAlert
                        };

                        if (sharedAlertResponseDetails.SharingList.HasItem())
                        {
                            shareAlertAccessViewModel.SharingList = Mapper.Map<List<UserSharingData>, List<UserSharingDataViewModel>>(sharedAlertResponseDetails.SharingList);
                        }
                        if (sharedAlertResponseDetails.IsUniversity || sharedAlertResponseDetails.IsGovernmentCompany)
                        {
                            shareAlertAccessViewModel.IsSendNotificationEmailToUser = false;
                        }
                        if (sharedAlertResponseDetails.CopyToItem.HasItem())
                        {
                            shareAlertAccessViewModel.CopyTo = sharedAlertResponseDetails.CopyToItem.Aggregate(string.Empty, (current, emailIn) => current + emailIn + ";").TrimEnd(";".ToCharArray());
                        }
                        alertAccessResult = PartialView(PartialViewPath.ShareAlertAccess, shareAlertAccessViewModel);
                    }
                }
                else
                {
                    alertAccessResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
            }
            else
            {
                alertAccessResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return alertAccessResult;
        }

        /// <summary>
        /// Saves the share alert access.
        /// </summary>
        /// <param name="shareAlertAccessViewModel">The share alert access view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveShareAlertAccess(ShareAlertAccessViewModel shareAlertAccessViewModel)
        {
            ActionResult alertAccessResult = null;
            if (shareAlertAccessViewModel != null && shareAlertAccessViewModel.AlertId > 0 && ModelState.IsValid && DataValidator.IsValid(shareAlertAccessViewModel.AlertId.ToString(CultureInfo.InvariantCulture), shareAlertAccessViewModel.Hash) && !string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
            {
                var emailList = new List<string>();
                var isValidEmailAddress = IsValidEmailAddress(shareAlertAccessViewModel.CopyTo, emailList);
                if (isValidEmailAddress)
                {
                    var sharedAlertRequest = new SharedAlertRequest
                    {
                        CompanyId = SessionManager.CompanyId ?? 0,
                        Email = SessionManager.UserEmailAddress,
                        AlertId = shareAlertAccessViewModel.AlertId,
                        UserId = SessionManager.UserId ?? 0,
                        UserName = SessionManager.UserFullName,
                        EmailTemplateData = new EmailTemplate
                        {
                            GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                        },
                        IsNoAlertsToOwner = shareAlertAccessViewModel.IsNoAlertsToOwner,
                        SendNotification = shareAlertAccessViewModel.IsSendNotificationEmailToUser
                    };

                    if (shareAlertAccessViewModel.SharingType == SharingTypes.Company && (shareAlertAccessViewModel.IsUniversity || shareAlertAccessViewModel.IsGovernmentCompany))
                    {
                        sharedAlertRequest.SendNotification = false;
                    }
                    sharedAlertRequest.CopyToItem = emailList;

                    if (shareAlertAccessViewModel.SharingType == SharingTypes.Company)
                    {
                        sharedAlertRequest.SharingType = SharingTypes.Company;
                        sharedAlertRequest.CompanyAccessType = shareAlertAccessViewModel.CompanyAccessType;
                    }
                    else if (shareAlertAccessViewModel.SharingType == SharingTypes.Group && shareAlertAccessViewModel.SharingList.HasItem())
                    {
                        sharedAlertRequest.SharingType = SharingTypes.Group;
                        if (shareAlertAccessViewModel.SharingList.HasItem())
                        {
                            sharedAlertRequest.SharingList = Mapper.Map<List<UserSharingDataViewModel>, List<UserSharingData>>(shareAlertAccessViewModel.SharingList);
                        }
                    }
                    else
                    {
                        sharedAlertRequest.SharingType = SharingTypes.Private;
                    }

                    var response = AlertService.SaveSharedAlertRequest(sharedAlertRequest);
                    if (!string.IsNullOrWhiteSpace(response) && string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        alertAccessResult = Json(LightBoxResult.GetResult(true, true, false), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                }
                else
                {
                    alertAccessResult = Json(LightBoxResult.GetResult(false, false, false, TextResources.SearchResultsEmailSearchResultsEmailIsValidation), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return alertAccessResult ?? new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Opens the tag alert partial view.
        /// </summary>
        /// <param name="tagAlertViewModel">The tag alert view model.</param>
        /// <returns>Returns Tag alert partial view</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadTagAlert(TagAlertViewModel tagAlertViewModel)
        {
            ActionResult tagAlertResult = null;
            if (SessionManager.UserId.HasValue)
            {
                if (!string.IsNullOrWhiteSpace(tagAlertViewModel.Hash) && !string.Equals(tagAlertViewModel.Hash, DataValidator.GetHash(tagAlertViewModel.AlertId.ToString(CultureInfo.InvariantCulture)), StringComparison.OrdinalIgnoreCase))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }

                var response = AlertService.GetAlertTagDetails(tagAlertViewModel.AlertId, (int)SessionManager.UserId);
                if (string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    if (response.Tags != null)
                        tagAlertViewModel.TagItemsViewModels = new List<SelectionItemsViewModel>(response.Tags.Select(x => new SelectionItemsViewModel
                        {
                            Id = x.Id,
                            Name = x.Name,
                            IsSelected = x.IsSelected.HasValue && x.IsSelected.Value
                        })).OrderByDescending(x => x.IsSelected).ThenBy(x => x.Name).ToList();
                    tagAlertViewModel.AlertName = response.Name;
                    tagAlertResult = PartialView(PartialViewPath.TagAlert, tagAlertViewModel);
                }
            }
            return tagAlertResult ?? new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Saves the changes for alert tag.
        /// </summary>
        /// <param name="tagAlertViewModel">The tag alert view model.</param>
        /// Returns Action messages respectively
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveTagAlert(TagAlertViewModel tagAlertViewModel)
        {
            ActionResult tagAlertActionResult;
            if (ModelState.IsValid)
            {
                List<string> newtagList = null;
                if (!string.IsNullOrWhiteSpace(tagAlertViewModel.AddTags))
                {
                    newtagList = tagAlertViewModel.AddTags.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList();
                }

                if (!IsValidTagMaxLength(newtagList, tagAlertViewModel) || IsDuplicateTagName(newtagList, tagAlertViewModel) || IsTagNameAlreadyExist(newtagList, tagAlertViewModel))
                {
                    tagAlertActionResult = PartialView(PartialViewPath.TagAlert, tagAlertViewModel);
                }
                else if (SessionManager.UserId.HasValue)
                {
                    if (tagAlertViewModel.TagItemsViewModels != null)
                    {
                        tagAlertViewModel.SelectedTags = new List<int>();
                        foreach (var tagItem in tagAlertViewModel.TagItemsViewModels.Where(x => x.IsSelected.Equals(true)))
                        {
                            tagAlertViewModel.SelectedTags.Add(tagItem.Id);
                        }
                    }
                    var alertTagRequest = new AlertTagRequest
                    {
                        UserId = (int)SessionManager.UserId,
                        AlertId = tagAlertViewModel.AlertId,
                        SelectedTags = tagAlertViewModel.SelectedTags ?? new List<int>(),
                        Tags = newtagList ?? new List<string>()
                    };
                    var status = AlertService.SaveAlertTagRequest(alertTagRequest);
                    if (string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                    {
                        tagAlertViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                        {
                            MessageType = MessageType.Error,
                            Message = TextResources.InvalidData
                        };
                        tagAlertActionResult = PartialView(PartialViewPath.TagAlert, tagAlertViewModel);
                    }
                    else
                    {
                        tagAlertActionResult = Json(LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                }
                else
                {
                    tagAlertActionResult = Json(LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            else
            {
                tagAlertActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return tagAlertActionResult;
        }

        /// <summary>
        /// open the change alert owner light box.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>Returns change alert owner partial view</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadChangeAlertOwner(ICollection<int> alertIds)
        {
            ActionResult alertOwnerActionResult;
            if (!string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
            {
                var changeAlertOwnerViewModel = new ChangeAlertOwnerViewModel
                {
                    AlertOwnerResponses = new List<AlertOwnerResponse>()
                };
                if (alertIds != null && SessionManager.UserId.HasValue)
                {
                    var requestData = new AlertOwnerRequest
                    {
                        UserId = SessionManager.UserId.Value,
                        AlertIds = alertIds
                    };
                    var responseData = AlertService.GetAlertOwnerInformation(requestData);
                    if (string.Equals(responseData.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                    {
                        alertOwnerActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                    else
                    {
                        changeAlertOwnerViewModel.AlertOwnerResponses = responseData.AlertOwners;
                        alertOwnerActionResult = PartialView(PartialViewPath.ChangeAlertOwner, changeAlertOwnerViewModel);
                    }
                }
                else
                {
                    alertOwnerActionResult = PartialView(PartialViewPath.ChangeAlertOwner, changeAlertOwnerViewModel);
                }
            }
            else
            {
                alertOwnerActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return alertOwnerActionResult;
        }

        /// <summary>
        /// Saves the changes for  alert owner.
        /// </summary>
        /// <param name="alertOwners">The list of new owner for alert</param>
        /// <returns>Returns JSON result with validation or success status</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveChangeAlertOwner(ICollection<AlertOwner> alertOwners)
        {
            ActionResult alertOwnerActionResult;
            if (!string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
            {
                if (SessionManager.UserId.HasValue && alertOwners.Any(x => x.NewOwnerId > 0))
                {
                    var requestData = new ChangeAlertOwnerRequest
                    {
                        UserId = (int)SessionManager.UserId
                    };
                    foreach (var item in alertOwners.Where(item => item.NewOwnerId > 0))
                    {
                        requestData.AlertOwners.Add(item);
                    }
                    var response = AlertService.ChangeAlertOwner(requestData);
                    alertOwnerActionResult = !string.IsNullOrWhiteSpace(response.Status) && string.Equals(response.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                        ? Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8)
                        : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                else
                {
                    alertOwnerActionResult = Json(LightBoxResult.GetResult(false, false, false, TextResources.ChangeOwnerSelectOwnerForAtleastOneAlert), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            else
            {
                alertOwnerActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return alertOwnerActionResult;
        }

        /// <summary>
        /// Open the subscription related alert lightbox.
        /// </summary>
        /// <param name="subscribeUnsubscribeAlertViewModel">The subscribe-unsubscribe alert viewmodel.</param>
        /// <returns>Returns subscribe unsubscribe alert owner partial view</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadSubscribeUnsubscribeAlert(SubscribeUnsubscribeAlertViewModel subscribeUnsubscribeAlertViewModel)
        {
            ActionResult subscribeUnsubscribeAlertActionResult;
            if (SessionManager.UserId.HasValue)
            {
                var requestData = new AlertEmailSubscriptionRequest
                {
                    AlertId = subscribeUnsubscribeAlertViewModel.AlertId,
                    UserId = (int)SessionManager.UserId,
                    IsSubscribe = subscribeUnsubscribeAlertViewModel.IsSubscribe
                };
                var response = AlertService.GetAlertEmailSubscription(requestData);
                if (string.Equals(response, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    subscribeUnsubscribeAlertActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                else
                {
                    subscribeUnsubscribeAlertViewModel.TitleText = response;
                    if (response.IsEqualWithoutCase(ResponseStatus.ConfirmUnsubscribe))
                    {
                        subscribeUnsubscribeAlertViewModel.IsSubscribe = false;
                        subscribeUnsubscribeAlertViewModel.TitleText = TextResources.SubscribeUnsubscribeHeaderUnsubscribe;
                    }
                    else if (response.IsEqualWithoutCase(ResponseStatus.ConfirmSubscription))
                    {
                        subscribeUnsubscribeAlertViewModel.IsSubscribe = true;
                        subscribeUnsubscribeAlertViewModel.TitleText = TextResources.SubscribeUnsubscribeHeaderSubscribe;
                    }
                    else if (response.IsEqualWithoutCase(ResponseStatus.AlreadyUnsubscribed))
                    {
                        subscribeUnsubscribeAlertViewModel.TitleText = TextResources.SubscribeUnsubscribeHeaderAlreadyUnsubscribed;
                    }
                    else if (response.IsEqualWithoutCase(ResponseStatus.AlertNotFound))
                    {
                        subscribeUnsubscribeAlertViewModel.TitleText = TextResources.SubscribeUnsubscribeHeaderUnsubscribe;
                        subscribeUnsubscribeAlertViewModel.IsSubscribe = null;
                    }
                    subscribeUnsubscribeAlertActionResult = PartialView(PartialViewPath.SubscribeUnsubscribeAlert, subscribeUnsubscribeAlertViewModel);
                }
            }
            else
            {
                subscribeUnsubscribeAlertActionResult = PartialView(PartialViewPath.SubscribeUnsubscribeAlert, subscribeUnsubscribeAlertViewModel);
            }
            return subscribeUnsubscribeAlertActionResult;
        }

        /// <summary>
        /// Saves the changes for  subscribe unsubscribe alert.
        /// </summary>
        /// <param name="subscribeUnsubscribeAlertViewModel">The subscribe unsubscribe alert view model.</param>
        /// Returns Action messages respectively
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveSubscribeUnsubscribeAlert(SubscribeUnsubscribeAlertViewModel subscribeUnsubscribeAlertViewModel)
        {
            ActionResult subscribeUnsubscribeAlertActionResult;
            var requestData = new AlertEmailSubscriptionRequest
            {
                AlertId = subscribeUnsubscribeAlertViewModel.AlertId,
                IsSubscribe = subscribeUnsubscribeAlertViewModel.IsSubscribe,
                UserId = SessionManager.UserId ?? 0
            };
            var status = AlertService.AlertEmailSubscription(requestData);
            subscribeUnsubscribeAlertActionResult = string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase)
                ? new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData)
                : (ActionResult)Json(LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, Encoding.UTF8);
            return subscribeUnsubscribeAlertActionResult;
        }

        /// <summary>
        /// open the custom filter light box.
        /// </summary>
        /// <param name="customFilterViewModel">The custom filter view model.</param>
        /// <returns>custom filter partial view</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadCustomFilter(CustomFilterViewModel customFilterViewModel)
        {
            ActionResult customFilterActionResult;
            ModelState.Clear();
            if (!string.IsNullOrWhiteSpace(customFilterViewModel.Hash) && !string.Equals(DataValidator.GetHash(customFilterViewModel.CustomFilterId.ToString()), customFilterViewModel.Hash, StringComparison.OrdinalIgnoreCase))
            {
                customFilterActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                if (customFilterViewModel.CustomFilterId.HasValue && customFilterViewModel.CustomFilterId.Value > 0)
                {
                    var response = CustomFilterService.GetCustomFilter(customFilterViewModel.CustomFilterId.Value, SessionManager.CompanyId ?? 0, 0, SessionManager.UserId ?? 0);
                    if (string.Equals(response.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                    {
                        customFilterActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                    else
                    {
                        customFilterViewModel.Name = response.Name;
                        customFilterViewModel.Remarks = response.Remarks;
                        customFilterViewModel.SortingPriority = response.SortingPriority;
                        customFilterViewModel.GroupId = response.GroupId;
                        customFilterViewModel.GroupSortingPriority = response.GroupSortingPriority;
                        customFilterViewModel.SiteSelectionItemsViewModels = new List<SelectionItemsViewModel>(UserSettingService.GetAccessibleSubSites(SessionManager.UserId ?? 0).Select(x => new SelectionItemsViewModel
                        {
                            Id = x.Id,
                            Name = x.Name,
                        }));
                        if (response.SelectedSites.HasItem())
                        {
                            foreach (var selectedSitesId in response.SelectedSites)
                            {
                                var selectedSitesObject = customFilterViewModel.SiteSelectionItemsViewModels.Find(x => x.Id == selectedSitesId);
                                if (selectedSitesObject != null)
                                {
                                    selectedSitesObject.IsSelected = true;
                                }
                            }
                        }
                        FillSaveCustomFilterFieldData(customFilterViewModel, customFilterViewModel.IsEdit);
                        customFilterActionResult = PartialView(PartialViewPath.SaveCustomFilter, customFilterViewModel);
                    }
                }
                else
                {
                    customFilterViewModel.SortingPriority = 0;
                    if (UserRoleManagement.IsAccessible(new List<string> { UserRole.CompanyAdministrator, UserRole.LegalIntelligenceAdministrator }))
                    {
                        var currentSubsiteId = SubSiteManager.GetSubSiteId();
                        customFilterViewModel.SiteSelectionItemsViewModels = new List<SelectionItemsViewModel>(UserSettingService.GetAccessibleSubSites(SessionManager.UserId ?? 0).Select(x => new SelectionItemsViewModel
                        {
                            Id = x.Id,
                            Name = x.Name,
                            IsSelected = x.Id == currentSubsiteId
                        }));
                    }
                    FillSaveCustomFilterFieldData(customFilterViewModel, customFilterViewModel.IsEdit);
                    customFilterActionResult = PartialView(PartialViewPath.SaveCustomFilter, customFilterViewModel);
                }
            }
            return customFilterActionResult;
        }

        /// <summary>
        /// Gets existing custom filter data.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>json result of custom filter data</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FillExistingCustomFilterData(int id)
        {
            ActionResult customFilterActionResult;
            if (SessionManager.UserId.HasValue && SessionManager.CompanyId.HasValue)
            {
                var customFilter = CustomFilterService.GetCustomFilter(id, SessionManager.CompanyId.Value, SessionManager.UserId.Value, SessionManager.UserId.Value);
                customFilterActionResult = string.Equals(customFilter.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase)
                    ? new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData)
                    : (ActionResult)Json(LightBoxResult.GetResult(true, false, false, customFilter), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else
            {
                customFilterActionResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return customFilterActionResult;
        }

        /// <summary>
        /// Save the changes for custom filter.
        /// </summary>
        /// <param name="customFilterViewModel">The custom filter view model.</param>
        /// Returns Action messages respectively
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveCustomFilter(CustomFilterViewModel customFilterViewModel)
        {
            ActionResult customFilterActionResult;
            if (!customFilterViewModel.IsEdit && customFilterViewModel.CustomFilterId.HasValue && customFilterViewModel.CustomFilterId.Value > 0 && string.IsNullOrWhiteSpace(customFilterViewModel.Name))
            {
                ModelState.Remove("customFilterViewModel.Name");
            }
            if (ModelState.IsValid)
            {
                if (customFilterViewModel.SiteSelectionItemsViewModels.HasItem() && !customFilterViewModel.SiteSelectionItemsViewModels.Exists(x => x.IsSelected))
                {
                    customFilterViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                    {
                        MessageType = MessageType.Error,
                        Message = TextResources.CustomFilterSelectAtleastOneSubSite
                    };
                    customFilterActionResult = Json(LightBoxResult.GetResult(false, false, false, customFilterViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                }
                else
                {
                    var requestData = GetCustomFilterSaveRequest(customFilterViewModel);
                    if (customFilterViewModel.IsEdit && !string.Equals(DataValidator.GetHash(customFilterViewModel.CustomFilterId.ToString()), customFilterViewModel.Hash, StringComparison.OrdinalIgnoreCase))
                    {
                        customFilterActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                    else
                    {
                        var status = CustomFilterService.SaveCustomFilter(requestData);
                        if (string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase) || string.Equals(status, ResponseStatus.Failure, StringComparison.OrdinalIgnoreCase))
                        {
                            customFilterActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                        }
                        else if (string.Equals(status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase))
                        {
                            customFilterViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                            {
                                MessageType = MessageType.Error,
                                Message = TextResources.CustomFilterMaxLimitReached
                            };
                            customFilterActionResult = Json(LightBoxResult.GetResult(false, false, false, customFilterViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                        }
                        else
                        {
                            customFilterActionResult = Json(LightBoxResult.GetResult(true, false, true, customFilterViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                        }
                    }
                }
            }
            else
            {
                customFilterActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return customFilterActionResult;
        }

        /// <summary>
        /// Loads the share custom filter access.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadShareCustomFilterAccess(int customFilterId, string hash)
        {
            ActionResult customFilterActionResult;
            if (customFilterId > 0 && DataValidator.IsValid(customFilterId.ToString(CultureInfo.InvariantCulture), hash) && !string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
            {
                var response = CustomFilterService.GetSharedCustomFilterDetails(customFilterId, SessionManager.CompanyId ?? 0, SessionManager.UserId ?? 0);
                if (response != null)
                {
                    if (string.Equals(response.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                    {
                        customFilterActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                    else
                    {
                        var shareCustomFilterAccessViewModel = new ShareCustomFilterAccessViewModel
                        {
                            CustomFilterId = customFilterId,
                            Hash = hash,
                            CustomFilterName = response.FilterName,
                            SharingType = response.SharingType,
                            IsSendNotificationEmailToUser = response.SendEmail,
                            IsUniversity = response.IsUniversity,
                            IsGovernmentCompany = response.IsGovernmentCompany,
                            CompanyAccessType = response.CompanyAccessType
                        };

                        if (response.SharingList.HasItem())
                        {
                            shareCustomFilterAccessViewModel.SharingList = Mapper.Map<List<UserSharingData>, List<UserSharingDataViewModel>>(response.SharingList);
                        }
                        if (response.IsUniversity || response.IsGovernmentCompany)
                        {
                            shareCustomFilterAccessViewModel.IsSendNotificationEmailToUser = false;
                        }
                        customFilterActionResult = PartialView(PartialViewPath.ShareCustomFilterAccess, shareCustomFilterAccessViewModel);
                    }
                }
                else
                {
                    customFilterActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
            }
            else
            {
                customFilterActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return customFilterActionResult;
        }

        /// <summary>
        /// Saves the share custom filter access.
        /// </summary>
        /// <param name="shareCustomFilterAccessViewModel">The share custom filter access view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveShareCustomFilterAccess(ShareCustomFilterAccessViewModel shareCustomFilterAccessViewModel)
        {
            ActionResult customFilterActionResult;
            if (shareCustomFilterAccessViewModel != null && shareCustomFilterAccessViewModel.CustomFilterId > 0 && ModelState.IsValid && DataValidator.IsValid(shareCustomFilterAccessViewModel.CustomFilterId.ToString(CultureInfo.InvariantCulture), shareCustomFilterAccessViewModel.Hash) && !string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
            {
                var sharedCustomFilterRequest = new SharedCustomFilterRequest
                {
                    CompanyId = SessionManager.CompanyId ?? 0,
                    Email = SessionManager.UserEmailAddress,
                    UserId = SessionManager.UserId ?? 0,
                    UserName = SessionManager.UserFullName,
                    EmailTemplateData = new EmailTemplate
                    {
                        GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                    },
                    ProfileId = shareCustomFilterAccessViewModel.CustomFilterId,
                    SendEmail = shareCustomFilterAccessViewModel.IsSendNotificationEmailToUser
                };

                if (shareCustomFilterAccessViewModel.SharingType == SharingTypes.Company && (shareCustomFilterAccessViewModel.IsUniversity || shareCustomFilterAccessViewModel.IsGovernmentCompany))
                {
                    sharedCustomFilterRequest.SendEmail = false;
                }

                if (shareCustomFilterAccessViewModel.SharingType == SharingTypes.Company)
                {
                    sharedCustomFilterRequest.SharingType = SharingTypes.Company;
                    sharedCustomFilterRequest.CompanyAccessType = shareCustomFilterAccessViewModel.CompanyAccessType;
                }
                else if (shareCustomFilterAccessViewModel.SharingType == SharingTypes.Group && shareCustomFilterAccessViewModel.SharingList.HasItem())
                {
                    sharedCustomFilterRequest.SharingType = SharingTypes.Group;
                    sharedCustomFilterRequest.SharingList = Mapper.Map<List<UserSharingDataViewModel>, List<UserSharingData>>(shareCustomFilterAccessViewModel.SharingList);
                }
                else
                {
                    sharedCustomFilterRequest.SharingType = SharingTypes.Private;
                }

                var response = CustomFilterService.SaveSharedCustomFilterRequest(sharedCustomFilterRequest);
                customFilterActionResult = !string.IsNullOrWhiteSpace(response) && string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                    ? Json(LightBoxResult.GetResult(true, true, false), ContentType.ApplicationJson, Encoding.UTF8)
                    : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                customFilterActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return customFilterActionResult;
        }

        /// <summary>
        /// open the delete alert  lightbox.
        /// </summary>
        /// <param name="deleteAlertViewModel">The delete alert view model.</param>
        /// <returns>delete alert partial view</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadDeleteAlert(DeleteAlertViewModel deleteAlertViewModel)
        {
            if (deleteAlertViewModel.SelectedAlerts.Count > 1)
            {
                deleteAlertViewModel.Message = TextResources.DeleteAlertConfirmationMessageForMultipleSelection;
                return PartialView(PartialViewPath.DeleteAlert, deleteAlertViewModel);
            }
            var alertId = deleteAlertViewModel.SelectedAlerts.Keys.First();
            var alertData = AlertService.GetSharingInformation(alertId, SessionManager.UserId ?? 0);
            deleteAlertViewModel.Message = alertData.SharingType == SharingTypes.Private ? TextResources.DeleteAlertConfirmationMessageForOwnerPrivate : TextResources.DeleteAlertConfirmationMessageForOwnerShared;
            if (alertData.UserId != SessionManager.UserId)
            {
                deleteAlertViewModel.Message = TextResources.DeleteAlertConfirmationMessageForSharedUser;
            }
            return PartialView(PartialViewPath.DeleteAlert, deleteAlertViewModel);
        }

        /// <summary>
        /// Delete alert.
        /// </summary>
        /// <param name="deleteAlertViewModel">The delete alert view model.</param>
        /// Returns Action messages respectively
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteAlert(DeleteAlertViewModel deleteAlertViewModel)
        {
            ActionResult alertActionResult;
            var alertIdList = deleteAlertViewModel.SelectedAlerts.Keys.ToList();
            var requestData = new DeleteAlertRequest
            {
                UserId = SessionManager.UserId ?? 0,
                AlertIds = alertIdList,
                IsSendNotificationEmailToSharedUsers = deleteAlertViewModel.IsSendNotificationEmailToSharedUsers
            };
            var status = AlertService.DeleteAlert(requestData);
            alertActionResult = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                ? Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8)
                : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            return alertActionResult;
        }

        /// <summary>
        /// open  delete custom filter light box.
        /// </summary>
        /// <param name="deleteCustomFilterViewModel">The delete custom filter view model.</param>
        /// <returns>delete custom filter  partial view</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadDeleteCustomFilter(DeleteCustomFilterViewModel deleteCustomFilterViewModel)
        {
            if (deleteCustomFilterViewModel.SelectedCustomFilters.Count > 1)
            {
                deleteCustomFilterViewModel.Message = TextResources.DeleteCustomFilterConfirmationMessageForMultipleSelection;
                return PartialView(PartialViewPath.DeleteCustomFilter, deleteCustomFilterViewModel);
            }
            var customFilterId = deleteCustomFilterViewModel.SelectedCustomFilters.FirstOrDefault().Key;
            var customFilterData = CustomFilterService.GetSharingInformation(customFilterId, SessionManager.UserId ?? 0);
            deleteCustomFilterViewModel.Message = customFilterData.SharingType == SharingTypes.Private ? TextResources.DeleteCustomFilterConfirmationMessageForOwnerPrivate : TextResources.DeleteCustomFilterConfirmationMessageForOwnerShared;
            if (customFilterData.UserId != SessionManager.UserId)
            {
                deleteCustomFilterViewModel.Message = TextResources.DeleteCustomFilterConfirmationMessageForSharedUser;
            }
            return PartialView(PartialViewPath.DeleteCustomFilter, deleteCustomFilterViewModel);
        }

        /// <summary>
        /// Delete custom filter.
        /// </summary>
        /// <param name="deleteCustomFilterViewModel">The delete custom filter view model.</param>
        /// Returns Action messages respectively
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCustomFilter(DeleteCustomFilterViewModel deleteCustomFilterViewModel)
        {
            ActionResult customFilterActionResult;
            var customFilterList = deleteCustomFilterViewModel.SelectedCustomFilters.Keys.ToList();
            var requestData = new DeleteCustomFilterRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CustomFilterIds = customFilterList,
                CompanyId = SessionManager.CompanyId ?? 0,
                IsSendNotificationEmailToSharedUsers = deleteCustomFilterViewModel.IsSendNotificationEmailToSharedUsers
            };
            var status = CustomFilterService.DeleteCustomFilter(requestData);
            customFilterActionResult = string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase)
                ? new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData)
                : (ActionResult)Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            return customFilterActionResult;
        }

        /// <summary>
        /// open the custom filter light box.
        /// </summary>
        /// <param name="alertViewModel">The alert view model.</param>
        /// <returns>
        /// alert partial view
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadAlert(AlertViewModel alertViewModel)
        {
            ModelState.Clear();
            ViewBag.Frequency = GetFrequencyList(alertViewModel.CallFrom);
            ViewBag.Days = GetDayList();
            ViewBag.RemarksTip = GetRemarksTip();
            alertViewModel.Dossiers = new Dictionary<string, string> { { string.Empty, TextResources.SaveAlertNewsletterDefaultText }, { "-1", TextResources.SaveAlertCreateNewsletter } };
            var dossiers = DossierManagementServiceProxy.GetDossiers(SessionManager.UserId ?? 0);
            if (dossiers.HasItem())
            {
                foreach (var itm in dossiers)
                {
                    alertViewModel.Dossiers.Add(itm.Key.ToString(CultureInfo.InvariantCulture), itm.Value);
                }
            }
            alertViewModel.SubDossiers = new Dictionary<string, string> { { string.Empty, TextResources.SaveAlertSubDossierDefaultText }, { "-1", TextResources.SaveAlertCreateSubDossier } };
            alertViewModel.IsSeparateCc = alertViewModel.IsMultipleSources;
            return PartialView(PartialViewPath.SaveAlert, alertViewModel);
        }

        /// <summary>
        /// Fills the sub dossier for save alert.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// json result of subdossier list 
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FillSubDossierForSaveAlert(int id)
        {
            ActionResult alertActionResult;
            var subDossier = SubDossierServiceProxy.GetSubDossiersForSaveAlert(id, SessionManager.UserId ?? 0);
            alertActionResult = string.Equals(subDossier.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase)
                ? new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData)
                : (ActionResult)Json(LightBoxResult.GetResult(true, false, false, subDossier.SubDossierDetails), ContentType.ApplicationJson, Encoding.UTF8);
            return alertActionResult;
        }

        /// <summary>
        /// Saves the alert.
        /// </summary>
        /// <param name="alertViewModel">The alert view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveAlert(AlertViewModel alertViewModel)
        {
            ActionResult saveAlertActionResult = null;
            FrontEndActionMessageViewModel frontEndActionMessageViewModel;
            if (ModelState.IsValid)
            {
                var alertRequestData = new SaveAlertRequest
                {
                    Name = alertViewModel.Name.Trim(),
                    IsShowOnHomepage = alertViewModel.IsShowOnHomepage,
                    IsEmail = alertViewModel.IsEmail,
                    Frequency = GetFrequencyList(alertViewModel.CallFrom).Exists(x => x.Value.Equals(alertViewModel.Frequency, StringComparison.OrdinalIgnoreCase)) ? alertViewModel.Frequency : AlertFrequency.Daily,
                    IsNewsletter = alertViewModel.IsNewsletter,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    Department = SessionManager.UserDepartment,
                    FunctionArea = SessionManager.UserFunctionArea,
                    IsSeparateCc = alertViewModel.IsSeparateCc
                };
                alertRequestData.AppliedFilterSuggestions.AddRange(alertViewModel.AppliedFilterSuggestions);
                AddFilters(alertViewModel, alertRequestData);
                alertRequestData.ExcludedFilters = alertViewModel.ExcludedFilters;
                if (alertRequestData.IsNewsletter)
                {
                    if (alertViewModel.MappedAlertDossiers == null)
                    {
                        frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.SaveAlertNewsletterDataInvalid };
                        alertViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                        saveAlertActionResult = Json(LightBoxResult.GetResult(false, false, false, alertViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                    else if (alertViewModel.MappedAlertDossiers != null)
                    {
                        saveAlertActionResult = ValidateSaveAlertRequest(alertViewModel, alertRequestData);
                    }
                }
                else
                {
                    alertRequestData.MappedAlertDossiers = Mapper.Map<ICollection<AlertNewsletterViewModel>, ICollection<DossierAlertMappingDetails>>(alertViewModel.MappedAlertDossiers);
                }
                if (saveAlertActionResult == null)
                {
                    var validationMessage = FillSaveAlertData(alertRequestData, alertViewModel);
                    if (!string.IsNullOrWhiteSpace(validationMessage))
                    {
                        frontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                        {
                            MessageType = MessageType.Error,
                            Message = validationMessage
                        };
                        alertViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                        saveAlertActionResult = Json(LightBoxResult.GetResult(false, false, false, alertViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                    }
                    else
                    {
                        var isBadRequest = false;
                        if (alertViewModel.IsEdit.HasValue && alertViewModel.IsEdit.Value)
                        {
                            alertRequestData.IsEdit = alertViewModel.IsEdit.Value;
                            alertRequestData.Id = alertViewModel.Id;
                            if (!string.Equals(DataValidator.GetHash(alertViewModel.Id.ToString()), alertViewModel.Hash, StringComparison.OrdinalIgnoreCase))
                            {
                                isBadRequest = true;
                            }
                        }
                        if (!isBadRequest)
                        {
                            if (alertViewModel.IsEditSearchProfile)
                            {
                                alertRequestData.Id = alertViewModel.Id;
                                alertRequestData.IsEditSearchProfile = true;
                            }
                            FillSearchInformationBySearchType(alertRequestData, alertViewModel);
                            var responseData = AlertService.SaveAlert(alertRequestData);
                            saveAlertActionResult = ProcessSaveAlertResponse(responseData, alertViewModel);
                        }
                        else
                        {
                            saveAlertActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                        }
                    }
                }
            }
            else
            {
                frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.SaveAlertInvalidData };
                alertViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                saveAlertActionResult = Json(LightBoxResult.GetResult(false, false, false, alertViewModel), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return saveAlertActionResult;
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="alertViewModel">The alert view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult GetAlertInformation(AlertViewModel alertViewModel)
        {
            ActionResult alertInfoActionResult;
            ModelState.Clear();
            if (alertViewModel.Id.HasValue)
            {
                var isEdit = alertViewModel.IsEdit ?? alertViewModel.IsEditSearchProfile;
                var alertInfo = AlertService.GetAlertInformation(SessionManager.UserId ?? 0, alertViewModel.Id.Value, isEdit);
                if (alertInfo != null)
                {
                    var isNoAccess = string.Equals(alertInfo.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase);
                    if (isNoAccess)
                    {
                        alertInfoActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                    else
                    {
                        alertViewModel = GetAlertViewModel(alertViewModel, alertInfo);
                        ViewBag.Frequency = GetFrequencyList(alertViewModel.CallFrom);
                        ViewBag.Days = GetDayList();
                        ViewBag.RemarksTip = GetRemarksTip();
                        alertInfoActionResult = PartialView(PartialViewPath.SaveAlert, alertViewModel);
                    }
                }
                else
                {
                    alertInfoActionResult = PartialView(PartialViewPath.SaveAlert, alertViewModel);
                }
            }
            else
            {
                alertInfoActionResult = PartialView(PartialViewPath.SaveAlert, alertViewModel);
            }
            return alertInfoActionResult;
        }

        /// <summary>
        /// Gets the alert view model.
        /// </summary>
        /// <param name="alertViewModel">The alert view model.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <returns>Return alert view model</returns>
        private static AlertViewModel GetAlertViewModel(AlertViewModel alertViewModel, AlertInformationResponse alertInfo)
        {
            alertViewModel.Name = alertInfo.Name;
            alertViewModel.Remarks = alertInfo.Remarks;
            if (alertInfo.IsEmail.HasValue)
            {
                alertViewModel.IsEmail = alertInfo.IsEmail.Value;
            }
            if (alertInfo.IsShowOnHomepage.HasValue)
            {
                alertViewModel.IsShowOnHomepage = alertInfo.IsShowOnHomepage.Value;
            }
            if (alertInfo.Dossiers.HasItem())
            {
                alertViewModel.Dossiers = alertInfo.Dossiers.ToDictionary(item => item.Key.ToString(CultureInfo.InvariantCulture), item => item.Value);
                alertViewModel.Dossiers = new Dictionary<string, string> { { string.Empty, TextResources.SaveAlertNewsletterDefaultText }, { "-1", TextResources.SaveAlertCreateNewsletter } }.Concat(alertViewModel.Dossiers).ToDictionary(k => k.Key, v => v.Value);
            }
            if (alertInfo.MappedAlertDossiers.HasItem())
            {
                alertViewModel.MappedAlertDossiers = Mapper.Map<ICollection<DossierAlertMappingDetails>, ICollection<AlertNewsletterViewModel>>(alertInfo.MappedAlertDossiers);
                alertViewModel.SubDossiers = GetSubDossiers(alertViewModel);
                GetSubDossiersValue(alertViewModel);
                alertViewModel.SubDossiers = new Dictionary<string, string> { { string.Empty, TextResources.SaveAlertSubDossierDefaultText }, { "-1", TextResources.SaveAlertCreateSubDossier } }.Concat(alertViewModel.SubDossiers).ToDictionary(k => k.Key, v => v.Value);
                alertViewModel.IsNewsletter = alertViewModel.MappedAlertDossiers.Count > 0;
                alertViewModel.IsShowOtherUserDossiersConnectedMessage = IsShowAlertLinkMessage(alertViewModel);
            }
            if (alertViewModel.SubDossiers == null)
            {
                alertViewModel.SubDossiers = new Dictionary<string, string> { { string.Empty, TextResources.SaveAlertSubDossierDefaultText }, { "-1", TextResources.SaveAlertCreateSubDossier } };
            }
            alertViewModel.Day = alertInfo.Day;
            alertViewModel.Frequency = alertInfo.Frequency;
            if (alertViewModel.IsEdit.HasValue && alertViewModel.IsEdit.Value)
            {
                alertViewModel.IsEdit = true;
            }
            if (alertViewModel.IsEditSearchProfile)
            {
                alertViewModel.IsEditSearchProfile = true;
            }
            alertViewModel.IsSeparateCc = alertInfo.IsSeparateCc ?? true;
            alertViewModel.IsMultipleSources = alertInfo.IsMultipleSources;
            return alertViewModel;
        }

        /// <summary>
        /// Gets the sub dossiers.
        /// </summary>
        /// <param name="alertViewModel">The alert view model.</param>
        /// <returns>Return sub dossier value and key dictionary</returns>
        private static Dictionary<string, string> GetSubDossiers(AlertViewModel alertViewModel)
        {
            var subDossiers = new Dictionary<string, string>();
            foreach (var subDossier in alertViewModel.MappedAlertDossiers.Select(x => x.SubDossiers))
            {
                if (subDossier != null && subDossier.Count > 0)
                {
                    foreach (var dossier in subDossier)
                    {
                        if (!subDossiers.ContainsKey(Convert.ToString(dossier.Key, CultureInfo.InvariantCulture)))
                        {
                            subDossiers.Add(Convert.ToString(dossier.Key, CultureInfo.InvariantCulture), dossier.Value);
                        }
                    }
                }
            }
            return subDossiers;
        }

        /// <summary>
        /// Gets the last view identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetLastViewId(int alertId)
        {
            if (alertId > 0)
            {
                var response = AlertService.GetLastViewId(alertId, SessionManager.UserId ?? 0);
                return string.Equals(response.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase)
                    ? new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData)
                    : (ActionResult)Json(new { response.ViewId });
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Determines whether is show alert link message the specified alert view model.
        /// </summary>
        /// <param name="alertViewModel">The alert view model.</param>
        /// <returns>
        ///   true ,if is show alert link message the specified alert view model otherwise, false.
        /// </returns>
        private static bool IsShowAlertLinkMessage(AlertViewModel alertViewModel)
        {
            var isShowMessage = false;
            if (alertViewModel.Dossiers.HasItem())
            {
                for (var i = 0; i < alertViewModel.MappedAlertDossiers.Count; i++)
                {
                    if (!alertViewModel.Dossiers.ContainsKey(alertViewModel.MappedAlertDossiers.ElementAt(i).DossierId.ToString()))
                    {
                        isShowMessage = true;
                        break;
                    }
                }
            }
            return isShowMessage;
        }

        /// <summary>
        /// Loads the custom filter change owner.
        /// </summary>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadCustomFilterChangeOwner(ICollection<int> customFilterIds)
        {
            ActionResult customFiltersOwnerActionResult;
            var customFilterChangeOwnerViewModel = new CustomFilterChangeOwnerViewModel
            {
                CustomFilterOwnerDetails = new List<CustomFilterOwnerDetail>()
            };
            if (customFilterIds != null && !string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
            {
                var requestData = new CustomFilterOwnerRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    CustomFilterIds = customFilterIds,
                    CompanyId = SessionManager.CompanyId ?? 0
                };
                var responseData = CustomFilterService.GetOwnerInformation(requestData);
                if (string.Equals(responseData.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
                {
                    customFiltersOwnerActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                else
                {
                    customFilterChangeOwnerViewModel.CustomFilterOwnerDetails = responseData.CustomFilterOwnerDetails;
                    customFiltersOwnerActionResult = PartialView(PartialViewPath.CustomFilterChangeOwner, customFilterChangeOwnerViewModel);
                }
            }
            else
            {
                customFiltersOwnerActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return customFiltersOwnerActionResult;
        }

        /// <summary>
        /// Saves the changes for  alert owner.
        /// </summary>
        /// <param name="owners">The list of new owner for alert</param>
        /// <returns>Returns JSON result with validation or success status</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveChangeOwnerCustomFilter(ICollection<CustomFilterOwner> owners)
        {
            ActionResult result;
            if (!string.Equals(CompanyType.Alumni, SessionManager.CompanyType, StringComparison.OrdinalIgnoreCase))
            {
                if (owners.Any(x => x.NewOwnerId > 0))
                {
                    var requestData = new CustomFilterChangeOwnerRequest
                    {
                        UserId = SessionManager.UserId ?? 0,
                        Owners = new List<CustomFilterOwner>(),
                        CompanyId = SessionManager.CompanyId ?? 0
                    };
                    foreach (var item in owners.Where(item => item.NewOwnerId > 0))
                    {
                        requestData.Owners.Add(item);
                    }
                    var response = CustomFilterService.ChangeOwner(requestData);
                    result = !string.IsNullOrWhiteSpace(response) && string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                        ? Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8)
                        : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                else
                {
                    result = Json(LightBoxResult.GetResult(false, false, false, TextResources.ChangeOwnerSelectOwnerForAtleastOneCustomFilter), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            else
            {
                result = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return result;
        }

        /// <summary>
        /// Loads the remove custom filters from homepage.
        /// </summary>
        /// <param name="removeCustomFilterFromHomepage">The remove custom filter from homepage.</param>
        /// <returns>Return partial view for removing custom filter from homepage.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadRemoveCustomFiltersFromHomepage(RemoveCustomFilterFromHomepage removeCustomFilterFromHomepage)
        {
            if (removeCustomFilterFromHomepage != null && removeCustomFilterFromHomepage.Id > 0 && !string.IsNullOrWhiteSpace(removeCustomFilterFromHomepage.Name))
            {
                var removeCustomFilterFromHomepageViewModel = new RemoveCustomFilterFromHomepageViewModel
                {
                    Id = removeCustomFilterFromHomepage.Id,
                    Name = removeCustomFilterFromHomepage.Name
                };
                return PartialView(PartialViewPath.RemoveSelectedCustomFilterFromHomepage, removeCustomFilterFromHomepageViewModel);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Removes the custom filters from homepage.
        /// </summary>
        /// <param name="removeCustomFilterFromHomepageViewModel">The remove custom filter from homepage view model.</param>
        /// <returns>Returns action result.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveCustomFiltersFromHomepage(RemoveCustomFilterFromHomepageViewModel removeCustomFilterFromHomepageViewModel)
        {
            if (removeCustomFilterFromHomepageViewModel != null && removeCustomFilterFromHomepageViewModel.Id > 0)
            {
                var removeCustomFilterFromHomepageRequest = new RemoveCustomFilterFromHomepageRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    Id = removeCustomFilterFromHomepageViewModel.Id
                };
                var status = CustomFilterWidgetManagerService.RemoveCustomFilterFromHomepage(removeCustomFilterFromHomepageRequest);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(true, JsonRequestBehavior.AllowGet);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the add custom filters on homepage.
        /// </summary>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadAddCustomFiltersOnHomepage(int[] customFilterIds)
        {
            ActionResult homepageActionResult;
            if (customFilterIds != null && customFilterIds.Any())
            {
                var addCustomFilterOnHomepageRequest = new AddCustomFilterOnHomepageRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    CustomFilterIds = customFilterIds,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    Department = SessionManager.UserDepartment,
                    FunctionArea = SessionManager.UserFunctionArea,
                };
                var response = CustomFilterWidgetManagerService.CheckCustomFiltersAddOnHomepage(addCustomFilterOnHomepageRequest);
                if (response != null && string.Equals(response.Status, ResponseStatus.NoAccess))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                if (response != null)
                {
                    var addSelectedCustomFiltersOnHomepageViewModel = new AddSelectedCustomFilterOnHomepageViewModel();
                    addSelectedCustomFiltersOnHomepageViewModel.AlreadyAddedCustomFilterItems.AddRange(response.IsAddCustomFilterOnHomepages.Where(p => p.Status == ResponseStatus.AlreadyExist).ToDictionary(p => p.Id, p => p.Name));
                    addSelectedCustomFiltersOnHomepageViewModel.NewCustomFilterItems.AddRange(response.IsAddCustomFilterOnHomepages.Where(p => p.Status == ResponseStatus.Confirm).ToDictionary(p => p.Id, p => p.Name));
                    addSelectedCustomFiltersOnHomepageViewModel.Status = response.Status;
                    homepageActionResult = PartialView(PartialViewPath.AddSelectedCustomFilterOnHomepage, addSelectedCustomFiltersOnHomepageViewModel);
                }
                else
                {
                    homepageActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
            }
            else
            {
                homepageActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return homepageActionResult;
        }

        /// <summary>
        /// Adds the selected CustomFilters on homepage.
        /// </summary>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddSelectedCustomFiltersOnHomepage(int[] customFilterIds)
        {
            ActionResult homepageActionResult;
            if (customFilterIds != null && customFilterIds.Any())
            {
                var addCustomFilterOnHomepageRequest = new AddCustomFilterOnHomepageRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    CustomFilterIds = customFilterIds,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    Department = SessionManager.UserDepartment,
                    FunctionArea = SessionManager.UserFunctionArea,
                };
                var status = CustomFilterWidgetManagerService.AddCustomFilterOnHomepage(addCustomFilterOnHomepageRequest);
                homepageActionResult = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) ? (ActionResult)Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8) : new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                homepageActionResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return homepageActionResult;
        }

        /// <summary>
        /// Gets the new documents.
        /// </summary>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <returns>
        /// Returns response
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetLastSendDates(ICollection<int> awarenessIds)
        {
            if (awarenessIds.HasItem())
            {
                var request = new AwarenessLastSendDateRequest
                {
                    UserId = SessionManager.UserId ?? 0
                };
                request.AwarenessIds.AddRange(awarenessIds.Take(@ConfigurationParameter.FrontEndPageSize).ToList());
                var response = AlertService.GetDates(request);
                return response.HasItem() ? Json(response, ContentType.ApplicationJson, Encoding.UTF8) : Json(new { });
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Adds the unpinned custom filter on homepage.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        public ActionResult AddUnpinnedCustomFilterOnHomepage(int customFilterId)
        {
            if (customFilterId > 0)
            {
                CustomFilterWidgetManagerService.AddUnpinnedCustomFilterOnHomepage(SessionManager.UserId ?? 0, customFilterId);
                return Json(true, JsonRequestBehavior.AllowGet);
            }
            return Json(false, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Homepages the maximum limit reached.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult HomepageMaxLimitReached()
        {
            return Json(AlertService.HomepageMaxLimitReached(SessionManager.UserId ?? 0), JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Determines whether alert exist the specified alert name.
        /// </summary>
        /// <param name="alertName">Name of the alert.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult IsAlertExist(string alertName)
        {
            return Json(AlertService.IsAlertExist(alertName, SessionManager.UserId ?? 0), JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Determines whether dossier collection type.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult IsDossierCollectionType(int alertId, string hash)
        {
            return DataValidator.IsValid(alertId.ToString(CultureInfo.InvariantCulture), hash)
                ? Json(AlertService.IsDossierCollectionType(alertId), JsonRequestBehavior.AllowGet)
                : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Automatics the complete alert list.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>Returns action result</returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult AutoCompleteAlertList(string query)
        {
            var safeQuery = CommonFunction.RemoveUnsafeCharacters(query);
            var userId = SessionManager.UserId ?? 0;
            var alertNames = AlertService.GetAlertNames(safeQuery, userId);
            var autoCompleteSuggestions = new List<Model.AutoCompleteSuggestion>();
            if (alertNames != null)
            {
                autoCompleteSuggestions.AddRange(alertNames.Select(items => new Model.AutoCompleteSuggestion
                {
                    Value = items
                }));
            }
            var result = new AutoCompleteResultsAdvance
            {
                Query = query,
                Suggestions = autoCompleteSuggestions
            };
            return new JsonNetActionResult(result);
        }


        /// <summary>
        /// Loads the remove alert from homepage.
        /// </summary>
        /// <param name="removeAwarenessFromHomepageViewModel">The remove awareness from homepage view model.</param>
        /// <returns>
        /// Returns partial view for removing alert from homepage.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadRemoveAlertFromHomepage(RemoveAwarenessFromHomepageViewModel removeAwarenessFromHomepageViewModel)
        {
            return removeAwarenessFromHomepageViewModel != null && removeAwarenessFromHomepageViewModel.AlertId > 0 && !string.IsNullOrWhiteSpace(removeAwarenessFromHomepageViewModel.Name) ? PartialView(PartialViewPath.RemoveSelectedAwarenessFromHomepage, removeAwarenessFromHomepageViewModel) : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Removes the alert from homepage.
        /// </summary>
        /// <param name="removeAwarenessFromHomepageViewModel">The remove awareness from homepage view model.</param>
        /// <returns>
        /// Returns the action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RemoveAlertFromHomepage(RemoveAwarenessFromHomepageViewModel removeAwarenessFromHomepageViewModel)
        {
            if (removeAwarenessFromHomepageViewModel != null && removeAwarenessFromHomepageViewModel.AlertId > 0)
            {
                var removeAwarenessFromHomepageRequest = new RemoveAwarenessFromHomepageRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    AlertId = removeAwarenessFromHomepageViewModel.AlertId
                };
                var status = AwarenessService.RemoveAwarenessFromHomepage(removeAwarenessFromHomepageRequest);
                if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    return Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
                }
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the add alerts on homepage.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Return partial view for adding alerts from homepage.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadAddAlertsOnHomepage(int[] alertIds)
        {
            ActionResult homepageActionResult;
            if (alertIds != null && alertIds.Any())
            {
                var addAwarenessOnHomepageRequest = new AddAwarenessOnHomepageRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    AwarenessItems = alertIds
                };
                var response = AwarenessService.CheckAwarenessAddedOnHomepage(addAwarenessOnHomepageRequest);
                if (response != null && string.Equals(response.Status, ResponseStatus.NoAccess))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                if (response != null)
                {
                    var addSelectedAwarenessOnHomepageViewModel = new AddSelectedAwarenessOnHomepageViewModel();
                    addSelectedAwarenessOnHomepageViewModel.AllReadyAddedAwarenessItems.AddRange(response.IsAddAwarenessOnHomepage.Where(p => p.Status == ResponseStatus.AlreadyExist).ToDictionary(p => p.Id, p => p.Name));
                    addSelectedAwarenessOnHomepageViewModel.NewAwarenessItems.AddRange(response.IsAddAwarenessOnHomepage.Where(p => p.Status == ResponseStatus.Confirm).ToDictionary(p => p.Id, p => p.Name));
                    addSelectedAwarenessOnHomepageViewModel.Status = response.Status;
                    homepageActionResult = PartialView(PartialViewPath.AddSelectedAwarenessOnHomepage, addSelectedAwarenessOnHomepageViewModel);
                }
                else
                {
                    homepageActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
            }
            else
            {
                homepageActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return homepageActionResult;
        }

        /// <summary>
        /// Adds the selected alerts on homepage.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddSelectedAlertsOnHomepage(int[] alertIds)
        {
            ActionResult homepageActionResult;
            if (alertIds != null && alertIds.Any())
            {
                var addAwarenessOnHomepageRequest = new AddAwarenessOnHomepageRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    AwarenessItems = alertIds,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    Department = SessionManager.UserDepartment,
                    FunctionArea = SessionManager.UserFunctionArea,
                    IsPinned = true
                };
                var status = AwarenessService.AddAwarenessOnPersonalHomepage(addAwarenessOnHomepageRequest);
                homepageActionResult = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) ? (ActionResult)Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8) : new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            else
            {
                homepageActionResult = Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return homepageActionResult;
        }

        /// <summary>
        /// Adds the filters.
        /// </summary>
        /// <param name="alertViewModel">The alert view model.</param>
        /// <param name="alertRequestData">The alert request data.</param>
        private static void AddFilters(AlertViewModel alertViewModel, SaveAlertRequest alertRequestData)
        {
            if (string.Equals(alertViewModel.SearchType, Core.General.WebConstants.SearchType.SourceAndCatalog, StringComparison.OrdinalIgnoreCase))
            {
                if (alertViewModel.Filters != null && alertViewModel.Filters.Count > 0)
                {
                    foreach (var navigationFilters in alertViewModel.Filters)
                    {
                        if (navigationFilters != null && !navigationFilters.Contains(CustomNavigations.SourceCollection))
                        {
                            alertRequestData.Filters.Add(navigationFilters);
                        }
                    }
                }
            }
            else
            {
                alertRequestData.Filters.AddRange(alertViewModel.Filters);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the alert meta data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <returns>
        /// Returns meta data list
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [NonAction]
        public static ICollection<string> GetAlertMetadata(IDictionary<string, ICollection<string>> data)
        {
            var alertInfo = new List<string>();
            foreach (var info in data)
            {
                if (info.Value == null || info.Value.Count == 0) continue;
                var infoValue = string.Empty;
                var alertPreviewSharedInfoMaxLength = ConfigurationParameter.AlertPreviewSharedInfoMaxLength;
                var increaseCharMaxLengthBy = ConfigurationParameter.IncreaseCharMaxLengthBy;
                infoValue = info.Value.Where(values => !string.IsNullOrWhiteSpace(values)).Aggregate(infoValue, (current, values) => current + ", " + values.GetDisplayText(alertPreviewSharedInfoMaxLength, false, increaseCharMaxLengthBy));
                if (string.IsNullOrWhiteSpace(infoValue)) continue;
                var keyName = CommonFunction.GetResourceAlertKeyName(info.Key);
                infoValue = infoValue.Substring(1) + " (" + keyName + ") ";
                alertInfo.Add(infoValue);
            }
            return alertInfo;
        }

        /// <summary>
        /// Executes the awareness.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public ActionResult ExecuteAwareness(int awarenessId)
        {
            var url = string.Format(CultureInfo.InvariantCulture, "~/AppError?type={0}", GeneralQueryStringValue.ReplayAlertDenied);
            var response = AwarenessService.GetAwarenessExecutionDetails(awarenessId, SessionManager.UserId ?? 0);
            if (response != null)
            {
                const string searchPageUrl = "~/search";
                const string sourcePageUrl = "~/sources";
                if (response.SendAlertEmail)
                {
                    url = string.Format(CultureInfo.InvariantCulture, "{0}?alertid={1}&executionmode=newsincelastalertsent&initiatedfrom={2}&lastsearchdate={3}", searchPageUrl, response.AwarenessId, RequestInitiator.PersonalHomepage.ToLowerInvariant(), response.LastSearchDate.ToString(CultureInfo.InvariantCulture).ToUrlEncode());
                    if (string.Equals(response.SearchType, LI.Core.Common.Constants.SearchType.Dossier, StringComparison.OrdinalIgnoreCase))
                    {
                        url = string.Format(CultureInfo.InvariantCulture, "~/dossierresults?alertid={0}&executionmode=newsincelastalertsent&initiatefrom={1}&lastsearchdate={2}", response.AwarenessId, RequestInitiator.PersonalHomepage.ToLowerInvariant(), response.LastSearchDate.ToString(CultureInfo.InvariantCulture).ToUrlEncode());
                    }
                    else if (string.Equals(response.SearchType, LI.Core.Common.Constants.SearchType.SourceAndCatalog, StringComparison.OrdinalIgnoreCase))
                    {
                        url = string.Format(CultureInfo.InvariantCulture, "{0}?alertid={1}&executionmode=newsincelastalertsent&initiatedfrom={2}&lastsearchdate={3}", sourcePageUrl, response.AwarenessId, RequestInitiator.PersonalHomepage.ToLowerInvariant(), response.LastSearchDate.ToString(CultureInfo.InvariantCulture).ToUrlEncode());
                    }
                }
                else
                {
                    url = string.Format(CultureInfo.InvariantCulture, "{0}?alertid={1}&executionmode=new&days=1&initiatedfrom={2}&lastsearchdate={3}", searchPageUrl, response.AwarenessId, RequestInitiator.PersonalHomepage.ToLowerInvariant(), response.LastSearchDate.ToString(CultureInfo.InvariantCulture).ToUrlEncode());
                    if (string.Equals(response.SearchType, LI.Core.Common.Constants.SearchType.Dossier, StringComparison.OrdinalIgnoreCase))
                    {
                        url = string.Format(CultureInfo.InvariantCulture, "{0}?alertid={1}&executionmode=new&initiatefrom={2}&lastsearchdate={3}", "~/dossierresults", response.AwarenessId, RequestInitiator.PersonalHomepage.ToLowerInvariant(), response.LastSearchDate.ToString(CultureInfo.InvariantCulture).ToUrlEncode());
                    }
                    else if (string.Equals(response.SearchType, LI.Core.Common.Constants.SearchType.SourceAndCatalog, StringComparison.OrdinalIgnoreCase))
                    {
                        url = string.Format(CultureInfo.InvariantCulture, "{0}?alertid={1}&executionmode=new&days=1&initiatedfrom={2}&lastsearchdate={3}", sourcePageUrl, response.AwarenessId, RequestInitiator.PersonalHomepage.ToLowerInvariant(), response.LastSearchDate.ToString(CultureInfo.InvariantCulture).ToUrlEncode());
                    }
                }
            }
            return Redirect(url);
        }

        /// <summary>
        /// Gets the text value for alert sharing .
        /// </summary>
        /// <param name="previewResponse">The preview response.</param>
        /// <returns>
        /// Returns String of alert sharing text
        /// </returns>
        private static string GetAlertSharingText(AlertPreviewResponse previewResponse)
        {
            var sharingText = string.Empty;
            var userId = SessionManager.UserId ?? 0;
            if (userId == previewResponse.OwnerUserId)
            {
                sharingText = TextResources.NotShared + " " + TextResources.Sharing; //Not shared to anybody
                if (previewResponse.TotalUserShared > 0 || previewResponse.TotalDepartmentShared > 0) //Shared to individual users or departments
                {
                    sharingText = TextResources.SharedOwner + " " + TextResources.Sharing;
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(previewResponse.TomeSharedAsUser)) // Somebody shared to me (individually)
                {
                    sharingText = TextResources.Shared + " (" + TextResources.User + " , " + previewResponse.TomeSharedAsUser + ")" + " " + TextResources.Sharing;
                }
                if (!string.IsNullOrWhiteSpace(previewResponse.TomeSharedAsDepartment))   //Somebody shared to me (department)
                {
                    sharingText = TextResources.Shared + " (" + TextResources.User + " , " + previewResponse.TomeSharedAsDepartment + ")" + " " + TextResources.Sharing;
                }
                if (!string.IsNullOrWhiteSpace(previewResponse.CompanyAccessRights)) //Company level sharing
                {
                    sharingText = TextResources.Shared + " (" + TextResources.User + " , " + previewResponse.CompanyAccessRights + ")" + " " + TextResources.Sharing;
                }
            }
            return sharingText;
        }

        /// <summary>
        /// Gets the custom filter sharing text.
        /// </summary>
        /// <param name="previewResponse">The preview response.</param>
        /// <returns>
        /// Returns String of custom filter sharing text
        /// </returns>
        private static string GetCustomFilterSharingText(CustomFilterPreviewResponse previewResponse)
        {
            string sharingText;
            var userId = SessionManager.UserId ?? 0;
            if (userId == previewResponse.CustomFilterUserId)
            {
                if (previewResponse.SharingType != SharingTypes.Private)
                {
                    sharingText = TextResources.SharedOwner + " " + TextResources.Sharing;
                    if (previewResponse.SharingType == SharingTypes.Group)
                    {
                        sharingText = previewResponse.IsPreSelectionProfileShared
                                          ? TextResources.SharedOwner + " " + TextResources.Sharing
                                          : TextResources.NotShared + " " + TextResources.Sharing;
                    }
                }
                else
                {
                    sharingText = TextResources.NotShared + " " + TextResources.Sharing;
                }
            }
            else
            {
                sharingText = previewResponse.SharingType != SharingTypes.Private
                    ? TextResources.Shared + " " + TextResources.Sharing
                    : TextResources.NotShared + " " + TextResources.Sharing;
            }
            return sharingText;
        }

        /// <summary>
        /// Gets the frequency text.
        /// </summary>
        /// <param name="alertPreview">The alert preview.</param>
        /// <returns>
        /// Returns String of frequency text
        /// </returns>
        private static string GetFrequencyText(AlertPreviewResponse alertPreview)
        {
            string frequency = null;
            var outType = string.Empty;
            if (alertPreview.SearchType.IsEqualWithoutCase(LI.Core.Common.Constants.SearchType.CurrentContent.ToLower(CultureInfo.CurrentCulture)) || alertPreview.SearchType.IsEqualWithoutCase(LI.Core.Common.Constants.SearchType.DocumentBrowserWithBron.ToLower(CultureInfo.CurrentCulture)))
            {
                if (alertPreview.ShowSeparateCcMessage.HasValue && alertPreview.ShowSeparateCcMessage.Value)
                {
                    outType = TextResources.AlertPreviewSeparateEachIssue;
                }
                else if (alertPreview.ShowSeparateCcMessage.HasValue && !alertPreview.ShowSeparateCcMessage.Value)
                {
                    outType = TextResources.AlertPreviewCombinedAllExpenditure;
                }
            }
            if (!alertPreview.IsSendAlertEmail)
            {
                frequency = TextResources.AlertPreviewInapplicable;
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(alertPreview.Frequency))
                {
                    frequency = TextResources.AlertPreviewWeekly;
                    if (alertPreview.Frequency.ToUpper(CultureInfo.InvariantCulture).IsEqualWithoutCase(AlertFrequency.Intraday))
                    {
                        frequency = TextResources.AlertPreviewByTheDay;
                    }
                    else if (alertPreview.Frequency.ToLower(CultureInfo.CurrentCulture).IsEqualWithoutCase(AlertFrequency.Daily))
                    {
                        frequency = TextResources.AlertPreviewDaily;
                    }
                }
            }
            if (!string.IsNullOrWhiteSpace(outType))
            {
                frequency = frequency + " " + outType;
            }
            return frequency;
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="alertPreview">The alert preview.</param>
        /// <returns>
        /// Returns Tuple of alert info
        /// </returns>
        private static Tuple<ICollection<string>, bool> GetAlertInfo(AlertPreviewResponse alertPreview)
        {
            ICollection<string> alertInfo = null;
            var showAlertInfo = false;
            if (alertPreview.AlertInfo != null)
            {
                alertInfo = GetAlertMetadata(alertPreview.AlertInfo);
                if (alertInfo.Count > 0)
                {
                    showAlertInfo = true;
                }
            }
            var data = Tuple.Create(alertInfo, showAlertInfo);
            return data;
        }

        /// <summary>
        /// Fills the save custom filter field data.
        /// </summary>
        /// <param name="customFilterViewModel">The custom filter view model.</param>
        /// <param name="isEditMode">if set to <c>true</c> [is edit mode].</param>
        private void FillSaveCustomFilterFieldData(CustomFilterViewModel customFilterViewModel, bool isEditMode)
        {
            var existingGroups = CustomFilterService.GetCustomFilterExistingGroup(SessionManager.CompanyId ?? 0);
            if (existingGroups.HasItem())
            {
                customFilterViewModel.ExistingGroupList = new List<CustomFilterGroupViewModel>(existingGroups.Select(x => new CustomFilterGroupViewModel { Id = x.Id, Name = x.Name, SortingPriority = x.SortingPriority }).ToList());
            }
            if (!isEditMode)
            {
                customFilterViewModel.CustomFilterList = CustomFilterService.GetCustomFilterList(SessionManager.UserId ?? 0);
            }
        }

        /// <summary>
        /// Gets the frequency list.
        /// </summary>
        /// <returns>
        /// Return list of alert frequency
        /// </returns>
        private static List<SelectListItem> GetFrequencyList(string callFrom)
        {
            var listItems = new List<SelectListItem>();
            if (!string.Equals(callFrom, Core.General.WebConstants.SearchType.SourceAndCatalog))
            {
                listItems.Add(new SelectListItem
                {
                    Text = TextResources.AlertPreviewByTheDay,
                    Value = AlertFrequency.Intraday
                });
            }
            listItems.AddRange(new List<SelectListItem>
            {
                new SelectListItem
                {
                    Text = TextResources.AlertPreviewDaily,
                    Value = AlertFrequency.Daily,
                    Selected = true
                },
                new SelectListItem
                {
                    Text = TextResources.AlertPreviewWeekly,
                    Value = AlertFrequency.Weekly
                }
            });
            return listItems;
        }

        /// <summary>
        /// Gets the day list.
        /// </summary>
        /// <returns>
        /// Returns list of days
        /// </returns>
        private static List<SelectListItem> GetDayList()
        {
            var days = new List<string>
                { TextResources.AlertWeekdayMonday, TextResources.AlertWeekdayTuesday, TextResources.AlertWeekdayWednesday,
                                                     TextResources.AlertWeekdayThursday ,  TextResources.AlertWeekdayFriday , TextResources.AlertWeekdaySaturday , TextResources.AlertWeekdaySunday};
            var listItems = new List<SelectListItem>();
            var index = 1;
            foreach (var day in days)
            {
                listItems.Add(new SelectListItem { Text = day, Value = index.ToString(CultureInfo.InvariantCulture) });
                index++;
            }
            return listItems;
        }

        /// <summary>
        /// Determines whether [is edit profile search link visible] [the specified search type].
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns></returns>
        private static bool IsEditProfileSearchLinkVisible(string searchType)
        {
            return string.Equals(searchType, LI.Core.Common.Constants.SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, LI.Core.Common.Constants.SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, LI.Core.Common.Constants.SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) || string.Equals(searchType, LI.Core.Common.Constants.SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Validates the search request.
        /// </summary>
        /// <param name="alertViewModel">The alert View Model</param>
        /// <returns>
        /// Returns action message respectively
        /// </returns>
        private static string ValidateSearchRequest(AlertViewModel alertViewModel)
        {
            var validationMessage = string.Empty;
            if (string.Equals(alertViewModel.SearchType, Core.General.WebConstants.SearchType.ComprehensiveSearch, StringComparison.OrdinalIgnoreCase))
            {
                var request = new ComprehensiveSearchViewModel
                {
                    SearchText = alertViewModel.SearchInfo.SearchText,
                    TitleSearchText = alertViewModel.SearchInfo.ComprehensiveSearchTitleText,
                    AuthorSearchText = alertViewModel.SearchInfo.ComprehensiveSearchAuthorText,
                    DateFilterField = alertViewModel.SearchInfo.DatumPublication,
                    DateFilterStartValue = alertViewModel.SearchInfo.ComprehensiveSearchFromDate?.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture) ?? string.Empty,
                    DateFilterEndValue = alertViewModel.SearchInfo.ComprehensiveSearchToDate?.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture) ?? string.Empty
                };
                validationMessage = SearchValidations.ValidateComprehensiveSearchRequest(request);
            }
            return validationMessage;
        }

        /// <summary>
        /// Determines whether email address is valid.
        /// </summary>
        /// <param name="copyTo">The copy to.</param>
        /// <param name="emailList">The email list.</param>
        /// <returns>
        /// Return true is copyTo value is empty or regex match else return false
        /// </returns>
        private static bool IsValidEmailAddress(string copyTo, ICollection<string> emailList)
        {
            var returnFlag = false;
            if (!string.IsNullOrWhiteSpace(copyTo))
            {
                var regexEmail = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
                var emails = copyTo.Split(CommonFunction.EmailAddressSeparators, StringSplitOptions.RemoveEmptyEntries);
                if (emails.Length > 0)
                {
                    foreach (var email in emails)
                    {
                        if (!string.IsNullOrWhiteSpace(email))
                        {
                            returnFlag = regexEmail.IsMatch(email.Trim());
                            if (returnFlag)
                            {
                                emailList.Add(email.Trim());
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }
            }
            else
            {
                returnFlag = true;
            }
            return returnFlag;
        }

        /// <summary>
        /// Determines whether [is valid tag maximum length] [the specified newtag list].
        /// </summary>
        /// <param name="newtagList">The newtag list.</param>
        /// <param name="tagAlertViewModel">The tag alert view model.</param>
        /// <returns>
        /// Return true if taglist is null or maximum length is not exceed then config value else return false
        /// </returns>
        private static bool IsValidTagMaxLength(IEnumerable<string> newtagList, TagAlertViewModel tagAlertViewModel)
        {
            var returnFlag = true;
            if (newtagList != null && newtagList.Any(item => item.Length > ConfigurationParameter.TagMaxLength))
            {
                tagAlertViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.TagMessageTagNameMoreThanMaxLength
                };
                returnFlag = false;
            }
            return returnFlag;
        }

        /// <summary>
        /// Determines whether specified tags have duplicate name.
        /// </summary>
        /// <param name="tags">The tags.</param>
        /// <param name="tagAlertViewModel">The tag alert view model.</param>
        /// <returns>
        /// Return false if null or does contain duplicate name else return true
        /// </returns>
        private static bool IsDuplicateTagName(IEnumerable<string> tags, TagAlertViewModel tagAlertViewModel)
        {
            var returnFlag = false;
            if (tags != null && tags.GroupBy(x => x).Any(x => x.Skip(1).Any()))
            {
                tagAlertViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.TagMessageDuplicateTagName
                };
                returnFlag = true;
            }
            return returnFlag;
        }

        /// <summary>
        /// Determines whether the specified tags are already exist.
        /// </summary>
        /// <param name="tags">The tags.</param>
        /// <param name="tagAlertViewModel">The tag alert view model.</param>
        /// <returns>
        /// Return false if null or does not contain duplicate name else return true
        /// </returns>
        private static bool IsTagNameAlreadyExist(IEnumerable<string> tags, TagAlertViewModel tagAlertViewModel)
        {
            var returnFlag = false;
            if (tags != null && tagAlertViewModel.TagItemsViewModels != null && tags.Intersect(tagAlertViewModel.TagItemsViewModels.Select(x => x.Name)).Any())
            {
                tagAlertViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Error,
                    Message = TextResources.TagMessageTagNameAlreadyExist
                };
                returnFlag = true;
            }
            return returnFlag;
        }

        /// <summary>
        /// Processes the save alert response.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <param name="alertViewModel">The alert view model.</param>
        /// <returns>
        /// Return action result
        /// </returns>
        private ActionResult ProcessSaveAlertResponse(string status, AlertViewModel alertViewModel)
        {
            ActionResult saveAlertActionResult = null;
            FrontEndActionMessageViewModel frontEndActionMessageViewModel;
            switch (status)
            {
                case ResponseStatus.Failure:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.SaveAlertFailureMessage };
                    alertViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    alertViewModel.Response = ResponseStatus.Failure;
                    saveAlertActionResult = Json(LightBoxResult.GetResult(true, false, false, alertViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                    break;
                case ResponseStatus.MaxLimitReached:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.SaveAlertMaxLimitReached };
                    alertViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    alertViewModel.Response = ResponseStatus.MaxLimitReached;
                    saveAlertActionResult = Json(LightBoxResult.GetResult(true, false, false, alertViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                    break;
                case ResponseStatus.Success + "_" + ResponseStatus.MaxAwarenessForHomepageLimitReached:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.SaverAlertMaxLimitToShowOnHomepage };
                    alertViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    alertViewModel.Response = ResponseStatus.MaxAwarenessForHomepageLimitReached;
                    saveAlertActionResult = Json(LightBoxResult.GetResult(true, false, false, alertViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                    break;
                case ResponseStatus.DuplicateDossierName:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.SaveAlertDuplicateNewsletter };
                    alertViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    alertViewModel.Response = ResponseStatus.DuplicateDossierName;
                    saveAlertActionResult = Json(LightBoxResult.GetResult(true, false, false, alertViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                    break;
                case ResponseStatus.MaxDossiersReached:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.SaveAlertNewsletterLimitReached };
                    alertViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    alertViewModel.Response = ResponseStatus.MaxDossiersReached;
                    saveAlertActionResult = Json(LightBoxResult.GetResult(true, false, false, alertViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                    break;
                case ResponseStatus.Success:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Success, Message = TextResources.SaveAlertSuccessMessage };
                    alertViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    alertViewModel.Response = ResponseStatus.Success;
                    saveAlertActionResult = Json(LightBoxResult.GetResult(true, false, false, alertViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                    break;
                case ResponseStatus.NoAccess:
                    saveAlertActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    break;
            }
            return saveAlertActionResult;
        }

        /// <summary>
        /// Validates the save alert request.
        /// </summary>
        /// <param name="alertViewModel">The alert view model.</param>
        /// <param name="alertRequestData">The alert request data.</param>
        /// <returns>
        /// Returns action result
        /// </returns>
        private ActionResult ValidateSaveAlertRequest(AlertViewModel alertViewModel, SaveAlertRequest alertRequestData)
        {
            ActionResult saveAlertActionResult = null;
            for (int i = 0; i < alertViewModel.MappedAlertDossiers.Count; i++)
            {
                FrontEndActionMessageViewModel frontEndActionMessageViewModel;
                if (alertViewModel.MappedAlertDossiers.ElementAt(i).DossierId == -1 && string.IsNullOrWhiteSpace(alertViewModel.MappedAlertDossiers.ElementAt(i).DossierName))
                {
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.SaveAlertNewsletterRequired };
                    alertViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    saveAlertActionResult = Json(LightBoxResult.GetResult(false, false, false, alertViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                }
                else if (alertViewModel.MappedAlertDossiers.ElementAt(i).SubDossierId == -1 && string.IsNullOrWhiteSpace(alertViewModel.MappedAlertDossiers.ElementAt(i).SubDossierName))
                {
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.SaveAlertSubDossierRequired };
                    alertViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    saveAlertActionResult = Json(LightBoxResult.GetResult(false, false, false, alertViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                }
                else if (alertViewModel.MappedAlertDossiers.ElementAt(i).DossierId == null)
                {
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.SaveAlertNewsletterDataInvalid };
                    alertViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    saveAlertActionResult = Json(LightBoxResult.GetResult(false, false, false, alertViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                }
                else
                {
                    alertRequestData.MappedAlertDossiers = Mapper.Map<ICollection<AlertNewsletterViewModel>, ICollection<DossierAlertMappingDetails>>(alertViewModel.MappedAlertDossiers);
                }
            }
            return saveAlertActionResult;
        }

        /// <summary>
        /// Fills the save alert data.
        /// </summary>
        /// <param name="alertRequestData">The alert request data.</param>
        /// <param name="alertViewModel">The alert view model.</param>
        /// <returns>
        /// Returns validation message
        /// </returns>
        private static string FillSaveAlertData(SaveAlertRequest alertRequestData, AlertViewModel alertViewModel)
        {
            var validationMessage = string.Empty;
            if (!string.IsNullOrWhiteSpace(alertViewModel.Remarks))
            {
                alertRequestData.Remarks = alertViewModel.Remarks;
            }
            var defaultDay = GetDayList().Select(x => x.Value).FirstOrDefault();
            alertRequestData.Day = string.Equals(alertViewModel.Frequency, AlertFrequency.Weekly, StringComparison.OrdinalIgnoreCase) ? defaultDay : null;
            if (!string.IsNullOrWhiteSpace(alertViewModel.Day))
            {
                alertRequestData.Day = GetDayList().Exists(x => x.Value.Equals(alertViewModel.Day, StringComparison.OrdinalIgnoreCase)) ? alertViewModel.Day : defaultDay;
            }
            if (!alertViewModel.IsAdvanceMode)
            {
                alertRequestData.IsEmail = alertViewModel.IsEmail;
                alertRequestData.Frequency = string.IsNullOrWhiteSpace(alertViewModel.Frequency) ? AlertFrequency.Daily : alertViewModel.Frequency;
            }
            alertRequestData.UserId = SessionManager.UserId ?? 0;
            if (alertViewModel.SearchInfo != null)
            {
                if (string.Equals(alertViewModel.SearchType, Core.General.WebConstants.SearchType.ComprehensiveSearch, StringComparison.OrdinalIgnoreCase))
                {
                    if (!string.IsNullOrWhiteSpace(alertViewModel.DateFilterStartValue))
                    {
                        alertViewModel.SearchInfo.ComprehensiveSearchFromDate = DateTime.ParseExact(alertViewModel.DateFilterStartValue, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                    }
                    if (!string.IsNullOrWhiteSpace(alertViewModel.DateFilterEndValue))
                    {
                        alertViewModel.SearchInfo.ComprehensiveSearchToDate = DateTime.ParseExact(alertViewModel.DateFilterEndValue, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                    }
                }
                validationMessage = ValidateSearchRequest(alertViewModel);
                if (string.IsNullOrWhiteSpace(validationMessage))
                {
                    alertViewModel.SearchInfo.SearchText = alertViewModel.SearchInfo.SearchText.ReplaceNewLine(" ");
                    alertRequestData.SearchInformation = alertViewModel.SearchInfo;
                }
            }
            return validationMessage;
        }

        /// <summary>
        /// Fills the type of the search information by search.
        /// </summary>
        /// <param name="alertRequestData">The alert request data.</param>
        /// <param name="alertViewModel">The alert view model.</param>
        private static void FillSearchInformationBySearchType(SaveAlertRequest alertRequestData, AlertViewModel alertViewModel)
        {
            switch (alertViewModel.SearchType)
            {
                case Core.General.WebConstants.SearchType.BasicSearch:
                    alertRequestData.SearchType = LI.Core.Common.Constants.SearchType.Basic;
                    break;
                case Core.General.WebConstants.SearchType.ComprehensiveSearch:
                    alertRequestData.SearchType = LI.Core.Common.Constants.SearchType.Comprehensive;
                    if (!string.IsNullOrWhiteSpace(alertViewModel.DateFilterStartValue))
                    {
                        alertRequestData.SearchInformation.ComprehensiveSearchFromDate = DateTime.ParseExact(alertViewModel.DateFilterStartValue, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                    }
                    if (!string.IsNullOrWhiteSpace(alertViewModel.DateFilterEndValue))
                    {
                        alertRequestData.SearchInformation.ComprehensiveSearchToDate = DateTime.ParseExact(alertViewModel.DateFilterEndValue, DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
                    }
                    if (!alertRequestData.SearchInformation.IsExtended.HasValue)
                    {
                        alertRequestData.SearchInformation.IsExtended = false;
                    }
                    if (alertRequestData.SearchInformation != null && string.IsNullOrWhiteSpace(alertRequestData.SearchInformation.SortBy))
                    {
                        alertRequestData.SearchInformation.SortBy = TextSearchSortOrder.RelevanceDesc;
                    }
                    if (!string.IsNullOrWhiteSpace(alertRequestData.SearchInformation.DatumPublication))
                    {
                        alertRequestData.SearchInformation.ComprehensiveSearchToDateChecked = 1;
                    }
                    break;
                case Core.General.WebConstants.SearchType.DossierSearch:
                    alertRequestData.SearchType = LI.Core.Common.Constants.SearchType.Dossier;
                    alertRequestData.SubDossierId = alertViewModel.SubDossierId;
                    break;
                case Core.General.WebConstants.SearchType.ParliamentHistorySearch:
                    alertRequestData.SearchType = LI.Core.Common.Constants.SearchType.ParliamentHistory;
                    break;
                case Core.General.WebConstants.SearchType.SourcesSearch:
                    alertRequestData.SearchType = LI.Core.Common.Constants.SearchType.DocumentBrowserWithBron;
                    if (alertViewModel.Sources.HasItem())
                    {
                        alertRequestData.Sources.AddRange(alertViewModel.Sources);
                    }
                    break;
                case Core.General.WebConstants.SearchType.SourceAndCatalog:
                    alertRequestData.SearchType = LI.Core.Common.Constants.SearchType.SourceAndCatalog;
                    break;
            }
        }

        /// <summary>
        /// Gets the custom filter save request.
        /// </summary>
        /// <param name="customFilterViewModel">The custom filter view model.</param>
        /// <returns>
        /// Returns Custom filter request
        /// </returns>
        private CustomFilterRequest GetCustomFilterSaveRequest(CustomFilterViewModel customFilterViewModel)
        {
            var requestData = new CustomFilterRequest
            {
                Name = customFilterViewModel.Name,
                Remarks = customFilterViewModel.Remarks,
                GroupName = customFilterViewModel.GroupName,
                GroupSortingPriority = customFilterViewModel.GroupSortingPriority ?? 0,
                SortingPriority = customFilterViewModel.SortingPriority ?? 0
            };
            if (!customFilterViewModel.IsEdit && customFilterViewModel.CustomFilterId.HasValue)
            {
                requestData.IsOverwrite = true;
            }
            if (string.IsNullOrWhiteSpace(requestData.Name) || customFilterViewModel.IsEdit)
            {
                requestData.Id = customFilterViewModel.CustomFilterId;
            }
            if (string.IsNullOrWhiteSpace(requestData.GroupName))
            {
                requestData.GroupId = customFilterViewModel.GroupId;
            }
            if (!customFilterViewModel.IsEdit)
            {
                if (!string.IsNullOrWhiteSpace(customFilterViewModel.ProfileDataFromNewSearch))
                {
                    requestData.ProfileData = customFilterViewModel.ProfileDataFromNewSearch;
                }
                requestData.TextFilterData.AddRange(customFilterViewModel.TextFilterData);
            }
            requestData.UserId = SessionManager.UserId ?? 0;
            requestData.CompanyId = SessionManager.CompanyId ?? 0;
            if (customFilterViewModel.SiteSelectionItemsViewModels != null && customFilterViewModel.SiteSelectionItemsViewModels.Exists(x => x.IsSelected))
            {
                foreach (var selectedSite in customFilterViewModel.SiteSelectionItemsViewModels.Where(x => x.IsSelected).Select(x => x).ToList())
                {
                    requestData.CustomFilterSiteMapping.Add(selectedSite.Id);
                }
            }
            else
            {
                requestData.CustomFilterSiteMapping.Add(SubSiteManager.GetSubSiteId(SubSiteCode));
            }
            return requestData;
        }

        /// <summary>
        /// Sets the sharing type text.
        /// </summary>
        /// <param name="response">The response.</param>
        private static void SetSharingTypeText(AwarenessListResponse response)
        {
            if (response.AwarenessItems == null || response.AwarenessItems.Count <= 0) return;
            foreach (var item in response.AwarenessItems)
            {
                item.SearchTypeCode = item.SearchType;
                item.SearchType = SearchHelper.GetResourceTextForSearchType(item.SearchType);
                if (string.Equals(item.ItemType, AwarenessFixFilterType.CustomFilter, StringComparison.OrdinalIgnoreCase))
                {
                    if (string.Equals(item.ShareTo, CustomSharingTypes.NotShared, StringComparison.OrdinalIgnoreCase))
                    {
                        item.ShareTo = TextResources.NotShared;
                    }
                    else if (string.Equals(item.ShareTo, CustomSharingTypes.SharedWithMe, StringComparison.OrdinalIgnoreCase))
                    {
                        item.ShareTo = TextResources.SharedWithMe;
                    }
                    else if (string.Equals(item.ShareTo, CustomSharingTypes.SharedByMe, StringComparison.OrdinalIgnoreCase))
                    {
                        item.ShareTo = TextResources.SharedByMe;
                    }
                }
            }
        }

        /// <summary>
        /// Sets the navigation label.
        /// </summary>
        /// <param name="response">The response.</param>
        private static void SetNavigationLabel(AwarenessListResponse response)
        {
            if (response.Navigation == null || response.Navigation.Count <= 0) return;
            foreach (var item in response.Navigation.SelectMany(navigation => navigation.AwarenessNavigationItems))
            {
                if (string.Equals(item.Value, AwarenessFixFilterType.CustomFilter, StringComparison.OrdinalIgnoreCase))
                {
                    item.Name = TextResources.PersonalFilters;
                }
                else if (string.Equals(item.Value, AwarenessFixFilterType.Alert, StringComparison.OrdinalIgnoreCase))
                {
                    item.Name = TextResources.Alert;
                }
                else if (string.Equals(item.Value, AwarenessFixFilterType.HomepageAlert, StringComparison.OrdinalIgnoreCase))
                {
                    item.Name = TextResources.PersonalHomepage;
                }
                else if (string.Equals(item.Value, AwarenessFixFilterType.Newsletter, StringComparison.OrdinalIgnoreCase))
                {
                    item.Name = TextResources.AwarenessListNavigationFilterDossiers;
                }
            }
        }

        /// <summary>
        /// Gets the tip to be displayed for Remarks input field
        /// </summary>
        /// <returns>
        /// Returns the tip to be displayed for Remarks input field
        /// </returns>
        private static string GetRemarksTip()
        {
            return string.Format(CultureInfo.InvariantCulture, TextResources.SaveAlertRemarksTip, Alert.Remarks.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Gets the sub dossiers value.
        /// </summary>
        /// <param name="alertViewModel">The alert view model.</param>
        private static void GetSubDossiersValue(AlertViewModel alertViewModel)
        {
            foreach (var subdossier in alertViewModel.MappedAlertDossiers)
            {
                subdossier.SubDossiers =
                    new Dictionary<long, string> { { 0, TextResources.SaveAlertSubDossierDefaultText }, { -1, TextResources.SaveAlertCreateSubDossier } }.Concat(subdossier.SubDossiers).ToDictionary(k => k.Key, v => v.Value);
            }
        }

        /// <summary>
        /// Sets the tour setting.
        /// </summary>
        /// <param name="model">The model.</param>
        private void SetTourSetting(AwarenessListViewModel model)
        {
            if (!(SessionManager.IsAutoLaunchAlertsTourCheckDone.HasValue && SessionManager.IsAutoLaunchAlertsTourCheckDone.Value))
            {
                SessionManager.IsAutoLaunchAlertsTourCheckDone = true;
                model.AutoLaunchAlertPageTour = WebsiteTourService.IsAutoTriggerTour(SessionManager.UserId ?? 0, WebsiteTourCode.AlertPage);
            }
        }

        /// <summary>
        /// Saves the sorting preference.
        /// </summary>
        /// <param name="sortBy">The sort by.</param>
        private void SaveSortingPreference(string sortBy)
        {
            sortBy = string.Equals(sortBy, AlertSortOrder.DateDesc, StringComparison.OrdinalIgnoreCase) ? AlertSortOrder.DateDesc : AlertSortOrder.Name;
            var request = new UserPreferenceRequest { UserId = SessionManager.UserId ?? 0, SortingAlert = sortBy };
            UserPreferencesServiceProxy.SaveAlertSortingPreference(request);
            SessionManager.AlertSortingPreference = sortBy;
        }

        /// <summary>
        /// Gets the shared users text.
        /// </summary>
        /// <param name="alertPreview">The alert preview.</param>
        /// <returns>
        /// Returns shared users text.
        /// </returns>
        private static string GetSharedUsersText(AlertPreviewResponse alertPreview)
        {
            string sharedUsers = null;
            if ((alertPreview.SharedUsers != null && alertPreview.SharedUsers.Count > 0) || alertPreview.ShowMoreLink)
            {
                if ((alertPreview.SharedUsers != null && alertPreview.SharedUsers.Count > 10) || alertPreview.ShowMoreLink)
                {
                    if (alertPreview.ShowMoreLink)
                    {
                        if (alertPreview.SharedUsers != null && alertPreview.SharedUsers.Count == 0 && alertPreview.SharedUserCountWithAnotherCompany > 0)
                        {
                            sharedUsers = string.Format(CultureInfo.InvariantCulture, TextResources.AlertPreviewSharedWithAnotherCompany, alertPreview.SharedUserCountWithAnotherCompany);
                        }
                        else
                        {
                            if (alertPreview.SharedUsers != null)
                                sharedUsers = string.Join(", ", alertPreview.SharedUsers) + TextResources.AndMoreUsers;
                        }
                    }
                    else
                    {
                        if (alertPreview.SharedUsers != null)
                        {
                            alertPreview.SharedUsers.AddRange(alertPreview.SharedUsers.Take(10).ToList());
                            sharedUsers = string.Join(", ", alertPreview.SharedUsers) + TextResources.AndMoreUsers;
                        }
                    }
                }
                else
                {
                    if (alertPreview.SharedUsers != null) sharedUsers = string.Join(", ", alertPreview.SharedUsers);
                }
            }
            return sharedUsers;
        }

        /// <summary>
        /// Logs the alert preview button click.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public void LogAlertPreviewButtonClick(int id)
        {
            var remarks = "[Alert Id]: " + id.ToString(CultureInfo.InvariantCulture);
            LogPreviewButtonClickEvent(EventType.AlertPreviewButtonClick, remarks);
        }

        /// <summary>
        /// Logs the custom filter preview button click.
        /// </summary>
        /// <param name="id">The identifier.</param>
        private void LogCustomFilterPreviewButtonClick(int id)
        {
            var remarks = "[Custom Filter Id]: " + id.ToString(CultureInfo.InvariantCulture);
            LogPreviewButtonClickEvent(EventType.CustomFilterPreviewButtonClick, remarks);
        }

        /// <summary>
        /// Logs the preview button click event.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="remarks">The remarks.</param>
        private void LogPreviewButtonClickEvent(int eventId, string remarks)
        {
            var logRequest = new AppUsageLogRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                EventId = eventId,
                Remarks = remarks,
                LanguageCode = UiCultureCode
            };
            LoggingService.LogAppUsageEvent(logRequest);
        }

        #endregion
    }
}