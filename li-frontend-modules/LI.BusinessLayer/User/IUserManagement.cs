using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the user management.
    /// </summary>
    public interface IUserManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Users the details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return user details data.
        /// </returns>
        UserDetails UserDetails(int userId);

        /// <summary>
        /// Updates the specified user details.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <returns>Return response status and userid.</returns>
        UserEditResponse Update(UserDetails userDetails);

        /// <summary>
        /// Adds the specified user details.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <returns>Return response status and userid.</returns>
        UserEditResponse Add(UserDetails userDetails);

        /// <summary>
        /// Registers the user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns User edit response
        /// </returns>
        UserEditResponse RegisterUser(RegistrationRequest requestData);

        /// <summary>
        /// Gets the default detail for new user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Get basic details of user when create new user.</returns>
        UserDetails GetDefaultDetailForNewUser(int companyId);

        /// <summary>
        /// Determines whether is valid edit the specified logged in user identifier.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return true if loggedin user's companyid and edit user company id are same else return false</returns>
        bool IsAccessibleUser(int? loggedInUserId, int userId);

        /// <summary>
        /// Activates the users.
        /// </summary>
        /// <param name="activateUserRequest">The activate user request.</param>
        /// <returns>Returns response status.</returns>
        string ActivateUsers(ActivateUserRequest activateUserRequest);

        /// <summary>
        /// Deletes the user guid for given user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns status as success if user guid successfully deleted otherwise not found.
        /// </returns>
        string DeleteUserGuid(ICollection<int> userIds);

        /// <summary>
        /// Checks the users belong to selected company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userIds">The user identifiers.</param>
        /// <returns>
        /// Returns true if users belong to selected company
        /// </returns>
        bool CheckUsersBelongToSelectedCompany(int companyId, string userIds);

        /// <summary>
        /// Gets the user name and company name by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user name and company name
        /// </returns>
        UserData GetNameAndCompanyNameById(int userId);

        /// <summary>
        /// Gets the departments by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of departments of specified company
        /// </returns>
        ICollection<string> GetDepartmentsByCompanyId(int companyId);

        /// <summary>
        /// Checks the user import.
        /// </summary>
        /// <param name="importUserRequest">The import user request.</param>
        /// <returns>Retuns import users</returns>
        ImportUserResponse CheckUserImport(ImportUserRequest importUserRequest);

        /// <summary>
        /// Adds the users.
        /// </summary>
        /// <param name="importUserRequest">The import user request.</param>
        /// <returns>Returns status of operation.</returns>
        string AddUsers(ImportUserRequest importUserRequest);

        /// <summary>
        /// Changes the password.
        /// </summary>
        /// <param name="changePasswordRequest">The change password request.</param>
        /// <returns>Returns the status weather password changed successfully or not</returns>
        string ChangePassword(ChangePasswordRequest changePasswordRequest);

        /// <summary>
        /// Determines whether is valid user to the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="identity">The identity.</param>
        /// <returns>
        /// True, if is valid user to the specified user identifier; otherwise, false.
        /// </returns>
        bool IsValidUser(int userId, string identity);

        /// <summary>
        /// Gets the alternative user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alternative userId
        /// </returns>
        string GetAlternativeUserId(int userId);

        /// <summary>
        /// Gets the user unique identifier by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the user uniqueId.
        /// </returns>
        string GetUserUniqueIdById(int userId);

        /// <summary>
        /// Determines whether is valid automatic log on key the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="autoLogOnKey">The automatic log on key.</param>
        /// <returns>
        /// True if is valid automatic log on key the specified user identifier; otherwise, false.
        /// </returns>
        bool IsValidAutoLogOnKey(int userId, string autoLogOnKey);

        /// <summary>
        /// Gets the user automatic log on key by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user automatic log on key
        /// </returns>
        string GetUserAutoLogOnKeyById(int userId);

        /// <summary>
        /// Gets the user terms and conditions status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Change password response
        /// </returns>
        ChangePasswordResponse GetUserTermsAndConditionsStatus(int userId);

        /// <summary>
        /// Resets the password.
        /// </summary>
        /// <param name="resetPasswordRequest">The reset password request.</param>
        /// <returns>
        /// Returns true if the password is reset.
        /// </returns>
        bool ResetPassword(ResetPasswordRequest resetPasswordRequest);

        /// <summary>
        /// Verifies the email address.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns email verification response.
        /// </returns>
        EmailVerificationResponse VerifyEmailAddress(int userId, string emailAddress);

        /// <summary>
        /// Updates the user information.
        /// </summary>
        /// <param name="userInformationData">The user information data.</param>
        /// <returns>
        /// Return status
        /// </returns>
        string UpdateUserInformation(UpdateUserInformationRequest userInformationData);

        /// <summary>
        /// Updates the last activity.
        /// </summary>
        /// <param name="request">The request data.</param>
        void UpdateLastActivity(UpdateUserStatusRequest request);

        /// <summary>
        /// Gets the last activity.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns last activity date
        /// </returns>
        DateTime? GetLastActivity(int userId);

        /// <summary>
        /// Gets the password.
        /// </summary>
        /// <param name="forgotPasswordRequest">The forgot password request.</param>
        /// <returns>
        /// Returns Forgot password response
        /// </returns>
        ForgotPasswordResponse GetPassword(ForgotPasswordRequest forgotPasswordRequest);

        /// <summary>
        /// Confirms the registration.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns></returns>
        string ConfirmRegistration(ConfirmRegistrationRequest requestData);

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="emailToUsersRequest">The email to users request.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        string SendMail(EmailToUsersRequest emailToUsersRequest);

        /// <summary>
        /// Gets the email by active user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns emailId for specific user</returns>
        string GetEmailByActiveUserId(int userId);

        /// <summary>
        /// Generates the password.
        /// </summary>
        /// <param name="generatePasswordRequest">The generate password request.</param>
        /// <returns>Returns the status</returns>
        string GeneratePassword(GeneratePasswordRequest generatePasswordRequest);

        /// <summary>
        /// Gets the alternate user identifier.
        /// </summary>
        /// <param name="samlSubject">The saml subject.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns alternate user identifier
        /// </returns>
        string GetAlternateUserId(string samlSubject, int companyId);

        /// <summary>
        /// Adjusts the dossier and alert.
        /// </summary>
        /// <param name="dependencyAdjustmentInfo">The dependency adjustment information.</param>
        /// <returns>Return true if adjust success else return false.</returns>
        bool AdjustDossierAndAlert(DependencyAdjustmentInfo dependencyAdjustmentInfo);

        /// <summary>
        /// Adds the multi session prevention token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the status</returns>
        string AddMultipleSessionsPreventionToken(MultipleSessionsPreventionTokenRequest request);

        /// <summary>
        /// Gets the multi session prevention token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        string GetMultipleSessionsPreventionToken(int userId);

        /// <summary>
        /// Removes the multiple sessions token cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void RemoveMultipleSessionsTokenCache(int userId);

        /// <summary>
        /// Registers as teacher.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string RegisterAsTeacher(RegisterAsTeacherRequest request);

        /// <summary>
        /// Determines whether the specified user identifier has valid automatic log on token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="autoLogOnKey">The automatic log on key.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier has valid automatic log on token; otherwise, <c>false</c>.
        /// </returns>
        bool IsValidAutoLogOnToken(int userId, string autoLogOnKey);

        #endregion
    }
}