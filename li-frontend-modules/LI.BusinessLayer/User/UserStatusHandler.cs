using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security.Cryptography;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User status handler class.
    /// </summary>
    public class UserStatusHandler : BusinessBase, IUserStatusHandler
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

        /// <summary>
        /// The app user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserStatusHandler"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="authorizer">The authorizer.</param>
        /// <param name="userListParser">The user list parser.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="userDetailProvider">The user detail provider.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="sendMailForGeneratePassword">The send mail for generate password.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        public UserStatusHandler(string subSiteCode, IAppUserRepository appUserRepository, IAuthorizer authorizer, IUserListParser userListParser, ISubSiteInformation subSiteInformation, IUserDetailProvider userDetailProvider, ILogger logger, IPasswordMailSender sendMailForGeneratePassword, IAppUserRoleRepository appUserRoleRepository)
        {
            _appUserRepository = appUserRepository;
            _authorizer = authorizer;
            _userListParser = userListParser;
            _subSiteInformation = subSiteInformation;
            _userDetailProvider = userDetailProvider;
            _logger = logger;
            _sendMailForGeneratePassword = sendMailForGeneratePassword;
            _appUserRoleRepository = appUserRoleRepository;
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
        /// Unblocks the user.
        /// </summary>
        /// <param name="unblockUserRequest">The unblock user request.</param>
        /// <returns>
        /// Unblock user and return unblock user response.
        /// </returns>
        public UnblockUserResponse Unblock(UnblockUserRequest unblockUserRequest)
        {
            if (unblockUserRequest == null)
            {
                return new UnblockUserResponse { Status = ResponseStatus.Failure };
            }
            if (!_authorizer.AuthorizeEditUserAccess(unblockUserRequest.LoggedInUserId, unblockUserRequest.UserIds))
            {
                return new UnblockUserResponse { Status = ResponseStatus.NoAccess };
            }
            if (unblockUserRequest.UserIds != null && unblockUserRequest.UserIds.Any())
            {
                var userList = _userListParser.ParseUsersWithSsoDetails(_appUserRepository.GetUserWithSsoDetails(unblockUserRequest.UserIds));
                if (userList != null && userList.Any())
                {
                    unblockUserRequest.UserList.AddRange(userList);
                    unblockUserRequest.LoggedInUserRole.AddRange(GetLoggedInUserRoles(unblockUserRequest.LoggedInUserId));
                    string password;
                    if (UnblockUser(unblockUserRequest, out password))
                    {
                        return new UnblockUserResponse { Status = ResponseStatus.Success, Password = password };
                    }
                }
            }
            return new UnblockUserResponse { Status = ResponseStatus.Failure };
        }

        /// <summary>
        /// Unblocks the user.
        /// </summary>
        /// <param name="unblockUserRequest">The unblock user request.</param>
        /// <param name="password">The password.</param>
        /// <returns>Returns true if passwords were generated, users were unblocked successfully</returns>
        private bool UnblockUser(UnblockUserRequest unblockUserRequest, out string password)
        {
            var failureCount = 0;
            password = null;
            foreach (var user in unblockUserRequest.UserList)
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
                var appUser = new LI.Data.Entity.DTO.AppUserDTO { UserID = user.UserId, Password = user.Password, Status = user.UserStatus, InvLogOnCount = 0, IsSsoPasswordGenerated = user.IsSsoPasswordGenerated, IsUpdateSsoUserLastActivateDate = user.IsUpdateSsoUserLastActivateDate };
                _appUserRepository.UpdateUserDetailsForGeneratedPassword(appUser);
                var siteDetails = _subSiteInformation.GetSiteByCode(SubSiteCode);
                var logData = new ApplicationUsageLog
                {
                    UserId = appUser.UserID,
                    EventId = EventType.UnblockUser,
                    ChangesMade = string.Concat("UnBlock the User - ", string.IsNullOrEmpty(user.FinalEmail) ? user.Email : user.FinalEmail),
                    Timestamp = DateTime.Now,
                    ChangesMadeByUserId = unblockUserRequest.LoggedInUserId,
                    SubSiteId = siteDetails?.ID ?? 0
                };
                _logger.LogApplicationUsage(logData);
                var siteCodeList = _userDetailProvider.GetAccessibleSitesForUser(user.UserId);
                var passwordMailInfo = new PasswordMailInfo
                {
                    LoggedInUserRole = unblockUserRequest.LoggedInUserRole,
                    User = user,
                    Password = newPassword,
                    SiteCodeList = siteCodeList,
                    IsUnblockUser = true
                };
                var userSsoDetails = _appUserRepository.GetUserSsoDetails(user.UserId);
                if (userSsoDetails != null && userSsoDetails.IsSsoPasswordGenerated.HasValue && userSsoDetails.IsSsoPasswordGenerated.Value && AllowPasswordGeneration(userSsoDetails.SsoPasswordGeneration, userSsoDetails.IsAllowUserLevelPasswordGeneration.HasValue && userSsoDetails.IsAllowUserLevelPasswordGeneration.Value))
                {
                    passwordMailInfo.SsoPasswordGenerated = true;
                }
                if (!_sendMailForGeneratePassword.Send(passwordMailInfo))
                {
                    failureCount++;
                }
                if (unblockUserRequest.CallFromUserEdit)
                {
                    password = newPassword;
                }
            }
            return failureCount == 0;
        }

        /// <summary>
        /// Gets the logged in user roles.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>Returns loggedin user roles.</returns>
        private ICollection<string> GetLoggedInUserRoles(int loggedInUserId)
        {
            return _appUserRoleRepository.GetUserRolesByUserId(loggedInUserId);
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

        /// <summary>
        /// Processes the log off stuff.
        /// </summary>
        /// <param name="logOffRequest">The log off request.</param>
        /// <returns>Returns Log off response</returns>
        public LogOffResponse ProcessLogOffStuff(LogOffRequest logOffRequest)
        {
            LogOffResponse logOffResponse = null;
            if (logOffRequest != null && logOffRequest.UserId > 0)
            {
                logOffResponse = new LogOffResponse();
                switch (logOffRequest.LogOffMode.ToUpper(CultureInfo.CurrentCulture))
                {
                    case "Y":
                        UpdateUserActiveStatus(logOffRequest.UserId, UserActiveStatusCode.NotLoggedIn);
                        var securityLog = new SecurityLog
                        {
                            EventId = EventType.LogOff,
                            Timestamp = DateTime.Now,
                            UserId = logOffRequest.UserId,
                            SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID
                        };
                        _logger.LogSecurity(securityLog);
                        logOffResponse.Status = ResponseStatus.Success;
                        break;

                    case "S":
                        UpdateUserActiveStatus(logOffRequest.UserId, UserActiveStatusCode.NotLoggedIn);
                        //Logging security - explicit logoff : Session Expiry
                        if (logOffRequest.IsOriginatedFromApp)
                        {
                            var logOfSecurity = new SecurityLog
                            {
                                EventId = EventType.SessionExpiryLogOff,
                                Timestamp = DateTime.Now,
                                UserId = logOffRequest.UserId,
                                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID
                            };
                            _logger.LogSecurity(logOfSecurity);
                        }
                        logOffResponse.Status = ResponseStatus.Success;
                        break;
                    case "F":
                        //Logging security - force logout by application
                        var logSecurity = new SecurityLog
                        {
                            EventId = EventType.ForceLogOffByApplication,
                            Timestamp = DateTime.Now,
                            UserId = logOffRequest.UserId,
                            SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID
                        };
                        _logger.LogSecurity(logSecurity);
                        logOffResponse.Status = ResponseStatus.Success;
                        logOffResponse.LoggedOnAnotherPC = true;
                        break;
                }
            }
            return logOffResponse;
        }

        /// <summary>
        /// Forces the log off.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void ForceLogOff(int userId)
        {
            UpdateUserActiveStatus(userId, UserActiveStatusCode.NotLoggedIn);
            var securityLog = new SecurityLog
            {
                Timestamp = DateTime.Now,
                UserId = userId,
                EventId = EventType.SsoUserLogOff,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID
            };
            _logger.LogSecurity(securityLog);
        }

        /// <summary>
        /// Updates the user active status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="activeStatus">The active status.</param>
        private void UpdateUserActiveStatus(int userId, string activeStatus)
        {
            _appUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _appUserRepository.UpdateActiveStatus(userId, activeStatus);
        }

        #endregion
    }
}
