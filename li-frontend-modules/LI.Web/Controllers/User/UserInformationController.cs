using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Security.Cryptography;
using LI.Model.BusinessModel.General;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.User;
using LI.Web.Core.Controllers;
using LI.Web.Core.Extension;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Globalization;
using System.Web.Mvc;

namespace LI.Web.Controllers.User
{
    /// <summary>
    /// User information controller class
    /// </summary>
    [AllowAnonymous]
    public class UserInformationController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The web content service proxy
        /// </summary>
        private IWebContentServiceProxy _webContentService;


        /// <summary>
        /// The user setting service proxy
        /// </summary>
        private IUserSettingServiceProxy _userSettingService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the web content service.
        /// </summary>
        /// <value>
        /// The web content service.
        /// </value>
        public IWebContentServiceProxy WebContentService
        {
            get
            {
                return _webContentService ?? (_webContentService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWebContentServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _webContentService = value; }
        }

        /// <summary>
        /// User setting service.
        /// </summary>
        /// <value>
        /// The User setting service
        /// </value>
        public IUserSettingServiceProxy UserSettingService
        {
            get
            {
                return _userSettingService ?? (_userSettingService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserSettingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _userSettingService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default method for user information page
        /// </summary>
        /// <param name="create">The create.</param>
        /// <param name="shouldUseAlternativeUserId">The should use alternative user identifier.</param>
        /// <param name="emailDomainInvalid">The email domain invalid.</param>
        /// <returns>
        /// returns user information view
        /// </returns>
        public ActionResult Index(string create, string shouldUseAlternativeUserId, string emailDomainInvalid)
        {
            var userInformationView = new UserInformationViewModel();
            if (!string.IsNullOrWhiteSpace(create) && string.Equals(create, "1", StringComparison.OrdinalIgnoreCase))
            {
                userInformationView.IsCreateMode = true;
            }
            else
            {
                if (!SessionManager.UserId.HasValue)
                {
                    return RedirectToAction("UserMenu", "LogOff", new { logoff = LogOffType.SessionTimeout });
                }
            }
            if (Request.Url != null)
            {
                TempData[GeneralTempDataKeyName.UserInformationFromQueryString] = Request.Url.ToQueryString();
            }
            InitializeUserInformationViewData();
            if (TempData[GeneralTempDataKeyName.SamlEmail] != null)
            {
                userInformationView.Email = TempData[GeneralTempDataKeyName.SamlEmail].ToString();
            }
            if (TempData[GeneralTempDataKeyName.SamlFullName] != null)
            {
                userInformationView.FullName = TempData[GeneralTempDataKeyName.SamlFullName].ToString();
            }
            if (!string.IsNullOrWhiteSpace(shouldUseAlternativeUserId) && string.Equals(shouldUseAlternativeUserId, "True", StringComparison.OrdinalIgnoreCase))
            {
                userInformationView.UseAlternativeUserId = true;
            }
            if (userInformationView.IsCreateMode && !string.IsNullOrWhiteSpace(emailDomainInvalid) && string.Equals(emailDomainInvalid, "1", StringComparison.OrdinalIgnoreCase))
            {
                userInformationView.PublicActionMessage = new PublicActionMessageViewModel
                {
                    MessageMain = TextResources.SsoEmailDomainInvalidErrorMain,
                    MessageSub = TextResources.SsoEmailDomainInvalidErrorSub,
                    MessageType = MessageType.Error
                };
            }
            return View(userInformationView);
        }

        /// <summary>
        /// Submit method for user information action 
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns>Returns respected page </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(UserInformationViewModel model)
        {
            ActionResult userInformationActionResult = null;
            if (ModelState.IsValid)
            {
                TempData[GeneralTempDataKeyName.TermsAccepted] = "1";
                if (string.IsNullOrWhiteSpace(model.FullName))
                {
                    model.FullName = SubSiteCode + new Random().Next(10000000, 999999999).ToString(CultureInfo.InvariantCulture);
                }
                var userInformation = Mapper.Map<UserInformationViewModel, UpdateUserInformationRequest>(model);
                userInformation.UserId = SessionManager.UserId.HasValue && SessionManager.UserId.Value > 0 ? SessionManager.UserId.Value : 0;
                if (!model.IsCreateMode)
                {
                    userInformation.UserStatus = UserStatusCode.Valid;
                    userInformation.EmailTemplateData = new EmailTemplate
                    {
                        GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                    };
                    userInformation.Url = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "EmailVerified?", GeneralQueryStringKey.EmailVerifiedToken, "=", System.Web.HttpUtility.UrlEncode(CryptoServiceProvider.EncryptAES(userInformation.UserId.ToString(CultureInfo.InvariantCulture))) + "&" + GeneralQueryStringKey.UserEmail +"=" + System.Web.HttpUtility.UrlEncode(CryptoServiceProvider.EncryptAES(userInformation.Email)));
                }
                var status = UserSettingService.UpdateUserInformation(userInformation);
                if (model.IsCreateMode)
                {
                    if (status.Equals(ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                    {
                        var userProfile = Tuple.Create(model.Email, model.FullName, SessionManager.UserId);

                        TempData[GeneralTempDataKeyName.UserProfile] = userProfile;
                        var queryStringParameter = string.Empty;
                        if (TempData[GeneralTempDataKeyName.UserInformationFromQueryString] != null)
                        {
                            queryStringParameter = TempData[GeneralTempDataKeyName.UserInformationFromQueryString].ToString();
                        }
                        userInformationActionResult = Redirect("~/" + "?" + queryStringParameter);
                    }
                    if (status.Equals(ResponseStatus.EmailAlreadyExist, StringComparison.OrdinalIgnoreCase))
                    {
                        model.PublicActionMessage = new PublicActionMessageViewModel
                        {
                            MessageMain = TextResources.EmailAlreadyExistMain,
                            MessageSub = TextResources.EmailAlreadyExistSub,
                            MessageType = MessageType.Error
                        };
                        InitializeUserInformationViewData();
                        userInformationActionResult = View("Index", model);
                    }
                }
                else
                {
                    SessionManager.UserStatus = UserStatusCode.Valid;
                    userInformationActionResult = RedirectToAction("Index", "PersonalHome", null);
                }
            }
            else
            {
                InitializeUserInformationViewData();
                userInformationActionResult = View("Index", model);
            }
            return userInformationActionResult;
        }

        #endregion

        #region Common Function

        /// <summary>
        /// Initializes the university detail view data.
        /// </summary>
        private void InitializeUserInformationViewData()
        {
            ViewData.Add(GeneralViewDataKeyName.WelcomeTextUserInformation, string.IsNullOrWhiteSpace(SessionManager.UserFullName) ? string.Format(CultureInfo.InvariantCulture, "{0} {1}.", TextResources.WelcomeTo, SubSiteManager.GetSubSiteName(SubSiteCode))
                                             : string.Format(CultureInfo.InvariantCulture, "{0}, {1} {2}.", SessionManager.UserFullName, TextResources.WelcomeTo, SubSiteManager.GetSubSiteName(SubSiteCode)));
            ViewData.Add(GeneralViewDataKeyName.UserInformationContent, WebContentService.GetWebContentByKey(ContentKey.UniversityDetailPageTermsContents));
        }

        #endregion
    }
}