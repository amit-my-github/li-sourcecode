using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.User;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Model.BusinessModel.Language;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Language;
using LI.ServiceProxy.User;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.Extension;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Core.Results;
using LI.Web.ViewModel;
using LI.Web.ViewModel.User;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Mvc;

namespace LI.Web.Controllers.User
{
    /// <summary>
    /// User Profile Controller Class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class UserProfileController : BaseController
    {
        #region Member variables

        /// <summary>
        ///The user setting service proxy
        /// </summary>
        private IUserSettingServiceProxy _userSettingService;

        /// <summary>
        /// The web content service proxy
        /// </summary>
        private IWebContentServiceProxy _webContentService;

        /// <summary>
        /// The _user management service
        /// </summary>
        private IUserManagementServiceProxy _userManagementService;

        /// <summary>
        /// The api secret key registration handler service proxy
        /// </summary>
        private IApiSecretKeyRegistrationHandlerServiceProxy _apiSecretKeyRegistrationHandlerServiceProxy;

        /// <summary>
        /// The user preferences service
        /// </summary>
        private IUserPreferencesServiceProxy _userPreferencesService;

        /// <summary>
        /// The language management service
        /// </summary>
        private ILanguageServiceProxy _languageService;

        /// <summary>
        /// The valid wetten document open preference
        /// </summary>
        private static readonly string[] ValidLawDocumentOpenPreference = new[] { DocumentOpenPreferenceType.LegalIntelligence, DocumentOpenPreferenceType.InView, DocumentOpenPreferenceType.Source };

        /// <summary>
        /// The valid jurisprudence document open preference
        /// </summary>
        private static readonly string[] ValidJurisprudenceDocumentOpenPreference = new[] { DocumentOpenPreferenceType.LegalIntelligence, DocumentOpenPreferenceType.Source };

        #endregion

        #region Properties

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
        /// Gets or sets the web content service.
        /// </summary>
        /// <value>
        /// The web content service.
        /// </value>
        public IWebContentServiceProxy WebContentService
        {
            get
            {
                return _webContentService ?? (_webContentService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWebContentServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _webContentService = value; }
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
        /// Gets or sets the API secret key registration handler service proxy.
        /// </summary>
        /// <value>
        /// The API secret key registration handler service proxy.
        /// </value>
        public IApiSecretKeyRegistrationHandlerServiceProxy ApiSecretKeyRegistrationHandlerServiceProxy
        {
            get
            {
                return _apiSecretKeyRegistrationHandlerServiceProxy ?? (_apiSecretKeyRegistrationHandlerServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IApiSecretKeyRegistrationHandlerServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _apiSecretKeyRegistrationHandlerServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the language service.
        /// </summary>
        /// <value>
        /// The language service.
        /// </value>
        public ILanguageServiceProxy LanguageService
        {
            get
            {
                return _languageService ?? (_languageService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILanguageServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _languageService = value; }
        }

        /// <summary>
        /// Gets or sets the user preferences service.
        /// </summary>
        /// <value>
        /// The user preferences service.
        /// </value>
        public IUserPreferencesServiceProxy UserPreferencesService
        {
            get
            {
                return _userPreferencesService ?? (_userPreferencesService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserPreferencesServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userPreferencesService = value; }
        }

        #endregion

        #region Method

        /// <summary>
        /// Indexes the specified showMsg.
        /// </summary>
        /// <param name="showMsg">The showMsg.</param>
        /// <param name="openGenerateApiKeyLightBox">The open generate API key light box.</param>
        /// <returns>
        /// User profile view
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Msg")]
        public ActionResult Index(string showMsg, bool? openGenerateApiKeyLightBox)
        {
            var userProfileViewModel = new UserProfileViewModel();
            var userProfileResponse = UserSettingService.GetUserProfile(SessionManager.UserId ?? 0);
            if (userProfileResponse != null)
            {
                userProfileViewModel.FullName = userProfileResponse.FullName;
                userProfileViewModel.PhoneNo = userProfileResponse.Telephone;
                userProfileViewModel.CompanyName = userProfileResponse.CompanyName;
                userProfileViewModel.CompanyType = userProfileResponse.CompanyType;
                userProfileViewModel.AffiliationType = userProfileResponse.AffiliationType;
                userProfileViewModel.Email = userProfileResponse.Email;
                userProfileViewModel.UniversityEmployeeType = userProfileResponse.UniversityEmployeeType;
                userProfileViewModel.NotifyInternalNews = userProfileResponse.NotifyInternalNews;
                userProfileViewModel.DisplayKnowhowOnPhp = userProfileResponse.DisplayKnowhowOnPhp;
            }
            if (!string.IsNullOrWhiteSpace(showMsg) && string.Equals(showMsg, "Yes", StringComparison.OrdinalIgnoreCase))
            {
                userProfileViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.UserProfileEmailNotFound, MessageType = MessageType.Warning };
            }
            GetUserPreferences(userProfileResponse, userProfileViewModel);
            userProfileViewModel.IsOpenGenerateApiLightBox = openGenerateApiKeyLightBox.HasValue && openGenerateApiKeyLightBox.Value;
            userProfileViewModel.Languages.AddRange(GetLanguageList());
            SetViewBagDropDownListValue();
            return View(userProfileViewModel);
        }

        /// <summary>
        /// Submit event for user profile index page
        /// </summary>
        /// <param name="userProfileViewModel">The user profile view model.</param>
        /// <returns>User Profile View with respected action message </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(UserProfileViewModel userProfileViewModel)
        {
            userProfileViewModel.IsOpenGenerateApiLightBox = false;
            if (ModelState.IsValid && IsValid(userProfileViewModel))
            {
                var userProfileRequest = new UpdateUserProfileRequest();
                FillUserProfileRequestModel(userProfileRequest, userProfileViewModel);
                var userProfileResponse = UserSettingService.UpdateUserProfile(userProfileRequest);
                if (!string.IsNullOrWhiteSpace(userProfileRequest.Email) && userProfileResponse.Status.IsEqualWithoutCase(ResponseStatus.Change))
                {
                    SessionManager.UserEmailAddress = userProfileViewModel.Email;
                }
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel();
                if (userProfileResponse.Status.IsEqualWithoutCase(ResponseStatus.Success) || userProfileResponse.Status.IsEqualWithoutCase(ResponseStatus.Change))
                {
                    SessionManager.UserFullName = userProfileViewModel.FullName;
                    SessionManager.IsShowResultNumber = userProfileViewModel.IsShowResultNumber;
                    SessionManager.SortingPreference = FillSortDropDown().Exists(x => x.Value == userProfileViewModel.SortResultsBy) ? userProfileViewModel.SortResultsBy : null;
                    CultureManager.SetCurrentUiCultureCode(userProfileViewModel.DefaultLanguage);
                    userProfileViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    userProfileViewModel.FrontEndActionMessageViewModel.MessageType = MessageType.Success;
                    userProfileViewModel.FrontEndActionMessageViewModel.Message = userProfileResponse.Status.IsEqualWithoutCase(ResponseStatus.Change) ? TextResources.UserProfileEmailChangedMessage : TextResources.UserProfileModifiedData;
                }
                else if (userProfileResponse.Status.IsEqualWithoutCase(ResponseStatus.EmailAlreadyExist))
                {
                    userProfileViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    userProfileViewModel.FrontEndActionMessageViewModel.Message = TextResources.EmailAlreadyExistMain;
                    userProfileViewModel.FrontEndActionMessageViewModel.MessageType = MessageType.Error;
                }
                else if (userProfileResponse.Status.IsEqualWithoutCase(ResponseStatus.SsoEmailDomainInvalid))
                {
                    userProfileViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                    userProfileViewModel.FrontEndActionMessageViewModel.Message = TextResources.SsoEmailDomainInvalidErrorMain;
                    userProfileViewModel.FrontEndActionMessageViewModel.MessageType = MessageType.Error;
                }
            }
            SetViewBagDropDownListValue();
            userProfileViewModel.Languages.AddRange(GetLanguageList());
            var userProfileData = UserSettingService.GetUserProfile(SessionManager.UserId ?? 0);
            if (userProfileData != null)
            {
                userProfileViewModel.CompanyType = userProfileData.CompanyType;
                userProfileViewModel.AffiliationType = userProfileData.AffiliationType;
                userProfileViewModel.UniversityEmployeeType = userProfileData.UniversityEmployeeType;
            }
            SetMoveToAlumniOption(userProfileViewModel);
            return View(userProfileViewModel);
        }

        /// <summary>
        /// Renders the User Password Page
        /// </summary>
        /// <returns>User Password View</returns>
        public ActionResult UserPassword()
        {
            var userPasswordViewModel = new UserPasswordViewModel();
            return PartialView(PartialViewPath.UserPassword, userPasswordViewModel);
        }

        /// <summary>
        /// Submit event for user password page.
        /// </summary>
        /// <param name="userPasswordViewModel">The user password view model.</param>
        /// <returns>User Password View</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UserPassword(UserPasswordViewModel userPasswordViewModel)
        {
            if (ModelState.IsValid)
            {
                var email = SessionManager.UserEmailAddress;
                if (!string.IsNullOrWhiteSpace(email))
                {
                    email = email.Substring(0, email.IndexOf("@", StringComparison.Ordinal));
                    if (string.Equals(email, userPasswordViewModel.NewPassword, StringComparison.OrdinalIgnoreCase))
                    {
                        ModelState.AddModelError(ModelStateErrorKey.PasswordLikeEmailMain, TextResources.PasswordLikeEmailMain);
                        ModelState.SetModelValue("NewPassword", new ValueProviderResult(string.Empty, string.Empty, CultureInfo.InvariantCulture));
                        return PartialView(PartialViewPath.UserPassword, userPasswordViewModel);
                    }
                }
                var changePasswordData = new ChangePasswordRequest
                {
                    UserId = SessionManager.UserId ?? 0,
                    Password = userPasswordViewModel.OldPassword,
                    NewPassword = userPasswordViewModel.NewPassword,
                    CompId = SessionManager.CompanyId ?? 0,
                    Department = SessionManager.UserDepartment,
                    FunctionArea = SessionManager.UserFunctionArea
                };
                var status = UserSettingService.ChangePassword(changePasswordData);
                if (status.Equals(ResponseStatus.OldPasswordNotMatch))
                {
                    ModelState.AddModelError(ModelStateErrorKey.CurrentPasswordNotCorrect, TextResources.UserPasswordCurrentPasswordNotCorrect);
                    ModelState.SetModelValue("NewPassword", new ValueProviderResult(string.Empty, string.Empty, CultureInfo.InvariantCulture));
                }
                else if (status.Equals(ResponseStatus.Success))
                {
                    var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                    {
                        MessageType = MessageType.Success,
                        Message = TextResources.UserPasswordPasswordChangedSuccessfully
                    };
                    userPasswordViewModel.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                }
            }
            return PartialView(PartialViewPath.UserPassword, userPasswordViewModel);

        }

        /// <summary>
        /// Open email verification page.
        /// </summary>
        /// <param name="isLoadFromRegisterAsTeacher">if set to <c>true</c> if is load from register as teacher.</param>
        /// <returns>
        /// Email verification partial view
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadEmailVerification(bool isLoadFromRegisterAsTeacher)
        {
            var content = WebContentService.GetWebContentByKey(ContentKey.EmailVerificationInformation);
            if (isLoadFromRegisterAsTeacher)
            {
                ViewData.Add(GeneralViewDataKeyName.EmailConfirmationContent, string.Format(CultureInfo.InvariantCulture, "{0}<br/><br/>{1}", TextResources.UserDetailRegisterAsTeacherEmailVerificationMessage, content));
            }
            else
            {
                ViewData.Add(GeneralViewDataKeyName.EmailConfirmationContent, content);
            }
            var userEmailVerificationViewModel = new UserEmailVerificationViewModel { Email = SessionManager.UserEmailAddress ?? string.Empty };
            return PartialView(PartialViewPath.EmailVerification, userEmailVerificationViewModel);
        }

        /// <summary>
        /// Emails the verification.
        /// </summary>
        /// <param name="userEmailVerificationViewModel">The user email verification view model.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EmailVerification(UserEmailVerificationViewModel userEmailVerificationViewModel)
        {
            if (ModelState.IsValid)
            {
                var status = SaveEmail(userEmailVerificationViewModel);

                if (string.Equals(status, ResponseStatus.Success))
                {
                    SessionManager.UserEmailAddress = userEmailVerificationViewModel.Email;
                }
                else if (string.Equals(status, ResponseStatus.EmailAlreadyExist))
                {
                    userEmailVerificationViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.EmailAlreadyExistMain, MessageType = MessageType.Error };
                    return Json(LightBoxResult.GetResult(false, false, false, userEmailVerificationViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                }
                else if (string.Equals(status, ResponseStatus.SsoEmailDomainInvalid))
                {
                    userEmailVerificationViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.SsoEmailDomainInvalidErrorMain, MessageType = MessageType.Error };
                    return Json(LightBoxResult.GetResult(false, false, false, userEmailVerificationViewModel), ContentType.ApplicationJson, Encoding.UTF8);
                }
                return Json(LightBoxResult.GetResult(true, true, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// The password generation view for SSO user.
        /// </summary>
        /// <returns>
        /// Returns partial view to generate password, for SSO user
        /// </returns>
        public ActionResult SsoUserPasswordGeneration()
        {
            var ssoUserGeneratePasswordViewModel = new SsoUserGeneratePasswordViewModel { Email = SessionManager.UserEmailAddress };
            return PartialView(PartialViewPath.SsoUserPasswordGeneration, ssoUserGeneratePasswordViewModel);
        }

        /// <summary>
        /// Adds/Generates the (SSO) user password.
        /// </summary>
        /// <param name="ssoUserGeneratePasswordViewModel">The SSO user generate password view model.</param>
        /// <returns>
        /// Returns SSO user password generation result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddSsoUserPassword(SsoUserGeneratePasswordViewModel ssoUserGeneratePasswordViewModel)
        {
            if (ModelState.IsValid)
            {
                UserManagementService.SsoUserPasswordGeneration(SessionManager.UserId ?? 0, ssoUserGeneratePasswordViewModel.NewPassword);
                SessionManager.IsSsoPasswordGenerated = true;
                return Json(LightBoxResult.GetResult(true, true, false), ContentType.ApplicationJson, Encoding.UTF8);
            }
            return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
        }

        /// <summary>
        /// Loads the API secret key.
        /// </summary>
        /// <param name="userDetailViewModel">The user detail view model.</param>
        /// <returns>Return api secret key partial view.</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadApiSecretKey(UserDetailViewModel userDetailViewModel)
        {
            var userActionViewModel = new UserActionViewModel();
            if (userDetailViewModel != null)
            {
                userActionViewModel.DisplayText = userDetailViewModel.FullName;
                userActionViewModel.IsLoadFromUserEdit = false;
            }
            return PartialView(PartialViewPath.AdministratorApiSecretKey, userActionViewModel);
        }

        /// <summary>
        /// Generates API key
        /// </summary>
        /// <returns>
        /// Returns the generated API secret key
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult GenerateApiKey()
        {
            var userId = SessionManager.UserId ?? 0;
            var apiKeyRequest = new ApiKeyRequest { UserId = userId, LoggedInUserId = userId };
            var response = ApiSecretKeyRegistrationHandlerServiceProxy.GenerateApiKey(apiKeyRequest);
            return Json(string.Equals(response.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase) ? LightBoxResult.GetResult(false, false, false, response) : LightBoxResult.GetResult(true, false, false, response.ApiKey), ContentType.ApplicationJson, Encoding.UTF8);
        }

        /// <summary>
        /// Loads the register as teacher.
        /// </summary>
        /// <param name="userDetailViewModel">The user detail view model.</param>
        /// <returns>
        /// Returns register as teacher partial view.
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult LoadRegisterAsTeacher(UserDetailViewModel userDetailViewModel)
        {
            var registerAsTeacherViewModel = new RegisterAsTeacherViewModel
            {
                FullName = userDetailViewModel.FullName,
                CompanyName = userDetailViewModel.CompanyName,
                PhoneNo = userDetailViewModel.Telephone,
                Fields = new List<string>(),
                Disciplines = new List<SelectListItem> { new SelectListItem { Text = TextResources.UserDetailRegisterAsTeacherSelectDisciplineMessage, Value = string.Empty } },
                ProfessionalRoles = new List<string>()
            };
            var disciplines = UserManagementService.GetUserDisciplines();
            if (disciplines != null && disciplines.Count > 0)
            {
                registerAsTeacherViewModel.Disciplines.AddRange(disciplines.Select(x => new SelectListItem { Text = x.Discipline, Value = x.Id.ToString(CultureInfo.InvariantCulture) }).ToList());
            }
            return PartialView(PartialViewPath.RegisterAsTeacher, registerAsTeacherViewModel);
        }

        /// <summary>
        /// Registers as teacher.
        /// </summary>
        /// <param name="registerAsTeacherViewModel">The register as teacher view model.</param>
        /// <returns>
        /// Returns Json result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult RegisterAsTeacher(RegisterAsTeacherViewModel registerAsTeacherViewModel)
        {
            ActionResult result;
            if (ModelState.IsValid && registerAsTeacherViewModel != null)
            {
                if (!registerAsTeacherViewModel.IsAgreed)
                {
                    if (registerAsTeacherViewModel.Fields == null)
                    {
                        registerAsTeacherViewModel.Fields = new List<string>();
                    }
                    if (registerAsTeacherViewModel.ProfessionalRoles == null)
                    {
                        registerAsTeacherViewModel.ProfessionalRoles = new List<string>();
                    }
                    var disciplines = UserManagementService.GetUserDisciplines();
                    if (disciplines != null && disciplines.Count > 0)
                    {
                        registerAsTeacherViewModel.Disciplines = new List<SelectListItem> { new SelectListItem { Text = TextResources.UserDetailRegisterAsTeacherSelectDisciplineMessage, Value = string.Empty } };
                        registerAsTeacherViewModel.Disciplines.AddRange(disciplines.Select(x => new SelectListItem { Text = x.Discipline, Value = x.Id.ToString(CultureInfo.InvariantCulture) }).ToList());
                    }
                    registerAsTeacherViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel() { MessageType = MessageType.Warning, Message = TextResources.UserDetailRegisterAsTeacherCheckboxWarningMessage };
                    result = PartialView(PartialViewPath.RegisterAsTeacher, registerAsTeacherViewModel);
                }
                else
                {
                    var request = Mapper.Map<RegisterAsTeacherViewModel, RegisterAsTeacherRequest>(registerAsTeacherViewModel);
                    request.UserId = SessionManager.UserId ?? 0;
                    var status = UserManagementService.RegisterAsTeacher(request);
                    result = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                        ? Json(LightBoxResult.GetResult(true, true, true), ContentType.ApplicationJson, Encoding.UTF8)
                        : Json(LightBoxResult.GetResult(false, false, false));
                }
            }
            else
            {
                result = Json(LightBoxResult.GetResult(false, false, false));
            }

            return result;
        }

        /// <summary>
        /// Moves to alumni company light box load action.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        public ActionResult MoveToAlumniCompany()
        {
            var model = new MoveToAlumniCompanyViewModel
            {
                WhenToMove = MoveUserScheduleType.Now
            };
            var status = UserManagementService.GetPendingAlumniCompanyMoveRequestStatus(SessionManager.UserId ?? 0);
            if (string.Equals(status, ResponseStatus.NoDataFound, StringComparison.OrdinalIgnoreCase))
            {
                SetContentForMoveToAlumniCompany(model);
            }
            else
            {
                model.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel() { MessageType = MessageType.Warning, Message = GetMessageForMoveToAlumniCompany(status) };
                model.HideForm = true;
                model.IsCancelRequest = true;
            }
            return PartialView(PartialViewPath.MoveToAlumniCompany, model);
        }

        /// <summary>
        /// Moves to alumni company save action.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MoveToAlumniCompany(MoveToAlumniCompanyViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = SessionManager.UserId ?? 0;
                if (IsValidateMoveToAlumniRequest(model, userId, out DateTime? scheduledOn))
                {
                    var request = new MoveToAlumniCompanyRequest
                    {
                        UserId = userId,
                        EmailAddress = model.EmailAddress.Trim(),
                        WhenToMove = model.WhenToMove,
                        ScheduledOn = scheduledOn,
                        EmailTemplateData = new LI.Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder }
                    };
                    if (!string.IsNullOrWhiteSpace(model.Field1))
                    {
                        request.FieldData.Add(new MoveToAlumniCompanyFieldData { Field = model.Field1, Level = model.Level1 });
                    }
                    if (!string.IsNullOrWhiteSpace(model.Field2))
                    {
                        request.FieldData.Add(new MoveToAlumniCompanyFieldData { Field = model.Field2, Level = model.Level2 });
                    }
                    if (!string.IsNullOrWhiteSpace(model.Field3))
                    {
                        request.FieldData.Add(new MoveToAlumniCompanyFieldData { Field = model.Field3, Level = model.Level3 });
                    }
                    var status = UserManagementService.MoveToAlumniCompany(request);
                    if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        model.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel() { MessageType = MessageType.Success, Message = TextResources.MoveToAlumniCompanySuccessMessage };
                        TempData[GeneralTempDataKeyName.MoveToAlumniCompanySuccess] = true;
                    }
                    else
                    {
                        model.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel() { MessageType = MessageType.Error, Message = TextResources.MoveToAlumniCompanyFailMessage };
                    }
                    model.HideForm = true;
                }
            }
            SetContentForMoveToAlumniCompany(model);
            return PartialView(PartialViewPath.MoveToAlumniCompany, model);
        }

        /// <summary>
        /// Loads the cancel move to alumni company.
        /// </summary>
        /// <returns>
        /// Returns cancel move to alumni company partial view.
        /// </returns>        
        public ActionResult LoadCancelMoveToAlumniCompany()
        {
            var cancelMoveToAlumniCompanyViewModel = new CancelMoveToAlumniCompanyViewModel();
            var status = UserManagementService.GetPendingAlumniCompanyMoveRequestStatus(SessionManager.UserId ?? 0);
            if (string.Equals(status, ResponseStatus.NoDataFound, StringComparison.OrdinalIgnoreCase))
            {
                cancelMoveToAlumniCompanyViewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Warning,
                    Message = TextResources.MoveToAlumniCompanyCancelFailMessage
                };
            }
            return PartialView(PartialViewPath.CancelMoveToAlumniCompany, cancelMoveToAlumniCompanyViewModel);
        }

        /// <summary>
        /// Cancels the move to alumni company.
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelMoveToAlumniCompany()
        {
            var status = UserManagementService.CancelMoveToAlumniCompanyRequest(SessionManager.UserId ?? 0);
            if (status)
            {
                TempData[GeneralTempDataKeyName.CancelMoveToAlumniCompanySuccess] = true;
                return Json(LightBoxResult.GetResult(true, false, true));
            }
            else
            {
                return Json(LightBoxResult.GetResult(false, false, false));
            }
        }

        /// <summary>
        /// Unsubscribes from NPS email
        /// </summary>
        /// <returns>
        /// Returns Action result
        /// </returns>
        public ActionResult NpsUnsubscribe(string code)
        {
            var userId = SessionManager.UserId ?? 0;
            if (!DataValidator.IsValid(userId.ToString(CultureInfo.InvariantCulture), code))
            {
                return Redirect(string.Format(CultureInfo.InvariantCulture, "~/usermenu/logoff/?{0}=F", GeneralQueryStringKey.HomeLogOff));
            }
            var status = UserPreferencesService.SetNpsEmailUnsubscribed(SessionManager.UserId ?? 0);
            if (string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
            {
                TempData[GeneralTempDataKeyName.NpsEmailUnsubscribedSuccess] = true;
                return Redirect("~/personalhome");
            }
            else if (string.Equals(status, ResponseStatus.Failure, StringComparison.OrdinalIgnoreCase))
            {
                TempData[GeneralTempDataKeyName.NpsEmailUnsubscribedFailure] = true;
                return Redirect("~/personalhome");
            }
            else
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, TextResources.InvalidData);
            }
        }

        #endregion

        #region Common Function

        /// <summary>
        /// Fills the user profile request model.
        /// </summary>
        private static void FillUserProfileRequestModel(UpdateUserProfileRequest updateUserProfileRequest, UserProfileViewModel userProfileViewModel)
        {
            updateUserProfileRequest.UserPreferenceRequest = new UserPreferenceRequest();
            if (CommonFunction.IsAlternateUserIdOn && !string.IsNullOrWhiteSpace(userProfileViewModel.Email) && !userProfileViewModel.Email.IsEqualWithoutCase(SessionManager.UserEmailAddress))
            {
                updateUserProfileRequest.Email = userProfileViewModel.Email;
                updateUserProfileRequest.IsEmailUpdated = true;
            }
            updateUserProfileRequest.FullName = userProfileViewModel.FullName;
            updateUserProfileRequest.Telephone = string.IsNullOrWhiteSpace(userProfileViewModel.PhoneNo) ? string.Empty : userProfileViewModel.PhoneNo;
            updateUserProfileRequest.EmailTemplateData = new LI.Model.BusinessModel.General.EmailTemplate();
            if (SessionManager.UserId.HasValue)
            {
                updateUserProfileRequest.UserId = SessionManager.UserId.Value;
                updateUserProfileRequest.UserPreferenceRequest.UserId = SessionManager.UserId.Value;
                updateUserProfileRequest.Url = CommonFunction.EmailVerificationUrl(SessionManager.UserId.Value, userProfileViewModel.Email);
            }
            if (!string.IsNullOrWhiteSpace(userProfileViewModel.SortResultsBy))
            {
                updateUserProfileRequest.UserPreferenceRequest.SortingPreference = FillSortDropDown().Exists(x => x.Value == userProfileViewModel.SortResultsBy) ? userProfileViewModel.SortResultsBy : null;
            }
            updateUserProfileRequest.UserPreferenceRequest.IsSendCombineAlertEmail = userProfileViewModel.IsAlertSummary;
            updateUserProfileRequest.UserPreferenceRequest.IsShowPhpSuggestion = userProfileViewModel.IsShowPhpSuggestion;
            updateUserProfileRequest.UserPreferenceRequest.IsShowThreeColumnsOnPhp = userProfileViewModel.IsShowThreeColumnsOnPhp;
            updateUserProfileRequest.UserPreferenceRequest.IsShowInternalKnowhowWidgetOnPhp = userProfileViewModel.IsShowInternalKnowhowWidgetOnPhp;
            updateUserProfileRequest.UserPreferenceRequest.IsShowSourceWidgetOnPhp = userProfileViewModel.IsShowSourceWidgetOnPhp;
            updateUserProfileRequest.UserPreferenceRequest.IsShowAlertWidgetOnPhp = userProfileViewModel.IsShowAlertWidgetOnPhp;
            updateUserProfileRequest.UserPreferenceRequest.IsShowDossierWidgetOnPhp = userProfileViewModel.IsShowDossierWidgetOnPhp;
            updateUserProfileRequest.UserPreferenceRequest.IsShowLastSearchWidgetOnPhp = userProfileViewModel.IsShowLastSearchWidgetOnPhp;
            updateUserProfileRequest.UserPreferenceRequest.IsShowCustomFilterWidgetOnPhp = userProfileViewModel.IsShowCustomFilterWidgetOnPhp;
            updateUserProfileRequest.UserPreferenceRequest.IsShowRssFeedWidgetOnPhp = userProfileViewModel.IsShowRssFeedWidgetOnPhp;
            updateUserProfileRequest.UserPreferenceRequest.IsShowResultNumber = userProfileViewModel.IsShowResultNumber;
            updateUserProfileRequest.UserPreferenceRequest.IsShowCustomLinkWidgetOnPhp = userProfileViewModel.IsShowCustomLinkWidgetOnPhp;
            updateUserProfileRequest.UserPreferenceRequest.IsSendInternalNewsEmailForNewsCategory = userProfileViewModel.SendInternalNewsEmailForNewsCategory;
            updateUserProfileRequest.UserPreferenceRequest.IsSendInternalNewsEmailForContentCategory = userProfileViewModel.SendInternalNewsEmailForContentCategory;
            updateUserProfileRequest.UserPreferenceRequest.IsSendInternalNewsEmailForWebsiteCategory = userProfileViewModel.SendInternalNewsEmailForWebsiteCategory;
            updateUserProfileRequest.UserPreferenceRequest.IsSendInternalNewsEmailForReleaseCategory = userProfileViewModel.SendInternalNewsEmailForReleaseCategory;
            updateUserProfileRequest.UserPreferenceRequest.DefaultLanguage = userProfileViewModel.DefaultLanguage;
            updateUserProfileRequest.UserPreferenceRequest.IsShowLibraryCatalogWidgetOnPhp = userProfileViewModel.IsShowLibraryCatalogOnPhp && SessionManager.IsAllowAccessToLibraryCatalog.HasValue && SessionManager.IsAllowAccessToLibraryCatalog.Value;
            updateUserProfileRequest.UserPreferenceRequest.IsShowLastVisitedDocumentsOnPhp = userProfileViewModel.IsShowLastVisitedDocumentsOnPhp;
            updateUserProfileRequest.UserPreferenceRequest.WettenDocumentOpenPreference = GetLawDocumentOpenPreference(userProfileViewModel.WettenDocumentOpenPreference);
            updateUserProfileRequest.UserPreferenceRequest.RechtspraakDocumentOpenPreference = GetJurisprudenceDocumentOpenPreference(userProfileViewModel.RechtspraakDocumentOpenPreference);
        }

        /// <summary>
        /// Gets user preferences.
        /// </summary>
        /// <param name="userProfileResponse">The user profile response.</param>
        /// <param name="userProfileViewModel">The user profile view model.</param>
        private void GetUserPreferences(UserProfileResponse userProfileResponse, UserProfileViewModel userProfileViewModel)
        {
            if (userProfileResponse.UserPreferenceResponse != null)
            {
                userProfileViewModel.IsAlertSummary = userProfileResponse.UserPreferenceResponse.SendCombineAlertEmail;
                userProfileViewModel.IsShowPhpSuggestion = userProfileResponse.UserPreferenceResponse.IsShowPhpSuggestion;
                userProfileViewModel.IsShowThreeColumnsOnPhp = userProfileResponse.UserPreferenceResponse.IsShowThreeColumnsOnPhp;
                userProfileViewModel.IsShowInternalKnowhowWidgetOnPhp = userProfileResponse.UserPreferenceResponse.IsShowInternalKnowhowWidgetOnPhp;
                userProfileViewModel.IsShowSourceWidgetOnPhp = userProfileResponse.UserPreferenceResponse.IsShowSourceWidgetOnPhp;
                userProfileViewModel.IsShowAlertWidgetOnPhp = userProfileResponse.UserPreferenceResponse.IsShowAlertWidgetOnPhp;
                userProfileViewModel.IsShowDossierWidgetOnPhp = userProfileResponse.UserPreferenceResponse.IsShowDossierWidgetOnPhp;
                userProfileViewModel.IsShowLastSearchWidgetOnPhp = userProfileResponse.UserPreferenceResponse.IsShowLastSearchWidgetOnPhp;
                userProfileViewModel.IsShowCustomFilterWidgetOnPhp = userProfileResponse.UserPreferenceResponse.IsShowCustomFilterWidgetOnPhp;
                userProfileViewModel.IsShowRssFeedWidgetOnPhp = userProfileResponse.UserPreferenceResponse.IsShowRssFeedWidgetOnPhp;
                userProfileViewModel.IsShowResultNumber = userProfileResponse.UserPreferenceResponse.IsShowResultNumber;
                userProfileViewModel.IsShowCustomLinkWidgetOnPhp = userProfileResponse.UserPreferenceResponse.IsShowCustomLinkWidgetOnPhp;
                userProfileViewModel.SendInternalNewsEmailForNewsCategory = userProfileResponse.NotifyInternalNews && userProfileResponse.UserPreferenceResponse.SendInternalNewsEmailForNewsCategory;
                userProfileViewModel.SendInternalNewsEmailForContentCategory = userProfileResponse.NotifyInternalNews && userProfileResponse.UserPreferenceResponse.SendInternalNewsEmailForContentCategory;
                userProfileViewModel.SendInternalNewsEmailForWebsiteCategory = userProfileResponse.NotifyInternalNews && userProfileResponse.UserPreferenceResponse.SendInternalNewsEmailForWebsiteCategory;
                userProfileViewModel.SendInternalNewsEmailForReleaseCategory = userProfileResponse.NotifyInternalNews && userProfileResponse.UserPreferenceResponse.SendInternalNewsEmailForReleaseCategory;
                userProfileViewModel.DefaultLanguage = userProfileResponse.UserPreferenceResponse.DefaultLanguage;
                userProfileViewModel.IsShowLibraryCatalogOnPhp = userProfileResponse.UserPreferenceResponse.IsShowLibraryCatalogWidgetOnPhp && SessionManager.IsAllowAccessToLibraryCatalog.HasValue && SessionManager.IsAllowAccessToLibraryCatalog.Value;
                userProfileViewModel.IsShowLastVisitedDocumentsOnPhp = userProfileResponse.UserPreferenceResponse.IsShowLastVisitedDocumentsOnPhp;
                userProfileViewModel.WettenDocumentOpenPreference = userProfileResponse.UserPreferenceResponse.WettenDocumentOpenPreference;
                userProfileViewModel.RechtspraakDocumentOpenPreference = userProfileResponse.UserPreferenceResponse.RechtspraakDocumentOpenPreference;
            }
            if (SessionManager.SortingPreference != null)
            {
                userProfileViewModel.SortResultsBy = SessionManager.SortingPreference;
            }
            SetMoveToAlumniOption(userProfileViewModel);
        }

        /// <summary>
        /// Sets the move to alumni option.
        /// </summary>
        /// <param name="userProfileViewModel">The user profile view model.</param>
        private void SetMoveToAlumniOption(UserProfileViewModel userProfileViewModel)
        {
            var status = UserManagementService.GetPendingAlumniCompanyMoveRequestStatus(SessionManager.UserId ?? 0);
            userProfileViewModel.IsShowMoveToAlumniOption = string.Equals(userProfileViewModel.CompanyType, CompanyType.University, StringComparison.OrdinalIgnoreCase) && CommonFunction.IsEnableAlumniCompanyFeature() && UserManagementService.IsAlumniCompanyExist();
            if (string.Equals(status, ResponseStatus.NoDataFound, StringComparison.OrdinalIgnoreCase) && userProfileViewModel.IsShowMoveToAlumniOption)
            {
                userProfileViewModel.IsShowMoveToAlumniCancelOption = true;
            }
        }

        /// <summary>
        /// Fills the drop down.
        /// </summary>
        /// <returns>Select ListItem for drop down</returns>
        private static List<SelectListItem> FillSortDropDown()
        {
            var listItems = new List<SelectListItem>
                {
                    CommonFunction.GetSelectListItem(TextResources.DropDownSelectText, string.Empty, true),
                    CommonFunction.GetSelectListItem(TextResources.UserProfileSortDropDownRelevance, "score", false),
                    CommonFunction.GetSelectListItem(TextResources.UserProfileSortDropDownDatePub, "PublicationDate", false),
                    CommonFunction.GetSelectListItem(TextResources.UserProfileSortDropDownDateOfIssue, "EnactmentDate", false),
                    CommonFunction.GetSelectListItem(TextResources.UserProfileSortDropDownInvertDatePub, "PublicationDate asc", false)
                };
            return listItems;
        }


        /// <summary>
        /// Saves the email.
        /// </summary>
        /// <param name="userEmailVerificationViewModel">The user email verification view model.</param>
        /// <returns>
        /// Returns status response
        /// </returns>
        private string SaveEmail(UserEmailVerificationViewModel userEmailVerificationViewModel)
        {
            var emailVerificationData = new EmailVerificationRequest();
            if (SessionManager.UserId.HasValue)
            {
                emailVerificationData.UserId = SessionManager.UserId.Value;
                emailVerificationData.Url = CommonFunction.EmailVerificationUrl(SessionManager.UserId.Value, userEmailVerificationViewModel.Email);
            }
            emailVerificationData.Email = userEmailVerificationViewModel.Email;
            return UserSettingService.UpdateUserEmail(emailVerificationData);
        }

        /// <summary>
        /// Sets the view bag for drop down list value.
        /// </summary>
        private void SetViewBagDropDownListValue()
        {
            ViewBag.GetShortByResultList = FillSortDropDown();
            ViewBag.LawDocumentOpenOptions = LawDocumentOpenOptions;
            ViewBag.JurisprudenceDocumentOpenOptions = JurisprudenceDocumentOpenOptions;
        }

        /// <summary>
        /// Gets the language list.
        /// </summary>
        /// <returns>
        /// The List of Languages.
        /// </returns>
        private ICollection<LanguageDetail> GetLanguageList()
        {
            return LanguageService.GetLanguagesByCompany(SessionManager.CompanyId ?? 0);
        }

        /// <summary>
        /// Validates the given language.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        /// <returns>
        /// <c>true</c> if the specified view model is valid; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValid(UserProfileViewModel viewModel)
        {
            var languages = LanguageService.GetLanguagesByCompany(SessionManager.CompanyId ?? 0);
            if (!(languages != null && languages.Select(x => x.CultureCode).Contains(viewModel.DefaultLanguage)))
            {
                viewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.UserProfileInvalidLanguageSelection, MessageType = MessageType.Warning };
                return false;
            }
            if (CommonFunction.IsEnableLawDocumentOpenPreference() && !IsValidLawDocumentOpenPreferences(viewModel.WettenDocumentOpenPreference))
            {
                viewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.UserProfileInvalidLawDocumentOpenPreferenceSelection, MessageType = MessageType.Warning };
                return false;
            }
            if (CommonFunction.IsEnableJurisprudenceDocumentOpenPreference() && !IsValidJurisprudenceDocumentOpenPreferences(viewModel.RechtspraakDocumentOpenPreference))
            {
                viewModel.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel { Message = TextResources.UserProfileInvalidJurisprudenceDocumentOpenPreferenceSelection, MessageType = MessageType.Warning };
                return false;
            }
            return true;
        }

        /// <summary>
        /// Sets the content for move to alumni company.
        /// </summary>
        /// <param name="model">The model.</param>
        private void SetContentForMoveToAlumniCompany(MoveToAlumniCompanyViewModel model)
        {
            model.ContentText = WebContentService.GetWebContentByKey(ContentKey.UserProfileMoveToAlumniCompanyText);
        }

        /// <summary>
        /// Gets the message for move to alumni company.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <returns>
        /// Returns message
        /// </returns>
        private static string GetMessageForMoveToAlumniCompany(string status)
        {
            var message = TextResources.MoveToAlumniCompanyPendingVerification;
            if (string.Equals(status, ResponseStatus.RequestVerified, StringComparison.OrdinalIgnoreCase))
            {
                message = TextResources.MoveToAlumniCompanyVerifiedAndPendingProcessing;
            }
            else if (string.Equals(status, ResponseStatus.RequestVerifiedAndScheduled, StringComparison.OrdinalIgnoreCase))
            {
                message = TextResources.MoveToAlumniCompanyVerifiedAndScheduled;
            }
            return message;
        }

        /// <summary>
        /// Determines whether move to alumni request is validate.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="scheduledOn">The scheduled on.</param>
        /// <returns>
        ///   <c>true</c> if move to alumni request is validate; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidateMoveToAlumniRequest(MoveToAlumniCompanyViewModel model, int userId, out DateTime? scheduledOn)
        {
            var isValid = true;
            scheduledOn = null;
            if (string.Equals(model.WhenToMove, MoveUserScheduleType.Schedule, StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(model.ScheduledOn))
                {
                    ModelState.AddModelError(ModelStateErrorKey.InvalidScheduleDate, TextResources.MoveToAlumniCompanySelectDate);
                    isValid = false;
                }
                else
                {
                    if (DateTime.TryParseExact(model.ScheduledOn, DateFormat.InputDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                    {
                        if (parsedDate <= DateTime.Today)
                        {
                            ModelState.AddModelError(ModelStateErrorKey.InvalidScheduleDate, TextResources.MoveToAlumniCompanySelectFutureDate);
                            isValid = false;
                        }
                        else
                        {
                            scheduledOn = parsedDate;
                        }
                    }
                    else
                    {
                        ModelState.AddModelError(ModelStateErrorKey.InvalidScheduleDate, TextResources.MoveToAlumniCompanyInvalidDate);
                        isValid = false;
                    }
                }
            }
            if ((string.IsNullOrWhiteSpace(model.Field1) && !string.IsNullOrWhiteSpace(model.Level1)) || (string.IsNullOrWhiteSpace(model.Field2) && !string.IsNullOrWhiteSpace(model.Level2)) || (string.IsNullOrWhiteSpace(model.Field3) && !string.IsNullOrWhiteSpace(model.Level3)))
            {
                ModelState.AddModelError(ModelStateErrorKey.EmptyField, TextResources.MoveToAlumniCompanyEmptyField);
                isValid = false;
            }
            if (UserManagementService.IsEmailAddressExist(userId, model.EmailAddress.Trim()))
            {
                model.FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel() { MessageType = MessageType.Warning, Message = TextResources.MoveToAlumniCompanyEmailAlreadyRegistered };
                isValid = false;
            }
            return isValid;
        }

        /// <summary>
        /// Gets the law document open options.
        /// </summary>
        /// <value>
        /// The law document open options.
        /// </value>
        private static ICollection<SelectListItem> LawDocumentOpenOptions => new List<SelectListItem>
        {
            CommonFunction.GetSelectListItem(CommonFunction.IsEnableInViewLabelChangeFeature() ? TextResources.UserProfileDocumentOpenPreferenceInView : TextResources.UserProfileDocumentOpenPreferenceNavigator, DocumentOpenPreferenceType.InView, false),
            CommonFunction.GetSelectListItem(TextResources.UserProfileDocumentOpenPreferenceLegalIntelligence, DocumentOpenPreferenceType.LegalIntelligence, true),
            CommonFunction.GetSelectListItem(TextResources.UserProfileDocumentOpenPreferenceSource, DocumentOpenPreferenceType.Source, false)
        };

        /// <summary>
        /// Valid the law document open preferences.
        /// </summary>
        /// <returns>
        /// Returns valid law document open preferences.
        /// </returns>
        private static bool IsValidLawDocumentOpenPreferences(string preference)
        {
            return ValidLawDocumentOpenPreference.Contains(preference);
        }

        /// <summary>
        /// Gets the law document open preference.
        /// </summary>
        /// <param name="userPreference">The user preference.</param>
        /// <returns>
        /// Returns preference of open law document. 
        /// </returns>
        private static string GetLawDocumentOpenPreference(string userPreference)
        {
            var preference = DocumentOpenPreferenceType.LegalIntelligence;
            if (!string.IsNullOrWhiteSpace(userPreference))
            {
                var validOptions = new[] { DocumentOpenPreferenceType.InView, DocumentOpenPreferenceType.LegalIntelligence, DocumentOpenPreferenceType.Source };
                if (validOptions.ContainsWithoutCase(userPreference))
                {
                    preference = userPreference.ToUpper(CultureInfo.InvariantCulture);
                }
            }
            return preference;
        }

        /// <summary>
        /// Gets the jurisprudence document open options.
        /// </summary>
        /// <value>
        /// The jurisprudence document open options.
        /// </value>
        private static ICollection<SelectListItem> JurisprudenceDocumentOpenOptions => new List<SelectListItem>
        {
            CommonFunction.GetSelectListItem(TextResources.UserProfileDocumentOpenPreferenceLegalIntelligence, DocumentOpenPreferenceType.LegalIntelligence, true),
            CommonFunction.GetSelectListItem(TextResources.UserProfileDocumentOpenPreferenceSource, DocumentOpenPreferenceType.Source, false)
        };

        /// <summary>
        /// Determines whether is valid jurisprudence document open preferences the specified preference.
        /// </summary>
        /// <param name="preference">The preference.</param>
        /// <returns>
        ///   <c>true</c> if is valid jurisprudence document open preferences the specified preference; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsValidJurisprudenceDocumentOpenPreferences(string preference)
        {
            return ValidJurisprudenceDocumentOpenPreference.Contains(preference);
        }

        /// <summary>
        /// Gets the jurisprudence document open preference.
        /// </summary>
        /// <param name="userPreference">The user preference.</param>
        /// <returns>
        /// Returns preference of open jurisprudence document. 
        /// </returns>
        private static string GetJurisprudenceDocumentOpenPreference(string userPreference)
        {
            var preference = DocumentOpenPreferenceType.LegalIntelligence;
            if (!string.IsNullOrWhiteSpace(userPreference))
            {
                var validOptions = new[] { DocumentOpenPreferenceType.LegalIntelligence, DocumentOpenPreferenceType.Source };
                if (validOptions.ContainsWithoutCase(userPreference))
                {
                    preference = userPreference.ToUpper(CultureInfo.InvariantCulture);
                }
            }
            return preference;
        }

        #endregion
    }
}