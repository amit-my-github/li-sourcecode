using LI.Model.BusinessModel.SubSite;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// User setting service proxy class
    /// </summary>
    public class UserSettingServiceProxy : ServiceProxyBase, IUserSettingServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserSettingServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public UserSettingServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/User/UserSetting/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Resets the password.
        /// </summary>
        /// <param name="resetPasswordData">The reset password data.</param>
        /// <returns>
        /// Return true if user status is 'U' else false
        /// </returns>
        public bool ResetPassword(ResetPasswordRequest resetPasswordData)
        {
            return MakeRequest<bool, ResetPasswordRequest>("ResetPassword", ServiceRequestType.Post, resetPasswordData);
        }

        /// <summary>
        /// Updates the user details.
        /// </summary>
        /// <param name="userInformationData">The user data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string UpdateUserInformation(UpdateUserInformationRequest userInformationData)
        {
            return MakeRequest<string, UpdateUserInformationRequest>("UpdateUserInformation", ServiceRequestType.Post, userInformationData);
        }

        /// <summary>
        /// Gets the password.
        /// </summary>
        /// <param name="forgotPasswordRequest">The forgot password request.</param>
        /// <returns>
        /// Returns Forgot password response
        /// </returns>
        public ForgotPasswordResponse GetPassword(ForgotPasswordRequest forgotPasswordRequest)
        {
            return MakeRequest<ForgotPasswordResponse, ForgotPasswordRequest>("GetPassword", ServiceRequestType.Post, forgotPasswordRequest);
        }

        /// <summary>
        /// Generate password.
        /// </summary>
        /// <param name="generatePasswordRequest">The generate password request.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string GeneratePassword(GeneratePasswordRequest generatePasswordRequest)
        {
            return MakeRequest<string, GeneratePasswordRequest>("GeneratePassword", ServiceRequestType.Post, generatePasswordRequest);
        }

        /// <summary>
        /// Gets user session detail.
        /// </summary>
        /// <param name="userSessionDetailRequest">The user session detail request.</param>
        /// <returns>
        /// Returns User session detail
        /// </returns>
        public UserSessionDetail GetUserSessionDetail(UserSessionDetailRequest userSessionDetailRequest)
        {
            return MakeRequest<UserSessionDetail, UserSessionDetailRequest>("GetUserSessionDetail", ServiceRequestType.Post, userSessionDetailRequest);
        }

        /// <summary>
        /// Gets accessible sub sites.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns sub sites
        /// </returns>
        public List<SubSiteInformation> GetAccessibleSubSites(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<List<SubSiteInformation>>("GetAccessibleSubSites", queryParam);
        }

        /// <summary>
        /// Gets email verification status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Boolean to indicate whether email address is verified
        /// </returns>
        public bool GetEmailVerificationStatus(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<bool>("GetEmailVerificationStatus", queryParam);
        }

        /// <summary>
        /// Gets the user session detail after site selection.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns User session detail
        /// </returns>
        public UserSessionDetail GetUserSessionDetailAfterSiteSelection(int userId, int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<UserSessionDetail>("GetUserSessionDetailAfterSiteSelection", queryParam);
        }
        
        /// <summary>
        /// Gets the user profile.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns User profile response
        /// </returns>
        public UserProfileResponse GetUserProfile(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId",userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<UserProfileResponse>("GetUserProfile", queryParam);
        }

        /// <summary>
        /// Updates the user profile.
        /// </summary>
        /// <param name="updateUserProfileRequest">The update user profile request.</param>
        /// <returns>
        /// Returns Update user profile response
        /// </returns>
        public UpdateUserProfileResponse UpdateUserProfile(UpdateUserProfileRequest updateUserProfileRequest)
        {
            return MakeRequest<UpdateUserProfileResponse, UpdateUserProfileRequest>("UpdateUserProfile", ServiceRequestType.Post, updateUserProfileRequest);
        }

        /// <summary>
        /// Updates the user email.
        /// </summary>
        /// <param name="emailVerificationRequest">The email verification request.</param>
        /// <returns>
        /// Return user status
        /// </returns>
        public string UpdateUserEmail(EmailVerificationRequest emailVerificationRequest)
        {
            return MakeRequest<string, EmailVerificationRequest>("UpdateUserEmail", ServiceRequestType.Post, emailVerificationRequest);
        }

        /// <summary>
        /// Changes the password.
        /// </summary>
        /// <param name="changePasswordRequest">The change password request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string ChangePassword(ChangePasswordRequest changePasswordRequest)
        {
            return MakeRequest<string, ChangePasswordRequest>("ChangePassword", ServiceRequestType.Post, changePasswordRequest);

        }

        /// <summary>
        /// Updates the last activity.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void UpdateLastActivity(UpdateUserStatusRequest requestData)
        {
            MakeRequest<string, UpdateUserStatusRequest>("UpdateLastActivity", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the last activity.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns last activity date
        /// </returns>
        public DateTime? GetLastActivity(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<DateTime?>("GetLastActivity", queryParam);
        }

        /// <summary>
        /// Gets the user terms and conditions status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return change password response class
        /// </returns>
        public ChangePasswordResponse GetUserTermsAndConditionsStatus(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ChangePasswordResponse>("GetUserTermsAndConditionsStatus", queryParam);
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
            return MakeRequest<string, AccountValidationMailRequest>("SendAccountValidationMail", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Verifies the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="token">The token.</param>
        /// <returns>
        /// Returns true if link is valid otherwise false
        /// </returns>
        public bool Verify(int userId, string token)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"token", token}
                };
            return GetRequest<bool>("Verify", queryParam);
        }

        /// <summary>
        /// Gets the email by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns email by userid
        /// </returns>
        public string GetEmailByUserId(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<string>("GetEmailByUserId", queryParam);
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
            return MakeRequest<string, int>("SetAsValidUser", ServiceRequestType.Post, userId);
        }

        #endregion
    }
}
