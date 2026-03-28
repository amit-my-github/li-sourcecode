using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Net;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.User;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Mvc;
using EmailTemplate = LI.Model.BusinessModel.General.EmailTemplate;

namespace LI.Web.Controllers.User
{
    /// <summary>
    /// Registration controller class
    /// </summary>
    [AllowAnonymous]
    public class RegistrationController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The web content service proxy
        /// </summary>
        private IWebContentServiceProxy _webContentService;

        /// <summary>
        /// The user management service proxy
        /// </summary>
        private IUserManagementServiceProxy _userManagementService;

        /// <summary>
        /// The authentication service
        /// </summary>
        private IAuthenticationServiceProxy _authenticationService;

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
            get { return _webContentService ?? (_webContentService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWebContentServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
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
            get { return _userManagementService ?? (_userManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _userManagementService = value; }
        }

        /// <summary>
        /// Gets or sets the authentication service.
        /// </summary>
        /// <value>
        /// The authentication service.
        /// </value>
        public IAuthenticationServiceProxy AuthenticationService
        {
            get { return _authenticationService ?? (_authenticationService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAuthenticationServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _authenticationService = value; }
        }


        #endregion

        #region Actions

        /// <summary>
        /// Rendering Registration page
        /// </summary>
        /// <param name="ignoreAutoSso">The ignore automatic sso.</param>
        /// <param name="ssoTest">The sso test.</param>
        /// <returns>
        /// Registration page.
        /// </returns>
        public ActionResult Index(string ignoreAutoSso, string ssoTest)
        {
            if (SessionManager.UserId.HasValue)
            {
                return Redirect("~/personalhome");
            }
            if (!(!string.IsNullOrWhiteSpace(ignoreAutoSso) && string.Equals(ignoreAutoSso, "1", StringComparison.Ordinal)))
            {
                var ipV4Addresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(Request.ServerVariables[ServerVariables.HttpXForwardedForServerVariable], Request.ServerVariables[ServerVariables.RemoteAddressServerVariable]), HttpContext.Request.UserHostAddress);
                var isSsoTest = !string.IsNullOrWhiteSpace(ssoTest) && string.Equals(ssoTest, "1", StringComparison.Ordinal);
                var request = new SsoConfigurationCheckRequest
                {
                    IsSsoTest = isSsoTest
                };
                request.IpAddresses.AddRange(ipV4Addresses);
                var response = AuthenticationService.CheckSsoConfiguration(request);
                if (!string.IsNullOrWhiteSpace(response) && string.Equals(response, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    //Redirect to logon page for sso recognition
                    return Redirect("~/" + (isSsoTest ? "?" + GeneralQueryStringKey.HomeSsoTest + "=1" : string.Empty));
                }
            }
            return View(InitializeRegistrationViewModel(false));
        }

        /// <summary>
        /// Submit event of Registration view..
        /// </summary>
        /// <param name="model">The Registration view model.</param>
        /// <returns>Return Registration view with respected action messages.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(RegistrationViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Captcha != null && TempData[GeneralTempDataKeyName.RegistrationCaptchaCode] != null && !string.Equals(model.Captcha.CaptchaCode, TempData[GeneralTempDataKeyName.RegistrationCaptchaCode].ToString(), StringComparison.Ordinal))
                {
                    ModelState.AddModelError(ModelStateErrorKey.InvalidCaptcha, TextResources.InvalidCaptcha);
                    ModelState.SetModelValue("Captcha.CaptchaCode", new ValueProviderResult(string.Empty, string.Empty, CultureInfo.InvariantCulture));
                }
                else
                {
                    var registrationRequestDetail = Mapper.Map<RegistrationViewModel, RegistrationRequest>(model);
                    registrationRequestDetail.EmailTemplateData = new EmailTemplate
                    {
                        GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                    };
                    registrationRequestDetail.Url = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "ConfirmRegistration?{0}");
                    registrationRequestDetail.IgnoreAutoSso = !string.IsNullOrWhiteSpace(model.IgnoreAutoSso) && string.Equals(model.IgnoreAutoSso, "1", StringComparison.Ordinal);

                    var status = UserManagementService.RegisterUser(registrationRequestDetail);

                    ModelState.Clear();
                    var registrationStatus = false;
                    var mainMessage = string.Empty;
                    var subMessage = string.Empty;
                    var messageType = MessageType.Error;
                    if (string.Equals(status, ResponseStatus.EmailAlreadyExist, StringComparison.Ordinal) || string.Equals(status, ResponseStatus.Invalid, StringComparison.Ordinal) || string.Equals(status, ResponseStatus.InvalidContractDate, StringComparison.Ordinal))
                    {
                        mainMessage = TextResources.RegistrationDeniedMessage;
                        subMessage = string.Empty;
                    }
                    else if (string.Equals(status, ResponseStatus.SsoCompany, StringComparison.Ordinal))
                    {
                        //Redirect to logon page for sso recognition
                        return Redirect("~/");
                    }
                    else if (string.Equals(status, ResponseStatus.Success, StringComparison.Ordinal))
                    {
                        mainMessage = TextResources.RegistrationProcessed;
                        subMessage = string.Empty;
                        messageType = MessageType.Success;
                        registrationStatus = true;
                    }
                    var registrationViewModel = InitializeRegistrationViewModel(registrationStatus);
                    registrationViewModel.PublicActionMessage = new PublicActionMessageViewModel
                    {
                        MessageMain = mainMessage,
                        MessageSub = subMessage,
                        MessageType = messageType,
                        ShowMessageWithBackground = true
                    };
                    return View(registrationViewModel);
                }
            }
            model = InitializeRegistrationViewModel(false);
            return View(model);
        }

        #endregion

        #region Common Function

        /// <summary>
        /// Initializes the registration view model .
        /// </summary>
        /// <returns>
        /// Returns Registration view model
        /// </returns>
        private RegistrationViewModel InitializeRegistrationViewModel(bool isRegistrationProcessed)
        {

            RegistrationViewModel registrationView;
            if (isRegistrationProcessed)
            {
                var webContents = WebContentService.GetWebContentByKeys(new List<string>
                    {
                        ContentKey.RegistrationProcessedContent,
                        ContentKey.RegistrationContentMessage
                    });

                registrationView = new RegistrationViewModel
                {
                    IsRegistrationProcessed = true,
                    Captcha = new CaptchaViewModel
                    {
                        Page = CaptchaCodeSupportPageNames.Registration
                    }
                };
                ViewData.Add(GeneralViewDataKeyName.RegistrationContentMessageKey, webContents[ContentKey.RegistrationContentMessage]);
                ViewData.Add(GeneralViewDataKeyName.RegistrationProcessedContent, webContents[ContentKey.RegistrationProcessedContent]);
            }
            else
            {
                ViewData.Add(GeneralViewDataKeyName.RegistrationContentMessageKey, WebContentService.GetWebContentByKey(ContentKey.RegistrationContentMessage));
                registrationView = new RegistrationViewModel
                {
                    IsRegistrationProcessed = false,
                    Captcha = new CaptchaViewModel
                    {
                        Page = CaptchaCodeSupportPageNames.Registration
                    }
                };
            }
            return registrationView;
        }

        #endregion
    }
}