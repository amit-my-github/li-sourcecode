using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User list provider class
    /// </summary>
    public class UserListProvider : BusinessBase, IUserListProvider
    {
        #region Member variables

        /// <summary>
        /// The user list parser
        /// </summary>
        private readonly IUserListParser _userListParser;

        /// <summary>
        /// The authorizer
        /// </summary>
        private readonly IAuthorizer _authorizer;

        /// <summary>
        /// The excel generator
        /// </summary>
        private readonly IExcelGenerator _excelGenerator;

        /// <summary>
        /// The user management unit of work
        /// </summary>
        private readonly IUserManagementUnitOfWork _userManagementUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserListProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="userManagementUnitOfWork">The user management unit of work.</param>
        /// <param name="userListParser">The user list parser.</param>
        /// <param name="authorizer">The authorizer.</param>
        /// <param name="excelGenerator">The excel generator.</param>
        public UserListProvider(string subSiteCode, IUserManagementUnitOfWork userManagementUnitOfWork, IUserListParser userListParser, IAuthorizer authorizer, IExcelGenerator excelGenerator)
        {
            _userManagementUnitOfWork = userManagementUnitOfWork;
            _userListParser = userListParser;
            _authorizer = authorizer;
            _excelGenerator = excelGenerator;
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
            _userListParser.SubSiteCode = subSiteCode;
            _authorizer.SubSiteCode = subSiteCode;
            _excelGenerator.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _userListParser.UiCultureCode = uiCultureCode;
            _authorizer.UiCultureCode = uiCultureCode;
            _excelGenerator.UiCultureCode = uiCultureCode;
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
            var responseItems = new CompanyDataWithUserCounts();

            _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var userActiveStatusToleranceMinutes = DateTime.Now.AddMinutes(-1 * ConfigurationParameter.UserActiveStatusToleranceMinutes);
            var companyType = _userManagementUnitOfWork.CompanyRepository.GetCompanyType(companyId);
            var isCompanyTypeUniversity = false;
            if (string.Equals(companyType, CompanyType.University, StringComparison.OrdinalIgnoreCase))
            {
                isCompanyTypeUniversity = true;
            }
            var userCountData = _userManagementUnitOfWork.AppUserRepository.GetUserCounts(companyId, isCompanyTypeUniversity, userActiveStatusToleranceMinutes);

            if (userCountData.HasData())
            {
                responseItems.MaxUsers = userCountData.Tables[0].Rows[0].Field<int>("MaxUsers");
                responseItems.ActiveUsers = userCountData.Tables[1].Rows[0].Field<int>("ActiveUsers");
                responseItems.LoggedInUsers = userCountData.Tables[2].Rows[0].Field<int>("LoggedInUsers");
                responseItems.BlockedUsers = userCountData.Tables[3].Rows[0].Field<int>("BlockedUsers");
                responseItems.CompanyAdministrators = userCountData.Tables[4].Rows[0].Field<int>("CompanyAdministrators");
                responseItems.ExpiredUsers = userCountData.Tables[5].Rows[0].Field<int>("ExpiredUsers");
                responseItems.NotActiveUsers = userCountData.Tables[6].Rows[0].Field<int>("NotActiveUsers");
                responseItems.DeactivatedUsers = userCountData.Tables[7].Rows[0].Field<int>("DeactivatedUsers");
                responseItems.ApplicationNotYetUsed = userCountData.Tables[8].Rows[0].Field<int>("ApplicationNotYetUsed");
                responseItems.ApplicationNotUsedForLongTime = userCountData.Tables[9].Rows[0].Field<int>("ApplicationNotUsedForLongTime");
                responseItems.UnconfirmedUsers = userCountData.Tables[10].Rows[0].Field<int>("UnconfirmedUsers");
                responseItems.DeletedUsers = userCountData.Tables[11].Rows[0].Field<int>("DeletedUsers");
                if (userCountData.Tables.Count > 12 && isCompanyTypeUniversity)
                {
                    responseItems.UniversityStudents = userCountData.Tables[12].Rows[0].Field<int>("UniversityStudents");
                    responseItems.UniversityEmployees = userCountData.Tables[13].Rows[0].Field<int>("UniversityEmployees");
                    responseItems.UniversityTeachers = userCountData.Tables[14].Rows[0].Field<int>("UniversityTeachers");
                }                    
            }

            responseItems.CompanyName = _userManagementUnitOfWork.CompanyRepository.GetCompanyNameById(companyId);
            responseItems.CompanyType = companyType;
            var contractEndDate = _userManagementUnitOfWork.CompanyRepository.GetCompanyContractDetail(companyId).Contract_End;
            responseItems.AllowUserCreation = contractEndDate == null || contractEndDate >= DateTime.Now;
            responseItems.AllowUserImport = IsImportUsersAllowed(companyId, currentLoggedInUserId);
            return responseItems;
        }

        /// <summary>
        /// Determines whether is import users allowed.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="currentLoggedInUserId">The current logged in user identifier.</param>
        /// <returns>
        /// Returns true if import users functionality allowed, otherwise returns false.
        /// </returns>
        private bool IsImportUsersAllowed(int companyId, int currentLoggedInUserId)
        {
            var subscriptionType = _userManagementUnitOfWork.CompanyRepository.GetCompanySubscriptionType(companyId);
            var currentLoggedInUserRoles = _userManagementUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(currentLoggedInUserId);
            return currentLoggedInUserRoles.Contains(UserRole.LegalIntelligenceAdministrator) && (string.IsNullOrWhiteSpace(subscriptionType) || !subscriptionType.Equals(SubscriptionTypeCode.Sso));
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
            if (requestData != null)
            {
                _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var userActiveStatusToleranceMinutes = DateTime.Now.AddMinutes(-1 * ConfigurationParameter.UserActiveStatusToleranceMinutes);
                var startIndex = requestData.StartOffset;
                var endIndex = startIndex + ConfigurationParameter.PageSizeForAdminModule - 1;
                var userData = _userManagementUnitOfWork.AppUserRepository.GetUsers(requestData.SearchText, requestData.SortOrder, startIndex, endIndex, requestData.CompanyId, userActiveStatusToleranceMinutes);
                var response = new UserListResponse
                {
                    TotalResult = userData != null && userData.Tables["UsersTotal"] != null && userData.Tables["UsersTotal"].Rows.Count > 0 ? Convert.ToInt32(userData.Tables["UsersTotal"].Rows[0]["Count"], CultureInfo.InvariantCulture) : 0,
                    UserActiveStatusToleranceTime = userActiveStatusToleranceMinutes
                };
                response.Users.AddRange(FillUsers(userData));
                return response;
            }
            return null;
        }


        /// <summary>
        /// Exports the specified request data.
        /// </summary>
        /// <param name="requestData">request data.</param>
        /// <returns>
        /// Byte array of user details.
        /// </returns>
        public byte[] Export(UserListRequest requestData)
        {
            if (requestData != null)
            {
                _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var userActiveStatusToleranceMinutes = DateTime.Now.AddMinutes(-1 * ConfigurationParameter.UserActiveStatusToleranceMinutes);
                var userData = _userManagementUnitOfWork.AppUserRepository.GetUsers(requestData.SearchText, requestData.SortOrder, null, null, requestData.CompanyId, userActiveStatusToleranceMinutes);
                return _excelGenerator.Export(FillUsers(userData) as List<UserData>);
            }
            return new byte[0];
        }

        /// <summary>
        /// Gets the user list response.
        /// </summary>
        /// <param name="userData">The user data.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        private ICollection<UserData> FillUsers(DataSet userData)
        {
            var userDataResponse = new List<UserData>();
            if (userData != null && userData.Tables.Count > 0 && userData.Tables[0] != null && userData.Tables[0].Rows.Count > 0)
            {
                userDataResponse.AddRange(_userListParser.Parse(userData.Tables["UsersData"]));
            }
            return userDataResponse;
        }

        /// <summary>
        /// Gets the emails by user ids.
        /// </summary>
        /// <param name="groupEmailRequest">The group email request.</param>
        /// <returns>
        /// Returns status of operation and list of users containing their name and email address
        /// </returns>
        public GroupEmailResponse GetEmailsByUserIds(GroupEmailRequest groupEmailRequest)
        {
            if (groupEmailRequest != null)
            {
                if (!_authorizer.AuthorizeEditUserAccess(groupEmailRequest.LoggedInUserId, groupEmailRequest.UserIds))
                    return new GroupEmailResponse { Status = ResponseStatus.NoAccess };

                _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                if (groupEmailRequest.UserIds != null && groupEmailRequest.UserIds.Any())
                {
                    var userData = _userManagementUnitOfWork.AppUserRepository.GetEmailsByUserIds(groupEmailRequest.UserIds);
                    var appUserList = new List<AppUser>();
                    if (userData != null && userData.Tables[0] != null && userData.Tables[0].Rows.Count > 0)
                    {
                        appUserList.AddRange(from DataRow dataRow in userData.Tables[0].Rows select new AppUser { FullName = dataRow.Field<string>("FullName"), Email = dataRow.Field<string>("Email") });
                    }
                    return new GroupEmailResponse { Status = ResponseStatus.Success, Users = appUserList };
                }
                return new GroupEmailResponse { Status = ResponseStatus.Failure };
            }
            return null;
        }

        /// <summary>
        /// Gets the company admin email details by user email.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns list of company admin email addresses
        /// </returns>
        public ICollection<string> GetCompanyAdminEmailDetailsByUserEmail(string emailAddress)
        {
            var companyEmailDetailsList = _userManagementUnitOfWork.AppUserRepository.GetCompanyAdminEmailDetailsByUserEmail(emailAddress);
            return _userListParser.ParseUsersWithSsoDetails(companyEmailDetailsList).Select(x => x.VerifiedEmail).ToList();
        }

        /// <summary>
        /// Gets all company users.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns all company users response.
        /// </returns>
        public AllCompanyUserListResponse GetAllCompanyUsers(UserListRequest requestData)
        {
            if (requestData != null)
            {
                _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var userActiveStatusToleranceMinutes = DateTime.Now.AddMinutes(-1 * ConfigurationParameter.UserActiveStatusToleranceMinutes);
                var startIndex = requestData.StartOffset;
                var endIndex = startIndex + ConfigurationParameter.PageSizeForAdminModule - 1;
                var userOverviewData = Mapper.Map<UserListRequest, UserOverviewCriteria>(requestData);
                userOverviewData.StartIndex = startIndex;
                userOverviewData.EndIndex = endIndex;
                userOverviewData.UserActiveStatusToleranceMinutes = userActiveStatusToleranceMinutes;
                var userData = _userManagementUnitOfWork.AppUserRepository.GetAllCompanyUsers(userOverviewData);
                var response = new AllCompanyUserListResponse
                {
                    TotalResult = userData != null && userData.Tables["UsersTotal"] != null && userData.Tables["UsersTotal"].Rows.Count > 0 ? Convert.ToInt32(userData.Tables["UsersTotal"].Rows[0]["Count"], CultureInfo.InvariantCulture) : 0
                };
                response.Users.AddRange(FillAllCompanyUsers(userData));
                return response;
            }
            return null;
        }

        /// <summary>
        /// Gets the user list response.
        /// </summary>
        /// <param name="userData">The user data.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        private ICollection<AllCompanyUserData> FillAllCompanyUsers(DataSet userData)
        {
            var companyUserData = new List<AllCompanyUserData>();
            if (userData != null && userData.Tables.Count > 0 && userData.Tables[0] != null && userData.Tables[0].Rows.Count > 0)
            {
                companyUserData.AddRange(_userListParser.AllCompanyUsersParse(userData.Tables["UsersData"]));
            }
            return companyUserData;
        }

        /// <summary>
        /// Gets the emails for all company admin.
        /// </summary>
        /// <returns>Returns status of operation and list of company admin users containing their name and email address</returns>
        public GroupEmailResponse GetEmailsForAllCompanyAdmin()
        {
            _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var userData = _userManagementUnitOfWork.AppUserRepository.GetEmailsForAllCompanyAdmin();
            var appUserList = new List<AppUser>();
            if (userData != null && userData.Tables[0] != null && userData.Tables[0].Rows.Count > 0)
            {
                appUserList.AddRange(userData.Tables[0].Rows.Cast<DataRow>().Select(dataRow => new AppUser { FullName = dataRow.Field<string>("FullName"), Email = dataRow.Field<string>("Email") }));
            }
            return new GroupEmailResponse { Status = ResponseStatus.Success, Users = appUserList };
        }

        /// <summary>
        /// Gets the emails for all company admin.
        /// </summary>
        /// <returns>Returns status of operation and list of users containing their name and email address having IncludeInMailings true.</returns>
        public GroupEmailResponse GetEmailsForUserMailing()
        {
            _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var userData = _userManagementUnitOfWork.AppUserRepository.GetEmailsForUserMailing(UserMailingOperation.General);
            var appUserList = new List<AppUser>();
            if (userData != null && userData.Tables[0] != null && userData.Tables[0].Rows.Count > 0)
            {
                appUserList.AddRange(userData.Tables[0].Rows.Cast<DataRow>().Select(dataRow => new AppUser { FullName = dataRow.Field<string>("FullName"), Email = dataRow.Field<string>("Email") }));
            }
            return new GroupEmailResponse { Status = ResponseStatus.Success, Users = appUserList };
        }

        /// <summary>
        /// Gets the user automatic complete list.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of users for the given company id</returns>
        public ICollection<AppUser> GetUserAutoCompleteListForFeatureAccess(string searchText, int companyId, int featureId)
        {
            var result = new List<AppUser>();
            if (companyId > 0 && featureId > 0)
            {
                _userManagementUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var userData = _userManagementUnitOfWork.AppUserRepository.GetUserAutoCompleteListForFeatureAccess(searchText, companyId, featureId);
                result = Mapper.Map<List<AppUserDTO>, List<AppUser>>(userData.ToList());
            }
            return result;
        }

        /// <summary>
        /// Gets the user details by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the user details.
        /// </returns>
        public AppUserDTO GetUserDetailsByUserId(int userId)
        {
            var userDetails = _userManagementUnitOfWork.AppUserRepository.UserDetailsByUserId(userId);
            return userDetails ?? new AppUserDTO();
        }

        #endregion
    }
}