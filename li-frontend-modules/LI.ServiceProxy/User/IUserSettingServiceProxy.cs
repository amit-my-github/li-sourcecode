using LI.Model.BusinessModel.SubSite;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// Interface for the user setting service proxy.
    /// </summary>
    public interface IUserSettingServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Resets the password.
        /// </summary>
        /// <param name="resetPasswordData">The reset password data.</param>
        /// <returns>
        /// Return true if user status is 'U' else false
        /// </returns>
        bool ResetPassword(ResetPasswordRequest resetPasswordData);

        /// <summary>
        /// Update user details.
        /// </summary>
        /// <param name="userInformationData">The user data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string UpdateUserInformation(UpdateUserInformationRequest userInformationData);

        /// <summary>
        /// Generate password.
        /// </summary>
        /// <param name="generatePasswordRequest">The generate password request.</param>
        /// <returns>
        /// Returns response status 
        /// </returns>
        string GeneratePassword(GeneratePasswordRequest generatePasswordRequest);

        /// <summary>
        /// Gets the password.
        /// </summary>
        /// <param name="forgotPasswordRequest">The forgot password request.</param>
        /// <returns>
        /// Returns Forgot password response
        /// </returns>
        ForgotPasswordResponse GetPassword(ForgotPasswordRequest forgotPasswordRequest);

        /// <summary>
        /// Gets the user session detail.
        /// </summary>
        /// <param name="userSessionDetailRequest">The user session detail request.</param>
        /// <returns>
        /// Returns User session detail
        /// </returns>
        UserSessionDetail GetUserSessionDetail(UserSessionDetailRequest userSessionDetailRequest);

        /// <summary>
        /// Gets the accessible sub sites.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns sub sites
        /// </returns>
        List<SubSiteInformation> GetAccessibleSubSites(int userId);

        /// <summary>
        /// Gets the email verification status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Boolean to indicate whether email address is verified
        /// </returns>
        bool GetEmailVerificationStatus(int userId);


        /// <summary>
        /// Gets the user session detail after site selection.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns User session detail
        /// </returns>
        UserSessionDetail GetUserSessionDetailAfterSiteSelection(int userId, int companyId);
        
        /// <summary>
        /// Gets the user profile.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns User profile response
        /// </returns>
        UserProfileResponse GetUserProfile(int userId);

        /// <summary>
        /// Updates the user profile.
        /// </summary>
        /// <param name="updateUserProfileRequest">The update user profile request.</param>
        /// <returns>
        /// Returns Update user profile response
        /// </returns>
        UpdateUserProfileResponse UpdateUserProfile(UpdateUserProfileRequest updateUserProfileRequest);


        /// <summary>
        /// Updates the user email.
        /// </summary>
        /// <param name="emailVerificationRequest">The email verification request.</param>
        /// <returns>
        /// Return user status
        /// </returns>
        string UpdateUserEmail(EmailVerificationRequest emailVerificationRequest);

        /// <summary>
        /// Changes the password.
        /// </summary>
        /// <param name="changePasswordRequest">The change password request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string ChangePassword(ChangePasswordRequest changePasswordRequest);

        /// <summary>
        /// Updates the last activity.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void UpdateLastActivity(UpdateUserStatusRequest requestData);

        /// <summary>
        /// Gets the user terms and conditions status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return change password response class
        /// </returns>
        ChangePasswordResponse GetUserTermsAndConditionsStatus(int userId);

        /// <summary>
        /// Sends the account validation mail.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SendAccountValidationMail(AccountValidationMailRequest request);

        /// <summary>
        /// Verifies the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="token">The token.</param>
        /// <returns>
        /// Returns true if link is valid otherwise false
        /// </returns>
        bool Verify(int userId, string token);

        /// <summary>
        /// Gets the email by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns email by userid
        /// </returns>
        string GetEmailByUserId(int userId);

        /// <summary>
        /// Gets the last activity.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns last activity date
        /// </returns>
        DateTime? GetLastActivity(int userId);

        /// <summary>
        /// Sets as valid user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SetAsValidUser(int userId);

        #endregion
    }
}
