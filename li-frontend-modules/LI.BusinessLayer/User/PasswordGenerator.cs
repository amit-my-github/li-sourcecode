using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security.Cryptography;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Password generator class.
    /// </summary>
    public class PasswordGenerator : BusinessBase, IPasswordGenerator
    {

        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The authorizer
        /// </summary>
        private readonly IAuthorizer _authorizer;

        /// <summary>
        /// The user list parser
        /// </summary>
        private readonly IUserListParser _userListParser;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The _user detail provider
        /// </summary>
        private readonly IUserDetailProvider _userDetailProvider;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The send mail for generate password
        /// </summary>
        private readonly IPasswordMailSender _sendMailForGeneratePassword;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PasswordGenerator" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="authorizer">The authorizer.</param>
        /// <param name="userListParser">The user list parser.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="userDetailProvider">The user detail provider.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="sendMailForGeneratePassword">The send mail for generate password.</param>
        public PasswordGenerator(string subSiteCode, IAppUserRepository appUserRepository, IAuthorizer authorizer, IUserListParser userListParser, ISubSiteInformation subSiteInformation, IUserDetailProvider userDetailProvider, ILogger logger, IPasswordMailSender sendMailForGeneratePassword)
        {
            _appUserRepository = appUserRepository;
            _authorizer = authorizer;
            _userListParser = userListParser;
            _subSiteInformation = subSiteInformation;
            _userDetailProvider = userDetailProvider;
            _logger = logger;
            _sendMailForGeneratePassword = sendMailForGeneratePassword;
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
            _authorizer.SubSiteCode = subSiteCode;
            _userListParser.SubSiteCode = subSiteCode;
            _userDetailProvider.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
            _sendMailForGeneratePassword.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _authorizer.UiCultureCode = uiCultureCode;
            _userListParser.UiCultureCode = uiCultureCode;
            _userDetailProvider.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
            _sendMailForGeneratePassword.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Generates the specified password request.
        /// </summary>
        /// <param name="passwordRequest">The password request.</param>
        /// <returns>
        /// Generate password, change it and return password response.
        /// </returns>
        public PasswordResponse Generate(PasswordRequest passwordRequest)
        {
            if (passwordRequest != null)
            {
                if (!_authorizer.AuthorizeEditUserAccess(passwordRequest.LoggedInUserId, passwordRequest.UserIds))
                {
                    return new PasswordResponse { Status = ResponseStatus.NoAccess };
                }
                if (passwordRequest.UserIds != null && passwordRequest.UserIds.Any())
                {
                    var userList = _userListParser.ParseUsersWithSsoDetails(_appUserRepository.GetUserWithSsoDetails(passwordRequest.UserIds) as List<AppUserDTO>);
                    if (userList != null && userList.Any())
                    {
                        passwordRequest.UserList.AddRange(userList);
                        if (GeneratePassword(passwordRequest, out string password))
                        {
                            return new PasswordResponse { Status = ResponseStatus.Success, Password = password };
                        }                            
                    }
                }
            }
            return new PasswordResponse { Status = ResponseStatus.Failure };
        }

        /// <summary>
        /// Sso user password generation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        public void SsoUserPasswordGeneration(int userId, string password)
        {
            if (userId > 0 && !string.IsNullOrWhiteSpace(password))
            {
                _appUserRepository.SsoUserPasswordGeneration(userId, CryptoServiceProvider.CreatePbkdf2Hash(password));
                var log = new SecurityLog
                {
                    EventId = EventType.UserAccountNewPasswordGenerated,
                    UserId = userId,
                    Timestamp = DateTime.Now,
                    SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID
                };
                _logger.LogSecurity(log);
            }
        }

        /// <summary>
        /// Generates the password.
        /// </summary>
        /// <param name="passwordRequest">The password request.</param>
        /// <param name="password">The password.</param>
        /// <returns>Returns true if passwords were generated, users were unblocked successfully</returns>
        private bool GeneratePassword(PasswordRequest passwordRequest, out string password)
        {
            var failureCount = 0;
            password = null;
            foreach (var user in passwordRequest.UserList)
            {
                var newPassword = Core.Text.PasswordGenerator.GeneratePassword();
                user.Password = CryptoServiceProvider.CreatePbkdf2Hash(newPassword);
                if (string.IsNullOrWhiteSpace(user.UserStatus) || (!string.Equals(user.UserStatus, UserStatusCode.NotYetActive, StringComparison.OrdinalIgnoreCase) && !string.Equals(user.UserStatus, UserStatusCode.Unconfirmed, StringComparison.OrdinalIgnoreCase)))
                {
                    user.UserStatus = UserStatusCode.Released;
                }
                var userData = _appUserRepository.GetUserStatusAndSelfServiceById(user.UserId);
                if (userData != null && userData.AllowSelfService && !string.IsNullOrWhiteSpace(userData.Status) && userData.Status == UserStatusCode.Deactivated)
                {
                    user.IsUpdateSsoUserLastActivateDate = true;
                }
                var appUser = new AppUserDTO { UserID = user.UserId, Password = user.Password, Status = user.UserStatus, InvLogOnCount = 0, IsSsoPasswordGenerated = user.IsSsoPasswordGenerated, IsUpdateSsoUserLastActivateDate = user.IsUpdateSsoUserLastActivateDate };
                _appUserRepository.UpdateUserDetailsForGeneratedPassword(appUser);
                SetSsoData(user, userData);
                var siteDetails = _subSiteInformation.GetSiteByCode(SubSiteCode);
                var logData = new ApplicationUsageLog
                {
                    UserId = appUser.UserID,
                    EventId = EventType.NewPasswordGenerated,
                    ChangesMade = string.Concat("Generate new Password for User - [", user.Email, "] UserID: ", appUser.UserID),
                    Timestamp = DateTime.Now,
                    ChangesMadeByUserId = passwordRequest.LoggedInUserId,
                    SubSiteId = siteDetails?.ID ?? 0
                };
                _logger.LogApplicationUsage(logData);
                var siteCodeList = _userDetailProvider.GetAccessibleSitesForUser(user.UserId);
                var passwordMailInfo = new PasswordMailInfo
                {
                    LoggedInUserRole = null,
                    User = user,
                    Password = newPassword,
                    SiteCodeList = siteCodeList,
                    IsUnblockUser = false
                };
                if (!_sendMailForGeneratePassword.Send(passwordMailInfo))
                {
                    failureCount++;
                }
                if (passwordRequest.CallFromUserEdit)
                {
                    password = newPassword;
                }
            }
            return failureCount == 0;
        }

        /// <summary>
        /// Sets the sso data.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="userData">The user data.</param>
        private void SetSsoData(AppUser user, AppUserDTO userData)
        {
            if (userData != null && string.Equals(userData.SubscriptionType, SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase))
            {
                var userSsoDetails = _appUserRepository.GetUserSsoDetails(user.UserId);
                if (userSsoDetails != null && !(userSsoDetails.IsIgnoreSSO.HasValue && userSsoDetails.IsIgnoreSSO.Value) && AllowPasswordGeneration(userSsoDetails.SsoPasswordGeneration, userSsoDetails.IsAllowUserLevelPasswordGeneration.HasValue && userSsoDetails.IsAllowUserLevelPasswordGeneration.Value))
                {
                    if (!(user.IsSsoPasswordGenerated.HasValue && user.IsSsoPasswordGenerated.Value))
                    {
                        _appUserRepository.SetSsoPasswordGenerated(user.UserId);
                    }
                    _appUserRepository.UpdateAccountValidationDate(user.UserId);
                }
            }
        }

        /// <summary>
        /// Allows the password generation.
        /// </summary>
        /// <param name="ssoPasswordGeneration">The sso password generation.</param>
        /// <param name="isAllowUserLevelPasswordGeneration">Allow user level password generation</param>
        /// <returns>
        /// Returns true if allow password generation enable otherwise return false
        /// </returns>
        private static bool AllowPasswordGeneration(string ssoPasswordGeneration, bool isAllowUserLevelPasswordGeneration)
        {
            return string.Equals(ssoPasswordGeneration, SsoPasswordGenerationOptions.Company) || (string.Equals(ssoPasswordGeneration, SsoPasswordGenerationOptions.User) && isAllowUserLevelPasswordGeneration);
        }

        #endregion

    }
}
