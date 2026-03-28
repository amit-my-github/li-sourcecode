using LI.BusinessLayer.Company;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.Core.Common.Constants;
using LI.Core.Common.RegularExpressions;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace LI.BusinessLayer.User
{

    /// <summary>
    /// Send mail for unblock user class
    /// </summary>
    public class PasswordMailSender : BusinessBase, IPasswordMailSender
    {
        #region Member variables

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The user list provider
        /// </summary>
        private readonly IUserListProvider _userListProvider;

        /// <summary>
        /// The company detail
        /// </summary>
        private readonly ICompanyDetail _companyDetail;

        /// <summary>
        /// The user detail provider
        /// </summary>
        private readonly IUserDetailProvider _userDetailProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PasswordMailSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="userListProvider">The user list provider.</param>
        /// <param name="companyDetail">The company detail.</param>
        /// <param name="userDetailProvider">The user detail provider.</param>
        public PasswordMailSender(string subSiteCode, IMailManager mailManager, IUserListProvider userListProvider, ICompanyDetail companyDetail, IUserDetailProvider userDetailProvider)
        {
            _mailManager = mailManager;
            _userListProvider = userListProvider;
            _companyDetail = companyDetail;
            _userDetailProvider = userDetailProvider;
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
            _userListProvider.SubSiteCode = subSiteCode;
            _companyDetail.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _mailManager.UiCultureCode = uiCultureCode;
            _userListProvider.UiCultureCode = uiCultureCode;
            _companyDetail.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the specified password mail information.
        /// </summary>
        /// <param name="passwordMailInfo">The password mail information.</param>
        /// <returns>
        /// Returns true if mail is sent successfully, otherwise returns false.
        /// </returns>
        public bool Send(PasswordMailInfo passwordMailInfo)
        {
            var siteCode = SubSiteCode;
            if (passwordMailInfo == null)
            {
                return false;
            }
            if (passwordMailInfo.SiteCodeList != null && passwordMailInfo.SiteCodeList.Count > 0)
            {
                var siteInformationDto = passwordMailInfo.SiteCodeList.OrderBy(x => x.Name).FirstOrDefault();
                siteCode = siteInformationDto != null ? siteInformationDto.Code : siteCode;
            }

            var templatePlaceHolders = new Dictionary<string, string>
                {
                    {
                        Core.Common.Constants.Placeholder.UserEmail,
                        passwordMailInfo.User.Email
                    }
                };
            var userCultureCode = _userDetailProvider.GetLanguage(passwordMailInfo.User.UserId);
            templatePlaceHolders.Add(Core.Common.Constants.Placeholder.Password, passwordMailInfo.Password);
            string templateKey;
            if (_companyDetail.IsCustomerSsoEnabled(passwordMailInfo.User.CompanyId, passwordMailInfo.User.SsoStatus))
            {
                if (passwordMailInfo.SsoPasswordGenerated && passwordMailInfo.IsUnblockUser)
                {
                    return SendMail(passwordMailInfo.User, Core.Common.Constants.Template.UserGeneratePassword, templatePlaceHolders, string.Empty, siteCode, userCultureCode);
                }
                templateKey = Core.Common.Constants.Template.SsoUnblockUser;
            }
            else
            {
                templateKey = Core.Common.Constants.Template.UserUnblockAccount;
            }
            return passwordMailInfo.IsUnblockUser ? SendMail(passwordMailInfo.User, templateKey, templatePlaceHolders, string.Empty, siteCode, userCultureCode) : SendMail(passwordMailInfo.User, Core.Common.Constants.Template.UserGeneratePassword, templatePlaceHolders, string.Empty, siteCode, userCultureCode);
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="templateKey">The template key.</param>
        /// <param name="templatePlaceholders">The template placeholders.</param>
        /// <param name="subject">The subject.</param>
        /// <param name="siteCode">The site code.</param>
        /// <param name="userCultureCode">The user culture code.</param>
        /// <returns>
        /// Returns true if mail is sent successfully, otherwise returns false.
        /// </returns>
        private bool SendMail(AppUser user, string templateKey, Dictionary<string, string> templatePlaceholders, string subject, string siteCode, string userCultureCode)
        {
            var emailRegex = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
            if (emailRegex.IsMatch(user.Email))
            {
                _mailManager.TemplateKey = templateKey;
                _mailManager.TemplatePlaceholders = templatePlaceholders;
                _mailManager.Subject = subject;
                if (!string.IsNullOrWhiteSpace(userCultureCode))
                {
                    _mailManager.UiCultureCode = userCultureCode;
                }
                _mailManager.SetTemplate();

                var mailData = new MailData
                {
                    FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, siteCode),
                    FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, siteCode),
                    IsHtmlBody = true,
                    ToEmail = user.Email.Trim()
                };

                if (_companyDetail.IsMailToCompanyAdminsRequired(user.CompanyId))
                {
                    var companyAdminEmails = GetCompanyAdminEmailDetailsByUserEmail(user.Email);
                    if (!string.IsNullOrWhiteSpace(companyAdminEmails))
                    {
                        mailData.Bcc = companyAdminEmails;
                    }
                }

                return _mailManager.SendMail(mailData);
            }
            return false;
        }

        /// <summary>
        /// Gets the company admin email details by user email.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns combined company admin email addresses
        /// </returns>
        private string GetCompanyAdminEmailDetailsByUserEmail(string emailAddress)
        {
            var companyAdminEmailList = _userListProvider.GetCompanyAdminEmailDetailsByUserEmail(emailAddress);
            var comanyAdminEmails = string.Empty;
            if (companyAdminEmailList != null && companyAdminEmailList.Any())
            {
                comanyAdminEmails = companyAdminEmailList.Aggregate(comanyAdminEmails, (current, email) => string.Concat(current, email, ','));
                return comanyAdminEmails.Substring(0, comanyAdminEmails.LastIndexOf(','));
            }
            return string.Empty;
        }

        #endregion
    }

}