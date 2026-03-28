using AutoMapper;
using LI.Core.Common.Constants;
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
using System.Globalization;
using System.Web.Mvc;

namespace LI.Web.Controllers.User
{
    /// <summary>
    /// Forgot password controller class 
    /// </summary>
    [AllowAnonymous]
    public class ForgotPasswordController : BaseController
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
        /// Gets the web content service.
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

        #endregion

        #region Method

        /// <summary>
        /// Rendering Forgot password view 
        /// </summary>
        /// <returns>Return : Forgot password view Model</returns>
        public ActionResult Index()
        {
            ActionResult forgotPasswordActionResult;
            if (SessionManager.IsSsoLogOn.HasValue)
            {
                var model = new ForgotPasswordViewModel();
                var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                {
                    MessageType = MessageType.Warning,
                    Message = TextResources.ForgotPasswordWarningForSsoUser
                };
                model.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                model.Email = SessionManager.UserEmailAddress ?? string.Empty;
                forgotPasswordActionResult = PartialView(PartialViewPath.ForgotPassword, model);
            }
            else
            {
                forgotPasswordActionResult = View(InitializeForgotPasswordViewModel(false));
            }
            return forgotPasswordActionResult;
        }

        /// <summary>
        /// Submit event of forgot password view model view.
        /// </summary>
        /// <param name="model">forgot password view model</param>
        /// <returns> Return Action result for forgot password view model.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ForgotPasswordViewModel model)
        {
            ActionResult forgotPasswordActionResult;
            if (ModelState.IsValid)
            {
                if (model.Captcha != null && TempData[GeneralTempDataKeyName.ForgotPasswordCaptchaCode] != null && !string.Equals(model.Captcha.CaptchaCode, TempData[GeneralTempDataKeyName.ForgotPasswordCaptchaCode].ToString(), StringComparison.Ordinal))
                {
                    ModelState.AddModelError(ModelStateErrorKey.InvalidCaptcha, TextResources.InvalidCaptcha);
                    ModelState.SetModelValue("Captcha.CaptchaCode", new ValueProviderResult(string.Empty, string.Empty, CultureInfo.InvariantCulture));
                    forgotPasswordActionResult = View(model);
                }
                else
                {
                    var forgotPasswordRequestDetail = Mapper.Map<ForgotPasswordViewModel, ForgotPasswordRequest>(model);
                    forgotPasswordRequestDetail.EmailTemplateData = new LI.Model.BusinessModel.General.EmailTemplate
                    {
                        GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                    };
                    forgotPasswordRequestDetail.BaseUrl = string.Concat(WebsiteUrlManager.WebsiteBaseAddress, "GeneratePassword");
                    var forgetPasswordResponse = UserSettingService.GetPassword(forgotPasswordRequestDetail);

                    //Reset Model
                    ModelState.Clear();
                    if (forgetPasswordResponse.IsValid)
                    {
                        if (SessionManager.IsSsoLogOn.HasValue)
                        {
                            var frontEndActionMessageViewModel = new FrontEndActionMessageViewModel
                            {
                                MessageType = MessageType.Success,
                                Message = TextResources.ForgotPasswordSuccessfulSubmissionMain
                            };
                            model.FrontEndActionMessageViewModel = frontEndActionMessageViewModel;
                            forgotPasswordActionResult = PartialView(PartialViewPath.ForgotPassword, model);
                        }
                        else
                        {
                            model = InitializeForgotPasswordViewModel(true);
                            model.PublicActionMessage = new PublicActionMessageViewModel
                            {
                                MessageMain = TextResources.ForgotPasswordSuccessfulSubmissionMain,
                                MessageSub = TextResources.ForgotPasswordSuccessfulSubmissionSub,
                                MessageType = MessageType.Success
                            };
                            forgotPasswordActionResult = View(model);
                        }
                    }
                    else
                    {
                        model = InitializeForgotPasswordViewModel(true);
                        if (string.Equals(forgetPasswordResponse.Status, ResponseStatus.AccountDeactivated, StringComparison.OrdinalIgnoreCase))
                        {
                            model.PublicActionMessage = new PublicActionMessageViewModel
                            {
                                MessageMain = TextResources.ForgotPasswordDeactivateAccountMain,
                                MessageSub = TextResources.ForgotPasswordDeactivateAccountSub,
                                MessageType = MessageType.Success
                            };
                        }
                        forgotPasswordActionResult = View(model);
                    }
                }
            }
            else
            {
                SetViewData();
                forgotPasswordActionResult = SessionManager.IsSsoLogOn.HasValue ? PartialView(PartialViewPath.ForgotPassword, model) : (ActionResult)View(model);
            }
            return forgotPasswordActionResult;
        }

        /// <summary>
        /// Initializes the forgot password view model.
        /// </summary>
        /// <returns>Return forgot password view model</returns>
        private ForgotPasswordViewModel InitializeForgotPasswordViewModel(bool isViewHomeButton)
        {
            var forgotPasswordViewModel = new ForgotPasswordViewModel
            {
                IsViewHomeButton = isViewHomeButton,
                Captcha = new CaptchaViewModel
                {
                    Page = CaptchaCodeSupportPageNames.ForgotPassword
                }
            };
            SetViewData();
            return forgotPasswordViewModel;
        }

        /// <summary>
        /// Sets the view data for forgotPassword
        /// </summary>
        private void SetViewData()
        {
            ViewData.Add(GeneralViewDataKeyName.ForgotPasswordContentMessageKey, WebContentService.GetWebContentByKey(ContentKey.ForgotPasswordContentMessage));
        }

        #endregion
    }
}