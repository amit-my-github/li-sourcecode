using LI.Core.Common.Constants;
using LI.Core.Security.Cryptography;
using LI.Model.BusinessModel.General;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.User;
using LI.Web.Core.Controllers;
using LI.Web.Core.Filters;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using StructureMap;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace LI.Web.Controllers.User
{
    /// <summary>
    /// Generate password controller class 
    /// </summary>
    [AllowAnonymous]
    public class GeneratePasswordController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The web content service proxy
        /// </summary>
        private IWebContentServiceProxy _webContentService;

        /// <summary>
        ///The user setting service proxy
        /// </summary>
        private IUserSettingServiceProxy _userSettingService;

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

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
        /// User setting service 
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

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILoggingManager LogManager
        {
            get { return _logManager ?? (_logManager = new LoggingManager()); }
            set { _logManager = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Rendering generate password password view
        /// </summary>
        /// <param name="src">The source.</param>
        /// <param name="tk">The tk.</param>
        /// <param name="u">The u.</param>
        /// <returns>
        /// Return Action result for Generate password view.
        /// </returns>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "u"), SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src"), SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "tk")]
        [QueryStringChecksumValidator]
        public ActionResult Index(string src, string tk, string u)
        {
            GeneratePasswordViewModel model;
            var userId = 0;
            var generatePasswordContent = WebContentService.GetWebContentByKey(ContentKey.GeneratePasswordContent);
            ViewBag.GeneratePasswordContent = generatePasswordContent;
            if (!string.IsNullOrWhiteSpace(src))
            {
                string status = null;
                model = new GeneratePasswordViewModel();
                if (!string.IsNullOrWhiteSpace(u))
                {
                    if (!string.IsNullOrWhiteSpace(tk))
                    {
                        var result = Decrypt(tk);
                        if (result.Item2 != null && result.Item1 == null)
                        {
                            return View(result.Item2);
                        }
                        if (!string.IsNullOrWhiteSpace(result.Item1) && Convert.ToInt32(result.Item1, CultureInfo.InvariantCulture) > 0)
                        {
                            userId = Convert.ToInt32(result.Item1, CultureInfo.InvariantCulture);
                            var email = UserSettingService.GetEmailByUserId(userId);
                            const string pattern = @"(?<=[\w]{1})[\w-\._\+%]*(?=[\w]{0}@)";
                            model.Email = !string.IsNullOrWhiteSpace(email) ? Regex.Replace(email, pattern, m => new string('*', m.Length), RegexOptions.None, TimeSpan.FromSeconds(60)) : string.Empty;
                        }
                    }
                    var resultData = Decrypt(u);
                    if (resultData.Item2 != null && resultData.Item1 == null)
                    {
                        return View(resultData.Item2);
                    }
                    if (UserSettingService.Verify(userId, resultData.Item1))
                    {
                        model.IsViewGeneratePasswordButton = true;
                    }
                    else
                    {
                        status = ResponseStatus.LinkExpired;
                    }
                }
                else
                {
                    status = ResponseStatus.LinkExpired;
                }
                if (!string.IsNullOrWhiteSpace(status) && status.Equals(ResponseStatus.LinkExpired, StringComparison.Ordinal))
                {
                    model = SetActionMessage(TextResources.GeneratePasswordLinkExpiredMain, TextResources.GeneratePasswordLinkExpiredSub, MessageType.Error, string.Empty);
                }
            }
            else
            {
                model = SetActionMessage(TextResources.InvalidQueryStringMain, TextResources.InvalidQueryStringMain, MessageType.Error, string.Empty);
            }
            return View(model);
        }

        /// <summary>
        /// Submit event of generate password view model view.
        /// </summary>
        /// <returns>
        /// Return Action result for generate password view model.
        /// </returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(Model.GeneratePasswordRequest generatePasswordModel)
        {
            var generatePasswordContent = WebContentService.GetWebContentByKey(ContentKey.GeneratePasswordContent);
            ViewBag.GeneratePasswordContent = generatePasswordContent;
            if (string.IsNullOrWhiteSpace(generatePasswordModel.EncryptedEmailAddress))
            {
                return View("Index", GetResponseStatusMessage(ResponseStatus.Invalid));
            }
            if (string.IsNullOrWhiteSpace(generatePasswordModel.UniqueId))
            {
                return View("Index", GetResponseStatusMessage(ResponseStatus.LinkExpired));
            }
            var userId = 0;
            var encryptEmail = generatePasswordModel.EncryptedEmailAddress;
            if (!string.IsNullOrWhiteSpace(generatePasswordModel.Token))
            {
                var result = Decrypt(generatePasswordModel.Token);
                if (result.Item2 != null && result.Item1 == null)
                {
                    return View("Index", result.Item2);
                }
                if (!string.IsNullOrWhiteSpace(result.Item1) && Convert.ToInt32(result.Item1, CultureInfo.InvariantCulture) > 0)
                {
                    userId = Convert.ToInt32(result.Item1, CultureInfo.InvariantCulture);
                }
            }
            var resultData = Decrypt(generatePasswordModel.UniqueId);
            if (resultData.Item2 != null && resultData.Item1 == null)
            {
                return View("Index", resultData.Item2);
            }
            if (UserSettingService.Verify(userId, resultData.Item1))
            {
                var generatePasswordRequest = new GeneratePasswordRequest
                {
                    UniqueId = resultData.Item1,
                    UserId = userId,
                    EncryptEmail = encryptEmail,
                    EmailTemplateData = new EmailTemplate
                    {
                        GlobalPlaceholders = EmailTemplateManager.GlobalPlaceholder
                    }
                };
                var model = GetResponseStatusMessage(UserSettingService.GeneratePassword(generatePasswordRequest));
                return View("Index", model);
            }
            return View("Index", GetResponseStatusMessage(ResponseStatus.LinkExpired));
        }


        /// <summary>
        /// Sets the action message.
        /// </summary>
        /// <param name="mainMessage">The main message.</param>
        /// <param name="subMessage">The sub message.</param>
        /// <param name="messageType">Type of the message.</param>
        /// <param name="errorId">The error identifier.</param>
        /// <returns>
        /// Returns Generate Password View Model
        /// </returns>
        private static GeneratePasswordViewModel SetActionMessage(string mainMessage, string subMessage, MessageType messageType, string errorId)
        {
            var model = new GeneratePasswordViewModel
            {
                PublicActionMessage = new PublicActionMessageViewModel
                {
                    MessageMain = mainMessage,
                    MessageSub = subMessage,
                    MessageType = messageType,
                    ErrorId = errorId
                }
            };
            return model;
        }

        /// <summary>
        /// Decrypts the specified value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns Generate Password View Model and string
        /// </returns>
        private Tuple<string, GeneratePasswordViewModel> Decrypt(string value)
        {
            string decryptedValue = null;
            var model = new GeneratePasswordViewModel();
            try
            {
                decryptedValue = CryptoServiceProvider.DecryptAES(value).Trim();
            }
            catch (FormatException ex)
            {
                var errorId = LoggingManager.AddErrorId(ex);
                model = SetActionMessage(TextResources.InvalidEmailLinkMain, TextResources.InvalidEmailLinkSub, MessageType.Error, errorId);
                LogManager.LogException(ex, ControllerContext.HttpContext);
            }
            catch (CryptographicException ex)
            {
                var errorId = LoggingManager.AddErrorId(ex);
                model = SetActionMessage(TextResources.InvalidEmailLinkMain, TextResources.InvalidEmailLinkSub, MessageType.Error, errorId);
                LogManager.LogException(ex, ControllerContext.HttpContext);

            }
            return new Tuple<string, GeneratePasswordViewModel>(decryptedValue, model);
        }

        /// <summary>
        /// Gets the response status message.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <returns>
        /// Return action message model as per status.
        /// </returns>
        private static GeneratePasswordViewModel GetResponseStatusMessage(string status)
        {
            if (status.Equals(ResponseStatus.LinkExpired, StringComparison.Ordinal))
            {
                return SetActionMessage(TextResources.GeneratePasswordLinkExpiredMain, TextResources.GeneratePasswordLinkExpiredSub, MessageType.Error, string.Empty);
            }
            if (status.Equals(ResponseStatus.UserNotFound, StringComparison.Ordinal))
            {
                return SetActionMessage(TextResources.UserNotFoundMain, TextResources.UserNotFoundSub, MessageType.Error, string.Empty);
            }
            if (status.Equals(ResponseStatus.InvalidEmail, StringComparison.Ordinal))
            {
                return SetActionMessage(TextResources.InvalidQueryStringMain, TextResources.InvalidQueryStringMain, MessageType.Error, string.Empty);
            }
            if (status.Equals(ResponseStatus.Invalid, StringComparison.Ordinal))
            {
                return SetActionMessage(TextResources.InvalidQueryStringMain, TextResources.InvalidQueryStringMain, MessageType.Error, string.Empty);
            }
            if (status.Equals(ResponseStatus.Success, StringComparison.Ordinal))
            {
                return SetActionMessage(TextResources.GeneratePasswordSuccessfulSubmissionMain, TextResources.GeneratePasswordSuccessfulSubmissionSub, MessageType.Success, string.Empty);
            }
            return new GeneratePasswordViewModel();
        }

        #endregion

    }
}