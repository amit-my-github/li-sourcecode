using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security.Cryptography;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.User;
using LI.Web.Core.Controllers;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Mvc;

namespace LI.Web.Controllers.User
{
    /// <summary>
    /// Email Verified controller class
    /// </summary>
    [AllowAnonymous]
    public class EmailVerifiedController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The web content service proxy
        /// </summary>
        private IWebContentServiceProxy _webContentService;

        /// <summary>
        /// The user setting service  proxy
        /// </summary>
        private IUserManagementServiceProxy _userManagementService;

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
        /// Default method for email verified page
        /// </summary>
        /// <param name="token">The token.</param>
        /// <param name="email">The email.</param>
        /// <returns>
        /// email verified view
        /// </returns>
        public ActionResult Index(string token, string email)
        {
            ActionResult emailVerificationActionResult;
            var emailVerifiedViewModel = new EmailVerifiedViewModel();
            if (!string.IsNullOrWhiteSpace(token) && !string.IsNullOrWhiteSpace(email))
            {
                var decryptedUserId = Convert.ToInt32(CryptoServiceProvider.DecryptAES(token), CultureInfo.InvariantCulture);
                var decryptedEmail = Convert.ToString(CryptoServiceProvider.DecryptAES(email), CultureInfo.InvariantCulture);
                var verificationResponse = UserManagementService.VerifyEmailAddress(decryptedUserId, decryptedEmail);
                var contents =
                    WebContentService.GetWebContentByKeys(new List<string>
                    {
                        ContentKey.EmailVerifiedContent
                    });
                var content = contents.ContainsKeyWithoutCase(ContentKey.EmailVerifiedContent) ? contents[ContentKey.EmailVerifiedContent] : string.Empty;
                emailVerifiedViewModel.Content = content;
                if (verificationResponse != null)
                {
                    if (verificationResponse.IsEmailAlreadyVerified)
                    {
                        emailVerifiedViewModel = SetActionMessage(TextResources.EmailVerifiedEmailAlreadyVerifiedMain, TextResources.EmailVerifiedEmailAlreadyVerifiedSub, MessageType.Error);
                    }
                    else
                    {
                        emailVerifiedViewModel.Content = content.Replace(GeneralPlaceholderKey.EmailVerifiedEmailAddress, verificationResponse.Email);
                    }
                }
                else
                {
                    emailVerifiedViewModel = SetActionMessage(TextResources.UserNotFoundMain, TextResources.UserNotFoundSub, MessageType.Error);
                    emailVerifiedViewModel.Content = string.Empty;
                }
                emailVerificationActionResult = View(emailVerifiedViewModel);
            }
            else
            {
                emailVerifiedViewModel = SetActionMessage(TextResources.UserNotFoundMain, TextResources.UserNotFoundSub, MessageType.Error);
                emailVerificationActionResult = View(emailVerifiedViewModel);
            }

            return emailVerificationActionResult;
        }

        #endregion

        /// <summary>
        /// Sets the action message.
        /// </summary>
        /// <param name="mainMessage">The main message.</param>
        /// <param name="subMessage">The sub message.</param>
        /// <param name="messageType">Type of the message.</param>
        /// <returns>
        /// Returns EmailVerified view model
        /// </returns>
        private static EmailVerifiedViewModel SetActionMessage(string mainMessage, string subMessage, MessageType messageType)
        {
            var model = new EmailVerifiedViewModel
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

    }
}