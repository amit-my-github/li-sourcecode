using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// Interface for the user management service proxy.
    /// </summary>
    public interface IUserManagementServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Verifies the email address.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns Email verification details
        /// </returns>
        EmailVerificationResponse VerifyEmailAddress(int userId, string emailAddress);

        /// <summary>
        /// Registers the user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Status
        /// </returns>
        string RegisterUser(RegistrationRequest requestData);

        /// <summary>
        /// Confirms the registration.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Status
        /// </returns>
        string ConfirmRegistration(ConfirmRegistrationRequest requestData);

        /// <summary>
        /// Gets the user identifier by email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns userId 
        /// </returns>
        int GetUserIdByEmail(string email);

        /// <summary>
        /// Gets the user and department list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        ICollection<SharingAutoCompleteData> GetUserAndDepartmentList(string searchText, int userId, string dossierType);

        /// <summary>
        /// Validate the bulk users list
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Validate user list response
        /// </returns>
        ValidateUserEmailsResponse GetValidatedUsers(ValidateUserEmailsRequest requestData);

        /// <summary>
        /// Ssoes the user password generation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        void SsoUserPasswordGeneration(int userId, string password);

        /// <summary>
        /// Gets the user role assignment details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>
        /// Returns list of security roles
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "login")]
        ICollection<SecurityRole> GetUserRoleAssignments(int companyId, int userId, int loggedInUserId);

        /// <summary>
        /// Gets the user name and company name by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user name and company name
        /// </returns>
        UserData GetNameAndCompanyNameById(int userId);

        /// <summary>
        /// Saves the role assignment details.
        /// </summary>
        /// <param name="userRoleAssignmentRequest">The user role assignment request.</param>
        /// <returns>
        /// Returns status string
        /// </returns>
        string SaveRoleAssignmentDetails(UserRoleAssignmentRequest userRoleAssignmentRequest);

        /// <summary>
        /// Gets the user counts.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="currentLoggedInUserId">The current logged in user identifier.</param>
        /// <returns>
        /// Returns Company data with user counts
        /// </returns>
        CompanyDataWithUserCounts GetUserCounts(int companyId, int currentLoggedInUserId);

        /// <summary>
        /// Gets the user list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns User list response
        /// </returns>
        UserListResponse GetUsers(UserListRequest requestData);

        /// <summary>
        /// Activates the users.
        /// </summary>
        /// <param name="activateUserRequest">The activate user request.</param>
        /// <returns>Return response status.</returns>
        string ActivateUsers(ActivateUserRequest activateUserRequest);

        /// <summary>
        /// Gets the emails by user ids.
        /// </summary>
        /// <param name="groupEmailRequest">The group email request.</param>
        /// <returns>
        /// Returns status and list of users containing their name and email address
        /// </returns>
        GroupEmailResponse GetEmailsByUserIds(GroupEmailRequest groupEmailRequest);

        /// <summary>
        /// Moves the users.
        /// </summary>
        /// <param name="moveUserRequest">The move user request.</param>
        string MoveUsers(MoveUserRequest moveUserRequest);

        /// <summary>
        /// Gets the admin and dossier details.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        /// <returns>
        /// Returns Remove user response data
        /// </returns>
        RemoveUserResponse GetAdminAndDossierDetails(RemoveUserRequest removeUserRequest);

        /// <summary>
        /// Removes the users.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        /// <returns>Retunrs status operation.</returns>
        string RemoveUsers(RemoveUserRequest removeUserRequest);

        /// <summary>
        /// Deletes the user guid for given userids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns Status.
        /// </returns>
        string DeleteUserGuid(ICollection<int> userIds);

        /// <summary>
        /// Gets the user detail data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user detail data based on userid.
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
        /// Gets the default detail for new user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return basic user details when create new user</returns>
        UserDetails GetDefaultDetailForNewUser(int companyId);

        /// <summary>
        /// Determines whether is valid edit the specified logged in user identifier.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return true if loggedin user's companyid and edit user company id are same else return false
        /// </returns>
        bool IsAccessibleUser(int? loggedInUserId, int userId);

        /// <summary>
        /// Gets the departments by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of departments of specified company
        /// </returns>
        ICollection<string> GetDepartmentsByCompanyId(int companyId);

        /// <summary>
        /// Gets all company users.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns all company users.</returns>
        AllCompanyUserListResponse GetAllCompanyUsers(UserListRequest requestData);

        /// <summary>
        /// Gets the emails for all company admin.
        /// </summary>
        /// <returns>Returns company admin users containing their name and email address.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        GroupEmailResponse GetEmailsForAllCompanyAdmin();

        /// <summary>
        /// Gets the emails for user mailing.
        /// </summary>
        /// <returns>Returns users containing their name and email address having IncludeInMailings true.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        GroupEmailResponse GetEmailsForUserMailing();

        /// <summary>
        /// Gets the import users.
        /// </summary>
        /// <param name="importUserRequest">The import user request.</param>
        /// <returns>Returns import users.</returns>
        ImportUserResponse GetImportUsers(ImportUserRequest importUserRequest);

        /// <summary>
        /// Adds the users.
        /// </summary>
        /// <param name="importUserRequest">The import user request.</param>
        /// <returns>Returns staus operation.</returns>
        string AddUsers(ImportUserRequest importUserRequest);

        /// <summary>
        /// Exports the specified user list request.
        /// </summary>
        /// <param name="userListRequest">The user list request.</param>
        /// <returns>
        /// Byte array of excel file
        /// </returns>
        byte[] Export(UserListRequest userListRequest);

        /// <summary>
        /// Gets the users for change ownership.
        /// </summary>
        /// <param name="autoCompleteUserRequest">The automatic complete user request.</param>
        /// <returns>
        /// Returns users for change ownership.
        /// </returns>
        ICollection<AutoCompleteUserData> GetUsersForChangeOwnership(AutoCompleteUserRequest autoCompleteUserRequest);

        /// <summary>
        /// Gets all roles.
        /// </summary>
        /// <returns>Returns all roles</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<SecurityRole> GetAllRoles();

        /// <summary>
        /// Gets the user automatic complete list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="companyId">The comapny identifier.</param>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>
        /// Returns user collection for autocomplete list.
        /// </returns>
        ICollection<AppUser> GetUserAutoCompleteListForFeatureAccess(string searchText, int companyId, int featureId);

        /// <summary>
        /// Gets the email contacts which was used by user recently.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns email contacts which was used by user recently.</returns>
        ICollection<string> GetEmailContacts(int userId);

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
        /// Sends the mail.
        /// </summary>
        /// <param name="emailToUsersRequest">The email to users request.</param>
        /// <returns>
        /// Returns Status
        /// </returns>
        string SendMail(EmailToUsersRequest emailToUsersRequest);

        /// <summary>
        /// Adds the multiple session prevention token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns Status</returns>
        string AddMultipleSessionsPreventionToken(MultipleSessionsPreventionTokenRequest request);

        /// <summary>
        /// Gets the multiple session prevention token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns multi session prevention token</returns>
        string GetMultipleSessionsPreventionToken(int userId);

        /// <summary>
        /// Removes the multiple sessions token cache.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void RemoveMultipleSessionsTokenCache(int userId);

        /// <summary>
        /// Gets the user disciplines.
        /// </summary>
        /// <returns>
        /// Returns list of user discipline
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<UserDisciplineData> GetUserDisciplines();

        /// <summary>
        /// Registers as teacher.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string RegisterAsTeacher(RegisterAsTeacherRequest request);

        /// <summary>
        /// Gets the pending alumni company move request status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string GetPendingAlumniCompanyMoveRequestStatus(int userId);

        /// <summary>
        /// Determines whether alumni company exist.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if alumni company exist; otherwise, <c>false</c>.
        /// </returns>
        bool IsAlumniCompanyExist();

        /// <summary>
        /// Determines whether the specified email address exist.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        ///   <c>true</c> if the specified email address exist; otherwise, <c>false</c>.
        /// </returns>
        bool IsEmailAddressExist(int userId, string emailAddress);

        /// <summary>
        /// Moves to alumni company.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string MoveToAlumniCompany(MoveToAlumniCompanyRequest request);

        /// <summary>
        /// Validates the move to alumni company request.
        /// </summary>
        /// <param name="queueId">The queue identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string ValidateMoveToAlumniCompanyRequest(long queueId);

        /// <summary>
        /// Determines whether the specified user identifier is teacher.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier is teacher; otherwise, <c>false</c>.
        /// </returns>
        bool IsTeacher(int userId);

        /// <summary>
        /// Cancels the move to alumni company request.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns True if Move to alumni company cancels; otherwise false
        /// </returns>
        bool CancelMoveToAlumniCompanyRequest(int id);

        /// <summary>
        /// Deletes the recent email address.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string DeleteRecentEmailAddress(int userId, string email);

        #endregion
    }
}