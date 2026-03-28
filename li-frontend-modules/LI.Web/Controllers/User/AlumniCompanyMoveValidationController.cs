using LI.Core.Common.Constants;
using LI.Core.Security.Cryptography;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.User;
using LI.Web.Core.Controllers;
using LI.Web.Core.Filters;
using LI.Web.Core.General;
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
    /// Alumni company move validation controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [AllowAnonymous]
    public class AlumniCompanyMoveValidationController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The user management service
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
                return _userManagementService ?? (_userManagementService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserManagementServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _userManagementService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Index action.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns view.</returns>
        [QueryStringChecksumValidator]
        public ActionResult Index(AlumniCompanyMoveValidationRequest request)
        {
            var model = new AlumniCompanyMoveValidationViewModel();
            if (request != null && !string.IsNullOrWhiteSpace(request.Id))
            {
                var id = Convert.ToInt64(CryptoServiceProvider.DecryptAES(request.Id), CultureInfo.InvariantCulture);
                var status = UserManagementService.ValidateMoveToAlumniCompanyRequest(id);
                SetMessage(status, model);
                if(string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                {
                    if (!string.IsNullOrWhiteSpace(CookieManager.LIRememberMe))
                    {
                        CookieManager.AddLIRememberMe(0, string.Empty, DateTime.Now, string.Empty);
                    }
                    CookieManager.AddUserLogOffWithValueY();
                    SessionManager.Abandon();
                }
            }
            else
            {
                return Redirect(string.Format(CultureInfo.InvariantCulture, "~/AppError?{0}={1}", GeneralQueryStringKey.ErrorType, GeneralQueryStringValue.InvalidQueryString));
            }
            return View(model);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sets the message.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <param name="model">The model.</param>
        private static void SetMessage(string status, AlumniCompanyMoveValidationViewModel model)
        {
            switch (status)
            {
                case ResponseStatus.LinkExpired:
                    model.PublicActionMessage = new PublicActionMessageViewModel
                    {
                        MessageMain = TextResources.MoveToAlumniCompanyValidationLinkExpiredMain,
                        MessageSub = TextResources.MoveToAlumniCompanyValidationLinkExpiredSub,
                        MessageType = MessageType.Error
                    };
                    break;
                case ResponseStatus.EmailAlreadyExist:
                    model.PublicActionMessage = new PublicActionMessageViewModel
                    {
                        MessageMain = TextResources.MoveToAlumniCompanyValidationEmailAlreadyRegisteredMain,
                        MessageSub = TextResources.MoveToAlumniCompanyValidationEmailAlreadyRegisteredSub,
                        MessageType = MessageType.Error
                    };
                    break;
                case ResponseStatus.LinkAlreadyUsed:
                    model.PublicActionMessage = new PublicActionMessageViewModel
                    {
                        MessageMain = TextResources.MoveToAlumniCompanyValidationLinkAlreadyUsedMain,
                        MessageSub = TextResources.MoveToAlumniCompanyValidationLinkAlreadyUsedSub,
                        MessageType = MessageType.Error
                    };
                    break;
                case ResponseStatus.RequestVerifiedAndScheduled:
                    model.PublicActionMessage = new PublicActionMessageViewModel
                    {
                        MessageMain = TextResources.MoveToAlumniCompanyValidationRequestVerifiedAndScheduledMain,
                        MessageSub = TextResources.MoveToAlumniCompanyValidationRequestVerifiedAndScheduledSub,
                        MessageType = MessageType.Success
                    };
                    break;
                case ResponseStatus.Success:
                    model.PublicActionMessage = new PublicActionMessageViewModel
                    {
                        MessageMain = TextResources.MoveToAlumniCompanyValidationSuccessMain,
                        MessageSub = TextResources.MoveToAlumniCompanyValidationSuccessSub,
                        MessageType = MessageType.Success
                    };
                    break;
                default:
                    model.PublicActionMessage = new PublicActionMessageViewModel
                    {
                        MessageMain = TextResources.MoveToAlumniCompanyValidationInvalidLinkMain,
                        MessageSub = TextResources.MoveToAlumniCompanyValidationInvalidLinkSub,
                        MessageType = MessageType.Error
                    };
                    break;
            }
        }

        #endregion
    }
}