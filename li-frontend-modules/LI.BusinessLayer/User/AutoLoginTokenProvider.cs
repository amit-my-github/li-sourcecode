using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Automatic login token provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAutoLoginTokenProvider" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    public class AutoLoginTokenProvider : BusinessBase, IAutoLoginTokenProvider
    {

        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoLoginTokenProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public AutoLoginTokenProvider(string subSiteCode, IAppUserRepository appUserRepository)
        {
            _appUserRepository = appUserRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Determines whether the specified user identifier is authorized.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return authorization status
        /// </returns>
        public string IsAuthorized(int userId)
        {
            var message = ResponseStatus.Invalid;
            if (userId > 0)
            {
                message = ValidateUser(_appUserRepository.GetUserDetailToGenerateAutoLoginToken(userId,null), false);
            }
            return message;
        }

        /// <summary>
        /// Verifies the specified user identifier and update first log on.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return user email address with status.
        /// </returns>
        public AutoLogOnResponse VerifyAndUpdateFirstLogOn(int userId)
        {
            var response = new AutoLogOnResponse {Status = ResponseStatus.NotFound};
            if (userId > 0)
            {
                var authorizedUserEmailAddress = _appUserRepository.GetAutoLoginUserEmail(userId);
                if (!string.IsNullOrWhiteSpace(authorizedUserEmailAddress))
                {
                    response.EmailAddress = authorizedUserEmailAddress;
                    response.Status = ResponseStatus.Success;
                    _appUserRepository.UpdateFirstLogOnDate(userId);
                }
            }
            return response;
        }

        /// <summary>
        /// Validates the user.
        /// </summary>
        /// <param name="userInformation">The user information.</param>
        /// <param name="isAutoLoginUser">if set to <c>true</c> then validate existing user for automatic login.</param>
        /// <returns>
        /// Returns validation status
        /// </returns>
        public string ValidateUser(AppUserDTO userInformation, bool isAutoLoginUser)
        {
            var message = ResponseStatus.UserNotFound;
            if (userInformation != null)
            {
                message = string.Empty;
                if (userInformation.CompanyContractStart > DateTime.Today)
                {
                    message = ResponseStatus.LogOnBeforeContract;
                }
                else if (userInformation.CompanyContractEnd.HasValue && userInformation.CompanyContractEnd.Value < DateTime.Today)
                {
                    message = ResponseStatus.LogOnAfterContract;
                }
                else if (userInformation.StartDate.HasValue && userInformation.StartDate.Value > DateTime.Today)
                {
                    message = ResponseStatus.LogOnBeforeUserContract;
                }
                else if (userInformation.EndDate.HasValue && userInformation.EndDate.Value < DateTime.Today)
                {
                    message = ResponseStatus.LogOnAfterUserContract;
                }
                else if (!isAutoLoginUser && !userInformation.AllowToLoginViaAutoLoginToken)
                {
                    message = ResponseStatus.NotAllowedToLoginViaAutoLoginToken; 
                    
                }
                else if (!isAutoLoginUser && !userInformation.AllowToGenerateAutoLoginToken)
                {
                    message = ResponseStatus.NotAllowedToGenerateAutoLoginToken;
                }
                else if (isAutoLoginUser && string.Equals(userInformation.Status, UserStatusCode.Blocked, StringComparison.OrdinalIgnoreCase))
                {
                    message = ResponseStatus.AccountBlocked;
                }
                else if (isAutoLoginUser && string.Equals(userInformation.Status, UserStatusCode.Deactivated, StringComparison.OrdinalIgnoreCase))
                {
                    _appUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    _appUserRepository.ActivateUsers(new List<int> { userInformation.UserID }, UserStatusCode.Valid);
                }
            }
            return message;
        }

        #endregion

    }
}
