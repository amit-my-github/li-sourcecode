using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Core.Security.Cryptography;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Account validator class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAccountValidator" />
    public class AccountValidator : BusinessBase, IAccountValidator
    {
        #region Member variables

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountValidator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public AccountValidator(string subSiteCode, IMailManager mailManager, ILogger logger, ISubSiteInformation subSiteInformation, IAppUserRepository appUserRepository)
        {
            _mailManager = mailManager;
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            _appUserRepository = appUserRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _mailManager.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _mailManager.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the account validation mail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string SendAccountValidationMail(AccountValidationMailRequest request)
        {
            var status = ResponseStatus.Invalid;
            if (request != null && !string.IsNullOrWhiteSpace(request.Email))
            {
                request.Email = request.Email.Trim();
                var user = _appUserRepository.GetUserDetailsByEmailId(request.Email);
                if (user != null)
                {
                    var queryParameter = new Dictionary<string, string> { { "u", CryptoServiceProvider.EncryptAES(user.UserID.ToString(CultureInfo.InvariantCulture)) }, { "ts", CryptoServiceProvider.EncryptAES(DateTime.UtcNow.ToString(CultureInfo.InvariantCulture)) } };
                    var url = string.Format(CultureInfo.InvariantCulture, "{0}?{1}", request.AccountValidationLink, QueryStringValidator.GetQueryStringWithChecksum(queryParameter));
                    var templatePlaceholder = new Dictionary<string, string>
                    {
                        {Core.Common.Constants.Placeholder.AccountValidationLink, url}
                    };
                    _mailManager.TemplateKey = Core.Common.Constants.Template.AccountValidation;
                    _mailManager.TemplatePlaceholders = templatePlaceholder;
                    _mailManager.GlobalPlaceholders = request.EmailTemplateData.GlobalPlaceholders.HasItem() ? request.EmailTemplateData.GlobalPlaceholders : null;
                    _mailManager.SetTemplate();
                    var mailData = new MailData
                    {
                        FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                        FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode),
                        IsHtmlBody = true,
                        ToEmail = request.Email
                    };
                    var result = _mailManager.SendMail(mailData);
                    if (result)
                    {
                        LogSecurityEvent(new SecurityLog { EventId = EventType.AccountValidationEmailSent, UserId = user.UserID, CompanyId = user.CompID, Remark = request.Email });
                        status = ResponseStatus.Success;
                    }
                }
            }
            return status;
        }

        /// <summary>
        /// Sets as valid user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string SetAsValidUser(int userId)
        {
            var status = ResponseStatus.UserNotFound;
            if(userId > 0)
            {
                var companyId = _appUserRepository.GetCompanyId(userId);
                if (companyId.HasValue)
                {
                    _appUserRepository.UpdateAccountValidationDate(userId);
                    LogSecurityEvent(new SecurityLog { EventId = EventType.AccountValidationSuccess, UserId = userId, CompanyId = companyId });
                    return ResponseStatus.Success;
                }
            }
            LogSecurityEvent(new SecurityLog { EventId = EventType.AccountValidationFail, UserId = userId, Remark = "User not found" });
            return status;
        }

        /// <summary>
        /// Logs the security event.
        /// </summary>
        /// <param name="logData">The log data.</param>
        private void LogSecurityEvent(SecurityLog logData)
        {
            logData.Timestamp = DateTime.Now;
            logData.SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
            _logger.LogSecurity(logData);
        }

        #endregion
    }
}
