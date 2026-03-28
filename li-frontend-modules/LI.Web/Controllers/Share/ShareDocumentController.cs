using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Core.Search;
using LI.Core.Security;
using LI.Core.Text;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.Search;
using LI.ServiceProxy.Dossier;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.Mail;
using LI.ServiceProxy.User;
using LI.Web.Core.Attributes;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.Extension;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.Model;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using EmailTemplate = LI.Model.BusinessModel.General.EmailTemplate;

namespace LI.Web.Controllers.Share
{
    /// <summary>
    /// Share document controller class
    /// </summary>
    /// <seealso cref="Controller" />
    public class ShareDocumentController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingServiceProxy;

        /// <summary>
        /// The note service proxy
        /// </summary>
        private INoteServiceProxy _noteServiceProxy;

        /// <summary>
        /// The user management service proxy
        /// </summary>
        private IUserManagementServiceProxy _userManagementService;

        /// <summary>
        /// The result sender service proxy
        /// </summary>
        private IResultSenderServiceProxy _resultSenderServiceProxy;

        /// <summary>
        /// The dossier management service
        /// </summary>
        private IDossierManagementServiceProxy _dossierManagementService;

        #endregion

        #region Properties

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

        /// <summary>
        /// Gets or sets the note service.
        /// </summary>
        /// <value>
        /// The note service.
        /// </value>
        public INoteServiceProxy NoteService
        {
            get { return _noteServiceProxy ?? (_noteServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<INoteServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _noteServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the user management service.
        /// </summary>
        /// <value>
        /// The user management service.
        /// </value>
        public IUserManagementServiceProxy UserManagementService
        {
            get
            {
                return _userManagementService ?? (_userManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userManagementService = value; }
        }


        /// <summary>
        /// Gets or sets the result sender service.
        /// </summary>
        /// <value>
        /// The result sender service.
        /// </value>
        public IResultSenderServiceProxy ResultSenderService
        {
            get { return _resultSenderServiceProxy ?? (_resultSenderServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IResultSenderServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _resultSenderServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the dossier management service.
        /// </summary>
        /// <value>
        /// The dossier management service.
        /// </value>
        public IDossierManagementServiceProxy DossierManagementService
        {
            get
            {
                return _dossierManagementService ?? (_dossierManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IDossierManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _dossierManagementService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Share document via social media.
        /// </summary>
        /// <param name="socialMediaShareRequest">The social media share request.</param>
        /// <returns>Return Social media post url and status as a json object</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SocialMediaShare(SocialMediaShareRequest socialMediaShareRequest)
        {
            var title = socialMediaShareRequest.Title;
            var permalinkUrl = socialMediaShareRequest.Url;
            var postUrl = string.Empty;
            int textMaxLen = 100;
            var increaseCharMaxLengthBy = ConfigurationParameter.IncreaseCharMaxLengthBy;

            if (!string.IsNullOrWhiteSpace(socialMediaShareRequest.ShareType))
            {
                if (socialMediaShareRequest.ShareType.IsEqualWithoutCase(CommonConstants.Twitter))
                {
                    postUrl = AppSettingManager.SocialTwitterPostUrl;
                    textMaxLen = ConfigurationParameter.SocialTwitterTextMaxLength;
                }
                if (socialMediaShareRequest.ShareType.IsEqualWithoutCase(CommonConstants.LinkedIn))
                {
                    postUrl = AppSettingManager.SocialLinkedInPostUrl;
                    textMaxLen = ConfigurationParameter.SocialLinkedInTextMaxLength;
                }
                if (socialMediaShareRequest.ShareType.IsEqualWithoutCase(CommonConstants.Facebook))
                {
                    postUrl = AppSettingManager.SocialFacebookPostUrl;
                    textMaxLen = ConfigurationParameter.SocialFacebookTextMaxLength;
                }
            }

            if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(permalinkUrl))
            {
                StringHelper.CheckMaxLengthAndApplyFormatText(title, textMaxLen, false, Convert.ToInt32(increaseCharMaxLengthBy, CultureInfo.InvariantCulture));
                postUrl = Regex.Replace(postUrl, GeneralPlaceholderKey.SocialPlaceholderUrl, HttpUtility.UrlEncode(permalinkUrl), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                postUrl = Regex.Replace(postUrl, GeneralPlaceholderKey.SocialPlaceholderText, HttpUtility.UrlEncode(title), RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                LogUsageForDocumentShareViaSocialMedia(socialMediaShareRequest);
                return Json(LightBoxResult.GetResult(true, false, false, postUrl), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return Json(ResponseStatus.Invalid, ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Shares the search result.
        /// </summary>
        /// <param name="shareSearchResultRequest">The share search result request.</param>
        /// <returns>Returns Partial View for the Share Search Result</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult ShareSearchResult(ShareSearchResultRequest shareSearchResultRequest)
        {
            if (!string.IsNullOrWhiteSpace(shareSearchResultRequest.SelectedDocId) && !shareSearchResultRequest.SelectedDocId.IsEqualWithoutCase("0") && !DataValidator.IsValid(shareSearchResultRequest.SelectedDocId.ToString(CultureInfo.InvariantCulture), shareSearchResultRequest.Hash))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            var shareSocialMediaRequestViewModel = new ShareSocialMediaViewModel();
            var shareSearchResultsModel = new ShareSearchResultViewModel
            {
                // Here dossierId use for the export to pdf 
                SelectedDocId = shareSearchResultRequest.SelectedDocId,
                Hash = shareSearchResultRequest.Hash,
                DossierType = shareSearchResultRequest.DossierType,
                ShareOrExportType = shareSearchResultRequest.ShareOrExportType,
                IsExportSubDossierCall = shareSearchResultRequest.IsExportSubDossierCall,
                SubDossierId = shareSearchResultRequest.SubDossierId
            };
            if (shareSearchResultRequest.ShareSocialMediaViewModel != null)
            {
                var countDocumentIds = shareSearchResultRequest.ShareSocialMediaViewModel.Count;
                if (countDocumentIds != 0)
                {
                    shareSearchResultsModel.IsViewSocialMedia = countDocumentIds == 1;
                }
                foreach (var ids in shareSearchResultRequest.ShareSocialMediaViewModel)
                {
                    // share social media for the Contain Set //
                    if (countDocumentIds == 1)
                    {
                        shareSocialMediaRequestViewModel.DocumentId = ids.DocumentId;
                        shareSocialMediaRequestViewModel.Title = ids.Title;
                        shareSocialMediaRequestViewModel.Subtitle = ids.Subtitle;
                        shareSocialMediaRequestViewModel.IsPendingNote = ids.IsPendingNote;
                        shareSocialMediaRequestViewModel.Url = WebsiteUrlManager.WebsiteBaseAddress + ids.Url;
                        if (!string.IsNullOrWhiteSpace(ids.DocumentType) && (string.Equals(ids.DocumentType, ResultDocumentType.DossierNote, StringComparison.OrdinalIgnoreCase) || string.Equals(ids.DocumentType, DossierDocumentType.Note, StringComparison.OrdinalIgnoreCase)))
                        {
                            shareSocialMediaRequestViewModel.Url = NoteService.GetDossierNotePermalinkByNoteId(Convert.ToInt32(ids.DocumentId, CultureInfo.InvariantCulture));
                        }
                    }
                    else
                    {
                        shareSocialMediaRequestViewModel.Title = ids.Title;
                        shareSocialMediaRequestViewModel.Subtitle = ids.Subtitle;
                        break;
                    }
                }
                shareSearchResultsModel.ShareSocialMediaRequestViewModel = shareSocialMediaRequestViewModel;
                if (string.Equals(DocumentExportType.ShareFromSocialMedia, shareSearchResultsModel.ShareOrExportType))
                {
                    shareSearchResultsModel.EmailGreeting = TextResources.SearchResultsShareResultGreetings;
                    shareSearchResultsModel.EmailSignature = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", TextResources.SearchResultsShareResultSignature, "\n", SessionManager.UserFullName);
                }
            }
            shareSearchResultsModel.RecentEmailAddresses.AddRange(UserManagementService.GetEmailContacts(SessionManager.UserId ?? 0));
            return PartialView(PartialViewPath.ShareSearchResults, shareSearchResultsModel);
        }

        /// <summary>
        /// Shares the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Share(ShareResultRequest request)
        {
            if (request != null)
            {
                if (request.DossierId.HasValue && !DataValidator.IsValid(request.DossierId.Value.ToString(CultureInfo.InvariantCulture), request.Hash))
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
                }
                ActionResult shareResultsOutcome;
                request.HasRecentEmailListChecked = request.EmailList.HasItem();
                var regexMail = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
                if (!string.IsNullOrWhiteSpace(request.OtherEmailAddress))
                {
                    var splittedArray = request.OtherEmailAddress.Split(CommonFunction.EmailAddressSeparators, StringSplitOptions.RemoveEmptyEntries);
                    if (splittedArray.Length > 0)
                    {
                        foreach (var email in splittedArray)
                        {
                            if (!regexMail.IsMatch(email))
                            {
                                return Json(LightBoxResult.GetResult(false, false, false, TextResources.SearchResultsEmailSearchResultsEmailIsValidation), ContentType.ApplicationJson, Encoding.UTF8);
                            }
                            request.EmailList.Add(email);
                        }
                    }
                }
                if (request.EmailList.Count > 0 || request.IsSendCopyToYourself)
                {
                    if (request.IsShareEmail)
                    {
                        request.CompanyThemePath = WebsiteUrlManager.GetThemeImagePath();
                        shareResultsOutcome = SendEmailSearchResult(request);
                    }
                    else
                    {
                        shareResultsOutcome = ExportDossier(request);
                    }
                }
                else
                {
                    shareResultsOutcome = Json(LightBoxResult.GetResult(false, false, false, TextResources.SearchResultsEmailSearchResultsEmailNotBlank), ContentType.ApplicationJson, Encoding.UTF8);
                }
                return shareResultsOutcome;
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Deletes the recent email address.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteRecentEmailAddress(string email)
        {
            if (!string.IsNullOrWhiteSpace(email))
            {
                var status = UserManagementService.DeleteRecentEmailAddress(SessionManager.UserId ?? 0, email);
                return !string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                    ? Json(LightBoxResult.GetResult(false, false, false), ContentType.ApplicationJson, Encoding.UTF8)
                    : (ActionResult)Json(LightBoxResult.GetResult(true, false, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Logs the usage for document share via social media.
        /// </summary>
        private void LogUsageForDocumentShareViaSocialMedia(SocialMediaShareRequest socialMediaShareRequest)
        {
            string changesMade = string.Empty;
            int eventId = 0;
            if (!string.IsNullOrWhiteSpace(socialMediaShareRequest.ShareType))
            {
                if (socialMediaShareRequest.ShareType.IsEqualWithoutCase(CommonConstants.Twitter))
                {
                    eventId = EventType.DocumentShareViaTwitter;
                    changesMade = string.Concat(CommonConstants.DocumentSharedVia, CommonConstants.Twitter);
                }
                else if (socialMediaShareRequest.ShareType.IsEqualWithoutCase(CommonConstants.LinkedIn))
                {
                    eventId = EventType.DocumentShareViaLinkedIn;
                    changesMade = string.Concat(CommonConstants.DocumentSharedVia, CommonConstants.LinkedIn);
                }
                else if (socialMediaShareRequest.ShareType.IsEqualWithoutCase(CommonConstants.Facebook))
                {
                    eventId = EventType.DocumentShareViaFacebook;
                    changesMade = string.Concat(CommonConstants.DocumentSharedVia, CommonConstants.Facebook);
                }
                var logRequest = new AppUsageLogRequest
                {
                    EventId = eventId,
                    ChangesMade = changesMade,
                    DocumentId = socialMediaShareRequest.DocumentId,
                    Remarks = socialMediaShareRequest.IsPendingNote.HasValue && socialMediaShareRequest.IsPendingNote.Value ? DocumentShareChangeLog.Uuid + NoteService.GetUuidForPendingNote(Convert.ToInt32(socialMediaShareRequest.DocumentId, CultureInfo.InvariantCulture)) : null,
                    LanguageCode = CultureManager.GetCurrentUiCultureCode()
                };
                SetUserDataForAppUsageLogRequest(logRequest);
                LoggingService.LogAppUsageEvent(logRequest);
            }
        }

        /// <summary>
        /// Sets the user data for application usage log request.
        /// </summary>
        /// <param name="logRequest">The log request.</param>
        private static void SetUserDataForAppUsageLogRequest(AppUsageLogRequest logRequest)
        {
            logRequest.UserId = SessionManager.UserId ?? 0;
            logRequest.CompanyId = SessionManager.CompanyId ?? 0;
            logRequest.Department = SessionManager.UserDepartment;
            logRequest.FunctionArea = SessionManager.UserFunctionArea;
            logRequest.IsUserDataSet = true;
        }

        /// <summary>
        /// Sends the email of search result.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns action result of sending email.
        /// </returns>
        private ActionResult SendEmailSearchResult(ShareResultRequest request)
        {
            ActionResult searchRequestActionResult = null;
            var emailSearchRequest = new EmailSearchResultRequest
            {
                DossierId = request.EmailRequest.DossierId,
                IsEmailToOwner = request.IsSendCopyToYourself,
                SearchType = SearchHelper.GetValidSearchType(request.EmailRequest.SearchType),
                EmailSubject = request.EmailSubject,
                EmailTemplateData = new EmailTemplate
                {
                    GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                },
                CompanyThemePath = request.CompanyThemePath,
                UserId = SessionManager.UserId ?? 0,
                Department = SessionManager.UserDepartment,
                FunctionArea = SessionManager.UserFunctionArea,
                HasRecentEmailListChecked = request.HasRecentEmailListChecked,
                HasOtherEmailAddress = !string.IsNullOrWhiteSpace(request.OtherEmailAddress),
                EmailGreeting = request.EmailGreeting,
                EmailSignature = request.EmailSignature,
                Identity = !string.IsNullOrWhiteSpace(SessionManager.UserEmailAddress) ? SessionManager.UserEmailAddress : UserManagementService.GetAlternativeUserId(SessionManager.UserId ?? 0)
            };
            emailSearchRequest.SelectedDocuments.AddRange(request.EmailRequest.SelectedDocuments);
            emailSearchRequest.Recipients.AddRange(request.EmailList.Distinct().ToList());
            var status = ResultSenderService.Send(emailSearchRequest);
            if (status.Equals(ResponseStatus.Success, StringComparison.Ordinal))
            {
                searchRequestActionResult = Json(LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (status.Equals(ResponseStatus.DocumentNotFound, StringComparison.Ordinal))
            {
                searchRequestActionResult = Json(LightBoxResult.GetResult(false, false, false, TextResources.ExportDossierToPdfNoDocumentFoundOrNoAccessMessage), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
            {
                searchRequestActionResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
            return searchRequestActionResult;
        }

        /// <summary>
        /// Exports the dossier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return action result
        /// </returns>
        private ActionResult ExportDossier(ShareResultRequest request)
        {
            ActionResult exportDossierActionResult = null;
            var dossierPdfExportRequest = new DossierPdfExportRequest
            {
                UserId = SessionManager.UserId ?? 0,
                DossierId = request.DossierId ?? 0,
                SubDossierId = request.SubDossierId ?? 0,
                EmailTemplateData = new EmailTemplate
                {
                    GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                },
                ExportType = request.ShareOrExportType,
                ExtraText = request.EmailText,
                IsExportSubDossierCall = request.IsExportSubDossierCall,
                IsEmailToOwner = Convert.ToBoolean(request.IsSendCopyToYourself, CultureInfo.InvariantCulture),
                Topic = request.EmailSubject
            };
            dossierPdfExportRequest.Recipients.AddRange(request.EmailList);
            var status = DossierManagementService.ExportDossier(dossierPdfExportRequest);
            if (!string.IsNullOrWhiteSpace(status) && status.Equals(ResponseStatus.Success, StringComparison.Ordinal))
            {
                exportDossierActionResult = Json(LightBoxResult.GetResult(true, false, true), ContentType.ApplicationJson, Encoding.UTF8);
            }
            else if (!string.IsNullOrWhiteSpace(status) && (status.Equals(ResponseStatus.DocumentNotFound, StringComparison.Ordinal) || status.Equals(ResponseStatus.NoAccess, StringComparison.Ordinal)))
            {
                var message = status.Equals(ResponseStatus.DocumentNotFound, StringComparison.Ordinal) ? TextResources.ExportDossierToPdfNoDocumentFoundOrNoAccessMessage : TextResources.NoAccess;
                exportDossierActionResult = Json(LightBoxResult.GetResult(false, false, false, message), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return exportDossierActionResult;
        }

        #endregion
    }
}