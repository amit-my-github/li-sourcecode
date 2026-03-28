using LI.Core.Common.Constants;
using LI.Core.Security.Cryptography;
using LI.Model.BusinessModel.Logging;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Logging;
using LI.ServiceProxy.User;
using LI.Web.Core.Controllers;
using LI.Web.Core.Filters;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Model;
using LI.Web.ViewModel;
using LI.Web.ViewModel.User;
using StructureMap;
using System;
using System.Globalization;
using System.Web.Mvc;

namespace LI.Web.Controllers.User
{
    /// <summary>
    /// Account validation controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [AllowAnonymous]
    public class AccountValidationController : BaseController
    {
        #region Member variables

        /// <summary>
        ///The user setting service proxy
        /// </summary>
        private IUserSettingServiceProxy _userSettingService;

        /// <summary>
        /// The logging service proxy
        /// </summary>
        private ILoggingServiceProxy _loggingServiceProxy;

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
        /// Index action.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns view.
        /// </returns>
        [QueryStringChecksumValidator]
        public ActionResult Index(AccountValidationRequest request)
        {
            var model = new AccountValidationViewModel();
            if(request != null && !string.IsNullOrWhiteSpace(request.UserId) && !string.IsNullOrWhiteSpace(request.Timestamp))
            {
                var userId = Convert.ToInt32(CryptoServiceProvider.DecryptAES(request.UserId), CultureInfo.InvariantCulture);
                DateTime timeStamp = Convert.ToDateTime(CryptoServiceProvider.DecryptAES(request.Timestamp), CultureInfo.InvariantCulture);
                if (timeStamp < DateTime.UtcNow.AddHours(-24))
                {
                    LoggingService.LogSecurityEvent(new SecurityLogRequest { EventId = EventType.AccountValidationFail, UserId = userId, Remark = "Invalid timestamp" });
                    model.PublicActionMessage = new PublicActionMessageViewModel
                    {
                        MessageMain = TextResources.AccountValidationOldUrlMain,
                        MessageSub = TextResources.AccountValidationOldUrlSub,
                        MessageType = MessageType.Error
                    };
                }
                else
                {
                    var status = UserSettingService.SetAsValidUser(userId);
                    model.PublicActionMessage = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase)
                        ? new PublicActionMessageViewModel
                        {
                            MessageMain = TextResources.AccountValidationSuccessMain,
                            MessageSub = TextResources.AccountValidationSuccessSub,
                            MessageType = MessageType.Success
                        }
                        : new PublicActionMessageViewModel
                        {
                            MessageMain = TextResources.AccountValidationFailMain,
                            MessageSub = TextResources.AccountValidationFailSub,
                            MessageType = MessageType.Error
                        };
                }
            }
            else
            {
                return Redirect(string.Format(CultureInfo.InvariantCulture, "~/AppError?{0}={1}", GeneralQueryStringKey.ErrorType, GeneralQueryStringValue.InvalidQueryString));
            }
            return View(model);
        }

        #endregion
    }
}