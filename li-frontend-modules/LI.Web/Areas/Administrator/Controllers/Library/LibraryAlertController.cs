using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Logging;
using LI.ServiceProxy.Awareness;
using LI.ServiceProxy.Digibieb;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Logging;
using LI.Web.Areas.Administrator.ViewModel.Digibieb;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.Extension;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Infrastructure.Attributes;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Library
{
    /// <summary>
    /// Library Controller class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator, UserRole.DigibiebShopAdministrator }, AllowAllUsersAccessToLibraryShop = true)]
    public class LibraryAlertController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The library alert manager service proxy
        /// </summary>
        private ILibraryAlertManagerServiceProxy _libraryAlertManagerServiceProxy;

        /// <summary>
        /// The alert service proxy
        /// </summary>
        private IAlertServiceProxy _alertServiceProxy;

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the library alert manager service.
        /// </summary>
        /// <value>
        /// The library alert manager service.
        /// </value>
        public ILibraryAlertManagerServiceProxy LibraryAlertManagerService
        {
            get
            {
                return _libraryAlertManagerServiceProxy ??
                       (_libraryAlertManagerServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILibraryAlertManagerServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _libraryAlertManagerServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the alert service proxy.
        /// </summary>
        /// <value>
        /// The alert service proxy.
        /// </value>
        public IAlertServiceProxy AlertServiceProxy
        {
            get
            {
                return _alertServiceProxy ??
                       (_alertServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlertServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _alertServiceProxy = value; }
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

        #region Actions

        /// <summary>
        /// Loads the alert.
        /// </summary>
        /// <returns>
        ///  return library alert view
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadAlert(Models.DigibiebBookshopRequest digibiebBookshopRequest)
        {
            var alertViewModel = new LibraryAlertViewModel();
            if (digibiebBookshopRequest != null)
            {
                ModelState.Clear();
                ViewBag.Frequency = GetFrequencyList();
                ViewBag.Days = GetDayList();
                ViewBag.RemarksTip = GetRemarksTip();
                alertViewModel.Filters.AddRange(digibiebBookshopRequest.NavigationFilters);
                alertViewModel.SearchText = CommonFunction.RemoveUnsafeCharacters(digibiebBookshopRequest.SearchText);
                alertViewModel.Sort = digibiebBookshopRequest.Sort;
            }
            return PartialView(PartialViewPath.AdministratorSaveLibraryAlert, alertViewModel);
        }

        /// <summary>
        /// Saves the alert.
        /// </summary>
        /// <param name="alertViewModel">The alert view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult SaveAlert(AlertViewModel alertViewModel)
        {
            ActionResult saveAlertActionResult;
            if (alertViewModel == null) return null;
            if (ModelState.IsValid)
            {
                var alertRequestData = new SaveAlertRequest
                {
                    Name = alertViewModel.Name.Trim(),
                    IsEmail = alertViewModel.IsEmail,
                    Frequency = GetFrequencyList().Exists(x => x.Value.Equals(alertViewModel.Frequency, StringComparison.OrdinalIgnoreCase)) ? alertViewModel.Frequency : AlertFrequency.Daily,
                    CompanyId = SessionManager.CompanyId ?? 0,
                    SearchType = LI.Core.Common.Constants.SearchType.Library,
                    UserId = SessionManager.UserId ?? 0,
                    IsEdit = alertViewModel.IsEdit.HasValue && alertViewModel.IsEdit.Value
                };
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
                if (alertViewModel.Filters.HasItem())
                {
                    alertRequestData.Filters.AddRange(alertViewModel.Filters);
                }
                if (alertViewModel.SearchInfo != null && !string.IsNullOrWhiteSpace(alertViewModel.SearchInfo.SearchText))
                {
                    alertRequestData.SearchInformation = new SearchInformation { SearchText = CommonFunction.RemoveUnsafeCharacters(alertViewModel.SearchInfo.SearchText).ReplaceNewLine(" "), SortBy = alertViewModel.SearchInfo.SortBy };
                }
                if (alertViewModel.Id.HasValue)
                {
                    alertRequestData.Id = alertViewModel.Id.Value;
                }
                var responseData = LibraryAlertManagerService.SaveLibraryAlert(alertRequestData);
                saveAlertActionResult = ProcessSaveAlertResponse(responseData, alertViewModel);
            }
            else
            {
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.SaveAlertInvalidData };
                alertViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                saveAlertActionResult = Json(LightBoxResult.GetResult(false, false, false, alertViewModel), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return saveAlertActionResult;
        }

        /// <summary>
        /// Library alert.
        /// </summary>
        /// <param name="sort">The sort.</param>
        /// <returns>
        /// Return library alerts
        /// </returns>
        [HttpGet]
        public ActionResult Index(string sort)
        {
            var digibiebAlerts = new LibraryAlertListViewModel();
            if(!string.IsNullOrWhiteSpace(sort))
            {
                digibiebAlerts.Sort = sort;
                var validSortTypes = new List<string> { AlertSortOrder.Name, AlertSortOrder.DateDesc };
                if (!validSortTypes.Exists(x => string.Equals(x, sort.ToUpper(CultureInfo.InvariantCulture), StringComparison.OrdinalIgnoreCase)))
                {                    
                    digibiebAlerts.Sort = AlertSortOrder.Name;
                }                
            }
            return View(digibiebAlerts);
        }

        /// <summary>
        /// library alert.
        /// </summary>
        /// <returns>
        /// Return library alerts
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult LoadLibraryAlerts(DigibiebAlertListRequest alertListRequest)
        {
            var libraryAlerts = new LibraryAlertListViewModel();
            if (alertListRequest != null)
            {
                var request = new DigibiebAlertListRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    PageNumber = alertListRequest.PageNumber,
                    SearchText = alertListRequest.SearchText,
                    SortBy = alertListRequest.SortBy
                };
                var responseData = LibraryAlertManagerService.GetLibraryAlerts(request);
                if (responseData != null)
                {
                    libraryAlerts = new LibraryAlertListViewModel { Count = responseData.Count, TotalAlertCount = responseData.TotalAlertCount };
                    foreach (var item in responseData.Alerts)
                    {
                        libraryAlerts.DigibiebAlerts.Add(new Models.Library.LibraryAlertData { Id = item.Id, Name = item.Name, DateCreated = item.DateCreated, LastSendDate = item.LastSendDate, Hash = item.Hash, IsSharedLibraryAlert = item.IsSharedLibraryAlert });
                    }
                }
            }
            return Json(libraryAlerts, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Gets the alerts sent details.
        /// </summary>
        /// <param name="selectedAlertId">The selected alert identifier.</param>
        /// <param name="pageIndex">Index of the page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns Json result of alert preview response
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetLibraryAlertsSentDetails(int selectedAlertId, int pageIndex, int pageSize)
        {
            ActionResult alertSentResult;
            var alertSentDetails = LibraryAlertManagerService.GetLibraryAlertsSentDetails(selectedAlertId, SessionManager.UserId ?? 0, pageIndex, pageSize);
            alertSentResult = alertSentDetails != null && alertSentDetails.SentAlerts != null
                ? Json(new
                {
                    SentAlertsInfo = alertSentDetails.SentAlerts
                })
                : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            return alertSentResult;
        }

        /// <summary>
        /// Gets the library alert preview.
        /// </summary>
        /// <param name="selectedAlertId">The selected alert identifier.</param>
        /// <returns>
        /// Returns Json result of alert preview response
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetLibraryAlertPreview(int selectedAlertId)
        {
            ActionResult previewResult;
            var request = new AlertPreviewRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                AlertId = selectedAlertId,
                PageSize = 12,
                PreviewRequestedBy = SessionManager.UserId
            };
            var showNewSinceLastAlertSent = false;
            var alertPreview = AlertServiceProxy.GetAlertPreview(request);
            LogAlertPreviewButtonClick(selectedAlertId);
            if (string.Equals(alertPreview.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                var frequency = GetFrequencyText(alertPreview);
                var alertInfoData = GetAlertInfo(alertPreview);
                var sharingText = GetLibraryAlertSharingText(alertPreview);
                var sharedUsers = GetSharedUsersText(alertPreview);
                if (alertPreview.IsSendAlertEmail && alertPreview.TotalMailSent > 0 && !string.IsNullOrWhiteSpace(alertPreview.LastViewId))
                {
                    showNewSinceLastAlertSent = true;
                }
                var totalMailSent = alertPreview.IsSendAlertEmail ? alertPreview.TotalMailSent.ToString(CultureInfo.InvariantCulture) : TextResources.AlertPreviewInapplicable;
                previewResult = Json(new
                {
                    alertPreview.Remarks,
                    ShowAlertInfo = alertInfoData.Item2,
                    ShowNewSinceLastAlertSent = showNewSinceLastAlertSent,
                    alertPreview.ShowAllResults,
                    alertPreview.ShowEmailOnOff,
                    alertPreview.ShowNewResults,
                    alertPreview.ShowDeleteAlertLink,
                    TotalMailSent = totalMailSent,
                    alertPreview.LastViewId,
                    alertPreview.IsSendAlertEmail,
                    alertPreview.IsSubscribedForEmail,
                    alertPreview.AdvanceFilters,
                    Frequency = frequency,
                    alertPreview.SentAlertsInfo,
                    alertPreview.TotalAwarenessSent,
                    AlertInfo = alertInfoData.Item1,
                    alertPreview.SharingType,
                    Sharing = sharingText,
                    SharedUsers = sharedUsers
                });
            }
            else
            {
                previewResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return previewResult;
        }

        /// <summary>
        /// Removes the library alerts.
        /// </summary>
        /// <param name="deleteAlertViewModel">The delete alert view model.</param>
        /// <returns>
        /// Returns Action messages respectively
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult RemoveLibraryAlerts(DeleteLibraryAlertViewModel deleteAlertViewModel)
        {
            ActionResult alertActionResult = null;
            if (deleteAlertViewModel != null)
            {
                var alertIdList = deleteAlertViewModel.SelectedAlerts.Keys.ToList();
                var requestData = new DeleteDigibiebAlertRequest
                {
                    UserId = SessionManager.UserId ?? 0
                };
                requestData.AlertIds.AddRange(alertIdList);
                var status = LibraryAlertManagerService.RemoveLibraryAlerts(requestData);
                alertActionResult = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                    ? Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8)
                    : (ActionResult)new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);

            }
            return alertActionResult;
        }

        /// <summary>
        /// open library alert delete confirmation lightbox.
        /// </summary>
        /// <param name="deleteLibraryAlert">The delete alert view model.</param>
        /// <returns>
        /// Return delete library alerts
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult OpenLibraryAlertDeleteConfirmation(DeleteLibraryAlertViewModel deleteLibraryAlert)
        {
            if (deleteLibraryAlert != null)
            {
                deleteLibraryAlert.Message = TextResources.AdminDeleteLibraryAlertConfirmationMessage;
            }
            return PartialView(PartialViewPath.AdministratorDeleteLibraryAlert, deleteLibraryAlert);
        }

        /// <summary>
        /// Gets the library alert information.
        /// </summary>
        /// <param name="alertViewModel">The alert view model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetLibraryAlertInformation(LibraryAlertViewModel alertViewModel)
        {
            ActionResult alertInfoActionResult = null;
            if (alertViewModel?.Id != null)
            {
                ModelState.Clear();
                var alertInfo = LibraryAlertManagerService.GetLibraryAlertInformation(SessionManager.UserId ?? 0, alertViewModel.Id.Value);
                if (alertInfo != null)
                {
                    var isNoAccess = string.Equals(alertInfo.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase);
                    if (isNoAccess)
                    {
                        alertInfoActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                    }
                    else
                    {
                        alertViewModel.Name = alertInfo.Name;
                        alertViewModel.Remarks = alertInfo.Remarks;
                        if (alertInfo.IsEmail.HasValue)
                        {
                            alertViewModel.IsEmail = alertInfo.IsEmail.Value;
                        }
                        alertViewModel.Day = alertInfo.Day;
                        alertViewModel.Frequency = alertInfo.Frequency;
                        if (alertViewModel.IsEdit.HasValue && alertViewModel.IsEdit.Value)
                        {
                            alertViewModel.IsEdit = true;
                        }
                        ViewBag.Frequency = GetFrequencyList();
                        ViewBag.Days = GetDayList();
                        ViewBag.RemarksTip = GetRemarksTip();
                        alertViewModel.IsAdvanceMode = true;
                        alertInfoActionResult = PartialView(PartialViewPath.AdministratorSaveLibraryAlert, alertViewModel);
                    }
                }
                else
                {
                    alertInfoActionResult = PartialView(PartialViewPath.AdministratorSaveLibraryAlert, alertViewModel);
                }

            }
            return alertInfoActionResult;
        }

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
            if (data == null) return alertInfo;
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

        #endregion

        #region Methods

        /// <summary>
        /// Gets the frequency text.
        /// </summary>
        /// <param name="alertPreview">The alert preview.</param>
        /// <returns>
        /// Returns String of frequency text
        /// </returns>
        private static string GetFrequencyText(AlertPreviewResponse alertPreview)
        {
            string frequency = string.Empty;
            if (!alertPreview.IsSendAlertEmail)
            {
                frequency = TextResources.AlertPreviewInapplicable;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(alertPreview.Frequency)) return frequency;
                frequency = alertPreview.Frequency.IsEqualWithoutCase(AlertFrequency.Daily) ? TextResources.AlertPreviewDaily : TextResources.AlertPreviewWeekly;
            }
            return frequency;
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
                case ResponseStatus.MaxLimitReached:
                    frontEndActionMessageViewModel = new FrontEndActionMessageViewModel { MessageType = MessageType.Error, Message = TextResources.SaveAlertMaxLimitReached };
                    alertViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    alertViewModel.Response = ResponseStatus.MaxLimitReached;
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
        /// Gets the tip to be displayed for Remarks input field
        /// </summary>
        /// <returns>
        /// Returns the tip to be displayed for Remarks input field
        /// </returns>
        private static string GetRemarksTip()
        {
            return string.Format(CultureInfo.InvariantCulture, TextResources.SaveAlertRemarksTip, LI.Core.Database.Tables.Alert.Remarks.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Gets the frequency list.
        /// </summary>
        /// <returns>
        /// Return list of alert frequency
        /// </returns>
        private static List<SelectListItem> GetFrequencyList()
        {
            var listItems = new List<SelectListItem>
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
            };
            return listItems;
        }

        /// <summary>
        /// Gets the day list.
        /// </summary>
        /// <returns>Return the day list</returns>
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
        /// Gets the text value for library alert sharing .
        /// </summary>
        /// <param name="previewResponse">The preview response.</param>
        /// <returns>
        /// Returns String of library alert sharing text
        /// </returns>
        private static string GetLibraryAlertSharingText(AlertPreviewResponse previewResponse)
        {
            return previewResponse.TotalUserShared > 0 || previewResponse.TotalDepartmentShared > 0
                ? TextResources.SharedOwner + " " + TextResources.Sharing
                : TextResources.NotShared + " " + TextResources.Sharing;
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
                    else if (alertPreview.SharedUsers != null)
                    {
                        var sharedUserList = alertPreview.SharedUsers.Take(10).ToList();
                        sharedUsers = string.Join(", ", sharedUserList) + TextResources.AndMoreUsers;
                    }
                }
                else if (alertPreview.SharedUsers != null)
                {
                    sharedUsers = string.Join(", ", alertPreview.SharedUsers);
                }
            }
            return sharedUsers;
        }

        /// <summary>
        /// Logs the alert preview button click.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        public void LogAlertPreviewButtonClick(int alertId)
        {
            var logRequest = new AppUsageLogRequest
            {
                UserId = SessionManager.UserId ?? 0,
                CompanyId = SessionManager.CompanyId ?? 0,
                EventId = EventType.AlertPreviewButtonClick,
                LanguageCode = UiCultureCode,
                Remarks = "[Alert Id]: " + alertId.ToString(CultureInfo.InvariantCulture)
            };
            LoggingService.LogAppUsageEvent(logRequest);
        }

        #endregion
    }
}