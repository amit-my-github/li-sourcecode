using LI.Core.Common.Constants;
using LI.Core.Security.Cryptography;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.User;
using LI.Web.Core.Configuration;
using LI.Web.Core.Controllers;
using LI.Web.Core.Filters;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Globalization;
using System.Web;
using System.Web.Mvc;
using EmailTemplate = LI.Model.BusinessModel.General.EmailTemplate;

namespace LI.Web.Controllers.User
{
    /// <summary>
    /// Confirm Registration controller class
    /// </summary>
    [AllowAnonymous]
    public class ConfirmRegistrationController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The _user management service proxy
        /// </summary>
        private IUserManagementServiceProxy _userManagementService;

        #endregion

        #region Properties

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
                return _userManagementService ?? (_userManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = UiCultureCode}));
            }
            set { _userManagementService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// default method for confirm registration 
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="token">The token.</param>
        /// <param name="timestamp">The timestamp.</param>
        /// <param name="from">From.</param>
        /// <returns>confirm registration  view with respected action messages </returns>
        [QueryStringChecksumValidator]
        public ActionResult Index(string id, string token, string timestamp, string from)
        {
            var model = new RegistrationViewModel();
            if (SessionManager.UserId.HasValue)
            {
                CookieManager.AddUserLogOffWithValueY();
                SessionManager.Clear();
                SessionManager.Abandon();
            }
            var confirmRegistrationRequestData = new ConfirmRegistrationRequest();
            if (!string.IsNullOrWhiteSpace(id) && !string.IsNullOrWhiteSpace(token))
            {
                const string reactivateValue = "reactivate";
                if (!string.IsNullOrWhiteSpace(timestamp))
                {
                    var timeStamp = CryptoServiceProvider.DecryptAES(HttpUtility.UrlDecode(timestamp.Trim()));
                    var dayCount = (DateTime.Now - Convert.ToDateTime(timeStamp, CultureInfo.InvariantCulture)).TotalDays;
                    var deactivateDays = ConfigurationParameter.SelfServiceActivationLinkValidityPeriod;
                    if (dayCount > deactivateDays)
                    {
                        model = SetActionMessage(TextResources.QueryStringExpiredMain, TextResources.QueryStringExpiredSub, MessageType.Error);
                        return View(model);
                    }
                }

                if (!string.IsNullOrWhiteSpace(from))
                {
                    confirmRegistrationRequestData.IsReactivate = string.Equals(from, reactivateValue, StringComparison.OrdinalIgnoreCase);
                }
                confirmRegistrationRequestData.UserId = Convert.ToInt32(CryptoServiceProvider.DecryptAES(HttpUtility.UrlDecode(id.Trim())), CultureInfo.InvariantCulture);
                confirmRegistrationRequestData.EmailTemplateData = new EmailTemplate
                    {
                        GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                    };
                var status = UserManagementService.ConfirmRegistration(confirmRegistrationRequestData);
                switch (status.ToUpper(CultureInfo.InvariantCulture))
                {
                    case ResponseStatus.Confirm:
                        model = SetActionMessage(TextResources.ConfirmRegistrationConfirmMain, TextResources.ConfirmRegistrationConfirmSub, MessageType.Success);
                        break;
                    case ResponseStatus.Failure:
                        model = SetActionMessage(TextResources.ConfirmRegistrationUnsuccessfulMain, TextResources.ConfirmRegistrationUnsuccessfulSub, MessageType.Error);
                        break;
                    case ResponseStatus.AlreadyRegistered:
                        model = SetActionMessage(TextResources.ConfirmRegistrationUserAlreadyRegisteredMain, TextResources.ConfirmRegistrationUserAlreadyRegisteredSub, MessageType.Error);
                        break;
                    case ResponseStatus.UserNotFound:
                        model = SetActionMessage(TextResources.UserNotFoundMain, TextResources.UserNotFoundSub, MessageType.Error);
                        break;
                    case ResponseStatus.Reactivate:
                        model = SetActionMessage(TextResources.ConfirmRegistrationUserReactivatedMain, TextResources.ConfirmRegistrationUserReactivatedSub, MessageType.Success);
                        break;
                    case ResponseStatus.AlreadyActivated:
                        model = SetActionMessage(TextResources.ConfirmRegistrationUserAlreadyActivatedMain, TextResources.ConfirmRegistrationUserAlreadyActivatedSub, MessageType.Error);
                        break;
                }
            }
            return View(model);
        }

        #endregion

        #region Common Function

        /// <summary>
        /// Sets the action message.
        /// </summary>
        /// <param name="mainMessage">The main message.</param>
        /// <param name="subMessage">The sub message.</param>
        /// <param name="messageType">Type of the message.</param>
        /// <returns>
        /// Returns Registration view model
        /// </returns>
        private static RegistrationViewModel SetActionMessage(string mainMessage, string subMessage, MessageType messageType)
        {
            var model = new RegistrationViewModel
                {
                    PublicActionMessage = new PublicActionMessageViewModel
                        {
                            MessageMain = mainMessage,
                            MessageSub = subMessage,
                            MessageType = messageType
                        }
                };
            return model;
        }

        #endregion
    }
}