using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security.Cryptography;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Appuser repository class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class AppUserRepository : RepositoryBase, IAppUserRepository
    {
        #region Methods

        /// <summary>
        /// Gets the company wise user identifier list.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return userid list
        /// </returns>
        public ICollection<int> GetCompanyWiseUserIdList(int companyId)
        {
            var userIdList = new List<int>();
            DataSet dsCompanyUsers;
            var sqlQuery = "SELECT AppUser.UserID FROM AppUser WHERE AppUser.CompID=@CompanyId AND AppUser.MarkDeleted <> 'Y' ";
            sqlQuery += "AND AppUser.UserID NOT IN (SELECT UserID FROM AppUser WHERE CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME) > CAST(CONVERT(VARCHAR,AppUser.EndDate,101) AS DATETIME) OR CAST(CONVERT(VARCHAR,AppUser.StartDate,101) AS DATETIME) > CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME)) ";
            sqlQuery += "AND AppUser.Email <> '' AND AppUser.Status <>'D'  AND AppUser.Status <> 'S' ";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                dsCompanyUsers = objDb.ExecuteDataSet(sqlQuery);
            }

            if (dsCompanyUsers != null && dsCompanyUsers.Tables[0].Rows.Count > 0)
            {
                userIdList.AddRange(from DataRow dr in dsCompanyUsers.Tables[0].Rows select Convert.ToInt32(dr["UserID"], CultureInfo.InvariantCulture));
            }

            return userIdList;
        }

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
        public DataSet GetUserAndDepartmentAutoCompleteListForTemplate(string searchText, int userId, int maxCountForUser, int companyId)
        {
            DataSet dsUserAndDepartmentDetails;
            var departmentQuery = string.Empty;
            var userNameQuery = string.Empty;
            var dbParams = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                departmentQuery = " and Department like '%' + @SearchText + '%' ";
                userNameQuery = " and FullName like '%' + @SearchText + '%' ";
                dbParams.Add("@SearchText", searchText);
            }

            var sqlQuery = "SELECT T.Text,T.Type,T.Value FROM( ";
            sqlQuery += "SELECT DISTINCT Department AS Text,'Department' AS Type,Department AS Value FROM AppUser ";
            sqlQuery += "WHERE MarkDeleted <>'Y' AND CompID=@CompanyId AND Status <> 'S' AND Department <> '' ";
            sqlQuery += "AND (StartDate IS NULL OR StartDate <= dbo.ufn_getDateOnly(GETDATE()) AND EndDate IS NULL OR EndDate >= dbo.ufn_getDateOnly(GETDATE())) " + departmentQuery;
            sqlQuery += "UNION ";
            sqlQuery += "SELECT DISTINCT TOP " + maxCountForUser.ToString(CultureInfo.InvariantCulture);
            sqlQuery += "FullName AS Text,'User' AS Type,CONVERT(NVARCHAR(20),AppUser.UserID )  AS Value FROM AppUser ";
            sqlQuery += "LEFT OUTER JOIN UserPreferences ON UserPreferences.UserID = AppUser.UserID ";
            sqlQuery += "WHERE MarkDeleted <>'Y' AND CompID=@CompanyId AND AppUser.UserID<>@UserId AND Status <> 'S' AND FullName <> '' ";
            sqlQuery += "AND (StartDate IS NULL OR StartDate <= dbo.ufn_getDateOnly(GETDATE()) AND EndDate IS NULL OR EndDate >= dbo.ufn_getDateOnly(GETDATE())) " + userNameQuery;
            sqlQuery += ") AS T ORDER BY T.Type,T.Text";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                foreach (KeyValuePair<string, object> paramItem in dbParams)
                {
                    objDb.AddParameter(paramItem.Key, paramItem.Value);
                }

                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@CompanyId", companyId);
                dsUserAndDepartmentDetails = objDb.ExecuteDataSet(sqlQuery);
            }

            return dsUserAndDepartmentDetails;
        }

        /// <summary>
        /// Already the added application user list by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns already added user data set by company id
        /// </returns>
        public DataSet AlreadyAddedAppUserListByCompanyId(int companyId, int sharingType, int? homepageTemplateId)
        {
            DataSet dsUserDetails;
            var sqlQuery = "SELECT DISTINCT AppUser.UserID,AppUser.FullName FROM AppUser ";
            sqlQuery += "INNER JOIN ShareHomepageTemplateIndividual ON ShareHomepageTemplateIndividual.UserId = AppUser.UserID ";
            sqlQuery += "INNER JOIN HomepageTemplate ON HomepageTemplate.Id = ShareHomepageTemplateIndividual.HomepageTemplateId ";
            sqlQuery += "WHERE HomepageTemplate.CompanyId=@CompanyId AND HomepageTemplate.SharingType=@SharingType ";
            if (homepageTemplateId.HasValue && homepageTemplateId.Value > 0)
            {
                sqlQuery += "AND ShareHomepageTemplateIndividual.HomepageTemplateId<>@HomepageTemplateId";
            }

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@SharingType", sharingType);
                if (homepageTemplateId.HasValue && homepageTemplateId.Value > 0)
                {
                    objDb.AddParameter("@HomepageTemplateId", homepageTemplateId.Value);
                }

                dsUserDetails = objDb.ExecuteDataSet(sqlQuery);
            }

            return dsUserDetails;
        }

        /// <summary>
        /// Gets the application user automatic complete list for catalog.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns catalog auto complete data for user name
        /// </returns>
        public DataSet GetAppUserAutoCompleteListForCatalog(string searchText, int companyId)
        {
            DataSet dsUserDetails;
            var sqlQuery = "SELECT AppUser.UserID,AppUser.FullName + ' - ' + AppUser.Email as FullName FROM AppUser ";
            sqlQuery += "INNER JOIN Company on AppUser.CompId=Company.CompID ";
            sqlQuery += "Where  AppUser.MarkDeleted <> 'Y' and Company.Contract_End >=dbo.ufn_getDateOnly(GETDATE()) and Company.CompID=@CompanyId ";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                sqlQuery += "and AppUser.FullName like '%' + @SearchText + '%' ";
            }

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    objDb.AddParameter("@SearchText", searchText);
                }

                objDb.AddParameter("@CompanyId", companyId);
                dsUserDetails = objDb.ExecuteDataSet(sqlQuery);
            }

            return dsUserDetails;
        }

        /// <summary>
        /// Already the added department list by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns already added department data by company id
        /// </returns>
        public DataSet AlreadyAddedDepartmentListByCompanyId(int companyId, int sharingType, int? homepageTemplateId)
        {
            DataSet dsUserDetails;
            var sqlQuery = "SELECT DISTINCT ShareHomepageTemplateDepartment.DepartmentName FROM ShareHomepageTemplateDepartment ";
            sqlQuery += "INNER JOIN HomepageTemplate ON HomepageTemplate.Id = ShareHomepageTemplateDepartment.HomepageTemplateId ";
            sqlQuery += "WHERE HomepageTemplate.CompanyId=@CompanyId AND HomepageTemplate.SharingType=@SharingType ";
            if (homepageTemplateId.HasValue && homepageTemplateId.Value > 0)
            {
                sqlQuery += "AND ShareHomepageTemplateDepartment.HomepageTemplateId<>@HomepageTemplateId";
            }

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@SharingType", sharingType);
                if (homepageTemplateId.HasValue && homepageTemplateId.Value > 0)
                {
                    objDb.AddParameter("@HomepageTemplateId", homepageTemplateId.Value);
                }

                dsUserDetails = objDb.ExecuteDataSet(sqlQuery);
            }

            return dsUserDetails;
        }

        /// <summary>
        /// Gets the last log on date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user last login timestamp
        /// </returns>
        public DateTime? GetLastLogOnDate(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(item => item.UserID == userId && item.MarkDeleted == DeleteStatus.No).Select(item => item.LastLogIn).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the user detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return user details</returns>
        public string GetUserName(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(item => item.UserID == userId).Select(item => item.FullName).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the user detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return user details</returns>
        public string GetUserEmail(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(item => item.UserID == userId).Select(item => item.Email).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the company name by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns company name
        /// </returns>
        public string GetCompanyNameByUser(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c }).Where(x => x.UserTable.UserID == userId).Select(x => x.CompanyTable.Name).FirstOrDefault();
            }
        }

        /// <summary>
        /// Validates the API user.
        /// </summary>
        /// <param name="clientId">The client identifier.</param>
        /// <returns>
        /// Returns Application user
        /// </returns>
        public AppUserDTO GetUserDetailWithSecretKey(string clientId)
        {
            var today = DateTime.Now.Date;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var validStatus = new List<string> { UserStatusCode.Valid, UserStatusCode.Released };
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c })
                    .Where(x => x.UserTable.Email == clientId && !x.UserTable.ApiSecretKey.Equals(null) && x.UserTable.MarkDeleted == DeleteStatus.No && x.CompanyTable.MarkDeleted == DeleteStatus.No && (validStatus.Contains(x.UserTable.Status) || (x.UserTable.Status.Equals(UserStatusCode.Deactivated) && x.UserTable.IsAllowApiAccessToDeactivatedUser))
                                && x.CompanyTable.Contract_Start <= today && (x.CompanyTable.Contract_End.Equals(null) || x.CompanyTable.Contract_End >= today))
                    .Select(x => new AppUserDTO { UserID = x.UserTable.UserID, StartDate = x.UserTable.StartDate, EndDate = x.UserTable.EndDate, ApiSecretKey = x.UserTable.ApiSecretKey }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the user by email address.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns Application user
        /// </returns>
        public AppUserDTO GetUserByEmailAddress(string emailAddress)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c })
                    .Where(x => x.UserTable.Email == emailAddress && x.UserTable.MarkDeleted == DeleteStatus.No && x.CompanyTable.MarkDeleted == DeleteStatus.No)
                    .Select(x => new AppUserDTO { UserID = x.UserTable.UserID, Email = x.UserTable.Email, CompID = x.UserTable.CompID }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Users the details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user detail data based on userid.
        /// </returns>
        public DataSet UserDetails(int userId)
        {
            var sqlQuery = new StringBuilder();

            sqlQuery.Append("SELECT AppUser.UserID AS UserID,ISNULL( AppUser.FullName,'' ) AS FullName, AppUser.AllowToCreateAccountViaAPI, AppUser.AllowToGenerateAutoLoginToken, AppUser.Email,AppUser.Telephone,Appuser.LastLogIn AS LastLoginDate, ISNULL(AppUser.LastActivityOn,Appuser.CurrentLogIn) as LastActivityDate,");
            sqlQuery.Append(" ISNULL( AppUser.IsFree,0 ) AS IsFree,AppUser.Status as Status,AppUser.ActiveStatus AS SessionStatus,");
            sqlQuery.Append(" AppUser.CompID AS CompanyID,Company.Name AS CompanyName, Company.CompanyType,appuser.department,");
            sqlQuery.Append(" Appuser.StartDate as StartDate,Appuser.EndDate as EndDate,ISNULL( appuser.IsIgnoreSSO,0 ) AS IsIgnoreSSO,appuser.ssostatus AS ssostatus,ISNULL( appuser.IncludeInMailings,0 ) AS IncludeInMailings,");
            sqlQuery.Append(" appuser.[functionArea] AS func,");
            sqlQuery.Append(" ISNULL(( SELECT UseAlternativeUserIdentification FROM CustomerSSODetail WHERE CustomerSSODetail.CompID = Company.CompID ),0 ) AS UseAlternativeUserIdentification,");
            sqlQuery.Append(" AppUser.AlternativeUserID, appuser.UserGUID,appuser.IsSsoPasswordGenerated,appuser.ApiSecretKey,AppUser.IsAllowUserLevelPasswordGeneration,ISNULL(AppUser.SendSourceAccessRightsChangeReport,0) AS SendSourceAccessRightsChangeReport,Company.NotifyInternalNews,Company.IsDisplayKnowhowOnPhp ");
            sqlQuery.Append(" ,AppUser.IsAllowApiAccessToDeactivatedUser ");
            sqlQuery.Append(" ,AppUser.IsExcludeUserFromDeactivation, AppUser.AffiliationType, AppUser.UniversityEmployeeType ");
            sqlQuery.Append(" FROM AppUser INNER JOIN Company ON AppUser.CompID = Company.CompID WHERE AppUser.MarkDeleted <> @MarkDeleted AND UserID IN( @UserID)");

            DataSet userDetailData;
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@MarkDeleted", DeleteStatus.Yes, DbType.AnsiString);
                userDetailData = objDb.ExecuteDataSet(sqlQuery.ToString());
            }

            return userDetailData;
        }

        /// <summary>
        /// Gets the departments.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Return user departments.
        /// </returns>
        public ICollection<string> GetDepartments(int companyId, string prefix)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.AppUsers.Where(x => x.MarkDeleted == DeleteStatus.No && x.CompID == companyId);
                query = !string.IsNullOrWhiteSpace(prefix)
                    ? query.Where(x => x.Department.StartsWith(prefix))
                    : query.Where(x => !x.Department.Equals(null) && x.Department != "");
                return query.OrderBy(x => x.Department).Select(x => x.Department).Distinct().ToList();
            }
        }

        /// <summary>
        /// Validate the bulk users list
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emails">array of emails.</param>
        /// <returns>
        /// Validate user list data
        /// </returns>
        public IList<AppUserDTO> GetValidateBulkUserList(int userId, ICollection<string> emails)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var today = DateTime.Now.Date;
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { User = a, Company = c })
                    .Where(x => x.User.Status != UserStatusCode.Unconfirmed && x.User.FullName != "" && x.User.MarkDeleted != DeleteStatus.Yes && x.User.UserID != userId && emails.Contains(x.User.Email) && (x.User.StartDate <= today || x.User.StartDate.Equals(null)) && (x.User.EndDate.Equals(null) || x.User.EndDate >= today) && x.User.CompID == ctx.AppUsers.FirstOrDefault(y => y.UserID == userId).CompID)
                    .Select(x => new AppUserDTO { FullName = x.User.FullName, UserID = x.User.UserID, Email = x.User.Email }).ToList();
            }
        }

        /// <summary>
        /// Gets the function area data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns user function area.
        /// </returns>
        /// <value>
        /// The function area data.
        /// </value>
        public ICollection<string> GetFunction(int companyId, string prefix)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.AppUsers.Where(x => x.MarkDeleted == DeleteStatus.No && x.CompID == companyId);
                query = !string.IsNullOrWhiteSpace(prefix)
                    ? query.Where(x => x.FunctionArea.StartsWith(prefix))
                    : query.Where(x => !x.FunctionArea.Equals(null) && x.FunctionArea != "");
                return query.OrderBy(x => x.FunctionArea).Select(x => x.FunctionArea).Distinct().ToList();
            }
        }

        /// <summary>
        /// Updates the specified application user.
        /// </summary>
        /// <param name="appUser">The application user.</param>
        /// <returns>
        /// Returns true if successfully updated data else false.
        /// </returns>
        public bool Update(AppUser appUser)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (appUser.UserID > 0)
                {
                    var userData = ctx.AppUsers.FirstOrDefault(m => m.UserID == appUser.UserID);
                    if (userData != null)
                    {
                        userData.FullName = appUser.FullName;
                        userData.Email = appUser.Email;
                        userData.Telephone = appUser.Telephone;
                        userData.Department = appUser.Department;
                        userData.IsIgnoreSSO = appUser.IsIgnoreSSO;
                        userData.IncludeInMailings = appUser.IncludeInMailings;
                        userData.IsFree = appUser.IsFree;
                        userData.StartDate = appUser.StartDate;
                        userData.EndDate = appUser.EndDate;
                        userData.FunctionArea = appUser.FunctionArea;
                        userData.SSOStatus = appUser.SSOStatus;
                        userData.IsAllowUserLevelPasswordGeneration = appUser.IsAllowUserLevelPasswordGeneration;
                        userData.SendSourceAccessRightsChangeReport = appUser.SendSourceAccessRightsChangeReport;
                        userData.IsAllowApiAccessToDeactivatedUser = appUser.IsAllowApiAccessToDeactivatedUser;
                        userData.IsExcludeUserFromDeactivation = appUser.IsExcludeUserFromDeactivation;
                        userData.AllowToGenerateAutoLoginToken = appUser.AllowToGenerateAutoLoginToken;
                        userData.AllowToCreateAccountViaAPI = appUser.AllowToCreateAccountViaAPI;
                        ctx.SaveChanges();
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Determines whether the specified application user is user exist.
        /// </summary>
        /// <param name="appUser">The application user.</param>
        /// <param name="useAlternativeUserId">if set to <c>true</c> then use alternative user identifier.</param>
        /// <returns>
        ///   <c>true</c> if specified application user is user exist; otherwise, <c>false</c>.
        /// </returns>
        public bool IsUserExist(AppUser appUser, bool useAlternativeUserId)
        {
            if (appUser != null)
            {
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var query = new StringBuilder();
                    if (useAlternativeUserId && !string.IsNullOrWhiteSpace(appUser.AlternativeUserID))
                    {
                        query.Append("SELECT AppUser.UserId FROM AppUser INNER JOIN Company ON AppUser.CompID=Company.CompID WHERE AppUser.MarkDeleted=@MarkDeleted AND Company.MarkDeleted=@MarkDeleted AND (AppUser.AlternativeUserID=@AlternativeUserID");
                        if (!string.IsNullOrWhiteSpace(appUser.Email))
                        {
                            query.Append(" OR AppUser.Email=@Email");
                            db.AddParameter("@Email", appUser.Email, DbType.AnsiString);
                        }
                        query.Append(")");
                        db.AddParameter("@AlternativeUserID", appUser.AlternativeUserID, DbType.AnsiString);
                    }
                    else
                    {
                        query.Append("SELECT AppUser.UserId FROM AppUser INNER JOIN Company ON AppUser.CompID=Company.CompID WHERE AppUser.MarkDeleted=@MarkDeleted AND Company.MarkDeleted=@MarkDeleted AND AppUser.Email=@Email");
                        db.AddParameter("@Email", appUser.Email, DbType.AnsiString);
                    }
                    db.AddParameter("@MarkDeleted", DeleteStatus.No, DbType.AnsiString);
                    var data = db.ExecuteDataSet(query.ToString());
                    return data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0;
                }
            }
            return false;
        }

        /// <summary>
        /// Gets the user data for dossier note indexing.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user data
        /// </returns>
        public ICollection<AppUserDTO> GetUserDataForDossierNoteIndexing(ICollection<int> userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c }).Where(x => userId.Contains(x.UserTable.UserID)).Select(x => new AppUserDTO { CompanyName = x.CompanyTable.Name, Email = x.UserTable.Email, CompID = x.CompanyTable.CompID, UserID = x.UserTable.UserID }).ToList();
            }
        }

        /// <summary>
        /// Gets the user counts.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="isCompanyTypeUniversity">if set to true then company type is university.</param>
        /// <param name="userActiveStatusToleranceMinutes">The user active status tolerance minutes.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetUserCounts(int companyId, bool isCompanyTypeUniversity, DateTime userActiveStatusToleranceMinutes)
        {
            DataSet dsData;
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var query = new StringBuilder();
                query.Append("SELECT MaxUsers FROM Company WHERE CompId = @CompanyId ");
                query.Append("SELECT COUNT(UserId) AS ActiveUsers FROM AppUser ");
                query.Append("WHERE CompId = @CompanyId AND MarkDeleted <> 'Y' ");
                query.Append("SELECT COUNT(UserId) AS LoggedInUsers FROM AppUser ");
                query.Append("WHERE ActiveStatus IN('" + UserActiveStatusCode.Active + "','" + UserActiveStatusCode.ActiveRegular + "','" + UserActiveStatusCode.ActiveSsoOffice + "','" + UserActiveStatusCode.ActiveSsoOutside + "') AND LastActivityOn > @LoginStatusToleranceTime AND (StartDate IS NULL OR StartDate <= GETDATE()) AND (EndDate IS NULL OR EndDate >= GETDATE()) AND MarkDeleted <> 'Y' AND CompId = @CompanyId ");
                query.Append("SELECT COUNT(UserId) AS BlockedUsers FROM AppUser ");
                query.Append("WHERE Status IN('" + UserStatusCode.Blocked + "') AND MarkDeleted <> 'Y' AND CompId = @CompanyId ");
                query.Append("SELECT COUNT(UserId) AS CompanyAdministrators FROM AppUser ");
                query.Append("WHERE MarkDeleted <> 'Y' AND UserID IN (SELECT UserID FROM AppUserRole WHERE Authority IN ('" + UserRole.LegalIntelligenceAdministrator + "','" + UserRole.CompanyAdministrator + "')) AND CompId = @CompanyId ");
                query.Append("SELECT COUNT(UserId) AS ExpiredUsers FROM AppUser ");
                query.Append("WHERE (CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME) > CAST(CONVERT(VARCHAR,AppUser.EndDate,101) AS DATETIME)) AND MarkDeleted <> 'Y' AND CompId = @CompanyId ");
                query.Append("SELECT COUNT(UserId) AS NotActiveUsers FROM AppUser ");
                query.Append("WHERE (CAST(CONVERT(VARCHAR,AppUser.StartDate,101) AS DATETIME) > CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME) OR Status='" + UserStatusCode.NotYetActive + "') AND MarkDeleted <> 'Y' AND CompId = @CompanyId ");
                query.Append("SELECT COUNT(UserId) AS DeactivatedUsers FROM AppUser WHERE status IN('" + UserStatusCode.Deactivated + "') AND MarkDeleted <> 'Y' AND CompId = @CompanyId ");
                query.Append("SELECT COUNT(UserId) AS ApplicationNotYetUsed FROM AppUser ");
                query.Append("WHERE Status IN('" + UserStatusCode.Released + "') AND LastLogin IS NULL AND MarkDeleted <> 'Y' AND CompId = @CompanyId ");
                query.Append("SELECT COUNT(UserId) AS ApplicationNotUsedForLongTime FROM AppUser ");
                query.Append("WHERE DATEDIFF(d,CurrentLogin,GETDATE())>=30 AND LastLogIn IS NOT NULL AND MarkDeleted <>'Y' AND CompId = @CompanyId ");
                query.Append("SELECT COUNT(UserId) AS UnconfirmedUsers FROM AppUser ");
                query.Append("WHERE Status IN('" + UserStatusCode.Unconfirmed + "') AND LastLogIn IS NULL AND MarkDeleted <> 'Y' AND CompId = @CompanyId ");
                query.Append("SELECT COUNT(UserId) AS DeletedUsers FROM AppUser WHERE MarkDeleted = 'Y' AND CompId = @CompanyId ");
                if (isCompanyTypeUniversity)
                {
                    query.Append("SELECT COUNT(UserId) AS UniversityStudents FROM AppUser WHERE AffiliationType = '" + UniversityAffiliationType.Student + "' AND MarkDeleted <> 'Y' AND CompId = @CompanyId ");
                    query.Append("SELECT COUNT(UserId) AS UniversityEmployees FROM AppUser WHERE AffiliationType = '" + UniversityAffiliationType.Employee + "' AND UniversityEmployeeType IS NULL AND MarkDeleted <> 'Y' AND CompId = @CompanyId ");
                    query.Append("SELECT COUNT(UserId) AS UniversityTeachers FROM AppUser WHERE AffiliationType = '" + UniversityAffiliationType.Employee + "' AND UniversityEmployeeType = '" + UniversityEmployeeType.Teacher + "' AND MarkDeleted <> 'Y' AND CompId = @CompanyId ");
                }
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@LoginStatusToleranceTime", userActiveStatusToleranceMinutes);
                dsData = objDb.ExecuteDataSet(query.ToString());
            }

            return dsData;
        }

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
        public DataSet GetUsers(string searchText, string sortOrder, int? startIndex, int? endIndex, int companyId, DateTime userActiveStatusToleranceMinutes)
        {
            DataSet dsUser;
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var query = new StringBuilder();
                query.Append("SELECT UserId, FullName, Email, StartDate, EndDate, LastLoginDate, LastActivityDate, Status, IsFree, IsAdmin, IsIgnoreSSO, AllowSelfService, SSOStatus, CompanySSOStatus, SubscriptionType, Department, FunctionArea, ActiveStatus, BlockedOnDate, DeactivationDate, AlternativeUserId, UseAlternativeUserIdentification, IsEmailVerified, LastActivityOn,SSOPasswordGeneration,IsAllowUserLevelPasswordGeneration,Telephone,DeletedOn,MarkDeleted ");
                query.Append("FROM (SELECT ROW_NUMBER() OVER(ORDER BY " + ParseSortOrder(sortOrder) + ") as RowNum, AppUser.UserID as UserID, AppUser.FullName, AppUser.Email, ");
                query.Append("AppUser.Telephone, Appuser.LastLogIn AS LastLoginDate, ISNULL(AppUser.LastActivityOn,Appuser.CurrentLogIn) AS LastActivityDate, IsFree, ");
                query.Append("ISNULL((SELECT 1 FROM AppUserRole WHERE AppUserRole.UserID=AppUser.UserID AND Authority IN ('ROLE_LI_ADMIN','ROLE_COMPANY_ADMIN')),0) AS IsAdmin, ");
                query.Append("AppUser.ActiveStatus, AppUser.Department, AppUser.FunctionArea, ");
                query.Append("AppUser.StartDate, AppUser.EndDate, AppUser.IsIgnoreSSO, AppUser.SSOStatus, AppUser.Status, AppUser.BlockedOnDate, AppUser.DeactivationDate, AppUser.DeletedOn, AppUser.MarkDeleted, ");
                query.Append("AppUser.AlternativeUserId, AppUser.IsEmailVerified, UseAlternativeUserIdentification, AppUser.LastActivityOn, ");
                query.Append("Company.SubscriptionType, CSD.SSOStatus AS CompanySSOStatus, AllowSelfService,CSD.SSOPasswordGeneration, isnull( AppUser.IsAllowUserLevelPasswordGeneration,0) as IsAllowUserLevelPasswordGeneration ");
                query.Append("FROM AppUser INNER JOIN Company On AppUser.CompID = Company.CompID ");
                query.Append("LEFT OUTER JOIN CustomerSSODetail CSD ON CSD.CompID = Company.CompID ");
                query.Append("WHERE AppUser.CompID=@CompanyId ");
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query.Append("AND (AppUser.FullName like @SearchText OR AppUser.Email like @SearchText OR AlternativeUserId like @SearchText) ");
                    objDb.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", searchText.Trim().EscapeSqlLikeWildcardCharacter()));
                }
                if (!string.IsNullOrWhiteSpace(sortOrder))
                {
                    query.Append(ParseFilterOptions(sortOrder, userActiveStatusToleranceMinutes, objDb));
                }

                query.Append(") AS UserDetails ");
                if (startIndex.HasValue && endIndex.HasValue)
                {
                    query.Append("WHERE UserDetails.RowNum BETWEEN @StartIndex AND @EndIndex ");
                    objDb.AddParameter("@StartIndex", startIndex.Value);
                    objDb.AddParameter("@EndIndex", endIndex.Value);
                }

                query.Append("ORDER BY RowNum");
                objDb.AddParameter("@CompanyId", companyId);
                dsUser = objDb.ExecuteDataSet(query.ToString());
            }

            DataSet dsTotal;
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var query = new StringBuilder();
                query.Append("SELECT COUNT(*) FROM AppUser ");
                query.Append("INNER JOIN Company ON AppUser.CompID = Company.CompID ");
                query.Append("LEFT OUTER JOIN CustomerSSODetail CSD ON CSD.CompID = Company.CompID ");
                query.Append("WHERE AppUser.CompID = @CompanyId ");
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    query.Append("AND (AppUser.FullName like @SearchText OR AppUser.Email like @SearchText OR AlternativeUserId like @SearchText) ");
                    objDb.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", searchText.Trim().EscapeSqlLikeWildcardCharacter()));
                }
                if (!string.IsNullOrWhiteSpace(sortOrder))
                {
                    query.Append(ParseFilterOptions(sortOrder, userActiveStatusToleranceMinutes, objDb));
                }

                if (startIndex.HasValue && endIndex.HasValue)
                {
                    objDb.AddParameter("@StartIndex", startIndex.Value);
                    objDb.AddParameter("@EndIndex", endIndex.Value);
                }

                objDb.AddParameter("@CompanyId", companyId);
                dsTotal = objDb.ExecuteDataSet(query.ToString());
            }

            var dsFinal = new DataSet
            {
                Locale = CultureInfo.InvariantCulture
            };
            if (dsUser != null && dsUser.Tables.Count > 0)
            {
                dsUser.Tables[0].TableName = "UsersData";
                dsFinal.Tables.Add(dsUser.Tables[0].Copy());
            }

            if (dsTotal != null && dsTotal.Tables.Count > 0)
            {
                dsTotal.Tables[0].TableName = "UsersTotal";
                dsTotal.Tables["UsersTotal"].Columns[0].ColumnName = "Count";
                dsFinal.Tables.Add(dsTotal.Tables[0].Copy());
            }

            return dsFinal;
        }

        /// <summary>
        /// Parses the sort order.
        /// </summary>
        /// <param name="userSortOrder">The user sort order.</param>
        /// <returns>
        /// Returns sort order
        /// </returns>
        private static string ParseSortOrder(string userSortOrder)
        {
            string sortOrder;
            switch (userSortOrder)
            {
                case UserListOptions.Department:
                    sortOrder = "CASE WHEN (Department IS NULL OR Department = '') THEN 1 ELSE 0 END, Department ASC, Email ASC, AlternativeUserId ASC";
                    break;
                case UserListOptions.Function:
                    sortOrder = "CASE WHEN (FunctionArea IS NULL OR FunctionArea = '') THEN 1 ELSE 0 END, FunctionArea ASC, Email ASC, AlternativeUserId ASC";
                    break;
                case UserListOptions.Status:
                    sortOrder = "CASE WHEN (CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME) > CAST(CONVERT(VARCHAR,AppUser.EndDate,101) AS DATETIME)) THEN 7 ";
                    sortOrder += "WHEN (CAST(CONVERT(VARCHAR,AppUser.StartDate,101) AS DATETIME) > CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME)) THEN 5 ";
                    sortOrder += "WHEN AppUser.Status = '" + UserStatusCode.New + "' THEN 4 ";
                    sortOrder += "WHEN AppUser.Status = '" + UserStatusCode.Blocked + "' THEN 1 ";
                    sortOrder += "WHEN AppUser.Status = '" + UserStatusCode.Valid + "' THEN 3 ";
                    sortOrder += "WHEN AppUser.Status = '" + UserStatusCode.Released + "' THEN 9 ";
                    sortOrder += "WHEN AppUser.Status = '" + UserStatusCode.NotYetActive + "' THEN 5 ";
                    sortOrder += "WHEN AppUser.Status = '" + UserStatusCode.Deactivated + "' THEN 2 ";
                    sortOrder += "WHEN AppUser.Status = '" + UserStatusCode.Unconfirmed + "' THEN 6 ";
                    sortOrder += "END ASC, Email ASC, Email ASC, AlternativeUserId ASC";
                    break;
                case UserListOptions.LoggedIn:
                    sortOrder = "ActiveStatus ASC, Email ASC, AlternativeUserId ASC";
                    break;
                case UserListOptions.StartDate:
                    sortOrder = "StartDate DESC, Email ASC, AlternativeUserId ASC";
                    break;
                default:
                    sortOrder = "Email ASC, AlternativeUserId ASC";
                    break;
            }

            return sortOrder;
        }

        /// <summary>
        /// Parses the filter options.
        /// </summary>
        /// <param name="userSortOrder">The user sort order.</param>
        /// <param name="userActiveStatusToleranceMinutes">The user active status tolerance minutes.</param>
        /// <param name="db">The database.</param>
        /// <returns>
        /// Returns filter options
        /// </returns>
        private static string ParseFilterOptions(string userSortOrder, DateTime userActiveStatusToleranceMinutes, DatabaseHelper db)
        {
            string filterOption = string.Empty;
            if (!string.Equals(userSortOrder, UserListOptions.DeletedCustomers))
            {
                filterOption += "AND AppUser.MarkDeleted<>'Y' ";
            }
            if (string.Equals(userSortOrder, UserListOptions.ActiveUserName, StringComparison.OrdinalIgnoreCase))
            {
                filterOption += "AND (AppUser.Status <> @Deactivated) ";
                filterOption += "AND (EndDate IS NULL OR EndDate >= GETDATE()) ";
                db.AddParameter("@Deactivated", UserStatusCode.Deactivated, DbType.AnsiString);
            }
            else if (string.Equals(userSortOrder, UserListOptions.Administrators, StringComparison.OrdinalIgnoreCase))
            {
                var authorityRole = new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator };
                filterOption += "AND AppUser.UserId in (SELECT DISTINCT UserId FROM AppUserRole WHERE AppUserRole.UserID=AppUser.UserID AND Authority IN ({0}) ) ";
                var param = db.AddParameters("a", authorityRole, DbType.AnsiString);
                filterOption = string.Format(CultureInfo.InvariantCulture, filterOption, param);
            }
            else if (string.Equals(userSortOrder, UserListOptions.LoggedIn, StringComparison.OrdinalIgnoreCase))
            {
                var statusCodes = new List<string> { UserActiveStatusCode.Active, UserActiveStatusCode.ActiveRegular, UserActiveStatusCode.ActiveSsoOffice, UserActiveStatusCode.ActiveSsoOutside };
                filterOption += "AND ActiveStatus in ({0}) ";
                filterOption += " AND (LastActivityOn > @LastActivityOn) ";
                filterOption += "AND (StartDate IS NULL OR StartDate <= GETDATE()) and (EndDate IS NULL OR EndDate >= GETDATE()) ";
                db.AddParameter("@LastActivityOn", userActiveStatusToleranceMinutes);
                var paramStatusCode = db.AddParameters("s", statusCodes, DbType.AnsiString);
                filterOption = string.Format(CultureInfo.InvariantCulture, filterOption, paramStatusCode);
            }
            else if (string.Equals(userSortOrder, UserListOptions.Valid, StringComparison.OrdinalIgnoreCase))
            {
                filterOption += "AND (AppUser.Status = @ValidStatus) ";
                filterOption += "AND (EndDate IS NULL OR EndDate >= GETDATE()) ";
                filterOption += "AND (StartDate IS NULL OR StartDate < GETDATE()) ";
                db.AddParameter("@ValidStatus", UserStatusCode.Valid, DbType.AnsiString);
            }
            else if (string.Equals(userSortOrder, UserListOptions.Released, StringComparison.OrdinalIgnoreCase))
            {
                filterOption += "AND AppUser.Status = @Status AND LastLogIn IS NULL ";
                db.AddParameter("@Status", UserStatusCode.Released, DbType.AnsiString);
            }
            else if (string.Equals(userSortOrder, UserListOptions.Blocked, StringComparison.OrdinalIgnoreCase))
            {
                filterOption += "AND AppUser.Status = @BlockedStatus ";
                db.AddParameter("@BlockedStatus", UserStatusCode.Blocked, DbType.AnsiString);
            }
            else if (string.Equals(userSortOrder, UserListOptions.LastUsedMoreThan30Days, StringComparison.OrdinalIgnoreCase))
            {
                filterOption += "AND DATEDIFF(d,CurrentLogin,GETDATE())>=30 AND LastLogIn IS NOT NULL ";
            }
            else if (string.Equals(userSortOrder, UserListOptions.Deactivated, StringComparison.OrdinalIgnoreCase))
            {
                filterOption += "AND AppUser.Status = @DeactivatedStatus ";
                db.AddParameter("@DeactivatedStatus", UserStatusCode.Deactivated, DbType.AnsiString);
            }
            else if (string.Equals(userSortOrder, UserListOptions.Expired, StringComparison.OrdinalIgnoreCase))
            {
                filterOption += "AND DATEADD(day,1,EndDate) < GETDATE() ";
            }
            else if (string.Equals(userSortOrder, UserListOptions.NotActivated, StringComparison.OrdinalIgnoreCase))
            {
                filterOption += "AND (AppUser.Status = @NotYetActive OR CAST(CONVERT(VARCHAR,StartDate,101) AS DATETIME) > CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME)) ";
                db.AddParameter("@NotYetActive", UserStatusCode.NotYetActive, DbType.AnsiString);
            }
            else if (string.Equals(userSortOrder, UserListOptions.Unconfirmed, StringComparison.OrdinalIgnoreCase))
            {
                filterOption += "AND AppUser.Status = @Unconfirmed  AND LastLogIn IS NULL ";
                db.AddParameter("@Unconfirmed", UserStatusCode.Unconfirmed, DbType.AnsiString);
            }
            else if (string.Equals(userSortOrder, UserListOptions.UniversityStudents, StringComparison.OrdinalIgnoreCase))
            {
                filterOption += "AND AppUser.AffiliationType = @Student ";
                db.AddParameter("@Student", UniversityAffiliationType.Student, DbType.AnsiString);
            }
            else if (string.Equals(userSortOrder, UserListOptions.UniversityEmployees, StringComparison.OrdinalIgnoreCase))
            {
                filterOption += "AND AppUser.AffiliationType = @Employee AND AppUser.UniversityEmployeeType IS NULL ";
                db.AddParameter("@Employee", UniversityAffiliationType.Employee, DbType.AnsiString);
            }
            else if (string.Equals(userSortOrder, UserListOptions.UniversityTeachers, StringComparison.OrdinalIgnoreCase))
            {
                filterOption += "AND AppUser.UniversityEmployeeType = @Teacher ";
                db.AddParameter("@Teacher", UniversityEmployeeType.Teacher, DbType.AnsiString);
            }
            else if (string.Equals(userSortOrder, UserListOptions.DeletedCustomers, StringComparison.OrdinalIgnoreCase))
            {
                filterOption = "AND AppUser.MarkDeleted = 'Y' ";
            }
            return filterOption;
        }

        /// <summary>
        /// Activates the users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="status">The status.</param>
        /// <returns>
        /// Returns true if user status has been updated successfully, otherwise returns false
        /// </returns>
        public bool ActivateUsers(ICollection<int> userIds, string status)
        {
            if (userIds != null && userIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var currentDateTime = DateTime.Now;
                    foreach (var userId in userIds)
                    {
                        var user = ctx.AppUsers.FirstOrDefault(x => x.UserID == userId);
                        if (user != null)
                        {
                            user.Status = status;
                            user.ActivationDate = currentDateTime;
                            ctx.SaveChanges();
                        }
                    }
                }

                return true;
            }

            return false;
        }

        /// <summary>
        /// Gets the emails by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns list of users containing their name and email address
        /// </returns>
        public DataSet GetEmailsByUserIds(ICollection<int> userIds)
        {
            DataSet dsUsers;
            var sqlQuery = "SELECT FullName, Email FROM AppUser WHERE UserId IN ({0}) ";
            sqlQuery += "AND ISNULL(Email,'')<>'' ";
            sqlQuery += "AND UserId NOT IN (SELECT AppUser.UserId from AppUser INNER JOIN Company ON Appuser.CompId = Company.CompId INNER JOIN CustomerSSODetail ON company.CompID = CustomerSSODetail.CompID WHERE AppUser.MarkDeleted = 'N' AND Company.MarkDeleted = 'N' AND UseAlternativeUserIdentification = 1 AND ISNULL(AppUser.Email,'')<>'' AND ISNULL(AppUser.IsEmailVerified, 0) = 0) ";
            sqlQuery += "ORDER BY FullName Asc";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("u", userIds.ToList());
                dsUsers = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }

            return dsUsers;
        }

        /// <summary>
        /// Gets the user details for unblock list.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns List of users with sso details
        /// </returns>
        public ICollection<AppUserDTO> GetUserWithSsoDetails(ICollection<int> userIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .GroupJoin(ctx.Companies, appUser => appUser.CompID, company => company.CompID, (appUser, companyJoin) => new { appUser, companyJoin })
                    .SelectMany(x => x.companyJoin.DefaultIfEmpty(), (appUserCompanyJoin, company) => new { appUserCompanyJoin, company })
                    .Where(y => userIds.Contains(y.appUserCompanyJoin.appUser.UserID))
                    .Select(z => new AppUserDTO
                    {
                        UserID = z.appUserCompanyJoin.appUser.UserID,
                        FullName = z.appUserCompanyJoin.appUser.FullName,
                        Email = z.appUserCompanyJoin.appUser.Email,
                        CompID = z.company.CompID,
                        SSOStatus = z.appUserCompanyJoin.appUser.SSOStatus,
                        IsSsoPasswordGenerated = z.appUserCompanyJoin.appUser.IsSsoPasswordGenerated,
                        IsEmailVerified = z.appUserCompanyJoin.appUser.IsEmailVerified,
                        AlternativeUserID = z.appUserCompanyJoin.appUser.AlternativeUserID,
                        UseAlternativeUserIdentification = ctx.CustomerSSODetails
                                                                   .Where(customerSsoDetail => customerSsoDetail.CompID == z.company.CompID)
                                                                   .Select(customerSsoDetail => new
                                                                   {
                                                                       customerSsoDetail.UseAlternativeUserIdentification
                                                                   }
                                                                   ).FirstOrDefault().UseAlternativeUserIdentification ?? false

                    }
                    ).ToList();
            }
        }

        /// <summary>
        /// Gets the user status and self service by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Application user DTO
        /// </returns>
        public AppUserDTO GetUserStatusAndSelfServiceById(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .Join(ctx.Companies, appUser => appUser.CompID, company => company.CompID, (appUser, company) => new { appUser, company })
                    .Where(x => x.appUser.UserID == userId)
                    .Select(x => new AppUserDTO
                    {
                        Status = x.appUser.Status,
                        AllowSelfService = x.company.AllowSelfService ?? false,
                        SubscriptionType = x.company.SubscriptionType
                    }
                    ).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the user details for generated password.
        /// </summary>
        /// <param name="user">The user.</param>
        public void UpdateUserDetailsForGeneratedPassword(AppUserDTO user)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userDetails = ctx.AppUsers.FirstOrDefault(x => x.UserID == user.UserID);
                if (userDetails != null)
                {
                    userDetails.Password = user.Password;
                    userDetails.Status = user.Status;
                    userDetails.InvLogOnCount = user.InvLogOnCount;
                    userDetails.IsSsoPasswordGenerated = user.IsSsoPasswordGenerated;
                    userDetails.AutoLogOnKey = null;
                    if (user.IsUpdateSsoUserLastActivateDate)
                    {
                        userDetails.SelfServiceUserLastActivatedOn = DateTime.Now;
                    }

                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the company admin email by user email.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns list of company admins
        /// </returns>
        public ICollection<AppUserDTO> GetCompanyAdminEmailDetailsByUserEmail(string emailAddress)
        {
            int companyId;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                companyId = ctx.AppUsers.Where(y => y.Email == emailAddress && y.MarkDeleted == DeleteStatus.No).Select(x => x.CompID).FirstOrDefault();
            }
            return GetCompanyAdminEmailDetailsById(companyId);
        }

        /// <summary>
        /// Gets the company admin email details by identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company admin email details
        /// </returns>
        public ICollection<AppUserDTO> GetCompanyAdminEmailDetailsById(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .Join(ctx.AppUserRoles, appUser => appUser.UserID, appUserRoles => appUserRoles.UserID, (appUser, appUserRoles) => new { appUser, appUserRoles })
                    .GroupJoin(ctx.CustomerSSODetails, au => au.appUser.CompID, cs => cs.CompID, (au, cs) => new { au, cs })
                    .SelectMany(x => x.cs.DefaultIfEmpty(), (user, cs) => new { user, cs })
                    .Where(x => x.user.au.appUserRoles.Authority == UserRole.CompanyAdministrator && x.user.au.appUser.MarkDeleted == DeleteStatus.No && x.user.au.appUser.CompID == companyId)
                    .Select(x => new AppUserDTO
                    {
                        Email = x.user.au.appUser.Email,
                        AlternativeUserID = x.user.au.appUser.AlternativeUserID,
                        UseAlternativeUserIdentification = x.cs.UseAlternativeUserIdentification ?? false,
                        IsEmailVerified = x.user.au.appUser.IsEmailVerified
                    }).ToList();
            }
        }

        /// <summary>
        /// Users the count with limit.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns user counts along with limit
        /// </returns>
        public AppUserDTO GetUserCountWithLimit(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Companies
                    .Where(company => company.CompID == companyId)
                    .Select(company => new AppUserDTO
                    {
                        MaxUsers = company.MaxUsers,
                        UserCount = ctx.AppUsers.Count(appUser => appUser.CompID == company.CompID && appUser.MarkDeleted == DeleteStatus.No && !appUser.IsFree),
                        CompanyType = company.CompanyType
                    }
                    ).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the user start date end date by user identifier.
        /// </summary>
        /// <param name="userId">The user id.</param>
        /// <returns>
        /// Returns user start date and end date.
        /// </returns>
        public AppUserDTO GetUserStartDateEndDateByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .Where(user => user.UserID == userId)
                    .Select(userDetails => new AppUserDTO
                    {
                        UserID = userDetails.UserID,
                        StartDate = userDetails.StartDate,
                        EndDate = userDetails.EndDate
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the user details for company change.
        /// </summary>
        /// <param name="user">The user.</param>
        public void UpdateUserDetailsForCompanyChange(AppUserDTO user)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userDetails = ctx.AppUsers.FirstOrDefault(x => x.UserID == user.UserID);
                if (userDetails != null)
                {
                    userDetails.CompID = user.CompID;
                    userDetails.StartDate = user.StartDate;
                    userDetails.EndDate = user.EndDate;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the free user count by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns total count of free users.
        /// </returns>
        public int GetFreeUserCountByCompany(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Count(user => user.CompID == companyId && user.MarkDeleted == DeleteStatus.No && user.IsFree);
            }
        }

        /// <summary>
        /// Gets the basic information.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Application user
        /// </returns>
        public AppUserDTO GetBasicInformation(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => x.UserID == userId).Select(x => new AppUserDTO { UserID = x.UserID, Email = x.Email, CompID = x.CompID, Department = x.Department, FunctionArea = x.FunctionArea, FullName = x.FullName, IsEmailVerified = x.IsEmailVerified, AlternativeUserID = x.AlternativeUserID }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Saves the password.
        /// </summary>
        /// <param name="appUser">The application user.</param>
        /// <param name="allowSelfService">The allow self service.</param>
        /// <param name="isUpdateSsoUserLastActivateDate">is update sso user last activate date.</param>
        public void SavePassword(AppUser appUser, bool? allowSelfService, bool isUpdateSsoUserLastActivateDate)
        {
            if (appUser != null)
            {
                var sql = "UPDATE AppUser SET Password = @Password, Status = @Status, AutoLogOnKey = NULL, InvLogonCount = @InvLogonCount" + (appUser.IsSsoPasswordGenerated.HasValue && appUser.IsSsoPasswordGenerated.Value ? ", IsSsoPasswordGenerated=1" : string.Empty);
                if (isUpdateSsoUserLastActivateDate)
                {
                    sql += " , SelfServiceUserLastActivatedOn = getDate() ";
                }

                sql += " WHERE UserID=@UserID";
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@Password", appUser.Password, DbType.AnsiString);
                    objDb.AddParameter("@Status", appUser.Status, DbType.AnsiString);
                    objDb.AddParameter("@UserID", appUser.UserID);
                    objDb.AddParameter("@InvLogonCount", 0);
                    objDb.ExecuteNonQuery(sql);
                }
            }
        }

        /// <summary>
        /// Gets the admin email address.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Return admin email addresses based on register email address.
        /// </returns>
        public DataSet GetAdminEmailAddress(string emailAddress)
        {
            if (!string.IsNullOrWhiteSpace(emailAddress))
            {
                var sqlQuery = "SELECT tbl.VerifiedEmail AS Email ";
                sqlQuery += " FROM (Select appuser.UserID ,appuser.CompID as CompanyID,appuser.MarkDeleted,";
                sqlQuery += " case when IsNull((select UseAlternativeUserIdentification from CustomerSSODetail Where CustomerSSODetail.CompID=Company.CompID),0) = 1 ";
                sqlQuery += " then case when IsNull(AppUser.IsEmailVerified,0)=1 then IsNull(AppUser.Email,'') else '' end ";
                sqlQuery += " else IsNull(AppUser.Email,'')  end   as VerifiedEmail from AppUser ";
                sqlQuery += " INNER JOIN Company On AppUser.CompID = Company.CompID) AS tbl ";
                sqlQuery += " INNER JOIN AppUserRole ON tbl.UserID = AppUserRole.UserID ";
                sqlQuery += " WHERE tbl.CompanyID IN( SELECT AppUser.CompID FROM AppUser ";
                sqlQuery += " INNER JOIN Company ON AppUser.CompID = Company.CompID ";
                sqlQuery += " WHERE AppUser.Email = @Email AND AppUser.MarkDeleted = 'N' )";
                sqlQuery += " AND AppUserRole.Authority = @Authority AND tbl.MarkDeleted = 'N' AND ISNULL( tbl.VerifiedEmail,'' ) <> ''";

                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@Email", emailAddress, DbType.AnsiString);
                    objDb.AddParameter("@Authority", UserRole.CompanyAdministrator, DbType.AnsiString);
                    return objDb.ExecuteDataSet(sqlQuery);
                }
            }

            return null;

        }

        /// <summary>
        /// Gets the user identifier.
        /// </summary>
        /// <param name="alternateUserId">The alternate user identifier.</param>
        /// <returns>
        /// Return userid.
        /// </returns>
        public DataSet GetUserId(string alternateUserId)
        {
            const string sqlQuery = "SELECT UserID FROM AppUser WHERE AlternativeUserID=@AlternativeUserID AND MarkDeleted <> @MarkDeleted ";
            DataSet dsUser;
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@AlternativeUserID", alternateUserId, DbType.AnsiString);
                objDb.AddParameter("@MarkDeleted", DeleteStatus.Yes, DbType.AnsiString);
                dsUser = objDb.ExecuteDataSet(sqlQuery);
            }

            return dsUser;
        }

        /// <summary>
        /// Adds the specified application user.
        /// </summary>
        /// <param name="appUser">The application user.</param>
        /// <returns>
        /// Return userid of user.
        /// </returns>
        public int Add(AppUser appUser)
        {
            if (appUser != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.AppUsers.Add(appUser);
                    ctx.SaveChanges();
                }

                return appUser.UserID;
            }

            return 0;
        }

        /// <summary>
        /// Get the application user details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// The app user data
        /// </returns>
        public AppUser GetUserDetailsByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.FirstOrDefault(user => user.UserID == userId);
            }
        }

        /// <summary>
        /// Gets the user details for role assignment.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user details for role assignment
        /// </returns>
        public AppUserDTO GetUserDetailsForRoleAssignment(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .Join(ctx.Companies, appUser => appUser.CompID, company => company.CompID, (appUser, company) => new { appUser, company })
                    .Where(join => (join.appUser.UserID == userId) && join.appUser.MarkDeleted != DeleteStatus.Yes)
                    .Select(join => new AppUserDTO
                    {
                        FullName = join.appUser.FullName,
                        CompanyName = join.company.Name,
                        AllowInternalContent = join.company.IsAllowInternalContent,
                        IsPublisher = join.company.IsPublisher,
                        CompanyType = join.company.CompanyType,
                        AllowLibraryCatalog = join.company.IsAllowAccessToLibraryCatalog,
                        AllowAccessToContentApi = join.company.IsAllowAccessToContentApi
                    }
                    ).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the users for change ownership.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userIds">The user ids.</param>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns users for change ownership.
        /// </returns>
        public ICollection<AppUserDTO> GetUsersForChangeOwnership(int companyId, ICollection<int> userIds, string prefix)
        {
            var userRoles = new List<string> { UserRole.CompanyAdministrator, UserRole.LegalIntelligenceAdministrator };
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var users = ctx.AppUsers.GroupJoin(ctx.AppUserRoles, appUser => appUser.UserID, appRole => appRole.UserID, (appUser, roles) => new { appUser, roles })
                    .SelectMany(r => r.roles.Where(x => userRoles.Contains(x.Authority)).DefaultIfEmpty(), (r, role) => new { r, role }).Where(x => x.r.appUser.MarkDeleted == DeleteStatus.No &&
                                                                                                                                                    x.r.appUser.CompID == companyId &&
                                                                                                                                                    x.r.appUser.Status != UserStatusCode.Unconfirmed &&
                                                                                                                                                    !string.IsNullOrEmpty(x.r.appUser.FullName) && !string.IsNullOrEmpty(x.r.appUser.Email) &&
                                                                                                                                                    !userIds.Contains(x.r.appUser.UserID) &&
                                                                                                                                                    (x.r.appUser.EndDate.Equals(null) || x.r.appUser.EndDate >= DateTime.Now) && (x.r.appUser.StartDate.Equals(null) || x.r.appUser.StartDate <= DateTime.Now));

                if (!string.IsNullOrWhiteSpace(prefix))
                {
                    users = users.Where(c => c.r.appUser.FullName.StartsWith(prefix) || c.r.appUser.Email.StartsWith(prefix));
                }

                return users.OrderBy(@t => @t.r.appUser.FullName).Select(user => new AppUserDTO
                {
                    UserID = user.r.appUser.UserID,
                    FullName = user.r.appUser.FullName,
                    Email = user.r.appUser.Email,
                    AdminUserId = user.role.UserID
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the user name and company name by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user name and company name
        /// </returns>
        public AppUserDTO GetNameAndCompanyNameById(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .Join(ctx.Companies, appUser => appUser.CompID, company => company.CompID, (appUser, company) => new { appUser, company })
                    .Where(join => join.appUser.UserID == userId)
                    .Select(join => new AppUserDTO
                    {
                        FullName = join.appUser.FullName,
                        CompanyName = join.company.Name
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Deletes the user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteUser(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userDetails = ctx.AppUsers.FirstOrDefault(x => x.UserID == userId);
                if (userDetails != null)
                {
                    userDetails.MarkDeleted = DeleteStatus.Yes;
                    userDetails.DeletedOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Checks the users belong to selected company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userIdList">The user identifier list.</param>
        /// <returns>
        /// Returns true if users belong to selected company
        /// </returns>
        public bool CheckUsersBelongToSelectedCompany(int companyId, ICollection<int> userIdList)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Count(x => x.CompID == companyId && userIdList.Contains(x.UserID)) == userIdList.Count;
            }
        }

        /// <summary>
        /// Gets the company identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Get company id based on userid.
        /// </returns>
        public int? GetCompanyId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var companyId = ctx.AppUsers.Where(c => c.UserID == userId && c.MarkDeleted == DeleteStatus.No).Select(x => x.CompID).FirstOrDefault();
                return companyId > 0 ? companyId : (int?)null;
            }
        }

        /// <summary>
        /// Gets the company identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Get company id based on userid.
        /// </returns>
        public int? GetCompanyIdByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var companyId = ctx.AppUsers.Where(c => c.UserID == userId).Select(x => x.CompID).FirstOrDefault();
                return companyId > 0 ? companyId : (int?)null;
            }
        }

        /// <summary>
        /// Gets the user details by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user detail based on userid.
        /// </returns>
        public AppUserDTO UserDetailsByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => x.UserID == userId).Select(item => new AppUserDTO
                {
                    FullName = item.FullName,
                    Email = item.Email,
                    Password = item.Password,
                    Department = item.Department,
                    IsFree = item.IsFree,
                    StartDate = item.StartDate,
                    EndDate = item.EndDate,
                    IncludeInMailings = item.IncludeInMailings,
                    CompID = item.CompID,
                    IsAllowApiAccessToDeactivatedUser = item.IsAllowApiAccessToDeactivatedUser,
                    IsExcludeUserFromDeactivation = item.IsExcludeUserFromDeactivation
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the free users count from selected users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns number of free users from selected users
        /// </returns>
        public int GetFreeUsersCountFromSelectedUsers(ICollection<int> userIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Count(user => userIds.Contains(user.UserID) && user.MarkDeleted == DeleteStatus.No && user.IsFree);
            }
        }

        /// <summary>
        /// Gets the user count by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns user count by company id.
        /// </returns>
        public int GetUserCountByCompany(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Count(user => user.CompID == companyId && user.MarkDeleted == DeleteStatus.No && !user.IsFree);
            }
        }

        /// <summary>
        /// Determines whether is API secret key exist the specified API secret key.
        /// </summary>
        /// <param name="apiSecretKey">The API secret key.</param>
        /// <returns>Returns true if api secret key exist else return false.</returns>
        public bool IsApiSecretKeyExist(string apiSecretKey)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Count(x => x.ApiSecretKey == apiSecretKey) > 0;
            }
        }

        /// <summary>
        /// Updates the API secret key.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="apiSecretKey">The API secret key.</param>
        public void UpdateApiSecretKey(int userId, string apiSecretKey)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userData = ctx.AppUsers.FirstOrDefault(m => m.UserID == userId);
                if (userData != null)
                {
                    userData.ApiSecretKey = apiSecretKey;
                    ctx.SaveChanges();
                }
            }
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
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => x.CompID == companyId && x.MarkDeleted != DeleteStatus.Yes).Select(x => x.Department).Distinct().ToList();

            }
        }

        /// <summary>
        /// Gets the company admin emails.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of company admin emails
        /// </returns>
        public DataSet GetCompanyAdminEmails(int companyId)
        {
            var sqlQuery = "SELECT Email FROM AppUser U inner join AppUserRole R ON U.UserID=R.UserID ";
            sqlQuery += "WHERE R.Authority='" + UserRole.CompanyAdministrator + "' AND U.CompID=@CompanyId AND U.MarkDeleted='N' ";
            sqlQuery += "AND (U.EndDate is null OR cast(convert(varchar,getdate(),101) as datetime) <=  cast(convert(varchar,U.EndDate,101) as datetime)) AND (U.StartDate is null OR cast(convert(varchar,U.StartDate,101) as datetime) <= cast(convert(varchar,getdate(),101) as datetime)) ";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery);
            }
        }

        /// <summary>
        /// Deletes the user unique identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteUserGuid(ICollection<int> userIds)
        {
            if (userIds != null && userIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var userId in userIds)
                    {
                        if (userId <= 0) continue;
                        var userGuid = ctx.AppUsers.FirstOrDefault(c => c.UserID == userId);
                        if (userGuid != null && userGuid.UserGUID != null) userGuid.UserGUID = null;
                    }

                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the user details for move.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return user details for move
        /// </returns>
        public DataSet GetUserDetailsForMove(int userId)
        {
            var sqlQuery = "SELECT tbl.VerifiedEmail AS VerifiedEmail, tbl.UserID, tbl.Department";
            sqlQuery += " FROM (Select appuser.UserID ,appuser.Department, appuser.CompID as CompanyID,appuser.MarkDeleted,";
            sqlQuery += " case when IsNull((select UseAlternativeUserIdentification from CustomerSSODetail Where CustomerSSODetail.CompID=Company.CompID),0) = 1 ";
            sqlQuery += " then case when IsNull(AppUser.IsEmailVerified,0)=1 then IsNull(AppUser.Email,'') else '' end ";
            sqlQuery += " else IsNull(AppUser.Email,'')  end   as VerifiedEmail from AppUser ";
            sqlQuery += " INNER JOIN Company On AppUser.CompID = Company.CompID) AS tbl ";
            sqlQuery += " WHERE UserID= @userId";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@userId", userId);
                return objDb.ExecuteDataSet(sqlQuery);
            }
        }

        /// <summary>
        /// Gets user identifier by email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns userId
        /// </returns>
        public int GetUserIdByEmail(string email)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .Join(ctx.Companies, appUser => appUser.CompID, company => company.CompID, (appUser, company) => new { appUser, company })
                    .Where(x => x.appUser.Email == email && x.appUser.MarkDeleted == DeleteStatus.No && x.company.MarkDeleted == DeleteStatus.No)
                    .Select(x => x.appUser.UserID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets all company users.
        /// </summary>
        /// <param name="userOverviewCriteria">The user overview criteria.</param>
        /// <returns>
        /// Returns users data.
        /// </returns>
        public DataSet GetAllCompanyUsers(UserOverviewCriteria userOverviewCriteria)
        {
            if (userOverviewCriteria != null)
            {
                DataSet users;
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    var query = new StringBuilder();
                    query.Append("SELECT UserId,FullName,Email,CompanyName,CompanyId,FinalEmail,ActiveStatus,Status,StartDate,EndDate,LastLoginDate,CurrentLoginDateori ");
                    query.Append("FROM (SELECT UserId,FullName,Email,CompanyName,CompanyId, FinalEmail,ActiveStatus, Status,StartDate,EndDate,LastLoginDate,CurrentLoginDateori, ");
                    query.Append("ROW_NUMBER() OVER(ORDER BY CompanyName,FinalEmail asc) as RowNum FROM (SELECT UserId,FullName,Email,Company.Name CompanyName,AppUser.CompID CompanyId, ");
                    query.Append("case when IsNull((select UseAlternativeUserIdentification from CustomerSSODetail Where CustomerSSODetail.CompID=Company.CompID),0) = 1 ");
                    query.Append("then case when IsNull(AppUser.Email,'')<>'' and IsNull(AppUser.IsEmailVerified,0)=1 ");
                    query.Append("then IsNull(AppUser.Email,'') else IsNull(AppUser.AlternativeUserId,'') end  ");
                    query.Append("else IsNull(AppUser.Email,'')  end   as FinalEmail, ");
                    query.Append("AppUser.ActiveStatus, AppUser.Status Status,AppUser.StartDate StartDate,AppUser.EndDate EndDate,AlternativeUserId, ");
                    query.Append("CONVERT(varchar, dbo.AppUser.LastLogIn, 105) LastLoginDate,dbo.AppUser.CurrentLogIn CurrentLoginDateori, LastActivityOn FROM dbo.AppUser ");
                    query.Append("INNER JOIN dbo.Company ON dbo.AppUser.CompID = dbo.Company.CompID Where AppUser.MarkDeleted <> @MarkDeleted AND AppUser.compID NOT IN (select compID from Company Where MarkDeleted = @MarkDeleted)) as tbl Where 1=1 ");

                    if (!string.IsNullOrWhiteSpace(userOverviewCriteria.SearchText))
                    {
                        query.Append("AND (FinalEmail like @SearchText OR FullName like @SearchText OR AlternativeUserId like @SearchText) ");
                        objDb.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", userOverviewCriteria.SearchText.Trim().EscapeSqlLikeWildcardCharacter()));
                    }

                    if (!string.IsNullOrWhiteSpace(userOverviewCriteria.SortOrder))
                    {
                        query.Append(ParseAllCompanyUserListFilterOptions(userOverviewCriteria.SortOrder, userOverviewCriteria.UserActiveStatusToleranceMinutes, objDb));
                    }

                    query.Append(") AS UserDetails ");
                    query.Append("WHERE UserDetails.RowNum BETWEEN @StartIndex AND @EndIndex ");
                    query.Append("ORDER BY RowNum");

                    objDb.AddParameter("@StartIndex", userOverviewCriteria.StartIndex);
                    objDb.AddParameter("@EndIndex", userOverviewCriteria.EndIndex);
                    objDb.AddParameter("@MarkDeleted", DeleteStatus.Yes, DbType.AnsiString);
                    users = objDb.ExecuteDataSet(query.ToString());
                }

                var usersTotal = GetAllCompanyUsersCount(userOverviewCriteria);
                var usersFinal = new DataSet { Locale = CultureInfo.InvariantCulture };
                if (users != null && users.Tables.Count > 0)
                {
                    users.Tables[0].TableName = "UsersData";
                    usersFinal.Tables.Add(users.Tables[0].Copy());
                }

                if (usersTotal != null && usersTotal.Tables.Count > 0)
                {
                    usersTotal.Tables[0].TableName = "UsersTotal";
                    usersTotal.Tables["UsersTotal"].Columns[0].ColumnName = "Count";
                    usersFinal.Tables.Add(usersTotal.Tables[0].Copy());
                }

                return usersFinal;
            }

            return null;
        }

        /// <summary>
        /// Gets the emails for all company admin.
        /// </summary>
        /// <returns>
        /// Returns data for all company admin emails.
        /// </returns>
        public DataSet GetEmailsForAllCompanyAdmin()
        {
            DataSet dsUsers;
            var query = new StringBuilder();
            query.Append("SELECT appuser.fullname, appuser.email FROM appuser,company,AppUserRole ");
            query.Append("WHERE appuser.MarkDeleted = @MarkDeleted AND appuser.compid = company.compid ");
            query.Append("AND AppUser.UserID = AppUserRole.UserID AND company.MarkDeleted = @MarkDeleted AND appuser.userid NOT IN( ");
            query.Append("SELECT userid FROM appuser WHERE CAST( CONVERT( VARCHAR,GETDATE(),101 ) AS DATETIME ) > CAST( CONVERT( VARCHAR,appuser.EndDate,101 ) AS DATETIME ) ");
            query.Append("OR CAST( CONVERT( VARCHAR,appuser.StartDate,101 ) AS DATETIME ) > CAST( CONVERT( VARCHAR,GETDATE(),101 ) AS DATETIME )) ");
            query.Append("AND appuser.compid NOT IN( SELECT compid FROM company WHERE ");
            query.Append("CAST( CONVERT( VARCHAR,GETDATE(),101 ) AS DATETIME ) > CAST( CONVERT( VARCHAR,company.Contract_End,101 ) AS DATETIME ) ");
            query.Append("OR CAST( CONVERT( VARCHAR,company.Contract_Start,101 ) AS DATETIME ) > CAST( CONVERT( VARCHAR,GETDATE(),101 ) AS DATETIME )) ");
            query.Append("AND AppUserRole.Authority = @RoleAuthority AND ISNULL( appuser.email,'' ) <> '' AND appuser.userid NOT IN( ");
            query.Append("SELECT appuser.userid FROM appuser INNER JOIN company ON appuser.compid = company.compid INNER JOIN CustomerSSODetail ON company.CompID = CustomerSSODetail.CompID ");
            query.Append("WHERE appuser.MarkDeleted = @MarkDeleted AND company.MarkDeleted = @MarkDeleted AND UseAlternativeUserIdentification = @UseAlternativeUserIdentification ");
            query.Append("AND ISNULL( appuser.Email,'' ) <> '' AND ISNULL( appuser.IsEmailVerified,0 ) = 0 ) ORDER BY appuser.fullname ASC ");

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@MarkDeleted", DeleteStatus.No, DbType.AnsiString);
                objDb.AddParameter("@UseAlternativeUserIdentification", 1);
                objDb.AddParameter("@RoleAuthority", UserRole.CompanyAdministrator, DbType.AnsiString);
                dsUsers = objDb.ExecuteDataSet(query.ToString());
            }

            return dsUsers;
        }

        /// <summary>
        /// Gets the emails for user mailing.
        /// </summary>
        /// <param name="userMailingOperation">The user mailing operation.</param>
        /// <returns>
        /// Returns data for user emails having IncludeInMailings true.
        /// </returns>
        public DataSet GetEmailsForUserMailing(string userMailingOperation)
        {
            DataSet dsUsers;
            var query = new StringBuilder();
            if (string.Equals(userMailingOperation, UserMailingOperation.Pilot, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("SELECT AppUser.UserID,AppUser.Email,Company.Name AS CompanyName,Company.CompId as CompanyId,");
                query.Append("(SELECT TOP 1 Code FROM CompanySiteAccess INNER JOIN SiteInformation ON CompanySiteAccess.SiteId = SiteInformation.Id ");
                query.Append("WHERE CompanySiteAccess.CompId = AppUser.compId ORDER BY SiteInformation.Name) AS sitename ");
            }
            else
            {
                query.Append("SELECT AppUser.UserID,AppUser.FullName,AppUser.Email,Company.Name AS CompanyName,Company.CompId as CompanyId ");
            }

            query.Append("FROM AppUser,Company WHERE AppUser.MarkDeleted = 'N' ");
            query.Append("AND AppUser.CompId = Company.CompId AND Company.MarkDeleted = 'N' AND AppUser.UserId NOT IN( ");
            query.Append("SELECT UserId FROM AppUser WHERE CAST( CONVERT( VARCHAR,GETDATE(),101 ) AS DATETIME ) > CAST( CONVERT( VARCHAR, AppUser.EndDate,101 ) AS DATETIME ) ");
            query.Append("OR CAST( CONVERT( VARCHAR, AppUser.StartDate,101 ) AS DATETIME ) > CAST( CONVERT( VARCHAR,GETDATE(),101 ) AS DATETIME )) ");
            query.Append("AND AppUser.CompId NOT IN( SELECT CompId FROM Company WHERE CAST( CONVERT( VARCHAR,GETDATE(),101 ) AS DATETIME ) > CAST( CONVERT( VARCHAR,company.Contract_End,101 ) AS DATETIME ) ");
            query.Append("OR CAST( CONVERT( VARCHAR, Company.Contract_Start,101 ) AS DATETIME ) > CAST( CONVERT( VARCHAR,GETDATE(),101 ) AS DATETIME )) ");
            if (string.Equals(userMailingOperation, UserMailingOperation.General, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("AND AppUser.IncludeInMailings = 1 ");
            }
            else if (string.Equals(userMailingOperation, UserMailingOperation.Pilot, StringComparison.OrdinalIgnoreCase))
            {
                query.Append("AND  ISNULL(Company.PilotType,'') <> '' AND Company.IsSendUserMailsForPilot = 1 AND IsUserMailsSent = 0 ");
                query.Append("AND DATEADD(DAY, isnull(Company.SendUserMailsAfterDays, 0), CAST(CONVERT(VARCHAR, Company.Contract_Start, 101) AS DATETIME)) = CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME) ");
            }

            query.Append("AND ISNULL(AppUser.Email,'' ) <> '' AND AppUser.UserId NOT IN( ");
            query.Append("SELECT AppUser.UserId FROM AppUser INNER JOIN Company ON AppUser.CompId = Company.CompId INNER JOIN CustomerSSODetail ON Company.CompId = CustomerSSODetail.CompId ");
            query.Append("WHERE AppUser.MarkDeleted = 'N' AND Company.MarkDeleted = 'N' AND UseAlternativeUserIdentification = 1 ");
            query.Append("AND ISNULL(AppUser.Email,'' ) <> '' AND ISNULL(AppUser.IsEmailVerified,0 ) = 0 ) ORDER BY AppUser.fullname ASC");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                dsUsers = objDb.ExecuteDataSet(query.ToString());
            }

            return dsUsers;
        }

        /// <summary>
        /// Deletes the users by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteUsersByCompanyId(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var users = ctx.AppUsers.Where(x => companyIds.Contains(x.CompID));
                foreach (var user in users)
                {
                    user.MarkDeleted = DeleteStatus.Yes;
                    user.DeletedOn = DateTime.Now;
                }

                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the last log on by sso.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="uniqueId">The user unique identifier.</param>
        public void UpdateUniqueId(int userId, string uniqueId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var appUser = ctx.AppUsers.FirstOrDefault(c => c.UserID == userId);
                if (appUser != null)
                {
                    appUser.UniqueId = uniqueId;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the user data for remove company.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>Return user data.</returns>
        public ICollection<AppUserDTO> GetUserDataForRemoveCompany(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c }).Where(x => companyIds.Contains(x.UserTable.CompID)).Select(x => new AppUserDTO { UserID = x.UserTable.UserID, FullName = x.UserTable.FullName, Email = x.UserTable.Email, CompanyName = x.CompanyTable.Name, CompID = x.CompanyTable.CompID }).ToList();
            }
        }

        /// <summary>
        /// Gets the user identifier by unique identifier.
        /// </summary>
        /// <param name="uniqueId">The unique identifier.</param>
        /// <returns>
        /// Returns user id
        /// </returns>
        public int GetUserIdByUniqueId(string uniqueId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(item => item.UniqueId == uniqueId).Select(item => item.UserID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the valid status for deactivated user for company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void UpdateValidStatusForDeactivatedUserForCompany(int companyId)
        {
            const string sqlQuery = "update appuser set Status = @ValidStatus where status= @DeactivatedStatus and markdeleted= @MarkDeleted and CompID= @companyId";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@companyId", companyId);
                objDb.AddParameter("@ValidStatus", Convert.ToChar(UserStatusCode.Valid, CultureInfo.InvariantCulture));
                objDb.AddParameter("@DeactivatedStatus", Convert.ToChar(UserStatusCode.Deactivated, CultureInfo.InvariantCulture));
                objDb.AddParameter("@MarkDeleted", DeleteStatus.No, DbType.AnsiString);
                objDb.ExecuteNonQuery(sqlQuery);
            }
        }

        /// <summary>
        /// Gets all company users count.
        /// </summary>
        /// <param name="userOverviewCriteria">The user overview criteria.</param>
        /// <returns>Returns all company user count.</returns>
        private DataSet GetAllCompanyUsersCount(UserOverviewCriteria userOverviewCriteria)
        {
            DataSet totalUserCount;
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var query = new StringBuilder();
                query.Append("select COUNT(UserId) as TotalCount from (SELECT UserId,FullName,Email,Company.Name CompanyName, AppUser.CompID CompanyId, ");
                query.Append("case when IsNull((select UseAlternativeUserIdentification from CustomerSSODetail Where CustomerSSODetail.CompID=Company.CompID),0) = 1 ");
                query.Append("then case when IsNull(AppUser.Email,'')<>'' and IsNull(AppUser.IsEmailVerified,0)=1 then IsNull(AppUser.Email,'') else IsNull(AppUser.AlternativeUserId,'') end ");
                query.Append("else IsNull(AppUser.Email,'')  end   as FinalEmail,AppUser.ActiveStatus, AppUser.Status Status,AppUser.StartDate StartDate, ");
                query.Append("AppUser.EndDate EndDate,CONVERT(varchar, dbo.AppUser.LastLogIn, 105) LastLoginDate, dbo.AppUser.CurrentLogIn CurrentLoginDateori,LastActivityOn, AppUser.AlternativeUserId ");
                query.Append("FROM dbo.AppUser INNER JOIN dbo.Company ON dbo.AppUser.CompID = dbo.Company.CompID Where AppUser.MarkDeleted <> @MarkDeleted ");
                query.Append("AND AppUser.compID NOT IN (select compID from Company Where MarkDeleted = @MarkDeleted)) as tbl Where 1=1 ");
                if (!string.IsNullOrWhiteSpace(userOverviewCriteria.SearchText))
                {
                    query.Append("AND (FinalEmail like @SearchText OR FullName like @SearchText OR AlternativeUserId like @SearchText) ");
                    objDb.AddParameter("@SearchText", string.Format(CultureInfo.InvariantCulture, "%{0}%", userOverviewCriteria.SearchText.Trim().EscapeSqlLikeWildcardCharacter()));
                }

                if (!string.IsNullOrWhiteSpace(userOverviewCriteria.SortOrder))
                {
                    query.Append(ParseAllCompanyUserListFilterOptions(userOverviewCriteria.SortOrder, userOverviewCriteria.UserActiveStatusToleranceMinutes, objDb));
                }

                objDb.AddParameter("@StartIndex", userOverviewCriteria.StartIndex);
                objDb.AddParameter("@EndIndex", userOverviewCriteria.EndIndex);
                objDb.AddParameter("@MarkDeleted", DeleteStatus.Yes, DbType.AnsiString);
                totalUserCount = objDb.ExecuteDataSet(query.ToString());
            }

            return totalUserCount;
        }

        /// <summary>
        /// Parses all company user list filter options.
        /// </summary>
        /// <param name="userSortOrder">The user sort order.</param>
        /// <param name="userActiveStatusToleranceMinutes">The user active status tolerance minutes.</param>
        /// <param name="objDb">The object database.</param>
        /// <returns>Returns filet options.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private static string ParseAllCompanyUserListFilterOptions(string userSortOrder, DateTime userActiveStatusToleranceMinutes, DatabaseHelper objDb)
        {
            string filterOption;
            switch (userSortOrder)
            {
                case UserListOptions.LoggedIn:
                    var statusCodes = new List<string> { UserActiveStatusCode.Active, UserActiveStatusCode.ActiveRegular, UserActiveStatusCode.ActiveSsoOffice, UserActiveStatusCode.ActiveSsoOutside };
                    filterOption = "AND ActiveStatus in ({0})";
                    filterOption += " AND (LastActivityOn > @LastActivityOn)";
                    objDb.AddParameter("@LastActivityOn", userActiveStatusToleranceMinutes);
                    var paramStatusCode = objDb.AddParameters("s", statusCodes, DbType.AnsiString);
                    filterOption = string.Format(CultureInfo.InvariantCulture, filterOption, paramStatusCode);
                    break;
                case UserListOptions.Released:
                    filterOption = "AND Status = @Status AND LastLoginDate IS NULL ";
                    objDb.AddParameter("@Status", UserStatusCode.Released, DbType.AnsiString);
                    break;
                case UserListOptions.Blocked:
                    filterOption = "AND Status = @BlockedStatus ";
                    filterOption += "and CompanyID in(select compid from company where MarkDeleted = @NoMarkDeleted ";
                    filterOption += "and (Contract_Start <= CONVERT( DATETIME,CONVERT( VARCHAR( 110 ),GETDATE(),110 ),110 )) and (Contract_End is null or ";
                    filterOption += "Contract_End >= CONVERT(DATETIME,CONVERT(VARCHAR(110),GETDATE(),110),110)))AND (StartDate Is null Or StartDate <= CONVERT(DATETIME,CONVERT(VARCHAR(110),GETDATE(),110),110)) ";
                    filterOption += "and (EndDate is null or EndDate >= CONVERT(DATETIME,CONVERT(VARCHAR(110),GETDATE(),110),110))";
                    objDb.AddParameter("@BlockedStatus", UserStatusCode.Blocked, DbType.AnsiString);
                    objDb.AddParameter("@NoMarkDeleted", DeleteStatus.No, DbType.AnsiString);
                    break;
                case UserListOptions.LastUsedMoreThan30Days:
                    filterOption = "AND DATEDIFF(d,CurrentLoginDateori,getdate())>=30 and lastLogindate is not null ";
                    break;
                case UserListOptions.Deactivated:
                    filterOption = "AND Status = @DeactivatedStatus ";
                    filterOption += "and CompanyID in(select compid from company where MarkDeleted = @NoMarkDeleted ";
                    filterOption += "and (Contract_Start <= CONVERT( DATETIME,CONVERT( VARCHAR( 110 ),GETDATE(),110 ),110 )) and (Contract_End is null or ";
                    filterOption += "Contract_End >= CONVERT(DATETIME,CONVERT(VARCHAR(110),GETDATE(),110),110)))AND (StartDate Is null Or StartDate <= CONVERT(DATETIME,CONVERT(VARCHAR(110),GETDATE(),110),110)) ";
                    filterOption += "and (EndDate is null or EndDate >= CONVERT(DATETIME,CONVERT(VARCHAR(110),GETDATE(),110),110))";
                    objDb.AddParameter("@DeactivatedStatus", UserStatusCode.Deactivated, DbType.AnsiString);
                    objDb.AddParameter("@NoMarkDeleted", DeleteStatus.No, DbType.AnsiString);
                    break;
                case UserListOptions.Unconfirmed:
                    filterOption = "AND Status = @Unconfirmed  AND LastLoginDate IS NULL ";
                    objDb.AddParameter("@Unconfirmed", UserStatusCode.Unconfirmed, DbType.AnsiString);
                    break;
                case UserListOptions.AdminCompanyPilotUsers:
                    filterOption = "And CompanyID in (SELECT compid FROM company WHERE ISNULL(PilotType,'') <> '' AND Company.MarkDeleted = @NoMarkDeleted AND (Contract_Start <= @Date) AND (Contract_End is null or Contract_End >= @Date)) ";
                    objDb.AddParameter("@NoMarkDeleted", DeleteStatus.No, DbType.AnsiString);
                    objDb.AddParameter("@Date", DateTime.Now.Date);
                    break;
                case UserListOptions.RegularUsers:
                    filterOption = "And CompanyID in (select compid from company where (ISNULL(PilotType,'') = '') AND (ispublisher = 0 OR ispublisher is null) AND CompanyType = @RCompanyType and MarkDeleted = @NoMarkDeleted and (Contract_Start <= @Date) AND (Contract_End is null or Contract_End >= @Date) AND MarkDeleted = @NoMarkDeleted)";
                    objDb.AddParameter("@NoMarkDeleted", DeleteStatus.No, DbType.AnsiString);
                    objDb.AddParameter("@RCompanyType", CompanyType.Regular);
                    objDb.AddParameter("@Date", DateTime.Now.Date);
                    break;
                case UserListOptions.UniversitiesUsers:
                    filterOption = "And CompanyID in (select compid from company where (ISNULL(PilotType, '') = '') and CompanyType = @UCompanyType and MarkDeleted = @NoMarkDeleted and (Contract_Start <= @Date) and(Contract_End is null or Contract_End >= @Date) and MarkDeleted = @NoMarkDeleted)";
                    objDb.AddParameter("@NoMarkDeleted", DeleteStatus.No, DbType.AnsiString);
                    objDb.AddParameter("@Date", DateTime.Now.Date);
                    objDb.AddParameter("@UCompanyType", CompanyType.University);
                    break;
                case UserListOptions.GovernmentUsers:
                    filterOption = "AND CompanyID in (select compid from company where CompanyType = @GCompanyType and MarkDeleted = @NoMarkDeleted and (Contract_Start <= @Date) and (Contract_End is null or Contract_End >= @Date) and MarkDeleted = @NoMarkDeleted )";
                    objDb.AddParameter("@GCompanyType", CompanyType.Government);
                    objDb.AddParameter("@NoMarkDeleted", DeleteStatus.No, DbType.AnsiString);
                    objDb.AddParameter("@Date", DateTime.Now.Date);
                    break;
                case UserListOptions.PublishersUsers:
                    filterOption = "And CompanyID in (select compid from company where ispublisher = @IsPublisher and isnull(PilotType, '') = '' and MarkDeleted = @NoMarkDeleted and(Contract_Start <= @Date) and(Contract_End is null or Contract_End >= @Date) and MarkDeleted = @NoMarkDeleted )";
                    objDb.AddParameter("@IsPublisher", 1);
                    objDb.AddParameter("@NoMarkDeleted", DeleteStatus.No, DbType.AnsiString);
                    objDb.AddParameter("@Date", DateTime.Now.Date);
                    break;
                default:
                    filterOption = string.Empty;
                    break;
            }

            return filterOption;
        }

        /// <summary>
        /// Updates the sso status.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void UpdateSsoStatusForRegularUsers(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                //update AppUser set SSOStatus='R' where 
                //MarkDeleted='N' and UserID in (select UserID from AppUser where MarkDeleted='N' and SSOStatus='M' and CompID=@CompID)"
                var userIds = ctx.AppUsers.Where(x => x.SSOStatus == "M" && x.CompID.Equals(companyId) && x.MarkDeleted == DeleteStatus.No).ToList();
                foreach (var appUser in userIds)
                {
                    var users = ctx.AppUsers.FirstOrDefault(x => x.UserID.Equals(appUser.UserID) && x.MarkDeleted == DeleteStatus.No);
                    if (users != null) users.SSOStatus = "R";
                }

                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the users status.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void UpdateUsersForIgnoreSsoStatus(int companyId)
        {
            //update AppUser set SSOStatus='R' where MarkDeleted='N' and UserID in
            //(select UserID from AppUser where MarkDeleted='N' and SSOStatus='M' and IsIgnoreSSO=1 and CompID=@CompanyId)
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userIds = ctx.AppUsers.Where(x => x.MarkDeleted == DeleteStatus.No && x.SSOStatus == "M" && x.IsIgnoreSSO.Value.Equals(true) && x.CompID.Equals(companyId)).ToList();
                foreach (var appUser in userIds)
                {
                    var users = ctx.AppUsers.FirstOrDefault(x => x.UserID.Equals(appUser.UserID) && x.MarkDeleted == DeleteStatus.No);
                    if (users != null) users.SSOStatus = "R";
                }

                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the user sso status.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void UpdateSsoStatusForMigratedUsers(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {

                //'Update status of Users for this company (Regular->Migrated) ; Exclude 'Auto-created' 
                //update AppUser set SSOStatus='M' where MarkDeleted='N' and UserID in (select UserID from AppUser where MarkDeleted='N' and SSOStatus='R' and CompID=@CompanyId)"
                var users = ctx.AppUsers.Where(x => x.MarkDeleted == DeleteStatus.No && x.SSOStatus == "R" && x.CompID.Equals(companyId)).ToList();
                foreach (var appUser in users)
                {
                    if (appUser != null)
                    {
                        appUser.SSOStatus = "M";
                    }
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the user ids by email addresses.
        /// </summary>
        /// <param name="emailsAddresses">The emails addresses.</param>
        /// <returns>Returns list of users and its email ids.</returns>
        public ICollection<AppUserDTO> GetUserIdsByEmailAddresses(ICollection<string> emailsAddresses)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(item => item.MarkDeleted == DeleteStatus.No && emailsAddresses.Contains(item.Email)).Select(user => new AppUserDTO
                {
                    UserID = user.UserID,
                    Email = user.Email
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the user detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user detail.
        /// </returns>
        public AppUserDTO GetUserDetail(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(u => u.UserID == userId && u.MarkDeleted.Equals(DeleteStatus.No)).Select(u => new AppUserDTO
                {
                    UserID = u.UserID,
                    CompID = u.CompID,
                    Email = u.Email,
                    FullName = u.FullName
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the user sso details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user sso details
        /// </returns>
        public AppUserDTO GetUserSsoDetails(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var ssoInfo = from app in ctx.AppUsers
                              join comp in ctx.Companies on app.CompID equals comp.CompID
                              join sso in ctx.CustomerSSODetails on comp.CompID equals sso.CompID into customerSso
                              from custsso in customerSso.DefaultIfEmpty()
                              where app.UserID == userId && app.MarkDeleted.Equals(DeleteStatus.No)
                              select new AppUserDTO { IsSsoPasswordGenerated = app.IsSsoPasswordGenerated, LastLogOnBySso = app.LastLogOnBySso, IsIgnoreSSO = app.IsIgnoreSSO, SsoPasswordGeneration = custsso.SSOPasswordGeneration, IsAllowUserLevelPasswordGeneration = app.IsAllowUserLevelPasswordGeneration ?? false };
                return ssoInfo.FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the sso password generated by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        public void UpdateSsoPasswordGeneratedByCompany(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var appUsers = ctx.AppUsers.Where(x => x.MarkDeleted == DeleteStatus.No && !x.Password.Equals(null) && (x.IsSsoPasswordGenerated.Equals(null) || x.IsSsoPasswordGenerated.Value.Equals(false)) && x.LastLogOnBySso.Equals(null) && x.CompID.Equals(id)).Select(x => x).ToList();
                foreach (var appUser in appUsers)
                {
                    appUser.IsSsoPasswordGenerated = true;
                    appUser.SsoAccountValidatedOn = DateTime.Now;
                }

                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the sso password generated by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        public void UpdateSsoPasswordGeneratedByUser(int id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var appUser = ctx.AppUsers.Where(x => x.MarkDeleted == DeleteStatus.No && !x.Password.Equals(null) && (x.IsSsoPasswordGenerated.Equals(null) || x.IsSsoPasswordGenerated.Value.Equals(false)) && x.LastLogOnBySso.Equals(null) && x.UserID.Equals(id)).Select(x => x).FirstOrDefault();
                if (appUser != null)
                {
                    appUser.IsSsoPasswordGenerated = true;
                    appUser.SsoAccountValidatedOn = DateTime.Now;
                    ctx.SaveChanges();
                }

            }
        }

        /// <summary>
        /// Gets the active user identifier by email address.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns userId
        /// </returns>
        public int? GetActiveUserIdByEmailAddress(string emailAddress)
        {
            var today = DateTime.Now.Date;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var user = ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { User = a, Company = c }).FirstOrDefault(x => x.User.Email.Equals(emailAddress) && x.User.MarkDeleted.Equals(DeleteStatus.No) && x.Company.MarkDeleted == DeleteStatus.No && x.Company.Contract_Start <= today && (x.Company.Contract_End.Equals(null) || x.Company.Contract_End >= today) && (x.User.StartDate <= today || x.User.StartDate.Equals(null)) && (x.User.EndDate.Equals(null) || x.User.EndDate >= today));
                if (user != null) return user.User.UserID;
            }

            return null;
        }

        /// <summary>
        /// Sets the sso password generated for the specified user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void SetSsoPasswordGenerated(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var appUser = ctx.AppUsers.FirstOrDefault(c => c.UserID == userId && c.MarkDeleted == DeleteStatus.No);
                if (appUser != null)
                {
                    appUser.IsSsoPasswordGenerated = true;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the future users.
        /// </summary>
        /// <returns>
        /// Returns future users list.
        /// </returns>
        public DataSet GetFutureUsers()
        {
            var query = new StringBuilder();
            query.Append("SELECT AppUser.UserId, AppUser.CompId AS CompanyId, AppUser.Department, AppUser.FullName, AppUser.Email, AppUser.StartDate, Company.Name AS CompanyName, ");
            query.Append("Company.Contract_Start as ContractStartDate, AppUser.SsoStatus AS UserSsoStatus, ISNULL(CustomerSsoDetail.SsoStatus,0) AS CompanySsoStatus, Company.SubscriptionType, ISNULL(Appuser.IsIgnoreSso,0) as IsIgnoreSso, ");
            query.Append("CASE WHEN ISNULL((select UseAlternativeUserIdentification from CustomerSsoDetail Where CustomerSsoDetail.CompId=Company.CompId),0) = 1 ");
            query.Append("THEN CASE WHEN ISNULL(AppUser.IsEmailVerified,0)=1 then ISNULL(AppUser.Email,'') else '' end else ISNULL(AppUser.Email,'')  end   as VerifiedEmail, ");
            query.Append("AppUser.IsSsoPasswordGenerated, ISNULL(Company.IsMailToAdmins,0) as IsMailToAdmins ");
            query.Append("FROM Appuser INNER JOIN Company ON AppUser.CompId = Company.CompId ");
            query.Append("LEFT OUTER JOIN CustomerSsoDetail ON CustomerSsoDetail.CompId = Company.CompId ");
            query.Append("WHERE AppUser.MarkDeleted <> 'Y' AND AppUser.status = 'F' AND Company.MarkDeleted <> 'Y'");
            query.Append("ORDER BY CompanyName,FullName");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Updates the user status by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="status">The status.</param>
        public void UpdateUserStatusByUserId(int userId, string status)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userData = ctx.AppUsers.FirstOrDefault(m => m.UserID == userId);
                if (userData != null)
                {
                    userData.Status = status;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// /// Gets the users for deactivated.
        /// </summary>
        /// <param name="ssoDeactivationDate">The sso deactivation date.</param>
        /// <param name="selfServiceUserDeactivationDate">The self service user deactivation date.</param>
        /// <returns>
        /// Returns users for deactivation.
        /// </returns>
        public DataSet GetUsersForDeactivated(DateTime ssoDeactivationDate, DateTime selfServiceUserDeactivationDate)
        {
            var query = new StringBuilder();
            query.Append("SELECT UserId, (SELECT Name FROM Company WHERE CompId = AppUser.CompId) AS CompanyName,");
            query.Append("(CASE WHEN ISNull((SELECT UseAlternativeUserIdentification FROM CustomerSsoDetail WHERE CustomerSsoDetail.CompId=AppUser.CompId),0) = 1 ");
            query.Append("THEN CASE WHEN ISNULL(AppUser.IsEmailVerified,0)=1 then IsNull(AppUser.Email,'') else '' end else IsNull(AppUser.Email,'')  end) AS VerifiedEmail,");
            query.Append("ISNULL(AlternativeUserId,'') AS AlternativeUserId FROM AppUser WHERE ");
            query.Append("Status <> 'D' AND Status <> 'B' AND Status <> 'S' AND IsExcludeUserFromDeactivation=0 AND UserId NOT IN (SELECT UserId FROM AppUserRole WHERE Authority ='" + UserRole.LegalIntelligenceAdministrator + "') ");
            query.Append("AND DATEDIFF(MI,(SELECT CASE WHEN ( SELECT CASE WHEN ISNULL(CurrentLogIn, CONVERT( DATETIME, '1/1/1900')) > ISNULL(LastLogIn, CONVERT(DATETIME, '1/1/1900')) ");
            query.Append("THEN CurrentLogIn ELSE LastLogIn END ) >= ISNULL(ActivationDate, CONVERT(DATETIME, '1/1/1900')) THEN ");
            query.Append("(SELECT CASE WHEN ISNULL(CurrentLogIn, CONVERT( DATETIME, '1/1/1900')) > ISNULL(LastLogIn, CONVERT(DATETIME, '1/1/1900')) ");
            query.Append("THEN CurrentLogIn ELSE LastLogIn END) ELSE ActivationDate END ), @SsoDeactivationDate) >= 0 ");
            query.Append("AND MarkDeleted <> 'Y' AND (ISNULL(IsIgnoreSSO, 0) = 0 AND CompId IN (SELECT Company.CompId FROM Company, CustomerSsoDetail ");
            query.Append("WHERE Company.CompId = CustomerSsoDetail.CompId AND Company.subscriptiontype = 'S' AND CustomerSsoDetail.SsoStatus = 1 AND Company.MarkDeleted <> 'Y' AND Company.IsAllowAccountDeactivation = 1)) ");
            query.Append("UNION ");
            query.Append("SELECT UserId, (SELECT Name FROM Company WHERE CompId = AppUser.CompId) AS CompanyName,");
            query.Append("(CASE WHEN ISNULL((SELECT UseAlternativeUserIdentification FROM CustomerSsoDetail WHERE CustomerSsoDetail.CompId=AppUser.CompId),0) = 1 ");
            query.Append("THEN CASE WHEN ISNULL(AppUser.IsEmailVerified,0)=1 THEN ISNULL(AppUser.Email,'') ELSE '' END ELSE ISNULL(AppUser.Email,'')  END) AS VerifiedEmail, ISNULL(AlternativeUserId,'') AS AlternativeUserId ");
            query.Append("FROM appuser WHERE Status <> 'D' AND Status <> 'B' AND Status <> 'S' AND IsExcludeUserFromDeactivation=0 AND UserId NOT IN ");
            query.Append("(SELECT UserId FROM AppUserRole WHERE Authority = 'ROLE_LI_ADMIN') ");
            query.Append("AND DATEDIFF(dd, SelfServiceUserLastActivatedOn, @SelfServiceUserDeactivationDate) >= 0 ");
            query.Append("AND MarkDeleted <> 'Y'AND CompId IN(SELECT CompId FROM Company WHERE AllowSelfService = 1 AND MarkDeleted <> 'Y' AND (SubscriptionType <> 'S' OR SubscriptionType IS NULL)) ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@SsoDeactivationDate", ssoDeactivationDate);
                objDb.AddParameter("@SelfServiceUserDeactivationDate", selfServiceUserDeactivationDate);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Updates the user status for deactivation.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns true if user status updated else false.
        /// </returns>
        public bool UpdateUserStatusForDeactivation(ICollection<int> userIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var users = ctx.AppUsers.Where(x => userIds.Contains(x.UserID));
                foreach (var user in users)
                {
                    user.Status = UserStatusCode.Deactivated;
                    user.DeactivationDate = DateTime.Now;
                }

                ctx.SaveChanges();
                return true;
            }
        }

        /// <summary>
        /// Updates the sso password generated.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void UpdateSsoPasswordGenerated(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var appUser = ctx.AppUsers.FirstOrDefault(c => c.UserID == userId && c.MarkDeleted == DeleteStatus.No);
                if (appUser != null)
                {
                    appUser.IsSsoPasswordGenerated = true;
                    ctx.SaveChanges();
                }
            }
        }


        /// <summary>
        /// Gets the users for send source access rights change report.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns user data for send source access rights change report.
        /// </returns>
        public DataSet GetUsersForSendSourceAccessRightsChangeReport(int companyId)
        {
            var query = new StringBuilder();
            query.Append("SELECT AppUser.CompId, AppUser.UserId, (CASE WHEN ISNULL((SELECT UseAlternativeUserIdentification FROM CustomerSsoDetail WHERE CustomerSsoDetail.CompId = AppUser.CompId ), 0) = 1 ");
            query.Append("THEN CASE WHEN ISNULL(AppUser.IsEmailVerified, 0) = 1 THEN IsNull(AppUser.Email,'') ELSE '' END ELSE IsNull(AppUser.Email, '') END) AS Email ");
            query.Append("FROM AppUser,Company WHERE AppUser.MarkDeleted = 'N' AND AppUser.CompId = Company.CompId AND Company.MarkDeleted = 'N' ");
            query.Append("AND AppUser.UserId NOT IN (SELECT UserId FROM AppUser WHERE CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME) > CAST(CONVERT(VARCHAR, AppUser.EndDate, 101) AS DATETIME) ");
            query.Append("OR CAST(CONVERT(VARCHAR, AppUser.StartDate, 101) AS DATETIME) > CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME)) AND AppUser.CompId NOT IN ");
            query.Append("(SELECT CompId FROM Company WHERE CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME) > CAST(CONVERT(VARCHAR, company.Contract_End, 101) AS DATETIME) ");
            query.Append("OR CAST(CONVERT(VARCHAR, Company.Contract_Start, 101) AS DATETIME) > CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME)) ");
            query.Append("AND ISNULL(AppUser.Email, '') <> '' AND (CASE WHEN ISNULL( (SELECT UseAlternativeUserIdentification FROM CustomerSsoDetail WHERE CustomerSsoDetail.CompId = AppUser.CompId ), 0) = 1 ");
            query.Append("THEN CASE WHEN ISNULL(AppUser.IsEmailVerified, 0) = 1 THEN IsNull(AppUser.Email, '') ELSE '' END ELSE IsNull(AppUser.Email, '') END) != '' AND ISNULL(SendSourceAccessRightsChangeReport, 0) = 1 AND Company.CompId = @CompanyId ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the user company detail by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user company's details.
        /// </returns>
        public AppUserDTO GetUserCompanyDetailByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .Join(ctx.Companies, appUser => appUser.CompID, company => company.CompID, (appUser, company) => new { appUser, company })
                    .Where(join => join.appUser.UserID == userId)
                    .Select(join => new AppUserDTO
                    {
                        CompID = join.appUser.CompID,
                        CreateDate = join.appUser.CreateDate,
                        CompanyType = join.company.CompanyType
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the user automatic complete list for feature flag.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>
        /// Returns user data for autocomplete.
        /// </returns>
        public ICollection<AppUserDTO> GetUserAutoCompleteListForFeatureAccess(string searchText, int companyId, int featureId)
        {
            var today = DateTime.Now.Date;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c })
                    .Where(x => x.UserTable.CompID == companyId && x.UserTable.MarkDeleted == DeleteStatus.No && x.UserTable.FullName.Contains(searchText) && (x.UserTable.StartDate <= today || x.UserTable.StartDate.Equals(null)) && (x.UserTable.EndDate.Equals(null) || x.UserTable.EndDate >= today) &&
                                x.CompanyTable.MarkDeleted != DeleteStatus.Yes && x.CompanyTable.Contract_Start <= today && (x.CompanyTable.Contract_End.Equals(null) || x.CompanyTable.Contract_End >= today) &&
                                !ctx.FeatureUserAccesses.Where(p => p.FeatureId == featureId).Select(p => p.UserId).Contains(x.UserTable.UserID))
                    .Select(p => new AppUserDTO { FullName = p.UserTable.FullName, UserID = p.UserTable.UserID }).ToList();

            }
        }

        /// <summary>
        /// Gets the old password by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns old password of the given user id</returns>
        public string GetOldPasswordByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => x.UserID == userId).Select(x => x.Password).FirstOrDefault();
            }
        }

        /// <summary>
        /// Changes the password.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="newPassword">The new password.</param>
        public void ChangePassword(int userId, string newPassword)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var appUser = ctx.AppUsers.FirstOrDefault(c => c.UserID == userId);
                if (appUser != null)
                {
                    appUser.Password = newPassword;
                    appUser.AutoLogOnKey = null;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the email by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns email address with respect to given user identifier</returns>
        public string GetEmailByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(c => c.UserID == userId).Select(x => x.Email).FirstOrDefault();
            }
        }

        /// <summary>
        /// Sso user password generation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        public void SsoUserPasswordGeneration(int userId, string password)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userData = ctx.AppUsers.FirstOrDefault(c => c.UserID == userId);
                if (userData != null)
                {
                    userData.IsSsoPasswordGenerated = true;
                    userData.Password = password;
                    userData.AutoLogOnKey = null;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the user of company by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="userIdsToValidate">The user ids to validate.</param>
        /// <returns>
        /// Returns users which belong to specified user's company
        /// </returns>
        public ICollection<int> GetUserOfCompanyByUserId(int userId, ICollection<int> userIdsToValidate)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.AppUsers, appUser => appUser.CompID, userCompany => userCompany.CompID, (appUser, userCompany) => new { appUser, userCompany }).Where(x => x.userCompany.UserID == userId && userIdsToValidate.Contains(x.appUser.UserID)).Select(x => x.appUser.UserID).ToList();
            }
        }

        /// <summary>
        /// Gets soft delete users ids and message data.
        /// </summary>
        /// <returns>
        /// Returns users soft delete users ids and message. 
        /// </returns>
        public DataSet GetUserForSoftDeletion()
        {
            var query = new StringBuilder();
            query.Append("With CTE_SoftDeleteUsers as(  ");
            query.Append("select M.Id,M.DeleteReason,M.Email,M.CompID,M.Name, row_number() OVER(PARTITION BY M.Id ORDER BY  M.Id DESC) rownumber from( ");
            query.Append("select UserID as Id,'" + CleanupMessageConstants.SoftDeleteUserDeactivated + "' as DeleteReason,U.Email,C.CompID,c.Name from AppUser U inner join Company C on U.CompID=C.CompID where U.Status = 'D' and U.MarkDeleted<> 'Y' and U.IsAllowApiAccessToDeactivatedUser!=1 ");
            query.Append("AND(U.DeactivationDate IS NOT NULL AND U.DeactivationDate < DATEADD(YEAR, -1, CONVERT(date, getdate()))) ");
            query.Append("union ");
            query.Append("select UserID  as Id,'" + CleanupMessageConstants.SoftDeleteNotLogOnUser + "' as DeleteReason,U.Email,C.CompID,c.Name from AppUser U inner join Company C on U.CompID=C.CompID where Status = 'D' and U.MarkDeleted<> 'Y' and U.IsAllowApiAccessToDeactivatedUser!=1 ");
            query.Append("and DeactivationDate IS NULL AND LastLogOnBySso IS NULL AND CurrentLogIn IS NULL AND LastLogIn IS NULL ");
            query.Append("union ");
            query.Append("select UserID  as Id,'" + CleanupMessageConstants.SoftDeleteSinceYearNotLogOnUser + "' as DeleteReason,U.Email,C.CompID,c.Name from AppUser U inner join Company C on U.CompID=C.CompID  where U.Status = 'D' ");
            query.Append("and U.MarkDeleted<> 'Y' and U.IsAllowApiAccessToDeactivatedUser!=1 and DeactivationDate IS NULL AND IsNULL(LastLogOnBySso, CurrentLogIn) < DATEADD(YEAR, -1, CONVERT(date, getdate())) ");
            query.Append("union ");
            query.Append("select UserID  as Id,'" + CleanupMessageConstants.SoftDeleteBlockedUser + "' as DeleteReason,U.Email,C.CompID,c.Name from AppUser U inner join Company C on U.CompID=C.CompID where U.Status = 'B' and U.MarkDeleted<> 'Y' and U.IsAllowApiAccessToDeactivatedUser!=1 ");
            query.Append("and BlockedOnDate < DATEADD(YEAR, -1, CONVERT(date, getdate())) ");
            query.Append("union ");
            query.Append("select UserID  as Id,'" + CleanupMessageConstants.SoftDeleteContractExpireUser + "' as DeleteReason,U.Email,C.CompID,c.Name from AppUser U inner join Company C on U.CompID=C.CompID  where U.MarkDeleted <> 'Y' and U.IsAllowApiAccessToDeactivatedUser!=1 and EndDate < DATEADD(MONTH, -6, CONVERT(date, getdate())) ");
            query.Append(")M)select * from CTE_SoftDeleteUsers where rownumber = 1 ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Deletes the users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteUsers(ICollection<int> userIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var users = ctx.AppUsers.Where(x => userIds.Contains(x.UserID));
                foreach (var user in users)
                {
                    user.MarkDeleted = DeleteStatus.Yes;
                    user.DeletedOn = DateTime.Now;
                }

                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Deletes the users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void HardDeleteUsers(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE from AppUser WHERE UserID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the hard delete users id and message dataset.
        /// </summary>
        /// <returns>
        /// Returns hard delete user ids and message.
        /// </returns>
        public DataSet GetHardDeleteUserIds()
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("select UserID as Id,U.Email,C.Name,C.CompID from AppUser U inner join Company C on U.CompID = C.CompID where U.DeletedOn < DATEADD(Day, -365, CONVERT(date, getdate())) and  U.MarkDeleted = 'Y' ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the soft delete users.
        /// </summary>
        /// <returns>
        /// Return soft delete users.
        /// </returns>
        public DataSet GetSoftDeleteUsers()
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("select UserID as Id,'" + CleanupMessageConstants.SoftDeleteCompanyDeletedUser + "' as DeleteReason from AppUser where CompID in(select CompID from company  where (Contract_End< DATEADD(Day,-90,CONVERT(date,getdate())) ) and MarkDeleted <>'Y')");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the user and department automatic complete.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="maxCountForUser">The maximum count for user.</param>
        /// <param name="dossierType">Type of the dossier.</param>
        /// <returns>Returns Sharing automatic complete data for user name and department name</returns>
        public DataSet GetUserAndDepartmentAutoComplete(string searchText, int userId, int maxCountForUser, string dossierType)
        {
            var departmentQuery = string.Empty;
            var userNameQuery = string.Empty;
            var query = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                departmentQuery = " AND Department like '%' + @SearchText + '%' ";
                userNameQuery = " AND (FullName like '%'+@SearchText+'%' OR Email like '%'+@SearchText+'%')";
            }

            query.Append("DECLARE @CurrentDate DATE");
            query.Append(" SET @CurrentDate = CAST(GETDATE() AS DATE)");
            query.Append(" SELECT T.Text,T.Type,T.Value,T.Status,T.Email FROM( ");
            query.Append(" SELECT DISTINCT Department AS Text, 'Department' AS Type, Department AS Value,'' As Status,'' As Email FROM AppUser ");
            query.Append(" WHERE MarkDeleted <>'Y' AND CompID=(SELECT CompID FROM AppUser WHERE UserID=@UserId) AND Status <> 'S' AND Department <> '' ");
            query.Append(" AND(StartDate IS NULL OR CAST(StartDate AS DATE) <= @CurrentDate) AND(EndDate IS NULL OR CAST(EndDate AS DATE) >= @CurrentDate) " + departmentQuery);
            query.Append(" UNION ");
            query.Append(" SELECT DISTINCT TOP " + maxCountForUser.ToString(CultureInfo.InvariantCulture));
            query.Append(" FullName AS Text,'User' AS Type,CONVERT(NVARCHAR(20),UserID )  AS Value,Status as Status,Email FROM AppUser ");
            query.Append(" WHERE MarkDeleted <>'Y'  AND CompID=(SELECT CompID FROM AppUser WHERE UserID=@UserId) AND UserID<>@UserId AND Status <> 'S' AND FullName <> '' ");
            query.Append(" AND (StartDate IS NULL OR CAST(StartDate AS DATE) <= @CurrentDate) AND (EndDate IS NULL OR CAST(EndDate AS DATE) >= @CurrentDate)");
            query.Append(userNameQuery + " ) AS T ORDER BY T.Type,T.Text ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    objDb.AddParameter("@SearchText", searchText);
                }

                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Determines whether email already exist.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>True, if is email already exist otherwise, false.</returns>
        public bool IsEmailAlreadyExist(int userId, string emailAddress)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, u => u.CompID, c => c.CompID, (userTable, companyTable) => new { userTable, companyTable }).Count(x => x.userTable.UserID != userId && x.userTable.MarkDeleted != DeleteStatus.Yes && x.companyTable.MarkDeleted != DeleteStatus.Yes && x.userTable.Email == emailAddress) > 0;
            }
        }

        /// <summary>
        /// Updates the name and telephone.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="fullName">The full name.</param>
        /// <param name="telephone">The telephone.</param>
        public void UpdateNameAndTelephone(int userId, string fullName, string telephone)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userData = ctx.AppUsers.FirstOrDefault(c => c.UserID == userId);
                if (userData != null)
                {
                    userData.FullName = fullName;
                    userData.Telephone = telephone;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the email.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="email">The email.</param>
        public void UpdateEmail(int userId, string email)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userData = ctx.AppUsers.FirstOrDefault(c => c.UserID == userId);
                if (userData != null)
                {
                    userData.Email = email;
                    userData.IsEmailVerified = false;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the automatic log on user email.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Application user DTO
        /// </returns>
        public AppUserDTO GetAutoLogOnUserEmail(int userId)
        {
            var today = DateTime.Now.Date;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c })
                    .Where(x => x.UserTable.UserID == userId && x.UserTable.CompID == x.CompanyTable.CompID && x.UserTable.MarkDeleted == DeleteStatus.No && x.CompanyTable.MarkDeleted == DeleteStatus.No
                                && (x.UserTable.Status == UserStatusCode.Valid || x.UserTable.Status == UserStatusCode.Released)
                                && (x.UserTable.StartDate <= today || x.UserTable.StartDate.Equals(null)) && (x.UserTable.EndDate.Equals(null) || x.UserTable.EndDate >= today)
                                && x.CompanyTable.Contract_Start <= today && (x.CompanyTable.Contract_End.Equals(null) || x.CompanyTable.Contract_End >= today))
                    .Select(s => new AppUserDTO { Email = s.UserTable.Email }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the automatic log on user count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="identity">The identity.</param>
        /// <returns>
        /// Returns count
        /// </returns>
        public int GetAutoLogOnUserCount(int userId, string identity)
        {
            var today = DateTime.Now.Date;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c })
                    .Count(x => x.UserTable.UserID == userId && (x.UserTable.Email == identity || x.UserTable.AlternativeUserID == identity) && x.UserTable.CompID == x.CompanyTable.CompID && x.UserTable.MarkDeleted == DeleteStatus.No && x.CompanyTable.MarkDeleted == DeleteStatus.No
                                && (x.UserTable.Status == UserStatusCode.Valid || x.UserTable.Status == UserStatusCode.Released)
                                && (x.UserTable.StartDate <= today || x.UserTable.StartDate.Equals(null)) && (x.UserTable.EndDate.Equals(null) || x.UserTable.EndDate >= today)
                                && x.CompanyTable.Contract_Start <= today && (x.CompanyTable.Contract_End.Equals(null) || x.CompanyTable.Contract_End >= today));
            }
        }


        /// <summary>
        /// Determines whether user has valid status for automatic log-on.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="identity">The identity.</param>
        /// <returns>
        /// Returns true if user is valid for automatic log on the specified user identifier otherwise, false.
        /// </returns>
        public bool IsValidUserForAutoLogOn(int userId, string identity)
        {
            var today = DateTime.Now.Date;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                           .Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c })
                           .Count(x => x.UserTable.UserID == userId && (x.UserTable.Email == identity || x.UserTable.AlternativeUserID == identity) && x.UserTable.CompID == x.CompanyTable.CompID && x.UserTable.MarkDeleted == DeleteStatus.No && x.CompanyTable.MarkDeleted == DeleteStatus.No
                                       && (x.UserTable.Status == UserStatusCode.Valid)
                                       && (x.UserTable.StartDate <= today || x.UserTable.StartDate.Equals(null)) && (x.UserTable.EndDate.Equals(null) || x.UserTable.EndDate >= today)
                                       && x.CompanyTable.Contract_Start <= today && (x.CompanyTable.Contract_End.Equals(null) || x.CompanyTable.Contract_End >= today)) > 0;
            }
        }

        /// <summary>
        /// Determines whether the specified user identifier has valid automatic log on token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="autoLogOnKey">The automatic log on key.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier has valid automatic log on token; otherwise, <c>false</c>.
        /// </returns>
        public bool IsValidAutoLogOnToken(int userId, string autoLogOnKey)
        {
            var today = DateTime.Now.Date;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                           .Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c })
                           .Count(x => x.UserTable.UserID == userId && x.UserTable.AutoLogOnKey == autoLogOnKey && x.UserTable.CompID == x.CompanyTable.CompID && x.UserTable.MarkDeleted == DeleteStatus.No && x.CompanyTable.MarkDeleted == DeleteStatus.No
                                       && (x.UserTable.Status == UserStatusCode.Valid)
                                       && (x.UserTable.StartDate <= today || x.UserTable.StartDate.Equals(null)) && (x.UserTable.EndDate.Equals(null) || x.UserTable.EndDate >= today)
                                       && x.CompanyTable.Contract_Start <= today && (x.CompanyTable.Contract_End.Equals(null) || x.CompanyTable.Contract_End >= today)) > 0;
            }
        }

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
        public DataSet GetUserEmails(int sharingType, int userId, int compId, int profileId)
        {
            var query = new StringBuilder();
            if (sharingType == SharingTypes.Group)
            {
                query.Append("SELECT Email FROM (SELECT UserID,(SELECT VerifiedEmail FROM VW_UserListWithUniStuff WHERE UserID=appuser.UserID) AS Email FROM Appuser ");
                query.Append("WHERE CompID=@CompID AND MarkDeleted <> 'Y' ");
                query.Append("AND UserID IN(SELECT UserId FROM SharePreselectionProfiles WHERE PreselectionProfileId=@ProfileId AND IsAccess=1) ");
                query.Append("AND UserID NOT IN((SELECT UserID FROM appuser  WHERE  cast(convert(varchar,getdate(),101) AS datetime) > cast(convert(varchar,appuser.EndDate,101) AS datetime) ");
                query.Append("OR  cast(convert(varchar,appuser.StartDate,101) AS datetime) > cast(convert(varchar,getdate(),101) AS datetime))) AND UserID <> @UserID) AS T WHERE Email <> '' ");
                query.Append("UNION ");
                query.Append("SELECT Email FROM (SELECT UserID,(SELECT VerifiedEmail FROM VW_UserListWithUniStuff WHERE UserID=appuser.UserID) AS Email FROM Appuser ");
                query.Append("WHERE CompID=@CompID AND MarkDeleted <> 'Y' AND UserID IN(SELECT U.UserId FROM SharePreselectionProfileDept SPD,AppUser U ");
                query.Append("WHERE (Case When SPD.DepartmentName='" + DepartmentType.NoDepartmentv2.Trim() + "' Then '' else SPD.DepartmentName end)=ISNULL(U.Department,'') ");
                query.Append("AND U.UserID NOT IN(SELECT UserID FROM SharePreselectionProfiles WHERE PreselectionProfileID=@ProfileId AND IsAccess=0)  AND SPD.PreselectionProfileID=@ProfileId) ");
                query.Append("AND UserID NOT IN((SELECT UserID FROM appuser WHERE  cast(convert(varchar,getdate(),101) AS datetime) > cast(convert(varchar,appuser.EndDate,101) AS datetime) OR cast(convert(varchar,appuser.StartDate,101) AS datetime) > cast(convert(varchar,getdate(),101) AS datetime)))");
                query.Append("AND UserID <> @UserID) AS T WHERE Email <> '' ");
            }

            if (sharingType == SharingTypes.Company)
            {
                query.Append("SELECT Email FROM (SELECT UserID,(SELECT VerifiedEmail FROM VW_UserListWithUniStuff WHERE UserID=appuser.UserID) AS Email,status FROM Appuser ");
                query.Append("WHERE CompID=@CompID AND MarkDeleted <> 'Y' AND UserID NOT IN(SELECT UserID FROM SharePreselectionProfiles WHERE PreselectionProfileID=@ProfileId AND IsAccess=0) ");
                query.Append(" AND UserID NOT IN((SELECT UserID FROM appuser  WHERE cast(convert(varchar,getdate(),101) AS datetime) > cast(convert(varchar,appuser.EndDate,101) AS datetime) OR cast(convert(varchar,appuser.StartDate,101) AS datetime) > cast(convert(varchar,getdate(),101) AS datetime))) ");
                query.Append("AND UserID <> @UserID) AS T WHERE Email <> '' ");
            }

            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@CompID", compId);
                objDb.AddParameter("@ProfileId", profileId);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Get user name by userId.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns user name</returns>
        public string GetUserNameByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => x.UserID == userId).Select(x => x.Email).FirstOrDefault();
            }
        }

        /// <summary>
        /// Determines whether is display knowhow on PHP to the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True, if display knowhow on PHP; otherwise, false.
        /// </returns>
        public bool IsDisplayKnowhowOnPhp(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, u => u.CompID, c => c.CompID, (userTable, companyTable) => new { userTable, companyTable }).Where(x => x.userTable.UserID == userId).Select(x => x.companyTable.IsDisplayKnowhowOnPhp).FirstOrDefault();
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM SyncProgramRegistrationCode WHERE CompanyId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the user role.
        /// </summary>
        /// <param name="companyIds">The user ids.</param>
        public void DeleteAppUserRoleByUserId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM AppUserRole where userID IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the users for change alert owner.
        /// </summary>
        /// <param name="alertId">The alertId identifier.</param>
        /// <returns>
        /// Returns users details.
        /// </returns>
        public DataSet GetUsersForChangeAlertOwner(int alertId)
        {
            var query = new StringBuilder();
            query.Append("select appuser.userid, SharedAlerts.AccessRights, FullName as OwnerName,SharedAlerts.LastSearchDate as LastSearchDate,SharedAlerts.IsSubscribedForEmail from SharedAlerts,Appuser where appuser.Markdeleted='N' and SharedAlerts.userid=appuser.userid and alertid=@AlertID and (AddedFrom=@Individual or AddedFrom=@Company or AddedFrom=@Department) and AccessRights=@WriteAccess order by appuser.fullname");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@AlertID", alertId);
                objDb.AddParameter("@Individual", AlertSharingAddedFromType.Individual, DbType.AnsiString);
                objDb.AddParameter("@Company", AlertSharingAddedFromType.Company, DbType.AnsiString);
                objDb.AddParameter("@Department", AlertSharingAddedFromType.Department, DbType.AnsiString);
                objDb.AddParameter("@WriteAccess", SharingAccessType.Write, DbType.AnsiString);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>Gets the users email details.</summary>
        /// <param name="userId">The userId identifier.</param>
        /// <returns>Returns users details.</returns>
        public AppUserDTO GetUsersEmailDetails(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => x.MarkDeleted != DeleteStatus.Yes && x.UserID == userId).Select(x => new AppUserDTO { FullName = x.FullName, Email = x.Email }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Determines whether the user is eligible for nps feedback campaign selection criteria.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="daysFrom">The days from.</param>
        /// <param name="firstLogOnDaysFrom">The first log on days from.</param>
        /// <returns>
        /// True if the user eligible for nps feedback campaign selection criteria; otherwise, false.
        /// </returns>
        public bool IsEligibleForNpsFeedbackCampaignSelectionCriteria(int userId, int daysFrom, int firstLogOnDaysFrom)
        {
            var query = new StringBuilder();
            query.Append("SELECT AU.UserID FROM AppUser AS AU ");
            query.Append("INNER JOIN Company AS C ON AU.CompId = C.CompID AND C.MarkDeleted = 'N' ");
            query.Append("WHERE AU.MarkDeleted = 'N' AND AU.Status <> 'D' ");
            query.Append("AND (DATEDIFF(DAY, AU.FirstLogOn, GETDATE()) > " + firstLogOnDaysFrom.ToString(CultureInfo.InvariantCulture) + ") AND ((DATEDIFF(DAY, C.Contract_End, GETDATE()) < -" + daysFrom.ToString(CultureInfo.InvariantCulture) + " OR C.Contract_End IS NULL) ");
            query.Append("OR (DATEDIFF(DAY, AU.EndDate, GETDATE()) < -" + daysFrom.ToString(CultureInfo.InvariantCulture) + "  OR AU.EndDate IS NULL)) ");
            query.Append("AND C.IsInternalCompany = 0 AND C.IsAllowNpsFeedbackCampaign = 1 AND AU.UserID=@UserID");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                return Convert.ToInt32(objDb.ExecuteScalar(query.ToString()), CultureInfo.InvariantCulture) > 0;
            }
        }

        /// <summary>
        /// Deletes the homepageWidgetPosition by userId.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteHomepageWidgetPositionByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM HomepageWidgetPosition where userID in (select UserID from AppUser where CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the homepageKnowhowFilter by userId.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteHomepageKnowhowFilterByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM HomepageKnowhowFilter where userID in (select UserID from AppUser where CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Deletes the newsletterRecipient by userId.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteNewsletterRecipientByUserId(ICollection<int> userIds)
        {
            const string sqlQuery = "DELETE FROM NewsletterRecipient where userID in (select UserID from AppUser where CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", (List<int>)userIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the users by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        public ICollection<int> GetUsersByCompanyId(ICollection<int> companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(a => companyId.Contains(a.CompID)).Select(a => a.UserID).ToList();
            }
        }

        /// <summary>
        /// Gets the user data for delete company.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns></returns>
        public ICollection<AppUserDTO> GetUserDataForDeleteCompany(ICollection<int> companyIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c }).Where(x => companyIds.Contains(x.UserTable.CompID)).Select(x => new AppUserDTO { UserID = x.UserTable.UserID, FullName = x.UserTable.FullName, Email = x.UserTable.Email, CompanyName = x.CompanyTable.Name, CompID = x.CompanyTable.CompID }).ToList();
            }
        }

        /// <summary>
        /// Gets the user unique identifier by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the user uniqueId.
        /// </returns>
        public string GetUserUniqueIdById(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.FirstOrDefault(x => x.UserID == userId)?.UniqueId;
            }
        }

        /// <summary>
        /// Determines whether it is publisher user or not.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   Return true if it is publisher user otherwise return false.
        /// </returns>
        public bool IsPublisherUser(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, u => u.CompID, c => c.CompID, (userTable, companyTable) => new { userTable, companyTable }).Count(x => x.userTable.UserID == userId && x.companyTable.IsPublisher == true) > 0;
            }
        }

        /// <summary>
        /// Gets the li admin.
        /// </summary>
        /// <returns>
        /// Returns Application user
        /// </returns>
        public AppUserDTO GetLiAdmin()
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .Join(ctx.Companies, appUser => appUser.CompID, company => company.CompID, (appUser, company) => new { appUser, company })
                    .Join(ctx.AppUserRoles, userCompany => userCompany.appUser.UserID, appUserRole => appUserRole.UserID, (userCompany, appUserRole) => new { userCompany, appUserRole })
                    .Where(x => x.appUserRole.Authority.Equals(UserRole.LegalIntelligenceAdministrator) && x.userCompany.appUser.MarkDeleted.Equals(DeleteStatus.No) && x.userCompany.company.MarkDeleted.Equals(DeleteStatus.No))
                    .Select(y => new AppUserDTO
                    {
                        CompanyName = y.userCompany.company.Name,
                        FullName = y.userCompany.appUser.FullName,
                        Email = y.userCompany.appUser.Email,
                        CompID = y.userCompany.company.CompID,
                        UserID = y.userCompany.appUser.UserID,
                        AdminUserId = y.appUserRole.UserID
                    }).FirstOrDefault();
            }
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
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Count(x => x.UserID == userId && x.MarkDeleted.Equals(DeleteStatus.No) && x.AutoLogOnKey.Equals(autoLogOnKey)) > 0;
            }
        }

        /// <summary>
        /// Updates the automatic log on key.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="autoLogOnKey">The automatic log on key.</param>
        public void UpdateAutoLogOnKey(int userId, string autoLogOnKey)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userData = ctx.AppUsers.FirstOrDefault(m => m.UserID == userId);
                if (userData != null)
                {
                    userData.AutoLogOnKey = autoLogOnKey;
                    ctx.SaveChanges();
                }
            }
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
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => x.UserID == userId).Select(x => x.AutoLogOnKey).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the user status by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns status of the user.
        /// </returns>
        public string GetUserStatusById(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => x.UserID == userId && x.MarkDeleted == DeleteStatus.No).Select(x => x.Status).FirstOrDefault();
            }
        }

        /// <summary>
        /// Resets the password and status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="password">The password.</param>
        public void ResetPasswordAndStatus(int userId, string password)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userDetails = ctx.AppUsers.FirstOrDefault(x => x.UserID == userId);
                if (userDetails != null)
                {
                    userDetails.Password = password;
                    userDetails.Status = UserStatusCode.Valid;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Sets the email verified.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void SetEmailVerified(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userData = ctx.AppUsers.FirstOrDefault(c => c.UserID == userId);
                if (userData != null)
                {
                    userData.IsEmailVerified = true;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the university user details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="email">The email.</param>
        /// <param name="fullName">The full name.</param>
        public void UpdateUniversityUserDetails(int userId, string email, string fullName)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userData = ctx.AppUsers.FirstOrDefault(m => m.UserID == userId);
                if (userData != null)
                {
                    userData.Email = email;
                    userData.FullName = fullName;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the last activity.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="activeStatus">The active status.</param>
        public void UpdateLastActivity(int userId, string activeStatus)
        {
            if (userId > 0)
            {
                string currentActiveStatusOfUser;
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    currentActiveStatusOfUser = ctx.AppUsers.Where(m => m.UserID == userId).Select(x => x.ActiveStatus).FirstOrDefault();
                }

                const string baseUpdateQuery = "UPDATE AppUser SET {0} WHERE UserID = @UserId";
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    var updateParameters = new StringBuilder("LastActivityOn = @CurrentTimeStamp");
                    if (!string.IsNullOrWhiteSpace(activeStatus) && string.Equals(currentActiveStatusOfUser, UserActiveStatusCode.NotLoggedIn, StringComparison.OrdinalIgnoreCase))
                    {
                        updateParameters.Append(", ActiveStatus = @ActiveStatus");
                        objDb.AddParameter("@ActiveStatus", activeStatus, DbType.AnsiString);
                    }
                    objDb.AddParameter("@CurrentTimeStamp", DateTime.Now);
                    objDb.AddParameter("@UserId", userId);
                    var finalUpdateQuery = string.Format(CultureInfo.InvariantCulture, baseUpdateQuery, updateParameters.ToString());
                    objDb.ExecuteNonQuery(finalUpdateQuery);
                }
            }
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
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(m => m.UserID == userId).Select(m => m.LastActivityOn).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the user detail by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user details
        /// </returns>
        public DataSet GetUserDetailById(int userId)
        {
            var sqlQuery = new StringBuilder();
            DataSet dsUser;
            sqlQuery.Append("select AppUser.UserID,AppUser.CompID as CompID,AppUser.Department,AppUser.FullName,AppUser.Email,AppUser.StartDate,Company.Name as CompanyName,Company.Contract_Start,AppUser.ssostatus as UserSSOStatus, CustomerSSODetail.SSOStatus as CompSSOStatus,Company.SubscriptionType,Appuser.IsIgnoreSSO,Appuser.Status,dbo.ufn_GetVerifiedEmailAddress(AppUser.Email, CustomerSSODetail.UseAlternativeUserIdentification, AppUser.IsEmailVerified) as VerifiedEmail, Company.AllowSelfService ");
            sqlQuery.Append("from Appuser ");
            sqlQuery.Append("Inner Join Company ON AppUser.CompID=Company.CompID ");
            sqlQuery.Append("Left Outer Join CustomerSSODetail ON CustomerSSODetail.CompID =Company.CompID ");
            sqlQuery.Append("where AppUser.MarkDeleted <> 'Y' and AppUser.UserID=@UserID and Company.MarkDeleted <> 'Y'");
            sqlQuery.Append(" order by CompanyName,FullName");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                dsUser = objDb.ExecuteDataSet(sqlQuery.ToString());
            }

            return dsUser;
        }

        /// <summary>
        /// Updates the user status with last activated on date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="status">The status.</param>
        public void UpdateUserStatusWithLastActivatedOnDate(int userId, string status)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var user = ctx.AppUsers.FirstOrDefault(m => m.UserID == userId);
                if (user != null)
                {
                    user.SelfServiceUserLastActivatedOn = DateTime.Now;
                    user.Status = status;
                    ctx.SaveChanges();
                }
            }
        }

        ///<summary>
        ///  Determines whether it allows password generation for the specified company identifier
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// Returns <c>true</c> if password is generated for the specified company identifier; otherwise <c>false</c>.
        public bool IsAllowPasswordGeneration(int companyId, int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT  IsAllowPasswordGeneration = CASE WHEN CustomerSSODetail.SSOPasswordGeneration = '" + SsoPasswordGenerationOptions.Company + "' OR ( CustomerSSODetail.SSOPasswordGeneration = '" + SsoPasswordGenerationOptions.User + "'  AND (Select ISNULL( AppUser.IsAllowUserLevelPasswordGeneration,0) from AppUser where AppUser.UserID=@UserId AND AppUser.MarkDeleted <> 'Y'  ) = 1 ) THEN 1 ELSE 0 END ");
            sqlQuery.Append(" FROM CustomerSSODetail where CustomerSSODetail.CompID=@CompanyId  ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@UserId", userId);
                return Convert.ToInt32(objDb.ExecuteScalar(sqlQuery.ToString()), CultureInfo.InvariantCulture) > 0;
            }
        }

        /// <summary>
        /// Updates the self service user last activated on date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void UpdateSelfServiceUserLastActivatedOnDate(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var user = ctx.AppUsers.FirstOrDefault(x => x.UserID == userId && x.MarkDeleted == DeleteStatus.No);
                if (user != null)
                {
                    user.SelfServiceUserLastActivatedOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the user details by email identifier.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns user details for the specified identifier
        /// </returns>
        public AppUserDTO GetUserDetailsByEmailId(string email)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (user, company) => new { User = user, Company = company }).Where(x => x.User.Email == email && x.User.MarkDeleted == DeleteStatus.No && x.Company.MarkDeleted == DeleteStatus.No).Select(x => new AppUserDTO { Status = x.User.Status, CompID = x.User.CompID, StartDate = x.User.StartDate, EndDate = x.User.EndDate, UserID = x.User.UserID, Email = x.User.Email, CompanyContractStart = x.Company.Contract_Start, CompanyContractEnd = x.Company.Contract_End }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the allow self service detail by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns <c>true</c> if allow self service detail is there for the specified user identifier; otherwise false.
        /// </returns>
        public bool GetAllowSelfServiceByUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (user, company) => new { User = user, Company = company }).Where(x => x.User.UserID == userId).Select(x => x.Company.AllowSelfService ?? false).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets all users.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="status">The status.</param>
        /// <param name="userActiveStatusToleranceMinutes">The user active status tolerance minutes.</param>
        /// <returns>
        /// Returns all users
        /// </returns>
        public DataSet GetAllUsers(int? companyId, ICollection<string> status, DateTime userActiveStatusToleranceMinutes)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                DataSet dsUser = null;
                if (status.HasItem())
                {
                    var queries = new List<string>();
                    if (status.Contains(UserListOptions.Valid))
                    {
                        queries.Add("SELECT UserID,Email FROM AppUser WHERE CompID = @CompanyId AND MarkDeleted <> 'Y' AND Status = '" + UserStatusCode.Valid + "' AND (EndDate IS NULL OR EndDate >= GETDATE()) AND (StartDate IS NULL OR StartDate < GETDATE()) AND ISNULL(AppUser.IsEmailVerified, 0) = 1");
                    }

                    if (status.Contains(UserListOptions.Released))
                    {
                        queries.Add("SELECT UserID,Email FROM AppUser WHERE CompID = @CompanyId AND MarkDeleted <> 'Y' AND Status = '" + UserStatusCode.Released + "' AND (AppUser.LastLogIn IS NULL) AND ISNULL(AppUser.IsEmailVerified, 0) = 1  ");
                    }

                    if (status.Contains(UserListOptions.Unconfirmed))
                    {
                        queries.Add("SELECT UserID,Email FROM AppUser WHERE CompID = @CompanyId AND MarkDeleted <> 'Y' AND Status = '" + UserStatusCode.Unconfirmed + "' AND (AppUser.LastLogIn IS NULL) AND ISNULL(AppUser.IsEmailVerified, 0) = 1 ");
                    }

                    if (status.Contains(UserListOptions.LoggedIn))
                    {
                        var statusCodes = new List<string> { UserActiveStatusCode.Active, UserActiveStatusCode.ActiveRegular, UserActiveStatusCode.ActiveSsoOffice, UserActiveStatusCode.ActiveSsoOutside };
                        queries.Add("(SELECT UserID,Email FROM AppUser WHERE CompID = @CompanyId AND MarkDeleted <> 'Y' AND ActiveStatus IN (" + string.Join(",", statusCodes.Select(x => string.Format(CultureInfo.InvariantCulture, "'{0}'", x)).ToList()) + ") AND (LastActivityOn > @LastActivityOn) AND (StartDate IS NULL OR StartDate <= GETDATE()) and (EndDate IS NULL OR EndDate >= GETDATE()) AND ISNULL(AppUser.IsEmailVerified, 0) = 1)");
                        objDb.AddParameter("@LastActivityOn", userActiveStatusToleranceMinutes);
                    }

                    if (status.Contains(UserListOptions.LastUsedMoreThan30Days))
                    {
                        queries.Add("SELECT UserID,Email FROM AppUser WHERE CompID = @CompanyId AND MarkDeleted <> 'Y' AND DATEDIFF(d,AppUser.CurrentLogIn,GETDATE())>=30 AND (AppUser.LastLogIn IS NOT NULL) AND ISNULL(AppUser.IsEmailVerified, 0) = 1");
                    }

                    if (status.Contains(UserListOptions.Blocked))
                    {
                        queries.Add("SELECT UserID,Email FROM AppUser WHERE CompID = @CompanyId AND MarkDeleted <> 'Y' AND ISNULL(AppUser.IsEmailVerified, 0) = 1 AND Status = '" + UserStatusCode.Blocked + "'");
                    }

                    if (status.Contains(UserListOptions.Deactivated))
                    {
                        queries.Add("SELECT UserID,Email FROM AppUser WHERE CompID = @CompanyId AND MarkDeleted <> 'Y' AND ISNULL(AppUser.IsEmailVerified, 0) = 1 AND Status = '" + UserStatusCode.Deactivated + "'");
                    }

                    if (queries.Count > 0)
                    {
                        objDb.AddParameter("@CompanyId", companyId);
                        dsUser = objDb.ExecuteDataSet(string.Join(" UNION ", queries));
                    }

                }

                return dsUser;
            }
        }

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns></returns>
        public AppUserDTO GetUserDetailByUserIdAndEmail(int userId, string emailAddress)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(user => user.UserID == userId && user.Email == emailAddress).Select(x => new AppUserDTO
                {
                    Email = x.Email,
                    IsEmailVerified = x.IsEmailVerified
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the user email address.
        /// </summary>
        /// <param name="userIds">The user identifier.</param>
        /// <returns>Return the users email address</returns>
        public DataSet GetUserEmailAddress(string userIds)
        {
            var sqlQuery = "Select userid,email From (select userid,(Select VerifiedEmail from VW_UserListWithUniStuff Where UserId=appuser.userid) As Email from appuser where appuser.userid in('" + userIds.Trim().Replace(",", "','") + "')) As T Where email <> ''";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                return objDb.ExecuteDataSet(sqlQuery);
            }
        }

        /// <summary>
        /// Gets the user email address.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns the user email address.
        /// </returns>
        public DataSet GetUserEmailAddress(ICollection<int> userIds)
        {
            DataSet data;
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT UserId, Email FROM(SELECT UserId, (SELECT VerifiedEmail FROM VW_UserListWithUniStuff WHERE UserId = AppUser.UserId) As Email FROM AppUser WHERE AppUser.UserId IN ({0})) As T WHERE Email<> '' ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("u", (List<int>)userIds);
                data = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }

            return data;
        }

        /// <summary>
        /// Gets the company user details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the company user details.
        /// </returns>
        public DataSet GetCompanyUserDetails(int userId, int companyId)
        {
            var query = new StringBuilder();
            query.Append("SELECT UserId, Email FROM(SELECT UserId, (SELECT VerifiedEmail FROM VW_UserListWithUniStuff WHERE UserId = Appuser.UserID) AS Email, Status ");
            query.Append("FROM Appuser WHERE CompID = @CompanyId AND MarkDeleted<> 'Y' AND UserId NOT IN((SELECT userid FROM Appuser ");
            query.Append("WHERE CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME) > CAST(CONVERT(VARCHAR, Appuser.EndDate, 101) AS DATETIME) ");
            query.Append("OR CAST(CONVERT(VARCHAR, Appuser.StartDate, 101) AS DATETIME) > CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME))) ");
            query.Append("AND userid<> @UserId) AS T WHERE Email<> '' AND status<> 'D' AND status<> 'S' ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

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
        public DataSet GetSharedUserEmailDepartment(ICollection<string> departments, int alertId, int companyId, int userId)
        {
            DataSet data;
            var isNoDeptSelected = false;
            var sqlQuery = new StringBuilder();
            if (departments.Any(x => string.Equals(x, DepartmentType.NoDepartmentv2.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                sqlQuery.Append(" SELECT UserId,Email, CASE WHEN (select Count(*) from ShareAlertDept where AlertID=@AlertId ");
                sqlQuery.Append("AND  DepartmentName = '" + DepartmentType.NoDepartmentv2 + "' and AccessRights = @WriteAccess) > 0 then '" + SharingAccessType.Write + "' else '" + SharingAccessType.Read + "' END as AccessRights,LastSearchDate,IsSubscribedForEmail  ");
            }
            else
            {
                sqlQuery.Append("SELECT UserId,Email,AccessRights,LastSearchDate,IsSubscribedForEmail ");
            }
            sqlQuery.Append("FROM(SELECT UserId,(SELECT VerifiedEmail FROM VW_UserListWithUniStuff WHERE UserId = AppUser.UserId) AS Email, ");
            sqlQuery.Append("(SELECT TOP 1 AccessRights FROM ShareAlertDept WHERE DepartmentName = AppUser.Department AND AlertId = @AlertId) AS AccessRights,");
            sqlQuery.Append("(SELECT TOP 1 LastSearchDate FROM SharedAlerts WHERE UserId = AppUser.UserId and AddedFrom = 'D' and AlertId = @AlertId) as LastSearchDate,");
            sqlQuery.Append("(SELECT TOP 1 IsSubscribedForEmail From SharedAlerts Where UserId = AppUser.UserId and AddedFrom = 'D' and AlertId = @AlertId) as IsSubscribedForEmail,Status FROM AppUser WHERE ");
            if (departments.Any(x => string.Equals(x, DepartmentType.NoDepartmentv2.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                isNoDeptSelected = true;
            }

            sqlQuery.Append(isNoDeptSelected ? "(AppUser.Department IN({0}) OR(AppUser.Department IS NULL OR AppUser.Department = '')) " : "AppUser.Department IN({0}) ");
            sqlQuery.Append("AND UserId <> @UserId AND MarkDeleted <> 'Y' AND CompId= @CompanyId ");
            sqlQuery.Append("AND UserId NOT IN((SELECT UserId FROM AppUser WHERE CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME) > CAST(CONVERT(VARCHAR, AppUser.EndDate, 101) AS DATETIME) ");
            sqlQuery.Append("OR CAST(CONVERT(VARCHAR, AppUser.StartDate, 101) AS DATETIME) > CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME)))) AS T WHERE Email <> '' AND Status <> 'D' AND Status <> 'S' ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@AlertId", alertId);
                objDb.AddParameter("@WriteAccess", SharingAccessType.Write, DbType.AnsiString);
                var param = objDb.AddParameters("d", (List<string>)departments, DbType.AnsiString);
                data = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }

            return data;
        }

        /// <summary>
        /// Gets the remove shared user email department.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the remove shared user email department.
        /// </returns>
        public DataSet GetRemoveSharedUserEmailDepartment(ICollection<string> departments, int companyId, int userId)
        {
            DataSet data;
            var isNoDeptSelected = false;
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT UserId,Email FROM(SELECT UserId,(SELECT VerifiedEmail FROM VW_UserListWithUniStuff WHERE UserId = AppUser.UserId) AS Email,Status FROM AppUser WHERE ");
            if (departments.Any(x => string.Equals(x, DepartmentType.NoDepartmentv2.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                isNoDeptSelected = true;
            }

            sqlQuery.Append(isNoDeptSelected ? "(AppUser.Department IN({0}) OR(AppUser.Department IS NULL OR AppUser.Department = '')) " : "AppUser.Department IN({0}) ");
            sqlQuery.Append("AND UserId <> @UserId AND MarkDeleted <> 'Y' AND CompId= @CompanyId ");
            sqlQuery.Append("AND UserId NOT IN((SELECT UserId FROM AppUser WHERE CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME) > CAST(CONVERT(VARCHAR, AppUser.EndDate, 101) AS DATETIME) ");
            sqlQuery.Append("OR CAST(CONVERT(VARCHAR, AppUser.StartDate, 101) AS DATETIME) > CAST(CONVERT(VARCHAR, GETDATE(), 101) AS DATETIME)))) AS T WHERE Email <> '' AND Status <> 'D' AND Status <> 'S' ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.AddParameter("@CompanyId", companyId);
                var param = objDb.AddParameters("d", departments, DbType.AnsiString);
                data = objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }

            return data;
        }

        /// <summary>
        /// Gets the user data by identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return user email, name and company name
        /// </returns>
        public AppUserDTO GetUserDataById(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .Join(ctx.Companies, appUser => appUser.CompID, company => company.CompID, (appUser, company) => new { appUser, company })
                    .Where(join => join.appUser.UserID == userId)
                    .Select(join => new AppUserDTO
                    {
                        Email = join.appUser.Email,
                        FullName = join.appUser.FullName,
                        CompanyName = join.company.Name,
                        AccountManager = join.company.AccountManager
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the email by active user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns emailId for specific user</returns>
        public string GetEmailByActiveUserId(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(c => c.UserID == userId && c.MarkDeleted == DeleteStatus.No).Select(x => x.Email).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the borrowed by user identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Return user id</returns>
        public int GetBorrowedByUserId(long id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .Join(ctx.LibraryCatalogInformations, appUser => appUser.UserID, catalog => catalog.BorrowedByUserId, (appUser, catalog) => new { appUser, catalog })
                    .Where(join => join.catalog.Id == id)
                    .Select(x => x.appUser.UserID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Checks the valid user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return true if valid user otherwise return false</returns>
        public bool IsValidUser(int userId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Count(u => u.UserID == userId && u.MarkDeleted == DeleteStatus.No && u.CompID == companyId) > 0;
            }
        }

        /// <summary>
        /// Gets the library catalog admin user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        /// Returns Library catalog admin user detail
        public AppUserDTO GetLibraryCatalogAdminUser(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.AppUserRoles, au => au.UserID, aur => aur.UserID, (au, aur) => new { aur, au })
                    .Join(ctx.Companies, temp => temp.au.CompID, c => c.CompID, (temp, c) => new { temp, c })
                    .Where(cond => cond.c.CompID == companyId && cond.temp.aur.Authority == UserRole.LibraryCatalogAdministrator && cond.c.MarkDeleted == DeleteStatus.No && cond.temp.au.MarkDeleted == DeleteStatus.No)
                    .Select(prj => new AppUserDTO
                    {
                        UserID = prj.temp.au.UserID,
                        Email = prj.temp.au.Email
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user details
        /// </returns>
        public AppUserDTO GetUserDetails(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .Join(ctx.Companies, appUser => appUser.CompID, company => company.CompID, (appUser, company) => new { appUser, company })
                    .Where(join => join.appUser.UserID == userId && join.appUser.MarkDeleted == DeleteStatus.No)
                    .Select(join => new AppUserDTO
                    {
                        FullName = join.appUser.FullName,
                        CompanyName = join.company.Name,
                        Email = join.appUser.Email
                    }
                    ).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="useAlternativeUserId">if set to <c>true</c> use alternative user identifier.</param>
        /// <returns>
        /// Returns user details
        /// </returns>
        public DataSet GetUserDetails(AppUser user, bool useAlternativeUserId)
        {
            DataSet data = null;
            if (user != null)
            {
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var sqlQuery = new StringBuilder();
                    sqlQuery.Append("SELECT AppUser.UserId, AppUser.Email, AppUser.Status, AppUser.FullName, AppUser.CompID, AppUser.Department, AppUser.FunctionArea, AppUser.Telephone, AppUser.SAMLSubject, AppUser.IsSsoPasswordGenerated, AppUser.IsAllowUserLevelPasswordGeneration, CustomerSSODetail.SSOPasswordGeneration, AppUser.AlternativeUserID, AppUser.AffiliationType  ");
                    sqlQuery.Append("FROM AppUser INNER JOIN Company ON AppUser.CompID=Company.CompID ");
                    sqlQuery.Append("LEFT OUTER JOIN CustomerSSODetail ON CustomerSSODetail.CompID=Company.CompID ");
                    sqlQuery.Append("WHERE AppUser.MarkDeleted <> 'Y' AND Company.MarkDeleted <> 'Y' ");
                    if (user.UserID == 0)
                    {
                        if (useAlternativeUserId && !string.IsNullOrWhiteSpace(user.AlternativeUserID))
                        {
                            sqlQuery.Append("AND (AppUser.AlternativeUserID=@AlternativeUserID");
                            if (!string.IsNullOrWhiteSpace(user.Email))
                            {
                                sqlQuery.Append(" OR AppUser.Email=@Email");
                                db.AddParameter("@Email", user.Email, DbType.AnsiString);
                            }
                            sqlQuery.Append(")");
                            db.AddParameter("@AlternativeUserID", user.AlternativeUserID, DbType.AnsiString);
                        }
                        else
                        {
                            sqlQuery.Append("AND AppUser.Email=@Email");
                            db.AddParameter("@Email", !string.IsNullOrWhiteSpace(user.Email) ? user.Email : Guid.NewGuid().ToString(), DbType.AnsiString);
                        }
                    }
                    else
                    {
                        sqlQuery.Append("AND AppUser.UserId=@UserId");
                        db.AddParameter("@UserId", user.UserID);
                    }
                    data = db.ExecuteDataSet(sqlQuery.ToString());
                }
            }
            return data;
        }

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Return user details
        /// </returns>
        public ICollection<AppUserDTO> GetUserDetails(ICollection<int> userIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var oldDate = DateTime.Now.Subtract(new TimeSpan(1, 0, 0, 0, 0));
                var expiredUsers = ctx.AppUsers.Where(x => x.MarkDeleted == DeleteStatus.No && x.EndDate != null && x.EndDate <= oldDate && userIds.Contains(x.UserID)).Select(x => x.UserID).ToList();
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c })
                    .Where(x => x.UserTable.MarkDeleted == DeleteStatus.No && !expiredUsers.Contains(x.UserTable.UserID) && x.CompanyTable.MarkDeleted == DeleteStatus.No && x.UserTable.Status != UserStatusCode.Blocked && x.UserTable.Status != UserStatusCode.Deactivated && x.UserTable.Status != UserStatusCode.Unconfirmed && x.UserTable.Status != UserStatusCode.NotYetActive && userIds.Contains(x.UserTable.UserID))
                    .Select(x => new AppUserDTO { CompID = x.CompanyTable.CompID, UserID = x.UserTable.UserID, CompanyName = x.CompanyTable.Name, Email = x.UserTable.Email, FullName = x.UserTable.FullName }).ToList();
            }
        }

        /// <summary>
        /// Updates the active status of user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="activeStatus">The active status.</param>
        public void UpdateActiveStatus(int userId, string activeStatus)
        {
            if (userId > 0 && !string.IsNullOrWhiteSpace(activeStatus))
            {
                const string query = "UPDATE AppUser SET ActiveStatus = @ActiveStatus WHERE UserID = @UserId";
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@ActiveStatus", activeStatus, DbType.AnsiString);
                    objDb.AddParameter("@UserId", userId);
                    objDb.ExecuteNonQuery(query);
                }
            }
        }

        /// <summary>
        /// Gets the shared custom filter user details.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return user email </returns>
        public ICollection<string> GetSharedCustomFilterUserDetails(long profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.SharePreSelectionProfiles, u => u.UserID, p => p.UserID, (userTable, sharePreSelectionProfilesTable) => new { userTable, sharePreSelectionProfilesTable }).Where(x => x.sharePreSelectionProfilesTable.PreSelectionProfileID == profileId && x.userTable.Status != "D").Select(x => x.userTable.Email).Distinct().ToList();
            }
        }

        /// <summary>
        /// Gets the shared user email department.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return user department details</returns>
        public DataSet GetShareUserEmailDepartment(ICollection<string> departments, int userId, int companyId, int profileId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Select DISTINCT  userid,email, Department From ");
            sqlQuery.Append("(select userid,(Select VerifiedEmail from VW_UserListWithUniStuff Where UserId=appuser.userid) As email");
            sqlQuery.Append(" ,status,appuser.department as Department from appuser where ");
            sqlQuery.Append(" appuser.department IN({0}) ");
            sqlQuery.Append(" and userid<>@UserID and markdeleted <> 'Y' and compid=@CompID");
            sqlQuery.Append(" and userid not in((select userid from appuser where ");
            sqlQuery.Append(" cast(convert(varchar,getdate(),101) as datetime) > ");
            sqlQuery.Append(" cast(convert(varchar,appuser.EndDate,101) as datetime) OR ");
            sqlQuery.Append(" cast(convert(varchar,appuser.StartDate,101) as datetime) > cast(convert(varchar,getdate(),101) as datetime)))) As T Where Email <> '' ");
            sqlQuery.Append(" and status<>'D'  and status<>'S'");
            sqlQuery.Append(" And Userid not in(Select UserId From SharePreselectionProfiles Where Preselectionprofileid=@PreselectionProfileID)");
            if (departments != null && departments.Contains(DepartmentType.NoDepartmentv2))
            {
                sqlQuery.Append(" UNION ALL ");
                sqlQuery.Append("Select DISTINCT  userid,email,(case When Department IS NULL OR Department = '' then  '" + DepartmentType.NoDepartmentv2 + "'  Else Department End) as Department  From ");
                sqlQuery.Append("(select userid,(Select VerifiedEmail from VW_UserListWithUniStuff Where UserId=appuser.userid) As email");
                sqlQuery.Append(" ,status,appuser.department as Department from appuser where ");
                sqlQuery.Append(" (AppUser.Department IS NULL OR AppUser.Department = '') ");
                sqlQuery.Append(" and userid<>@UserID and markdeleted <> 'Y' and compid=@CompID");
                sqlQuery.Append(" and userid not in((select userid from appuser where ");
                sqlQuery.Append(" cast(convert(varchar,getdate(),101) as datetime) > ");
                sqlQuery.Append(" cast(convert(varchar,appuser.EndDate,101) as datetime) OR ");
                sqlQuery.Append(" cast(convert(varchar,appuser.StartDate,101) as datetime) > cast(convert(varchar,getdate(),101) as datetime)))) As T Where Email <> '' ");
                sqlQuery.Append(" and status<>'D'  and status<>'S'");
                sqlQuery.Append(" And Userid not in(Select UserId From SharePreselectionProfiles Where Preselectionprofileid=@PreselectionProfileID)");
            }
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@CompID", companyId);
                objDb.AddParameter("@PreselectionProfileID", profileId);
                var param = objDb.AddParameters("d", (List<string>)departments, DbType.AnsiString);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
        }

        /// <summary>
        /// Gets the company sharing email address.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return email address</returns>
        public DataSet GetCompanySharingEmailAddress(int userId, int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Select Email From ");
            sqlQuery.Append("(select (Select VerifiedEmail from VW_UserListWithUniStuff Where UserId=appuser.userid) As Email,'W' as accessrights,status");
            sqlQuery.Append(" from appuser where compid=@companyId and MarkDeleted <> 'Y' and userid <> @userId and userid ");
            sqlQuery.Append("not in (select userid from appuser where cast(convert(varchar,getdate(),101) as datetime) >  cast(convert(varchar,appuser.EndDate,101) as datetime) ");
            sqlQuery.Append("OR cast(convert(varchar,appuser.StartDate,101) as datetime) > cast(convert(varchar,getdate(),101) as datetime))) As T Where Email <> '' and status <>'D' ");
            sqlQuery.Append("and status <>'S'");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@userId", userId);
                objDb.AddParameter("@companyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the company users.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessRight">The access right.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Get company user details</returns>
        public DataSet GetCompanyUsers(int companyId, string accessRight, int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Select Email,AccessRights From (select (Select VerifiedEmail from VW_UserListWithUniStuff Where UserId=appuser.userid) As Email,'" + accessRight + "' as accessrights,status from appuser where compid=@companyId and MarkDeleted <> 'Y' and userid <> @userId");
            sqlQuery.Append(" and userid not in (select userid from appuser where cast(convert(varchar,getdate(),101) as datetime) >  cast(convert(varchar,appuser.EndDate,101) as datetime) OR cast(convert(varchar,appuser.StartDate,101) as datetime) > cast(convert(varchar,getdate(),101) as datetime))) As T");
            sqlQuery.Append(" Where Email <> ''");
            sqlQuery.Append(" and status <>'D'  and status <>'S'");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@userId", userId);
                objDb.AddParameter("@companyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the company users email.
        /// </summary>
        /// <param name="compId">The comp identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Get company user emails</returns>
        public DataSet GetCompanyUsersEmail(int compId, int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Select userid,email From (Select userid,(Select VerifiedEmail from VW_UserListWithUniStuff Where UserId=appuser.userid) As Email,status from Appuser where compid=@CompID and markdeleted <> 'Y'");
            sqlQuery.Append(" and userid not in((select userid from appuser ");
            sqlQuery.Append(" where  cast(convert(varchar,getdate(),101) as datetime) >  ");
            sqlQuery.Append(" cast(convert(varchar,appuser.EndDate,101) as datetime) OR  ");
            sqlQuery.Append(" cast(convert(varchar,appuser.StartDate,101) as datetime) > ");
            sqlQuery.Append(" cast(convert(varchar,getdate(),101) as datetime))) and userid <> @UserID ) as T");
            sqlQuery.Append(" Where Email <> ''");
            sqlQuery.Append(" and status <>'D'  and status <>'S'");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@CompID", compId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the remove shared user details for department.
        /// </summary>
        /// <param name="departments">The department.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return the shared user details</returns>
        public DataSet GetRemoveSharedUserDetailsForDepartment(ICollection<string> departments, int userId, int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT userid,email FROM (SELECT userid,(SELECT VerifiedEmail FROM VW_UserListWithUniStuff WHERE UserId=appuser.userid) As Email FROM appuser where ");
            sqlQuery.Append(" appuser.department IN({0}) ");
            sqlQuery.Append(" AND appuser.markdeleted <> 'Y' AND compid=@CompanyId ");
            sqlQuery.Append(" AND userid not in((SELECT userid FROM appuser WHERE ");
            sqlQuery.Append(" CAST(convert(varchar,getdate(),101) as datetime) > ");
            sqlQuery.Append(" CAST(convert(varchar,appuser.EndDate,101) as datetime) OR ");
            sqlQuery.Append(" CAST(convert(varchar,appuser.StartDate,101) as datetime) > CAST(convert(varchar,getdate(),101) as datetime))) AND userid <> @UserID ");
            sqlQuery.Append(" AND status <>'D' AND status <>'S' ");
            sqlQuery.Append(") As T WHERE Email <> ''");
            if (departments != null && departments.Contains(DepartmentType.NoDepartmentv2))
            {
                sqlQuery.Append("  UNION ALL ");
                sqlQuery.Append("SELECT userid,email FROM (SELECT userid,(SELECT VerifiedEmail FROM VW_UserListWithUniStuff WHERE UserId=appuser.userid) As Email FROM appuser where ");
                sqlQuery.Append(" (appuser.department IN({0}) OR(AppUser.Department IS NULL OR AppUser.Department = '')) ");
                sqlQuery.Append(" AND appuser.markdeleted <> 'Y' AND compid=@CompanyId ");
                sqlQuery.Append(" AND userid not in((SELECT userid FROM appuser WHERE ");
                sqlQuery.Append(" CAST(convert(varchar,getdate(),101) as datetime) > ");
                sqlQuery.Append(" CAST(convert(varchar,appuser.EndDate,101) as datetime) OR ");
                sqlQuery.Append(" CAST(convert(varchar,appuser.StartDate,101) as datetime) > CAST(convert(varchar,getdate(),101) as datetime))) AND userid <> @UserID ");
                sqlQuery.Append(" AND status <>'D' AND status <>'S' ");
                sqlQuery.Append(") As T WHERE Email <> ''");
            }
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.AddParameter("@CompanyId", companyId);
                var param = objDb.AddParameters("d", (List<string>)departments, DbType.AnsiString);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
        }

        /// <summary>
        /// Gets the user email add.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return user email details</returns>
        public DataSet GetUserEmailAdd(ICollection<int> userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Select userid,email From (select userid,(Select VerifiedEmail from VW_UserListWithUniStuff Where UserId=appuser.userid) As Email from appuser where appuser.userid IN({0}) ) As T Where email <> ''");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("d", (List<int>)userId);
                return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
        }

        /// <summary>
        /// Get shared users method
        /// </summary>
        /// <param name="profileId"></param>
        /// <returns>Return share user</returns>
        public ICollection<AppUserDTO> GetSharedUsers(int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .Join(ctx.SharePreSelectionProfiles, appUser => appUser.UserID, sharePreSelectionProfiles => sharePreSelectionProfiles.UserID, (appUser, sharePreSelectionProfiles) => new { appUser, sharePreSelectionProfiles })
                    .Where(x => x.sharePreSelectionProfiles.PreSelectionProfileID == profileId && x.appUser.MarkDeleted == DeleteStatus.No && x.sharePreSelectionProfiles.IsAccess)
                    .Select(user => new AppUserDTO
                    {
                        FullName = user.appUser.FullName,
                        UserID = user.appUser.UserID,
                        AccessRights = user.sharePreSelectionProfiles.AccessRights
                    }
                    ).OrderBy(x => x.FullName).ToList();
            }
        }

        /// <summary>
        /// Gets the email verification status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns email verification status.
        /// </returns>
        public bool? GetEmailVerificationStatus(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(c => c.UserID == userId).Select(x => x.IsEmailVerified).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the user automatic log on token status.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        public void UpdateUserAutoLogOnTokenStatus(int companyId)
        {
            if (companyId > 0)
            {
                const string query = "UPDATE AppUser SET AllowToCreateAccountViaAPI = 0, AllowToGenerateAutoLoginToken = 0 WHERE CompID = @CompanyId";
                using (var objDb = new DatabaseHelper(ConnectionString))
                {
                    objDb.AddParameter("@CompanyId", companyId);
                    objDb.ExecuteNonQuery(query);
                }
            }
        }

        /// <summary>
        /// Gets the user detail to generate automatic login token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns Application user information
        /// </returns>
        public AppUserDTO GetUserDetailToGenerateAutoLoginToken(int? userId, string emailAddress)
        {
            AppUserDTO user = null;
            if ((userId.HasValue && userId.Value > 0) || !string.IsNullOrWhiteSpace(emailAddress))
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var query = ctx.AppUsers
                        .Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c })
                        .Where(x => x.UserTable.MarkDeleted == DeleteStatus.No && x.CompanyTable.MarkDeleted == DeleteStatus.No);
                    if (userId.HasValue && userId.Value > 0)
                    {
                        query = query.Where(x => x.UserTable.UserID == userId.Value);
                    }
                    if (!string.IsNullOrWhiteSpace(emailAddress))
                    {
                        query = query.Where(x => x.UserTable.Email.Equals(emailAddress));
                    }

                    user = query.Select(x => new AppUserDTO { UserID = x.UserTable.UserID, CompID = x.CompanyTable.CompID, StartDate = x.UserTable.StartDate, EndDate = x.UserTable.EndDate, CompanyContractStart = x.CompanyTable.Contract_Start, CompanyContractEnd = x.CompanyTable.Contract_End, AllowToLoginViaAutoLoginToken = x.CompanyTable.AllowToLoginViaAutoLoginToken, AllowToGenerateAutoLoginToken = x.UserTable.AllowToGenerateAutoLoginToken, Status = x.UserTable.Status, IsAllowApiAccessToDeactivatedUser = x.UserTable.IsAllowApiAccessToDeactivatedUser }).FirstOrDefault();
                }
            }
            return user;
        }

        /// <summary>
        /// Determines whether is user allowed to create new user for automatic login.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        ///   <c>true</c> if user allowed to create new user for automatic login; otherwise, <c>false</c>.
        /// </returns>
        public bool IsUserAllowedToCreateNewUserForAutoLogin(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => x.UserID == userId).Select(x => x.AllowToCreateAccountViaAPI).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the automatic login user email.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns email address of authorized auto login user.
        /// </returns>
        public string GetAutoLoginUserEmail(int userId)
        {
            var today = DateTime.Now.Date;
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c })
                    .Where(x => x.UserTable.UserID == userId && x.CompanyTable.AllowToLoginViaAutoLoginToken && x.UserTable.MarkDeleted == DeleteStatus.No && x.CompanyTable.MarkDeleted == DeleteStatus.No
                                && x.UserTable.Status != UserStatusCode.Blocked
                                && (x.UserTable.StartDate <= today || x.UserTable.StartDate.Equals(null)) && (x.UserTable.EndDate.Equals(null) || x.UserTable.EndDate >= today)
                                && x.CompanyTable.Contract_Start <= today && (x.CompanyTable.Contract_End.Equals(null) || x.CompanyTable.Contract_End >= today))
                    .Select(s => s.UserTable.Email).FirstOrDefault();
            }
        }

        /// <summary>
        /// Determines whether is display knowhow on PHP to the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True, if display knowhow on PHP; otherwise, false.
        /// </returns>
        public bool IsDisplayLibraryCatalogOnPhp(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, u => u.CompID, c => c.CompID, (userTable, companyTable) => new { userTable, companyTable }).Where(x => x.userTable.UserID == userId).Select(x => x.companyTable.IsAllowAccessToLibraryCatalog).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the automatic fill book code setting.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return auto fill book code settings
        /// </returns>
        public AppUserDTO GetAutoFillBookCodeSettings(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, u => u.CompID, c => c.CompID, (userTable, companyTable) => new { userTable, companyTable }).Where(x => x.userTable.UserID == userId).Select(x => new AppUserDTO
                {
                    IsAllowToGenerateAutomaticBookCode = x.companyTable.IsAllowToGenerateAutomaticBookCode,
                    BookCodeStartValue = x.companyTable.BookCodeStartValue,
                    CompID = x.companyTable.CompID
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the sso detail by email address.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns Application user dto
        /// </returns>
        public AppUserDTO GetSsoDetailByEmailAddress(string emailAddress)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c })
                    .Where(x => x.UserTable.Email == emailAddress && x.UserTable.MarkDeleted == DeleteStatus.No && x.CompanyTable.MarkDeleted == DeleteStatus.No)
                    .Select(x => new AppUserDTO { UserID = x.UserTable.UserID, CompanyType = x.CompanyTable.CompanyType, IsIgnoreSSO = x.UserTable.IsIgnoreSSO }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Validates the user.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="isSso">if set to <c>true</c> then sso user.</param>
        /// <param name="useAlternativeUserId">if set to <c>true</c> use alternative user identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet ValidateUser(AppUser user, bool isSso, bool useAlternativeUserId)
        {
            DataSet data = null;
            if (user != null)
            {
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var validateUserPassword = false;
                    var sqlQuery = new StringBuilder();
                    sqlQuery.Append("SELECT AppUser.UserId, AppUser.Email, AppUser.Password, AppUser.Status, AppUser.FullName, AppUser.CompID, AppUser.StartDate, AppUser.EndDate, Company.Contract_Start AS CompanyContractStart, Company.Contract_End AS CompanyContractEnd, AppUser.Department, AppUser.FunctionArea, Company.AllowSelfService, AppUser.IsSsoPasswordGenerated, AppUser.LastLogOnBySso, AppUser.IsIgnoreSSO, Company.SubscriptionType, CustomerSSODetail.SSOStatus AS CompanySSOStatus, AppUser.IsAllowUserLevelPasswordGeneration, AppUser.IsExcludeUserFromDeactivation, CustomerSSODetail.SSOPasswordGeneration, AppUser.LastLogIn, AppUser.CurrentLogIn, AppUser.FirstLogOn, AppUser.SsoAccountValidatedOn ");
                    sqlQuery.Append("FROM AppUser INNER JOIN Company ON AppUser.CompID=Company.CompID ");
                    sqlQuery.Append("LEFT OUTER JOIN CustomerSSODetail ON CustomerSSODetail.CompID=Company.CompID ");
                    sqlQuery.Append("WHERE AppUser.MarkDeleted <> 'Y' AND Company.MarkDeleted <> 'Y' ");
                    if (isSso)
                    {
                        if (useAlternativeUserId && !string.IsNullOrWhiteSpace(user.AlternativeUserID))
                        {
                            sqlQuery.Append("AND (AppUser.AlternativeUserID=@AlternativeUserID");
                            db.AddParameter("@AlternativeUserID", user.AlternativeUserID, DbType.AnsiString);
                            if (!string.IsNullOrWhiteSpace(user.Email))
                            {
                                sqlQuery.Append(" OR AppUser.Email=@Email");
                                db.AddParameter("@Email", user.Email, DbType.AnsiString);
                            }
                            sqlQuery.Append(")");
                        }
                        else
                        {
                            sqlQuery.Append("AND AppUser.Email=@Email");
                            db.AddParameter("@Email", !string.IsNullOrWhiteSpace(user.Email) ? user.Email : Guid.NewGuid().ToString(), DbType.AnsiString);
                        }
                    }
                    else
                    {
                        validateUserPassword = true;
                        sqlQuery.Append("AND AppUser.Email=@Email");
                        db.AddParameter("@Email", user.Email, DbType.AnsiString);
                    }

                    data = db.ExecuteDataSet(sqlQuery.ToString());
                    if (validateUserPassword && data.HasData())
                    {
                        var existingPassword = data.Tables[0].Rows[0].Field<string>("Password");
                        var isValidUserPassword = !string.IsNullOrWhiteSpace(user.Password) && !string.IsNullOrWhiteSpace(existingPassword) && CryptoServiceProvider.VerifyPbkdf2Hash(user.Password, existingPassword);
                        if (!isValidUserPassword)
                        {
                            data = null;
                        }
                    }
                }
            }
            return data;
        }

        /// <summary>
        /// Gets the user by email or alternative user identifier.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="useAlternativeUserId">if set to <c>true</c> use alternative user identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetUserByEmailOrAlternativeUserId(AppUser user, bool useAlternativeUserId)
        {
            if (user != null)
            {
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var sqlQuery = new StringBuilder();
                    sqlQuery.Append("SELECT AppUser.UserId, AppUser.Email, AppUser.CompID, AppUser.InvLogonCount, AppUser.StartDate, AppUser.EndDate, Company.Contract_Start AS CompanyContractStart, Company.Contract_End AS CompanyContractEnd, AppUser.IsIgnoreSSO, Company.SubscriptionType, AppUser.Status, AppUser.IsSsoPasswordGenerated, Company.AllowSelfService, AppUser.BlockedOnDate ");
                    sqlQuery.Append("FROM AppUser INNER JOIN Company ON AppUser.CompID=Company.CompID ");
                    sqlQuery.Append("WHERE AppUser.MarkDeleted <> 'Y' AND Company.MarkDeleted <> 'Y' ");
                    if (useAlternativeUserId)
                    {
                        sqlQuery.Append("AND AppUser.AlternativeUserID=@AlternativeUserID");
                        db.AddParameter("@AlternativeUserID", user.AlternativeUserID, DbType.AnsiString);
                    }
                    else
                    {
                        sqlQuery.Append("AND AppUser.Email=@Email");
                        db.AddParameter("@Email", !string.IsNullOrWhiteSpace(user.Email) ? user.Email : Guid.NewGuid().ToString(), DbType.AnsiString);
                    }
                    return db.ExecuteDataSet(sqlQuery.ToString());
                }
            }
            return null;
        }

        /// <summary>
        /// Blocks the user.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="useAlternativeUserId">if set to <c>true</c> use alternative user identifier.</param>
        public void BlockUser(AppUser user, bool useAlternativeUserId)
        {
            if (user != null)
            {
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var sqlQuery = new StringBuilder();
                    sqlQuery.Append("UPDATE AppUser SET Status=@Status, ActiveStatus=@ActiveStatus, BlockedOnDate=@BlockedOnDate, InvLogonCount=@InvLogonCount ");
                    sqlQuery.Append("WHERE MarkDeleted <> 'Y' ");
                    if (useAlternativeUserId)
                    {
                        sqlQuery.Append("AND AlternativeUserID=@AlternativeUserID");
                        db.AddParameter("@AlternativeUserID", user.AlternativeUserID, DbType.AnsiString);
                    }
                    else
                    {
                        sqlQuery.Append("AND Email=@Email");
                        db.AddParameter("@Email", !string.IsNullOrWhiteSpace(user.Email) ? user.Email : Guid.NewGuid().ToString(), DbType.AnsiString);
                    }
                    db.AddParameter("@Status", UserStatusCode.Blocked, DbType.AnsiString);
                    db.AddParameter("@ActiveStatus", UserActiveStatusCode.NotLoggedIn, DbType.AnsiString);
                    db.AddParameter("@BlockedOnDate", DateTime.Now);
                    db.AddParameter("@InvLogonCount", user.InvLogOnCount ?? 1);
                    db.ExecuteNonQuery(sqlQuery.ToString());
                }
            }
        }

        /// <summary>
        /// Updates the invalid log on count.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="useAlternativeUserId">if set to <c>true</c> use alternative user identifier.</param>
        public void UpdateInvalidLogOnCount(AppUser user, bool useAlternativeUserId)
        {
            if (user != null)
            {
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var sqlQuery = new StringBuilder();
                    sqlQuery.Append("UPDATE AppUser SET InvLogonCount=@InvLogonCount ");
                    sqlQuery.Append("WHERE MarkDeleted <> 'Y' ");
                    if (useAlternativeUserId)
                    {
                        sqlQuery.Append("AND AlternativeUserID=@AlternativeUserID");
                        db.AddParameter("@AlternativeUserID", user.AlternativeUserID, DbType.AnsiString);
                    }
                    else
                    {
                        sqlQuery.Append("AND Email=@Email");
                        db.AddParameter("@Email", !string.IsNullOrWhiteSpace(user.Email) ? user.Email : Guid.NewGuid().ToString(), DbType.AnsiString);
                    }
                    db.AddParameter("@InvLogonCount", user.InvLogOnCount ?? 1);
                    db.ExecuteNonQuery(sqlQuery.ToString());
                }
            }
        }

        /// <summary>
        /// Updates the log on data.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="updateLogOnCount">if set to <c>true</c> update log on count.</param>
        public void UpdateLogOnData(AppUser user, bool updateLogOnCount)
        {
            if (user != null)
            {
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var sqlQuery = new StringBuilder();
                    sqlQuery.Append("UPDATE AppUser SET ActiveStatus=@ActiveStatus, InvLogonCount=0, CurrentLogin=@CurrentLogin, LastLogin=ISNULL(CurrentLogin,@CurrentLogin)");
                    if (updateLogOnCount)
                    {
                        sqlQuery.Append(", LogOnCount = LogOnCount + 1");
                    }
                    if (user.LastLogOnBySso.HasValue)
                    {
                        sqlQuery.Append(", LastLogOnBySso=@LastLogOnBySso");
                        db.AddParameter("@LastLogOnBySso", user.LastLogOnBySso.Value);
                    }
                    sqlQuery.Append(" WHERE UserID=@UserID");

                    db.AddParameter("@ActiveStatus", user.ActiveStatus, DbType.AnsiString);
                    db.AddParameter("@CurrentLogin", DateTime.Now);
                    db.AddParameter("@UserID", user.UserID);
                    db.ExecuteNonQuery(sqlQuery.ToString());
                }
            }
        }

        /// <summary>
        /// Gets the block notification setting.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Company dto
        /// </returns>
        public CompanyDTO GetBlockNotificationSetting(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c })
                    .Where(x => x.UserTable.UserID == userId)
                    .Select(x => new CompanyDTO { SendBlockNotification = x.CompanyTable.SendBlockNotification, IsMailtoAdmins = x.CompanyTable.IsMailtoAdmins }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the users for admin change dossier owner.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns> Returns users for change dossier owner</returns>
        public ICollection<AppUserDTO> GetUsersForAdminChangeDossierOwner(int companyId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var oldDate = DateTime.Now.Subtract(new TimeSpan(1, 0, 0, 0, 0));
                var expiredUsers = ctx.AppUsers.Where(x => x.MarkDeleted == DeleteStatus.No && x.UserID != userId && x.CompID == companyId && x.EndDate != null && x.EndDate <= oldDate).Select(x => x.UserID).ToList();
                return ctx.AppUsers
                    .Where(x => x.MarkDeleted == DeleteStatus.No && x.UserID != userId && x.CompID == companyId && !expiredUsers.Contains(x.UserID))
                    .Select(x => new AppUserDTO()
                    {
                        UserID = x.UserID,
                        FullName = x.FullName
                    }).ToList();
            }
        }

        /// <summary>
        /// Checks the user belong to same company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The userId identifier.</param>
        /// <returns>Returns true if users belong to same company</returns>
        public bool CheckUserBelongToSameCompany(int companyId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Count(x => x.CompID == companyId && x.UserID == userId) > 0;
            }
        }

        /// <summary>
        /// Updates the detail for sso.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="updateAffiliationType">if set to <c>true</c> update affiliation type.</param>
        public void UpdateDetailForSso(AppUser user, bool updateAffiliationType)
        {
            if (user != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var userData = ctx.AppUsers.FirstOrDefault(x => x.UserID == user.UserID);
                    if (userData != null)
                    {
                        if (!string.IsNullOrWhiteSpace(user.FullName))
                        {
                            userData.FullName = user.FullName;
                        }
                        if (!string.IsNullOrWhiteSpace(user.Department))
                        {
                            userData.Department = user.Department;
                        }
                        if (!string.IsNullOrWhiteSpace(user.Telephone))
                        {
                            userData.Telephone = user.Telephone;
                        }
                        if (!string.IsNullOrWhiteSpace(user.SAMLSubject))
                        {
                            userData.SAMLSubject = user.SAMLSubject;
                        }
                        if (!string.IsNullOrWhiteSpace(user.FunctionArea))
                        {
                            userData.FunctionArea = user.FunctionArea;
                        }
                        if (!string.IsNullOrWhiteSpace(user.AlternativeUserID))
                        {
                            userData.AlternativeUserID = user.AlternativeUserID;
                        }
                        if (updateAffiliationType)
                        {
                            userData.AffiliationType = user.AffiliationType;
                        }
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the user detail for automatic log on.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Application user dto
        /// </returns>
        public AppUserDTO GetUserDetailForAutoLogOn(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c }).Where(x => x.UserTable.UserID == userId && x.UserTable.MarkDeleted == DeleteStatus.No && x.CompanyTable.MarkDeleted == DeleteStatus.No).Select(x => new AppUserDTO { Email = x.UserTable.Email, CompID = x.CompanyTable.CompID, SubscriptionType = x.CompanyTable.SubscriptionType }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the change alert users.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return change ownership owners for alert
        /// </returns>
        public DataSet GetChangeOwnershipUsersForAlert(int companyId, int userId)
        {
            var query = new StringBuilder();
            query.Append("SELECT M.userid, M.OwnerName FROM( ");
            query.Append("SELECT appuser.userid, FullName AS OwnerName FROM Appuser WHERE appuser.Markdeleted = 'N' AND appuser.CompID = @CompanyId AND appUser.UserID != @UserId ");
            query.Append(")M WHERE M.UserID NOT IN(SELECT appuser.userid FROM Appuser WHERE appuser.Markdeleted = 'N' AND appuser.CompID = @CompanyId AND appUser.UserID != @UserId AND appUser.EndDate IS NOT NULL AND  DATEADD(day, 1, appUser.EndDate) < GETDATE()) ");
            query.Append("ORDER BY M.OwnerName");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@UserId", userId);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the department data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns user department.
        /// </returns>
        /// <value>
        /// The department data.
        /// </value>
        public ICollection<string> GetDepartment(int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => x.CompID == companyId).OrderBy(x => x.Department).Select(x => x.Department ?? DepartmentType.NoDepartmentv2).Distinct().ToList();

            }
        }

        /// <summary>
        /// Gets the user detail by alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>Return user detail</returns>
        public AppUserDTO GetUserDetailByAlertId(int alertId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Alerts, a => a.UserID, d => d.UserID, (a, d) => new { UserTable = a, AlertTable = d }).Where(x => x.AlertTable.ID == alertId).Select(x => new AppUserDTO
                {
                    FullName = x.UserTable.FullName,
                    Email = x.UserTable.Email,
                    UserID = x.UserTable.UserID
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Adds the multiple session prevention token.
        /// </summary>
        /// <param name="user">The application user.</param>
        public void AddMultipleSessionPreventionToken(AppUser user)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (user.UserID > 0)
                {
                    var userData = ctx.AppUsers.FirstOrDefault(m => m.UserID == user.UserID);
                    if (userData != null)
                    {
                        userData.LogOnSession = user.LogOnSession;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the multiple session prevention token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns multi-session  token value
        /// </returns>
        public string GetMultipleSessionPreventionToken(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => x.UserID == userId && x.MarkDeleted == DeleteStatus.No).Select(x => x.LogOnSession).FirstOrDefault();

            }
        }

        /// <summary>
        /// Gets the user unique identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns user unique identifier.
        /// </returns>
        public string GetUserGuid(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => x.UserID == userId).Select(x => x.UserGUID).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the user unique identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="guid">The unique identifier.</param>
        public void UpdateUserGuid(int userId, string guid)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var user = ctx.AppUsers.Find(userId);
                if (user != null)
                {
                    user.UserGUID = guid;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the user data dynamic.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <returns>
        /// Returns field value of table
        /// </returns>
        public string GetUserDataDynamic(int userId, string tableName, string fieldName)
        {
            var query = new StringBuilder();
            query.Append("SELECT " + tableName + "." + fieldName + " FROM AppUser INNER JOIN Company ON AppUser.CompID=Company.CompID WHERE AppUser.UserID=@UserID");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                return objDb.ExecuteScalar(query.ToString()).ToString();
            }
        }

        /// <summary>
        /// Gets the user with sso.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Application user dto
        /// </returns>
        public AppUserDTO GetUserWithSso(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers
                    .GroupJoin(ctx.CustomerSSODetails, appUser => appUser.CompID, cs => cs.CompID, (au, cs) => new { au, cs })
                    .SelectMany(x => x.cs.DefaultIfEmpty(), (user, cs) => new { user, cs })
                    .Where(x => x.user.au.UserID == userId)
                    .Select(x => new AppUserDTO
                    {
                        Email = x.user.au.Email,
                        CompID = x.user.au.CompID,
                        AlternativeUserID = x.user.au.AlternativeUserID,
                        UseAlternativeUserIdentification = x.cs.UseAlternativeUserIdentification ?? false,
                        IsEmailVerified = x.user.au.IsEmailVerified
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the current company user ids.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns current company user ids.
        /// </returns>
        public ICollection<int> GetCurrentCompanyUserIds(int userId, int companyId)
        {
            DataSet userData;
            var query = new StringBuilder();
            query.Append("SELECT UserID FROM AppUser WHERE Email <> '' AND Status <>'D' AND Status <>'S' AND MarkDeleted <> 'Y' ");
            query.Append("AND CompID = @CompanyId AND UserID NOT IN((SELECT UserID FROM AppUser WHERE CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME) > CAST(CONVERT(VARCHAR,AppUser.EndDate,101) AS DATETIME) ");
            query.Append("OR CAST(CONVERT(VARCHAR,AppUser.StartDate,101) AS DATETIME) > CAST(CONVERT(VARCHAR,GETDATE(),101) AS DATETIME))) ");
            query.Append("AND UserID <> @UserId");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@UserId", userId);
                userData = objDb.ExecuteDataSet(query.ToString());
            }
            var userIds = new List<int>();
            if (userData != null && userData.HasData())
            {
                userIds.AddRange(userData.Tables[0].AsEnumerable().Select(x => x.Field<int>("UserID")).ToList());
            }
            return userIds;
        }

        /// <summary>
        /// Gets the company details.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return user's company details</returns>
        public AppUserDTO GetCompanyDetails(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c }).Where(x => x.UserTable.UserID == userId).Select(x => new AppUserDTO { CompanyName = x.CompanyTable.Name, CompID = x.CompanyTable.CompID }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the affiliation type of user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns of affiliation type
        /// </returns>
        public AppUserDTO GetAffiliationTypeOfUser(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Join(ctx.Companies, a => a.CompID, c => c.CompID, (a, c) => new { UserTable = a, CompanyTable = c }).Where(x => x.UserTable.UserID == userId && x.UserTable.MarkDeleted == DeleteStatus.No).Select(x => new AppUserDTO { AffiliationType = x.UserTable.AffiliationType, UniversityEmployeeType = x.UserTable.UniversityEmployeeType, CompanyType = x.CompanyTable.CompanyType }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Gets the first log on of user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the first log on of user.
        /// </returns>
        public DateTime? GetFirstLogOnOfUser(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => x.UserID == userId && x.MarkDeleted == DeleteStatus.No).Select(x => x.FirstLogOn).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the first log on date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void UpdateFirstLogOnDate(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userDetails = ctx.AppUsers.FirstOrDefault(x => x.UserID == userId && x.FirstLogOn == null);
                if (userDetails != null)
                {
                    userDetails.FirstLogOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the account validation date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void UpdateAccountValidationDate(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var appUser = ctx.AppUsers.FirstOrDefault(c => c.UserID == userId);
                if (appUser != null)
                {
                    appUser.SsoAccountValidatedOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Registers as teacher.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string RegisterAsTeacher(AppUserDTO user)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userDetails = ctx.AppUsers.FirstOrDefault(x => x.UserID == user.UserID);
                if (userDetails != null && string.Equals(userDetails.AffiliationType, UniversityAffiliationType.Employee, StringComparison.OrdinalIgnoreCase))
                {
                    userDetails.FullName = user.FullName;
                    userDetails.Telephone = user.Telephone;
                    userDetails.UniversityEmployeeType = UniversityEmployeeType.Teacher;
                    if (user.UserDisciplineId != null && user.UserDisciplineId > 0)
                    {
                        userDetails.UserDisciplineId = user.UserDisciplineId;
                    }
                    ctx.SaveChanges();
                    return ResponseStatus.Success;
                }

                return ResponseStatus.Failure;
            }
        }

        /// <summary>
        /// Gets the telephone number.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns telephone number.
        /// </returns>
        public string GetTelephoneNumber(int userId)
        {
            var telephoneNumber = string.Empty;
            if (userId > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    telephoneNumber = ctx.AppUsers.Where(x => x.UserID == userId).Select(x => x.Telephone).FirstOrDefault();
                }
            }
            return telephoneNumber;
        }

        /// <summary>
        /// Updates the telephone number.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="telephoneNumber">The telephone number.</param>
        public void UpdateTelephoneNumber(int userId, string telephoneNumber)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var appUser = ctx.AppUsers.FirstOrDefault(c => c.UserID == userId);
                if (appUser != null)
                {
                    appUser.Telephone = telephoneNumber;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the user detail for move.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Application user dto
        /// </returns>
        public AppUserDTO GetUserDetailForMove(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(user => user.UserID == userId && user.MarkDeleted == DeleteStatus.No)
                    .Select(x => new AppUserDTO
                    {
                        UserID = x.UserID,
                        CompID = x.CompID,
                        Email = x.Email,
                        StartDate = x.StartDate,
                        EndDate = x.EndDate,
                        SAMLSubject = x.SAMLSubject
                    }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the user details for alumni company.
        /// </summary>
        /// <param name="user">The user.</param>
        public void UpdateUserDetailsForAlumniCompany(AppUser user)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userDetails = ctx.AppUsers.FirstOrDefault(x => x.UserID == user.UserID);
                if (userDetails != null)
                {
                    userDetails.CompID = user.CompID;
                    userDetails.Email = user.Email;
                    userDetails.IsEmailVerified = user.IsEmailVerified;
                    userDetails.OldEmailAddress = user.OldEmailAddress;
                    userDetails.OldSAMLSubject = user.OldSAMLSubject;
                    userDetails.UniversityCompanyId = user.UniversityCompanyId;
                    userDetails.AccountMovedOn = user.AccountMovedOn;
                    userDetails.UserGUID = user.UserGUID;
                    userDetails.StartDate = user.StartDate;
                    userDetails.EndDate = null;
                    userDetails.AutoLogOnKey = null;
                    userDetails.AlternativeUserID = null;
                    userDetails.SAMLSubject = null;
                    ctx.SaveChanges();
                }
            }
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
            var isTeacher = false;
            if (userId > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var appUser = ctx.AppUsers.FirstOrDefault(c => c.UserID == userId);
                    if (appUser != null && string.Equals(appUser.UniversityEmployeeType, UniversityEmployeeType.Teacher, StringComparison.OrdinalIgnoreCase))
                    {
                        isTeacher = true;
                    }
                }
            }
            return isTeacher;
        }

        /// <summary>
        /// Gets the user first log on date.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the user first log on date.
        /// </returns>
        public DateTime? GetUserFirstLogOnDate(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AppUsers.Where(x => x.UserID == userId).Select(x => x.FirstLogOn).FirstOrDefault();
            }
        }

        /// <summary>
        /// Determines whether to prevent alumni user to create account.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="samlSubject">The saml subject.</param>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns true when prevent account creation; otherwise false
        /// </returns>
        public bool IsPreventAlumniUserToCreateAccount(int companyId, string samlSubject, string email)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.AppUsers.Where(x => x.UniversityCompanyId == companyId);
                query = !string.IsNullOrWhiteSpace(email) ? query.Where(x => x.OldEmailAddress == email || x.OldSAMLSubject == samlSubject) : query.Where(x => x.OldSAMLSubject == samlSubject);
                return query.Count() > 0;
            }
        }

        /// <summary>
        /// Gets the user activity metrics.
        /// </summary>
        /// <param name="perCompany">if set to true, it is per company.</param>
        /// <returns>
        /// Returns user activity metrics
        /// </returns>
        public DataSet GetUserActivityMetrics(bool perCompany)
        {
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var query = new StringBuilder();
                query.Append("SELECT ");
                SetCompanyName(query, perCompany);
                query.Append("COUNT(*) AS TotalUsers, ");
                query.Append("COUNT(CASE WHEN AppUser.CurrentLogIn IS NULL THEN 1 END) AS Nonusers, ");
                query.Append("COUNT(CASE WHEN AppUser.CurrentLogIn IS NOT NULL AND AppUser.CurrentLogIn BETWEEN DATEADD(MONTH, -12, CONVERT(date, GETDATE())) AND DATEADD(MONTH, -6, CONVERT(date, GETDATE())) THEN 1 END) AS NonusersBetweenSixToTwelveMonths, ");
                query.Append("COUNT(CASE WHEN AppUser.CurrentLogIn IS NOT NULL AND AppUser.CurrentLogIn BETWEEN DATEADD(MONTH, -6, CONVERT(date, GETDATE())) AND DATEADD(MONTH, -3, CONVERT(date, GETDATE())) THEN 1 END) AS NonusersBetweenThreeToSixMonths, ");
                query.Append("COUNT(CASE WHEN AppUser.CurrentLogIn IS NOT NULL AND AppUser.CurrentLogIn < DATEADD(MONTH, -12, CONVERT(date, GETDATE())) THEN 1 END) AS NonusersMoreThanTwelveMonths, ");
                query.Append("COUNT(CASE WHEN AppUser.FirstLogOn IS NOT NULL AND AppUser.FirstLogOn BETWEEN ISNULL(AppUser.StartDate, AppUser.CreateDate) AND  DATEADD(MONTH, 3, CONVERT(date, ISNULL(AppUser.StartDate, AppUser.CreateDate))) THEN 1 END) AS FirstThreeMonthsUsage ");
                query.Append("FROM AppUser ");
                query.Append("INNER JOIN Company ON Company.CompID = AppUser.CompID ");
                query.Append("WHERE AppUser.MarkDeleted <> 'Y' AND (AppUser.StartDate IS NULL OR AppUser.StartDate <= GETDATE()) AND (AppUser.EndDate IS NULL OR AppUser.EndDate >= GETDATE()) ");
                query.Append("AND Company.MarkDeleted <> 'Y' AND (Company.IsInternalCompany IS NULL OR Company.IsInternalCompany = 0) AND Company.Contract_Start <= GETDATE() AND (Company.Contract_End IS NULL OR Company.Contract_End >= GETDATE()) ");
                SetGroupByClause(query, perCompany);
                return objDb.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Sets the name of the company.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="perCompany">if set to true, it is per company.</param>
        private static void SetCompanyName(StringBuilder query, bool perCompany)
        {
            if (perCompany)
            {
                query.Append("Company.Name AS CompanyName, ");
            }
        }

        /// <summary>
        /// Sets the group by clause.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="perCompany">if set to true, it is per company.</param>
        private static void SetGroupByClause(StringBuilder query, bool perCompany)
        {
            if (perCompany)
            {
                query.Append("GROUP BY Company.Name ");
            }
        }

        #endregion
    }
}