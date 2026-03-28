using LI.Model.BusinessModel.User;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// User management service proxy class
    /// </summary>
    public class UserManagementServiceProxy : ServiceProxyBase, IUserManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public UserManagementServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/User/UserManagement/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Verifies the email address.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns Email verification response
        /// </returns>
        public EmailVerificationResponse VerifyEmailAddress(int userId, string emailAddress)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"emailAddress", emailAddress}
                };
            return GetRequest<EmailVerificationResponse>("VerifyEmailAddress", queryParam);
        }

        /// <summary>
        /// Registers the user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Status
        /// </returns>
        public string RegisterUser(RegistrationRequest requestData)
        {
            return MakeRequest<string, RegistrationRequest>("RegisterUser", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Confirms the registration.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Status
        /// </returns>
        public string ConfirmRegistration(ConfirmRegistrationRequest requestData)
        {
            return MakeRequest<string, ConfirmRegistrationRequest>("ConfirmRegistration", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the user identifier by email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns userId
        /// </returns>
        public int GetUserIdByEmail(string email)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"email", email}
                };
            return GetRequest<int>("GetUserIdByEmail", queryParam);
        }

        /// <summary>
        /// Gets the user and department list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        public ICollection<SharingAutoCompleteData> GetUserAndDepartmentList(string searchText, int userId, string dossierType)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"searchText", searchText},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"dossierType", dossierType},
                };
            return GetRequest<ICollection<SharingAutoCompleteData>>("GetUserAndDepartmentList", queryParam);
        }

        /// <summary>
        /// Validate the bulk users list
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Validate user list response
        /// </returns>
        public ValidateUserEmailsResponse GetValidatedUsers(ValidateUserEmailsRequest requestData)
        {
            return MakeRequest<ValidateUserEmailsResponse, ValidateUserEmailsRequest>("GetValidatedUsers", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Ssoes the user password generation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        public void SsoUserPasswordGeneration(int userId, string password)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"password", password}
                };
            GetRequest<object>("SsoUserPasswordGeneration", queryParam);
        }

        /// <summary>
        /// Gets the user role assignment details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>
        /// Returns list of security roles
        /// </returns>
        public ICollection<SecurityRole> GetUserRoleAssignments(int companyId, int userId, int loggedInUserId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"loggedInUserId", loggedInUserId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<SecurityRole>>("GetUserRoleAssignments", queryParam);
        }

        /// <summary>
        /// Gets the user counts.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="currentLoggedInUserId">The current logged in user identifier.</param>
        /// <returns>
        /// Returns Company data with user counts
        /// </returns>
        public CompanyDataWithUserCounts GetUserCounts(int companyId, int currentLoggedInUserId)
        {
            var queryParam = new Dictionary<string, string>
                {
                     {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"currentLoggedInUserId", currentLoggedInUserId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<CompanyDataWithUserCounts>("GetUserCounts", queryParam);
        }

        /// <summary>
        /// Gets the user name and company name by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user name and company name
        /// </returns>
        public UserData GetNameAndCompanyNameById(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<UserData>("GetNameAndCompanyNameById", queryParam);
        }

        /// <summary>
        /// Gets the user list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns User list response
        /// </returns>
        public UserListResponse GetUsers(UserListRequest requestData)
        {
            return MakeRequest<UserListResponse, UserListRequest>("GetUsers", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Activates the users.
        /// </summary>
        /// <param name="activateUserRequest">The activate user request.</param>
        /// <returns>Returns response status.</returns>
        public string ActivateUsers(ActivateUserRequest activateUserRequest)
        {
            return MakeRequest<string, ActivateUserRequest>("ActivateUsers", ServiceRequestType.Post, activateUserRequest);
        }

        /// <summary>
        /// Gets the emails by user ids.
        /// </summary>
        /// <param name="groupEmailRequest">The group email request.</param>
        /// <returns>
        /// Returns status and list of users containing their name and email address
        /// </returns>
        public GroupEmailResponse GetEmailsByUserIds(GroupEmailRequest groupEmailRequest)
        {
            return MakeRequest<GroupEmailResponse, GroupEmailRequest>("GetEmailsByUserIds", ServiceRequestType.Post, groupEmailRequest);
        }

        /// <summary>
        /// Moves the users.
        /// </summary>
        /// <param name="moveUserRequest">The move user request.</param>
        public string MoveUsers(MoveUserRequest moveUserRequest)
        {
            return MakeRequest<string, MoveUserRequest>("MoveUsers", ServiceRequestType.Post, moveUserRequest);
        }

        /// <summary>
        /// Gets the admin and dossier details.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        /// <returns>
        /// Returns Remove user response data
        /// </returns>
        public RemoveUserResponse GetAdminAndDossierDetails(RemoveUserRequest removeUserRequest)
        {
            return MakeRequest<RemoveUserResponse, RemoveUserRequest>("GetAdminAndDossierDetails", ServiceRequestType.Post, removeUserRequest);
        }

        /// <summary>
        /// Removes the users.
        /// </summary>
        /// <param name="removeUserRequest">The remove user request.</param>
        /// <returns>
        /// Retunrs status operation.
        /// </returns>
        public string RemoveUsers(RemoveUserRequest removeUserRequest)
        {
            return MakeRequest<string, RemoveUserRequest>("RemoveUsers", ServiceRequestType.Post, removeUserRequest);
        }

        /// <summary>
        /// Deletes the user guid for given userids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns Status
        /// </returns>
        public string DeleteUserGuid(ICollection<int> userIds)
        {
            return MakeRequest<string, ICollection<int>>("DeleteUserGuid", ServiceRequestType.Post, userIds);
        }

        /// <summary>
        /// Gets the user detail data.
        /// </summary>
        /// <param name="userId">The comapny identifier.</param>
        /// <returns>
        /// Returns user detail data based on userid.
        /// </returns>
        public UserDetails UserDetails(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<UserDetails>("UserDetails", queryParam);
        }

        /// <summary>
        /// Saves the role assignment details.
        /// </summary>
        /// <param name="userRoleAssignmentRequest">The user role assignment request.</param>
        /// <returns>
        /// Returns status string
        /// </returns>
        public string SaveRoleAssignmentDetails(UserRoleAssignmentRequest userRoleAssignmentRequest)
        {
            return MakeRequest<string, UserRoleAssignmentRequest>("SaveRoleAssignmentDetails", ServiceRequestType.Post, userRoleAssignmentRequest);
        }

        /// <summary>
        /// Updates the specified user details.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <returns>
        /// Return reponse status and userid.
        /// </returns>
        public UserEditResponse Update(UserDetails userDetails)
        {
            return MakeRequest<UserEditResponse, UserDetails>("Update", ServiceRequestType.Post, userDetails);
        }

        /// <summary>
        /// Adds the specified user details.
        /// </summary>
        /// <param name="userDetails">The user details.</param>
        /// <returns>
        /// Return reponse status and userid.
        /// </returns>
        public UserEditResponse Add(UserDetails userDetails)
        {
            return MakeRequest<UserEditResponse, UserDetails>("Add", ServiceRequestType.Post, userDetails);
        }

        /// <summary>
        /// Gets the default detail for new user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return basic user details when create new user
        /// </returns>
        public UserDetails GetDefaultDetailForNewUser(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };

            return GetRequest<UserDetails>("GetDefaultDetailForNewUser", queryParam);
        }

        /// <summary>
        /// Gets the departments by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of departments of specified company
        /// </returns>
        public ICollection<string> GetDepartmentsByCompanyId(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<string>>("GetDepartmentsByCompanyId", queryParam);
        }

        /// <summary>
        /// Determines whether is valid edit the specified logged in user identifier.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return true if loggedin user's companyid and edit user company id are same else return false
        /// </returns>
        public bool IsAccessibleUser(int? loggedInUserId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"loggedInUserId", loggedInUserId.HasValue ? loggedInUserId.Value.ToString(CultureInfo.InvariantCulture) : null},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<bool>("IsAccessibleUser", queryParam);
        }

        /// <summary>
        /// Gets all company users.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns all company users.
        /// </returns>
        public AllCompanyUserListResponse GetAllCompanyUsers(UserListRequest requestData)
        {
            return MakeRequest<AllCompanyUserListResponse, UserListRequest>("GetAllCompanyUsers", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the emails for all company admin.
        /// </summary>
        /// <returns>
        /// Returns company admin users containing their name and email address.
        /// </returns>
        public GroupEmailResponse GetEmailsForAllCompanyAdmin()
        {
            return GetRequest<GroupEmailResponse>("GetEmailsForAllCompanyAdmin", null);
        }

        /// <summary>
        /// Gets the emails for user mailing.
        /// </summary>
        /// <returns>
        /// Returns users containing their name and email address having IncludeInMailings true.
        /// </returns>
        public GroupEmailResponse GetEmailsForUserMailing()
        {
            return GetRequest<GroupEmailResponse>("GetEmailsForUserMailing", null);
        }

        /// <summary>
        /// Gets the import users.
        /// </summary>
        /// <param name="importUserRequest">The import user request.</param>
        /// <returns>
        /// Returns import users.
        /// </returns>
        public ImportUserResponse GetImportUsers(ImportUserRequest importUserRequest)
        {
            return MakeRequest<ImportUserResponse, ImportUserRequest>("GetImportUsers", ServiceRequestType.Post, importUserRequest);
        }

        /// <summary>
        /// Adds the users.
        /// </summary>
        /// <param name="importUserRequest">The import user request.</param>
        /// <returns>
        /// Returns staus operation.
        /// </returns>
        public string AddUsers(ImportUserRequest importUserRequest)
        {
            return MakeRequest<string, ImportUserRequest>("AddUsers", ServiceRequestType.Post, importUserRequest);
        }

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="userListRequest">The report request.</param>
        /// <returns>
        /// Byte array of excel file
        /// </returns>
        public byte[] Export(UserListRequest userListRequest)
        {
            return MakeRequest<byte[], UserListRequest>("Export", ServiceRequestType.Post, userListRequest);
        }

        /// <summary>
        /// Gets the users for change ownership.
        /// </summary>
        /// <param name="autoCompleteUserRequest">The automatic complete user request.</param>
        /// <returns>
        /// Returns users for change ownership.
        /// </returns>
        public ICollection<AutoCompleteUserData> GetUsersForChangeOwnership(AutoCompleteUserRequest autoCompleteUserRequest)
        {
            return MakeRequest<ICollection<AutoCompleteUserData>, AutoCompleteUserRequest>("GetUsersForChangeOwnership", ServiceRequestType.Post, autoCompleteUserRequest);
        }

        /// <summary>
        /// Gets all roles.
        /// </summary>
        /// <returns>Returns all roles</returns>
        public ICollection<SecurityRole> GetAllRoles()
        {
            return GetRequest<ICollection<SecurityRole>>("GetAllRoles", null);
        }

        /// <summary>
        /// Gets the user automatic complete list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>
        /// Returns user List for autocomplete
        /// </returns>
        public ICollection<AppUser> GetUserAutoCompleteListForFeatureAccess(string searchText, int companyId, int featureId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"searchText", searchText},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"featureId", featureId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<AppUser>>("GetUserAutoCompleteListForFeatureAccess", queryParam);
        }

        /// <summary>
        /// Gets the email contacts which was used by user recently.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns email contacts which was used by user recently.
        /// </returns>
        public ICollection<string> GetEmailContacts(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId" , userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<string>>("GetEmailContacts", queryParam);
        }

        /// <summary>
        /// Determines whether is valid user to the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="identity">The identity.</param>
        /// <returns>
        /// True, if is valid user to the specified user identifier; otherwise, false.
        /// </returns>
        public bool IsValidUser(int userId, string identity)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId" , userId.ToString(CultureInfo.InvariantCulture)},
                {"identity" , identity}
            };
            return GetRequest<bool>("IsValidUser", queryParam);
        }

        /// <summary>
        /// Gets the alternative user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alternative userId
        /// </returns>
        public string GetAlternativeUserId(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId" , userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<string>("GetAlternativeUserId", queryParam);
        }

        /// <summary>
        /// Gets the user unique identifier by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the user uniqueId.
        /// </returns>
        public string GetUserUniqueIdById(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId" , userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<string>("GetUserUniqueIdById", queryParam);
        }

        /// <summary>
        /// Determines whether is valid automatic log on key the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="autoLogOnKey">The automatic log on key.</param>
        /// <returns>
        /// True if is valid automatic log on key the specified user identifier; otherwise, false.
        /// </returns>
        public bool IsValidAutoLogOnKey(int userId, string autoLogOnKey)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId" , userId.ToString(CultureInfo.InvariantCulture)},
                {"autoLogOnKey" , autoLogOnKey}
            };
            return GetRequest<bool>("IsValidAutoLogOnKey", queryParam);
        }

        /// <summary>
        /// Gets the user automatic log on key by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user automatic log on key
        /// </returns>
        public string GetUserAutoLogOnKeyById(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId" , userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<string>("GetUserAutoLogOnKeyById", queryParam);
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="emailToUsersRequest">The email to users request.</param>
        /// <returns>
        /// Returns Status
        /// </returns>
        public string SendMail(EmailToUsersRequest emailToUsersRequest)
        {
            return MakeRequest<string, EmailToUsersRequest>("SendMail", ServiceRequestType.Post, emailToUsersRequest);
        }

        /// <summary>
        /// Multiple session prevention token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///Returns Status
        /// </returns>
        public string AddMultipleSessionsPreventionToken(MultipleSessionsPreventionTokenRequest request)
        {
            return MakeRequest<string, MultipleSessionsPreventionTokenRequest>("AddMultipleSessionsPreventionToken", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the multiple session prevention token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns multiple session prevention token
        /// </returns>
        public string GetMultipleSessionsPreventionToken(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId" , userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<string>("GetMultipleSessionsPreventionToken", queryParam);
        }

        /// <summary>
        /// Multiple session prevention token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>

        public void RemoveMultipleSessionsTokenCache(int userId)
        {
            MakeRequest<object, int>("RemoveMultipleSessionsTokenCache", ServiceRequestType.Post, userId);
        }

        /// <summary>
        /// Gets the user disciplines.
        /// </summary>
        /// <returns>
        /// Returns list of user discipline
        /// </returns>
        public ICollection<UserDisciplineData> GetUserDisciplines()
        {
            return GetRequest<List<UserDisciplineData>>("GetUserDisciplines", null);
        }

        /// <summary>
        /// Registers as teacher.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string RegisterAsTeacher(RegisterAsTeacherRequest request)
        {
            return MakeRequest<string, RegisterAsTeacherRequest>("RegisterAsTeacher", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the pending alumni company move request status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string GetPendingAlumniCompanyMoveRequestStatus(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId" , userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<string>("GetPendingAlumniCompanyMoveRequestStatus", queryParam);
        }

        /// <summary>
        /// Determines whether alumni company exist.
        /// </summary>
        /// <returns>
        ///   <c>true</c> if alumni company exist; otherwise, <c>false</c>.
        /// </returns>
        public bool IsAlumniCompanyExist()
        {
            return GetRequest<bool>("IsAlumniCompanyExist", null);
        }

        /// <summary>
        /// Determines whether the specified email address exist.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        ///   <c>true</c> if the specified email address exist; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEmailAddressExist(int userId, string emailAddress)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId" , userId.ToString(CultureInfo.InvariantCulture)},
                {"emailAddress" , emailAddress}
            };
            return GetRequest<bool>("IsEmailAddressExist", queryParam);
        }

        /// <summary>
        /// Moves to alumni company.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string MoveToAlumniCompany(MoveToAlumniCompanyRequest request)
        {
            return MakeRequest<string, MoveToAlumniCompanyRequest>("MoveToAlumniCompany", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Validates the move to alumni company request.
        /// </summary>
        /// <param name="queueId">The queue identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string ValidateMoveToAlumniCompanyRequest(long queueId)
        {
            return MakeRequest<string, long>("ValidateMoveToAlumniCompanyRequest", ServiceRequestType.Post, queueId);
        }

        /// <summary>
        /// Determines whether the specified user identifier is teacher.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier is teacher; otherwise, <c>false</c>.
        /// </returns>
        public bool IsTeacher(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<bool>("IsTeacher", queryParam);
        }

        /// <summary>
        /// Cancels the move to alumni company request.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns True if Move to alumni company cancels; otherwise false
        /// </returns>
        public bool CancelMoveToAlumniCompanyRequest(int id)
        {
            return MakeRequest<bool, int>("CancelMoveToAlumniCompanyRequest", ServiceRequestType.Post, id);
        }

        /// <summary>
        /// Deletes the recent email address.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string DeleteRecentEmailAddress(int userId, string email)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId" , userId.ToString(CultureInfo.InvariantCulture)},
                {"email" , email}
            };
            return GetRequest<string>("DeleteRecentEmailAddress", queryParam);
        }

        #endregion
    }
}