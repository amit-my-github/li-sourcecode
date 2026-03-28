using LI.Core.Common.Constants;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.User;
using LI.Web.Core.Controllers;
using LI.Web.Core.Filters;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Globalization;
using System.Web.Mvc;

namespace LI.Web.Controllers.User
{
    /// <summary>
    /// Change Password controller class 
    /// </summary>
    public class ChangePasswordController : BaseController
    {
        #region Member variables

        /// <summary>
        ///The user setting service proxy
        /// </summary>
        private IUserSettingServiceProxy _userSettingService;

        /// <summary>
        /// The base address
        /// </summary>
        private readonly string _baseAddress = WebsiteUrlManager.WebsiteBaseAddress;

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
                return _userSettingService ?? (_userSettingService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserSettingServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _userSettingService = value; }
        }

        #endregion

        #region Method

        /// <summary>
        /// Rendering Change password view 
        /// </summary>
        /// <returns>Return Change password view</returns>
        [QueryStringChecksumValidator]
        public ActionResult Index(string newUser)
        {
            var changePasswordResponseModel = UserSettingService.GetUserTermsAndConditionsStatus(SessionManager.UserId ?? 0);
            if (string.Equals(changePasswordResponseModel.Status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase))
            {
                return Redirect(string.Format(CultureInfo.InvariantCulture, "~/AppError?type={0}", GeneralQueryStringValue.NoAccess));
            }
            var changePasswordViewModel = new ChangePasswordViewModel { IsTermConditionCheckBoxVisible = changePasswordResponseModel.IsTermConditionAccepted };
            SetProperty(newUser);
            ViewBag.Subsite = SubSiteCode;
            TempData[GeneralTempDataKeyName.ChangePasswordDone] = true;
            return View(changePasswordViewModel);
        }

        /// <summary>
        /// Post method to save changes for change password page.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="newUser">The new user.</param>
        /// <returns>
        /// Return View for Change Password with respected action messages
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ChangePasswordViewModel model, string newUser)
        {
            ActionResult changePasswordIndexActionResult;
            if (ModelState.IsValid)
            {
                var email = SessionManager.UserEmailAddress;
                if (!string.IsNullOrWhiteSpace(email))
                {
                    email = email.Substring(0, email.IndexOf("@", StringComparison.Ordinal));
                    if (string.Equals(email, model.NewPassword, StringComparison.OrdinalIgnoreCase))
                    {
                        ModelState.AddModelError("PasswordLikeEmailMain", TextResources.PasswordLikeEmailMain);
                        ModelState.SetModelValue("NewPassword", new ValueProviderResult(string.Empty, string.Empty, CultureInfo.InvariantCulture));
                    }
                }
                if (model.IsTermConditionCheckBoxVisible)
                {
                    var isChecboxUnCkecked = model.IsTermAndConditionAccepted;
                    if (!isChecboxUnCkecked)
                    {
                        ModelState.AddModelError("ChangePasswordLogOnConditionsNotAccepted", TextResources.ChangePasswordLogOnConditionsNotAccepted);
                    }
                }
                if (!ModelState.IsValid)
                {
                    SetProperty(newUser);
                    changePasswordIndexActionResult = View(model);
                }
                else
                {
                    var resetPasswordRequest = new ResetPasswordRequest
                    {
                        UserId = SessionManager.UserId ?? 0,
                        Password = model.NewPassword.Trim(),
                        UserEmail = !string.IsNullOrWhiteSpace(SessionManager.UserEmailAddress) ? SessionManager.UserEmailAddress : null,
                        CompId = SessionManager.CompanyId ?? 0
                    };

                    if (!string.IsNullOrWhiteSpace(newUser) && string.Equals(newUser.Trim(), CommonConstants.ConstantsYes, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(SessionManager.UserEmailAddress))
                    {
                        resetPasswordRequest.SendWelcomeEmail = true;
                    }

                    resetPasswordRequest.EmailTemplateData = new LI.Model.BusinessModel.General.EmailTemplate
                    {
                        GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                    };
                    resetPasswordRequest.Department = SessionManager.UserDepartment;
                    resetPasswordRequest.FunctionArea = SessionManager.UserFunctionArea;

                    if (UserSettingService.ResetPassword(resetPasswordRequest))
                    {
                        var url = string.Concat(_baseAddress, "personalhome");
                        TempData.Remove(GeneralTempDataKeyName.ChangePasswordDone);
                        changePasswordIndexActionResult = Redirect(url);
                    }
                    else
                    {
                        changePasswordIndexActionResult = Redirect(string.Format(CultureInfo.InvariantCulture, "~/apperror?type={0}", GeneralQueryStringValue.NoAccess));
                    }
                }
            }
            else
            {
                SetProperty(newUser);
                changePasswordIndexActionResult = View(model);
            }
            return changePasswordIndexActionResult;
        }

        /// <summary>
        /// Sets the property for pilot user
        /// </summary>
        /// <param name="newUser">The new user.</param>
        private void SetProperty(string newUser)
        {
            ViewBag.isPilotUser = !string.IsNullOrWhiteSpace(newUser) && string.Equals(newUser.Trim(), CommonConstants.ConstantsYes, StringComparison.OrdinalIgnoreCase);
        }

        #endregion
    }
}