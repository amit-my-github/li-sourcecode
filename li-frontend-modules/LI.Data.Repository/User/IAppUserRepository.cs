using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the app user repository
    /// </summary>
    public interface IAppUserRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the user detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return user details</returns>
        string GetUserEmail(int userId);

        /// <summary>
        /// Gets the company wise user identifier list.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return userids
        /// </returns>
        ICollection<int> GetCompanyWiseUserIdList(int companyId);

        /// <summary>
        /// Gets the user detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return user details</returns>
        string GetUserName(int userId);

        /// <summary>
        /// Gets the user and department automatic complete list for template.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="maxCountForUser">The maximum count for user.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Sharing automatic complete data for user name and department name
        /// </returns>
        DataSet GetUserAndDepartmentAutoCompleteListForTemplate(string searchText, int userId, int maxCountForUser, int companyId);

        /// <summary>
        /// Already the added application user list by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns already added user dataset by company id
        /// </returns>
        DataSet AlreadyAddedAppUserListByCompanyId(int companyId, int sharingType, int? homepageTemplateId);


        /// <summary>
        /// Already the added department list by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns already added department dataset by company id
        /// </returns>
        DataSet AlreadyAddedDepartmentListByCompanyId(int companyId, int sharingType, int? homepageTemplateId);

        /// <summary>
        /// Gets the last log on date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user last login timestamp
        /// </returns>
        DateTime? GetLastLogOnDate(int userId);

        /// <summary>
        /// Gets the company name by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns company name
        /// </returns>
        string GetCompanyNameByUser(int userId);

        /// <summary>
        /// Validates the API user.
        /// </summary>
        /// <param name="clientId">The client identifier.</param>
        /// <returns>
        /// Returns Application user
        /// </returns>
        AppUserDTO GetUserDetailWithSecretKey(string clientId);

        /// <summary>
        /// Gets the user by email address.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns Application user
        /// </returns>
        AppUserDTO GetUserByEmailAddress(string emailAddress);

        /// <summary>
        /// Gets the user data for dossier note indexing.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user data
        /// </returns>
        ICollection<AppUserDTO> GetUserDataForDossierNoteIndexing(ICollection<int> userId);

        /// <summary>
        /// Gets the basic information.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Application user
        /// </returns>
        AppUserDTO GetBasicInformation(int userId);

        /// <summary>
        /// Gets the user counts.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="isCompanyTypeUniversity">if set to true then company type is university.</param>
        /// <param name="userActiveStatusToleranceMinutes">The user active status tolerance minutes.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetUserCounts(int companyId, bool isCompanyTypeUniversity, DateTime userActiveStatusToleranceMinutes);

        /// <summary>
        /// Gets the user list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <param name="startIndex">The start index.</param>
        /// <param name="endIndex">The end index.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userActiveStatusToleranceMinutes">The user active status tolerance minutes.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetUsers(string searchText, string sortOrder, int? startIndex, int? endIndex, int companyId, DateTime userActiveStatusToleranceMinutes);

        /// <summary>
        /// Activates the users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="status">The status.</param>
        /// <returns>
        /// Returns true if user status has been updated successfully, otherwise returns false
        /// </returns>
        bool ActivateUsers(ICollection<int> userIds, string status);

        /// <summary>
        /// Gets the emails by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns list of users containing their name and email address
        /// </returns>
        DataSet GetEmailsByUserIds(ICollection<int> userIds);

        /// <summary>
        /// Gets the user details for unblock list.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns List of users with sso details
        /// </returns>
        ICollection<AppUserDTO> GetUserWithSsoDetails(ICollection<int> userIds);

        /// <summary>
        /// Gets the user status and self service by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Application user DTO
        /// </returns>
        AppUserDTO GetUserStatusAndSelfServiceById(int userId);

        /// <summary>
        /// Updates the user details for generated password.
        /// </summary>
        /// <param name="user">The user.</param>
        void UpdateUserDetailsForGeneratedPassword(AppUserDTO user);

        /// <summary>
        /// Gets the company admin email by user email.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns list of company admins
        /// </returns>
        ICollection<AppUserDTO> GetCompanyAdminEmailDetailsByUserEmail(string emailAddress);

        /// <summary>
        /// Users the count with limit.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns user counts along with limit
        /// </returns>
        AppUserDTO GetUserCountWithLimit(int companyId);

        /// <summary>
        /// Gets the user start date end date by user identifier.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>
        /// Returns user start date and end date.
        /// </returns>
        AppUserDTO GetUserStartDateEndDateByUserId(int userId);

        /// <summary>
        /// Updates the user details for company change.
        /// </summary>
        /// <param name="user">The user.</param>
        void UpdateUserDetailsForCompanyChange(AppUserDTO user);

        /// <summary>
        /// Gets the free user count by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns total count of free users.</returns>
        int GetFreeUserCountByCompany(int companyId);

        /// <summary>
        /// Users the details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user detail data based on userid.
        /// </returns>
        DataSet UserDetails(int userId);

        /// <summary>
        /// Gets the department.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return user department.</returns>
        ICollection<string> GetDepartment(int companyId);

        /// <summary>
        /// Gets the departments.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Return user departments.
        /// </returns>
        ICollection<string> GetDepartments(int companyId, string prefix);

        /// <summary>
        /// Gets the function.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns user function area data.
        /// </returns>
        ICollection<string> GetFunction(int companyId, string prefix);

        /// <summary>
        /// Updates the specified application user.
        /// </summary>
        /// <param name="appUser">The application user.</param>
        /// <returns>Returns true if successfully updated data else false.</returns>
        bool Update(AppUser appUser);

        /// <summary>
        /// Determines whether the specified application user is user exist.
        /// </summary>
        /// <param name="appUser">The application user.</param>
        /// <param name="useAlternativeUserId">if set to <c>true</c> then use alternative user identifier.</param>
        /// <returns>
        ///   <c>true</c> if specified application user is user exist; otherwise, <c>false</c>.
        /// </returns>
        bool IsUserExist(AppUser appUser, bool useAlternativeUserId);

        /// <summary>
        /// Saves the password.
        /// </summary>
        /// <param name="appUser">The application user.</param>
        /// <param name="allowSelfService">The allow self service.</param>
        /// <param name="isUpdateSsoUserLastActivateDate">if set to <c>true</c> is update sso user last activate date.</param>
        void SavePassword(AppUser appUser, bool? allowSelfService, bool isUpdateSsoUserLastActivateDate);

        /// <summary>
        /// Gets the admin email address.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Return admin email addresses based on register email address.
        /// </returns>
        DataSet GetAdminEmailAddress(string emailAddress);

        /// <summary>
        /// Gets the user identifier.
        /// </summary>
        /// <param name="alternateUserId">The alternate user identifier.</param>
        /// <returns>Return userid.</returns>
        DataSet GetUserId(string alternateUserId);

        /// <summary>
        /// Adds the specified application user.
        /// </summary>
        /// <param name="appUser">The application user.</param>
        /// <returns>Return userid for inserted data.</returns>
        int Add(AppUser appUser);

        /// <summary>
        /// Gets the company identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Get company id based on userid.</returns>
        int? GetCompanyId(int userId);

        /// <summary>
        /// Users the details by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return user detail based on userid.</returns>
        AppUserDTO UserDetailsByUserId(int userId);

        /// <summary>
        /// Gets the user count by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return user count by company id.</returns>
        int GetUserCountByCompany(int companyId);

        /// <summary>
        /// Determines whether is API secret key exist the specified API secret key.
        /// </summary>
        /// <param name="apiSecretKey">The API secret key.</param>
        /// <returns>Return true if api secret key exist else return false.</returns>
        bool IsApiSecretKeyExist(string apiSecretKey);

        /// <summary>
        /// Updates the API secret key.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="apiSecretKey">The API secret key.</param>
        void UpdateApiSecretKey(int userId, string apiSecretKey);

        /// <summary>
        /// Gets the user details by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns all details of user
        /// </returns>
        AppUser GetUserDetailsByUserId(int userId);

        /// <summary>
        /// Deletes the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteUser(int userId);

        /// <summary>
        /// Gets the free users count from selected users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns number of free users from selected users
        /// </returns>
        int GetFreeUsersCountFromSelectedUsers(ICollection<int> userIds);

        /// <summary>
        /// Gets the company admin emails.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List of company admin emails
        /// </returns>
        DataSet GetCompanyAdminEmails(int companyId);

        /// <summary>
        /// Gets the user details for role assignment.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user details for role assignment
        /// </returns>
        AppUserDTO GetUserDetailsForRoleAssignment(int userId);

        /// <summary>
        /// Gets the user name and company name by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user name and company name
        /// </returns>
        AppUserDTO GetNameAndCompanyNameById(int userId);

        /// <summary>
        /// Checks the users belong to selected company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userIdList">The user identifier list.</param>
        /// <returns>
        /// Returns true if users belong to selected company
        /// </returns>
        bool CheckUsersBelongToSelectedCompany(int companyId, ICollection<int> userIdList);

        /// <summary>
        /// Deletes the user unique identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteUserGuid(ICollection<int> userIds);

        /// <summary>
        /// Gets the departments by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of departments of specified company
        /// </returns>
        ICollection<string> GetDepartmentsByCompanyId(int companyId);

        /// <summary>
        /// Gets the user details for move.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return user details for move</returns>
        DataSet GetUserDetailsForMove(int userId);

        /// <summary>
        /// Gets user identifier by email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns userId
        /// </returns>
        int GetUserIdByEmail(string email);

        /// <summary>
        /// Gets all company users.
        /// </summary>
        /// <param name="userOverviewCriteria">The user overview criteria.</param>
        /// <returns>Returns users data set.</returns>
        DataSet GetAllCompanyUsers(UserOverviewCriteria userOverviewCriteria);

        /// <summary>
        /// Gets the emails for all company admin.
        /// </summary>
        /// <returns>Returns data set for all company admin emails.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetEmailsForAllCompanyAdmin();

        /// <summary>
        /// Gets the emails for user mailing.
        /// </summary>
        /// <param name="userMailingOperation">The user mailing operation.</param>
        /// <returns>
        /// Returns data set for user emails having IncludeInMailings true.
        /// </returns>
        DataSet GetEmailsForUserMailing(string userMailingOperation);

        /// <summary>
        /// Deletes the users by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteUsersByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Gets the user data for remove company.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>Return user data.</returns>
        ICollection<AppUserDTO> GetUserDataForRemoveCompany(ICollection<int> companyIds);

        /// <summary>
        /// Updates the unique identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="uniqueId">The user unique identifier.</param>
        void UpdateUniqueId(int userId, string uniqueId);

        /// <summary>
        /// Gets the user identifier by unique identifier.
        /// </summary>
        /// <param name="uniqueId">The unique identifier.</param>
        /// <returns>
        /// Returns user id
        /// </returns>
        int GetUserIdByUniqueId(string uniqueId);

        /// <summary>
        /// Updates the valid status for deactivated user for company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void UpdateValidStatusForDeactivatedUserForCompany(int companyId);

        /// <summary>
        /// Updates the sso status.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void UpdateSsoStatusForRegularUsers(int companyId);

        /// <summary>
        /// Updates the users for ignore sso status.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void UpdateUsersForIgnoreSsoStatus(int companyId);

        /// <summary>
        /// Updates the user sso status.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void UpdateSsoStatusForMigratedUsers(int companyId);

        /// <summary>
        /// Gets the user ids by email addresses.
        /// </summary>
        /// <param name="emailsAddresses">The emails addresses.</param>
        /// <returns>Returns list of users and its email ids.</returns>
        ICollection<AppUserDTO> GetUserIdsByEmailAddresses(ICollection<string> emailsAddresses);

        /// <summary>
        /// Gets the user detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user detail.
        /// </returns>
        AppUserDTO GetUserDetail(int userId);

        /// <summary>
        /// Gets the user sso details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user sso details
        /// </returns>
        AppUserDTO GetUserSsoDetails(int userId);

        /// <summary>
        /// Gets the active user identifier by email address.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns userId
        /// </returns>
        int? GetActiveUserIdByEmailAddress(string emailAddress);

        /// <summary>
        /// Updates the sso password generated by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        void UpdateSsoPasswordGeneratedByCompany(int id);

        /// <summary>
        /// Updates the sso password generated by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        void UpdateSsoPasswordGeneratedByUser(int id);

        /// <summary>
        /// Sets the sso password generated for the specified user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void SetSsoPasswordGenerated(int userId);

        /// <summary>
        /// Gets the future users.
        /// </summary>
        /// <returns>
        /// Returns future users list.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetFutureUsers();

        /// <summary>
        /// Updates the user status by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="status">The status.</param>
        void UpdateUserStatusByUserId(int userId, string status);

        /// <summary>
        /// Gets the users for change ownership.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userIds">The user ids.</param>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns users for change ownership.
        /// </returns>
        ICollection<AppUserDTO> GetUsersForChangeOwnership(int companyId, ICollection<int> userIds, string prefix);

        /// <summary>
        /// Gets the users for deactivated.
        /// </summary>
        /// <param name="ssoDeactivationDate">The sso deactivation date.</param>
        /// <param name="selfServiceUserDeactivationDate">The self service user deactivation date.</param>
        /// <returns>
        /// Returns users for deactivation.
        /// </returns>
        DataSet GetUsersForDeactivated(DateTime ssoDeactivationDate, DateTime selfServiceUserDeactivationDate);

        /// <summary>
        /// Updates the user status for deactivation.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns true if user status updated else false.
        /// </returns>
        bool UpdateUserStatusForDeactivation(ICollection<int> userIds);

        /// <summary>
        /// Updates the sso password generated.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void UpdateSsoPasswordGenerated(int userId);

        /// <summary>
        /// Validate the bulk users list
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emails">array of emails.</param>
        /// <returns>
        /// Validate user list data
        /// </returns>
        IList<AppUserDTO> GetValidateBulkUserList(int userId, ICollection<string> emails);

        /// <summary>
        /// Gets the users for send source access rights change report.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns user data for send source access rights change report.
        /// </returns>
        DataSet GetUsersForSendSourceAccessRightsChangeReport(int companyId);

        /// <summary>
        /// Gets the user company detail by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user company's details.
        /// </returns>

        AppUserDTO GetUserCompanyDetailByUserId(int userId);

        /// <summary>
        /// Gets the user automatic complete list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>
        /// Returns i collection
        /// </returns>
        ICollection<AppUserDTO> GetUserAutoCompleteListForFeatureAccess(string searchText, int companyId, int featureId);

        /// <summary>
        /// Gets the old password by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns old password of the given user id</returns>
        string GetOldPasswordByUserId(int userId);

        /// <summary>
        /// Changes the password.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="newPassword">The new password.</param>
        void ChangePassword(int userId, string newPassword);

        /// <summary>
        /// Gets the email by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns email address with respect to given user identifier</returns>
        string GetEmailByUserId(int userId);

        /// <summary>
        /// Sso user password generation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        void SsoUserPasswordGeneration(int userId, string password);

        /// <summary>
        /// Gets the user of company by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="userIdsToValidate">The user ids to validate.</param>
        /// <returns>Returns users which belong to </returns>
        ICollection<int> GetUserOfCompanyByUserId(int userId, ICollection<int> userIdsToValidate);

        /// <summary>
        /// Gets the user and department automatic complete.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="maxCountForUser">The maximum count for user.</param>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <returns>Returns Sharing automatic complete data for user name and department name</returns>
        DataSet GetUserAndDepartmentAutoComplete(string searchText, int userId, int maxCountForUser, string dossierType);

        /// <summary>
        /// Determines whether email already exist.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>True, if is email already exist otherwise, false.</returns>
        bool IsEmailAlreadyExist(int userId, string emailAddress);

        /// <summary>
        /// Updates the name and telephone.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="fullName">The full name.</param>
        /// <param name="telephone">The telephone.</param>
        void UpdateNameAndTelephone(int userId, string fullName, string telephone);

        /// <summary>
        /// Updates the email.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="email">The email.</param>
        void UpdateEmail(int userId, string email);

        /// <summary>
        /// Gets the automatic log on user email.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Application user DTO
        /// </returns>
        AppUserDTO GetAutoLogOnUserEmail(int userId);

        /// <summary>
        /// Gets the user emails.
        /// </summary>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="compId">The comp identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>
        /// Returns emails.
        /// </returns>
        DataSet GetUserEmails(int sharingType, int userId, int compId, int profileId);

        /// <summary>
        /// Gets soft delete users collection.
        /// </summary>
        /// <returns>
        /// Returns users soft delete ids. 
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetUserForSoftDeletion();

        /// <summary>
        /// Deletes the users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteUsers(ICollection<int> userIds);

        /// <summary>
        /// Gets the hard delete user list.
        /// </summary>
        /// <returns>
        /// Returns hard delete user ids.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetHardDeleteUserIds();

        /// <summary>
        /// Deletes the users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void HardDeleteUsers(ICollection<int> userIds);

        /// <summary>
        /// Get user name by userId.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns user name</returns>
        string GetUserNameByUserId(int userId);

        /// <summary>
        /// Determines whether is display knowhow on PHP to the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True, if display knowhow on PHP; otherwise, false.
        /// </returns>
        bool IsDisplayKnowhowOnPhp(int userId);

        /// <summary>
        /// Deletes the user role.
        /// </summary>
        /// <param name="companyIds">The user ids.</param>
        void DeleteAppUserRoleByUserId(ICollection<int> companyIds);

        /// <summary>
        /// Gets the company identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Get company id based on userid.
        /// </returns>
        int? GetCompanyIdByUserId(int userId);

        /// <summary>
        /// Gets the users for change alert owner.
        /// </summary>
        /// <param name="alertId">The alertId identifier.</param>
        /// <returns>
        /// Returns users details.
        /// </returns>
        DataSet GetUsersForChangeAlertOwner(int alertId);

        /// <summary>Gets the users email details.</summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return user email details.</returns>
        AppUserDTO GetUsersEmailDetails(int userId);

        /// <summary>
        /// Gets the soft delete users.
        /// </summary>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetSoftDeleteUsers();

        /// <summary>
        /// Determines whether the user is eligible for nps feedback campaign selection criteria.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="daysFrom">The days from.</param>
        /// <param name="firstLogOnDaysFrom">The first log on days from.</param>
        /// <returns>
        /// True if the user eligible for nps feedback campaign selection criteria; otherwise, false.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        bool IsEligibleForNpsFeedbackCampaignSelectionCriteria(int userId, int daysFrom, int firstLogOnDaysFrom);

        /// <summary>
        /// Deletes the homepageWidgetPosition by userId.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteHomepageWidgetPositionByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the homepageKnowhowFilter by userId.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteHomepageKnowhowFilterByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the newsletterRecipient by userId.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteNewsletterRecipientByUserId(ICollection<int> userIds);

        /// <summary>
        /// Gets the automatic log on user count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="identity">The identity.</param>
        /// <returns>
        /// Returns count
        /// </returns>
        int GetAutoLogOnUserCount(int userId, string identity);

        /// <summary>
        /// Gets the users by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        ICollection<int> GetUsersByCompanyId(ICollection<int> companyId);

        /// <summary>
        /// Gets the user data for delete company.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns></returns>
        ICollection<AppUserDTO> GetUserDataForDeleteCompany(ICollection<int> companyIds);

        /// <summary>
        /// Gets the user unique identifier by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the user uniqueId.
        /// </returns>
        string GetUserUniqueIdById(int userId);

        /// <summary>
        /// Determines whether it is publisher user or not.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   Return true if it is publisher user otherwise return false.
        /// </returns>
        bool IsPublisherUser(int userId);

        /// <summary>
        /// Gets the li admin.
        /// </summary>
        /// <returns>
        /// Returns Application user
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        AppUserDTO GetLiAdmin();

        /// <summary>
        /// Determines whether user has valid status for automatic log-on
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="identity">The identity.</param>
        /// <returns>
        /// Returns true if user is valid for automatic log on the specified user identifier otherwise, false.
        /// </returns>
        bool IsValidUserForAutoLogOn(int userId, string identity);

        /// <summary>
        /// Determines whether the specified user identifier has valid automatic log on token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="autoLogOnKey">The automatic log on key.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier has valid automatic log on token; otherwise, <c>false</c>.
        /// </returns>
        bool IsValidAutoLogOnToken(int userId, string autoLogOnKey);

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
        /// Updates the automatic log on key.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="autoLogOnKey">The automatic log on key.</param>
        void UpdateAutoLogOnKey(int userId, string autoLogOnKey);

        /// <summary>
        /// Gets the user automatic log on key by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user automatic log on key
        /// </returns>
        string GetUserAutoLogOnKeyById(int userId);

        /// <summary>
        /// Gets the user status by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns status of the user.
        /// </returns>
        string GetUserStatusById(int userId);

        /// <summary>
        /// Resets the password and status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        void ResetPasswordAndStatus(int userId, string password);

        /// <summary>
        /// Sets the email verified.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void SetEmailVerified(int userId);

        /// <summary>
        /// Updates the university user details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="email">The email.</param>
        /// <param name="fullName">The full name.</param>
        void UpdateUniversityUserDetails(int userId, string email, string fullName);

        /// <summary>
        /// Updates the last activity.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="activeStatus">The active status.</param>
        void UpdateLastActivity(int userId, string activeStatus);

        /// <summary>
        /// Gets the last activity.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns last activity date
        /// </returns>
        DateTime? GetLastActivity(int userId);

        /// <summary>
        /// Gets the user details by email identifier.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns user details for the specified identifier
        /// </returns>
        AppUserDTO GetUserDetailsByEmailId(string email);

        /// <summary>
        /// Determines whether it allows password generation for the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns <c>true</c> if password is generated for the specified company identifier; otherwise <c>false</c>.
        /// </returns>
        bool IsAllowPasswordGeneration(int companyId, int userId);

        /// <summary>
        /// Updates the self service user last activated on date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void UpdateSelfServiceUserLastActivatedOnDate(int userId);

        /// <summary>
        /// Gets the allow self service detail by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns <c>true</c> if allow self service detail is there for the specified user identifier; otherwise false.
        /// </returns>
        bool GetAllowSelfServiceByUserId(int userId);

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Return email
        /// </returns>
        AppUserDTO GetUserDetailByUserIdAndEmail(int userId, string emailAddress);

        ///<summary>
        /// Gets the user detail by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user details
        /// </returns>
        DataSet GetUserDetailById(int userId);

        /// <summary>
        /// Updates the user status with last activated on date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="status">The status.</param>
        void UpdateUserStatusWithLastActivatedOnDate(int userId, string status);

        /// <summary>
        /// Gets all users.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="status">The status.</param>
        /// <param name="userActiveStatusToleranceMinutes">The user active status tolerance minutes.</param>
        /// <returns>
        /// Returns all users
        /// </returns>
        DataSet GetAllUsers(int? companyId, ICollection<string> status, DateTime userActiveStatusToleranceMinutes);

        /// <summary>
        /// Gets the user email address.
        /// </summary>
        /// <param name="userIds">The user identifier.</param>
        /// <returns>Return the users email address</returns>
        DataSet GetUserEmailAddress(string userIds);

        /// <summary>
        /// Gets the user email address.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns the user email address.
        /// </returns>
        DataSet GetUserEmailAddress(ICollection<int> userIds);

        /// <summary>
        /// Gets the company user details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the company user details.
        /// </returns>
        DataSet GetCompanyUserDetails(int userId, int companyId);

        /// <summary>
        /// Gets the shared user email department.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the shared user email department.
        /// </returns>
        DataSet GetSharedUserEmailDepartment(ICollection<string> departments, int alertId, int companyId, int userId);

        /// <summary>
        /// Gets the remove shared user email department.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the remove shared user email department.
        /// </returns>
        DataSet GetRemoveSharedUserEmailDepartment(ICollection<string> departments, int companyId, int userId);

        /// <summary>
        /// Gets the user data by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return user email, name and company name
        /// </returns>
        AppUserDTO GetUserDataById(int userId);

        /// <summary>
        /// Gets the application user automatic complete list for catalog.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns catalog auto complete data for user name
        /// </returns>
        DataSet GetAppUserAutoCompleteListForCatalog(string searchText, int companyId);

        /// <summary>
        /// Gets the email by active user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns emailId for specific user</returns>
        string GetEmailByActiveUserId(int userId);

        /// <summary>
        /// Gets the borrowed by user identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Return user id</returns>
        int GetBorrowedByUserId(long id);

        /// <summary>
        /// Checks the valid user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return true if valid user otherwise return false</returns>
        bool IsValidUser(int userId, int companyId);


        /// <summary>
        /// Updates the active status of user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="activeStatus">The active status.</param>
        void UpdateActiveStatus(int userId, string activeStatus);

        /// <summary>
        /// Gets the library catalog admin user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// Returns Library catalog admin user detail
        AppUserDTO GetLibraryCatalogAdminUser(int companyId);

        /// <summary>
        /// Gets the shared custom filter user details.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return user email </returns>
        ICollection<string> GetSharedCustomFilterUserDetails(long profileId);

        /// <summary>
        /// Gets the shared user email department.
        /// </summary>
        /// <param name="departments">The department.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return user department details</returns>
        DataSet GetShareUserEmailDepartment(ICollection<string> departments, int userId, int companyId, int profileId);

        /// <summary>
        /// Gets the company sharing email address.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return email address</returns>
        DataSet GetCompanySharingEmailAddress(int userId, int companyId);

        /// <summary>
        /// Gets the company users.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessRight">The access right.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Get company user details</returns>
        DataSet GetCompanyUsers(int companyId, string accessRight, int userId);

        /// <summary>
        /// Gets the company users email.
        /// </summary>
        /// <param name="compId">The comp identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Get company user emails</returns>
        DataSet GetCompanyUsersEmail(int compId, int userId);

        /// <summary>
        /// Gets the remove shared user details for department.
        /// </summary>
        /// <param name="departments">The department.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return the shared user details</returns>
        DataSet GetRemoveSharedUserDetailsForDepartment(ICollection<string> departments, int userId, int companyId);

        /// <summary>
        /// Gets the user email add.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return user email details</returns>
        DataSet GetUserEmailAdd(ICollection<int> userId);

        /// <summary>
        /// Get shared users method
        /// </summary>
        /// <param name="profileId"></param>
        /// <returns>Return share user</returns>
        ICollection<AppUserDTO> GetSharedUsers(int profileId);

        /// <summary>
        /// Gets the email verification status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns email verification status.
        /// </returns>
        bool? GetEmailVerificationStatus(int userId);

        /// <summary>
        /// Updates the user automatic log on token status.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void UpdateUserAutoLogOnTokenStatus(int companyId);

        /// <summary>
        /// Gets the user detail to generate automatic login token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns Application user information
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        AppUserDTO GetUserDetailToGenerateAutoLoginToken(int? userId, string emailAddress);

        /// <summary>
        /// Determines whether is user allowed to create new user for automatic login.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if user allowed to create new user for automatic login; otherwise, <c>false</c>.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        bool IsUserAllowedToCreateNewUserForAutoLogin(int userId);

        /// <summary>
        /// Gets the automatic login user email.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns email address of authorized auto login user.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        string GetAutoLoginUserEmail(int userId);

        /// <summary>
        /// Determines whether it displays library catalog on PHP for the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if displays library catalog on PHP for the specified user identifier; otherwise, <c>false</c>.
        /// </returns>
        bool IsDisplayLibraryCatalogOnPhp(int userId);

        /// <summary>
        /// Gets the automatic fill book code setting.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return auto fill book code settings
        /// </returns>
        AppUserDTO GetAutoFillBookCodeSettings(int userId);

        /// <summary>
        /// Gets the sso detail by email address.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns Application user dto
        /// </returns>
        AppUserDTO GetSsoDetailByEmailAddress(string emailAddress);

        /// <summary>
        /// Validates the user.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="isSso">if set to <c>true</c> [is sso].</param>
        /// <param name="useAlternativeUserId">if set to <c>true</c> use alternative user identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet ValidateUser(AppUser user, bool isSso, bool useAlternativeUserId);

        /// <summary>
        /// Gets the user by email or alternative user identifier.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="useAlternativeUserId">if set to <c>true</c> use alternative user identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetUserByEmailOrAlternativeUserId(AppUser user, bool useAlternativeUserId);

        /// <summary>
        /// Blocks the user.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="useAlternativeUserId">if set to <c>true</c> use alternative user identifier.</param>
        void BlockUser(AppUser user, bool useAlternativeUserId);

        /// <summary>
        /// Updates the invalid log on count.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="useAlternativeUserId">if set to <c>true</c> use alternative user identifier.</param>
        void UpdateInvalidLogOnCount(AppUser user, bool useAlternativeUserId);

        /// <summary>
        /// Updates the log on data.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="updateLogOnCount">if set to <c>true</c> update log on count.</param>
        void UpdateLogOnData(AppUser user, bool updateLogOnCount);

        /// <summary>
        /// Gets the block notification setting.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Company dto
        /// </returns>
        CompanyDTO GetBlockNotificationSetting(int userId);

        /// <summary>
        /// Gets the company admin email details by identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company admin email details
        /// </returns>
        ICollection<AppUserDTO> GetCompanyAdminEmailDetailsById(int companyId);

        /// <summary>
        /// Gets the users for admin change dossier owner.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns> Returns users for change dossier owner</returns>
        ICollection<AppUserDTO> GetUsersForAdminChangeDossierOwner(int companyId, int userId);

        /// <summary>
        /// Checks the user belong to same company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The userId identifier.</param>
        /// <returns>Returns true if users belong to same company</returns>
        bool CheckUserBelongToSameCompany(int companyId, int userId);

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="useAlternativeUserId">if set to <c>true</c> use alternative user identifier.</param>
        /// <returns>
        /// Returns user details
        /// </returns>
        DataSet GetUserDetails(AppUser user, bool useAlternativeUserId);

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user details
        /// </returns>
        AppUserDTO GetUserDetails(int userId);

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>Return user details</returns>
        ICollection<AppUserDTO> GetUserDetails(ICollection<int> userIds);

        /// <summary>
        /// Updates the detail for sso.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="updateAffiliationType">if set to <c>true</c> update affiliation type.</param>
        void UpdateDetailForSso(AppUser user, bool updateAffiliationType);

        /// <summary>
        /// Gets the user detail for automatic log on.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Application user dto
        /// </returns>
        AppUserDTO GetUserDetailForAutoLogOn(int userId);

        /// <summary>
        /// Gets the change alert users.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return change ownership owners for alert
        /// </returns>
        DataSet GetChangeOwnershipUsersForAlert(int companyId, int userId);

        /// <summary>
        /// Gets the user detail by alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>Return user detail</returns>
        AppUserDTO GetUserDetailByAlertId(int alertId);

        /// <summary>
        /// Adds the multiple session prevention token.
        /// </summary>
        /// <param name="user">The user.</param>
        void AddMultipleSessionPreventionToken(AppUser user);

        /// <summary>
        /// Gets the multiple session prevention token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns multi-session  token value</returns>
        string GetMultipleSessionPreventionToken(int userId);


        /// <summary>
        /// Gets the user unique identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns user unique identifier</returns>
        string GetUserGuid(int userId);

        /// <summary>
        /// Updates the user unique identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="guid">The unique identifier.</param>
        void UpdateUserGuid(int userId, string guid);

        /// <summary>
        /// Gets the user data dynamic.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <returns>
        /// Returns field value of table
        /// </returns>
        string GetUserDataDynamic(int userId, string tableName, string fieldName);

        /// <summary>
        /// Gets the user with sso.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Application user dto
        /// </returns>
        AppUserDTO GetUserWithSso(int userId);

        /// <summary>
        /// Gets the current company user ids.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns current company user ids.
        /// </returns>
        ICollection<int> GetCurrentCompanyUserIds(int userId, int companyId);

        /// <summary>
        /// Gets the company details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return user's company details</returns>
        AppUserDTO GetCompanyDetails(int userId);

        /// <summary>
        /// Gets the affiliation type of user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns user's affiliation detail </returns>
        AppUserDTO GetAffiliationTypeOfUser(int userId);

        /// <summary>
        /// Gets the first log on of user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the first log on of user.
        /// </returns>
        DateTime? GetFirstLogOnOfUser(int userId);

        /// <summary>
        /// Updates the first log on date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void UpdateFirstLogOnDate(int userId);

        /// <summary>
        /// Updates the account validation date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void UpdateAccountValidationDate(int userId);

        /// <summary>
        /// Registers as teacher.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string RegisterAsTeacher(AppUserDTO user);

        /// <summary>
        /// Gets the telephone number.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the telephone number.
        /// </returns>
        string GetTelephoneNumber(int userId);

        /// <summary>
        /// Updates the telephone number.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="telephoneNumber">The telephone number.</param>
        void UpdateTelephoneNumber(int userId, string telephoneNumber);

        /// <summary>
        /// Gets the user detail for move.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Application user dto
        /// </returns>
        AppUserDTO GetUserDetailForMove(int userId);

        /// <summary>
        /// Updates the user details for alumni company.
        /// </summary>
        /// <param name="user">The user.</param>
        void UpdateUserDetailsForAlumniCompany(AppUser user);

        /// <summary>
        /// Determines whether the specified user identifier is teacher.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier is teacher; otherwise, <c>false</c>.
        /// </returns>
        bool IsTeacher(int userId);

        /// <summary>
        /// Gets the user first log on date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the user first log on date.
        /// </returns>
        DateTime? GetUserFirstLogOnDate(int userId);

        /// <summary>
        /// Determines whether to prevent alumni user to create account.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="samlSubject">The saml subject.</param>
        /// <param name="email">The email.</param>
        /// <returns>
        /// true indicate to prevent for creating another account.
        /// </returns>
        bool IsPreventAlumniUserToCreateAccount(int companyId, string samlSubject, string email);

        /// <summary>
        /// Gets the user activity metrics.
        /// </summary>
        /// <param name="perCompany">if set to true, it is per company.</param>
        /// <returns>
        /// Returns user activity metrics
        /// </returns>
        DataSet GetUserActivityMetrics(bool perCompany);

        #endregion
    }
}