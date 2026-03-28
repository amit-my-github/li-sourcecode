using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using AppUser = LI.Data.Entity.AppUser;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Move user logger class
    /// </summary>
    public class MoveUserLogger : BusinessBase, IMoveUserLogger
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The app user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructors and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="MoveUserLogger"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public MoveUserLogger(string subSiteCode, ILogger logger, IAppUserRepository appUserRepository, ICompanyRepository companyRepository, IAppUserRoleRepository appUserRoleRepository, ISubSiteInformation subSiteInformation)
        {
            _logger = logger;
            _appUserRepository = appUserRepository;
            _companyRepository = companyRepository;
            _appUserRoleRepository = appUserRoleRepository;
            _subSiteInformation = subSiteInformation;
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
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sets the log details..
        /// </summary>
        /// <param name="moveUserRequest">The move user request.</param>
        public void Log(MoveUserRequest moveUserRequest)
        {
            if (moveUserRequest != null)
            {
                var freeUsersCount = _appUserRepository.GetFreeUserCountByCompany(moveUserRequest.CompanyId);
                var paidUsersCount = _appUserRepository.GetUserCountByCompany(moveUserRequest.CompanyId);

                var freeUsersCountForOldCompany = _appUserRepository.GetFreeUserCountByCompany(moveUserRequest.PreviousCompanyId);
                var paidUsersCountForOldCompany = _appUserRepository.GetUserCountByCompany(moveUserRequest.PreviousCompanyId);

                var companyName = _companyRepository.GetCompanyNameById(moveUserRequest.CompanyId);
                var oldCompanyName = _companyRepository.GetCompanyNameById(moveUserRequest.PreviousCompanyId);
                var subSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
                var loggedInUserDetails = _appUserRepository.GetBasicInformation(moveUserRequest.CurrentLoggedInUserId);
                var loggedInUserName = loggedInUserDetails.FullName;
                var loggedInUserCompanyName = _companyRepository.GetCompanyNameById(loggedInUserDetails.CompID);
                foreach (var userId in moveUserRequest.UserIds)
                {
                    var userDetails = _appUserRepository.GetBasicInformation(userId);
                    var userRoles = _appUserRoleRepository.GetUserRolesByUserId(userId);
                    var changesMade = AddUserDetailsForCreationLog(userDetails, freeUsersCount, paidUsersCount, userRoles);
                    InsertUserCreationLog(moveUserRequest.CurrentLoggedInUserId, moveUserRequest.CompanyId, subSiteId, companyName, loggedInUserName, loggedInUserCompanyName, changesMade);
                    changesMade = AddUserDetailsForDeleteLog(userDetails, freeUsersCountForOldCompany, paidUsersCountForOldCompany);
                    InsertUserDeleteLog(moveUserRequest.CurrentLoggedInUserId, moveUserRequest.CompanyId, subSiteId, oldCompanyName, loggedInUserName, loggedInUserCompanyName, changesMade);
                }
            }
        }

        /// <summary>
        /// Adds the user details for creation log.
        /// </summary>
        /// <param name="userData">The user data.</param>
        /// <param name="freeUsersCount">The free users count.</param>
        /// <param name="paidUsersCount">The paid users count.</param>
        /// <param name="userRoles">The user roles.</param>
        /// <returns>
        /// Returns change string for user creation log
        /// </returns>
        private static string AddUserDetailsForCreationLog(AppUser userData, int freeUsersCount, int paidUsersCount, IEnumerable<string> userRoles)
        {
            var changesMade = new StringBuilder();
            //Add User
            changesMade.Append(AuditTrail.AddUserUsingMove + UsageLoggingControlCharacters.Linefeed);
            changesMade.Append(!string.IsNullOrWhiteSpace(userData.FullName) ? UserLoggingInfo.UserName + userData.FullName : string.Empty);
            changesMade.Append(!string.IsNullOrWhiteSpace(userData.Email) ? ", " + UserLoggingInfo.EmailAddress + userData.Email : string.Empty);
            changesMade.Append(userData.StartDate.HasValue && userData.StartDate != DateTime.MinValue ? ", " + CompanyLoggingInfo.StartDate + userData.StartDate.Value.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture) : string.Empty);
            changesMade.Append(userData.EndDate.HasValue && userData.EndDate != DateTime.MinValue ? ", " + CompanyLoggingInfo.EndDate + userData.EndDate.Value.ToString(DateFormat.ApplicationDefaultShortDate, CultureInfo.InvariantCulture) : string.Empty);
            changesMade.Append(UsageLoggingControlCharacters.Linefeed);
            ChangeAdminOptions(userData, userRoles, changesMade);
            changesMade = changesMade.Length > 2 ? changesMade.Remove(changesMade.Length - 2, 2) : changesMade;
            //Free Users
            if (userData.IsFree)
            {
                if (changesMade.Length > 0)
                {
                    changesMade.Append(UsageLoggingControlCharacters.Linefeed);
                }
                changesMade.Append(AuditTrail.FreeAccountIndicator + "Free");
            }
            changesMade.Append(UsageLoggingControlCharacters.Linefeed + UserLoggingInfo.TotalPaidAccounts + paidUsersCount.ToString(CultureInfo.InvariantCulture));
            changesMade.Append(UsageLoggingControlCharacters.Linefeed + UserLoggingInfo.TotalFreeAccounts + freeUsersCount.ToString(CultureInfo.InvariantCulture));
            return changesMade.ToString();
        }

        /// <summary>
        /// Adds the user details for delete log.
        /// </summary>
        /// <param name="userData">The user data.</param>
        /// <param name="freeUsersCountForOldCompany">The free users count for old company.</param>
        /// <param name="paidUsersCountForOldCompany">The paid users count for old company.</param>
        /// <returns>
        /// Returns change string for user delete log
        /// </returns>
        private static string AddUserDetailsForDeleteLog(AppUser userData, int freeUsersCountForOldCompany, int paidUsersCountForOldCompany)
        {
            var changesMade = new StringBuilder();
            changesMade.Append(AuditTrail.RemoveUserUsingMove);
            changesMade.Append(UsageLoggingControlCharacters.Linefeed);
            changesMade.Append(UserLoggingInfo.UserName + userData.FullName + ", ");
            changesMade.Append(UserLoggingInfo.EmailAddress + userData.Email + ", ");
            changesMade.Append(UsageLoggingControlCharacters.Linefeed);
            changesMade.Append(UserLoggingInfo.TotalPaidAccounts + paidUsersCountForOldCompany.ToString(CultureInfo.InvariantCulture));
            changesMade.Append(UsageLoggingControlCharacters.Linefeed);
            changesMade.Append(UserLoggingInfo.TotalFreeAccounts + freeUsersCountForOldCompany.ToString(CultureInfo.InvariantCulture));
            return changesMade.ToString();
        }

        /// <summary>
        /// Inserts the user creation log.
        /// </summary>
        /// <param name="currentLoggedInUserId">The current logged in user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="companyName">Name of the company.</param>
        /// <param name="loggedInUserName">Name of the logged in user.</param>
        /// <param name="loggedInUserCompanyName">Name of the logged in user company.</param>
        /// <param name="changesMade">The changes made.</param>
        private void InsertUserCreationLog(int currentLoggedInUserId, int companyId, int subSiteId, string companyName, string loggedInUserName, string loggedInUserCompanyName, string changesMade)
        {
            var logData = new ApplicationUsageLog
            {
                UserId = currentLoggedInUserId,
                EventId = EventType.UserCreated,
                ChangesMade = changesMade,
                Timestamp = DateTime.Now,
                ChangesMadeByUserId = currentLoggedInUserId,
                SubSiteId = subSiteId,
                CustomerCompanyId = companyId,
                CustomerCompanyName = companyName,
                AdministratorName = loggedInUserName,
                AdministratorCompanyName = loggedInUserCompanyName
            };
            _logger.LogApplicationUsage(logData);
        }

        /// <summary>
        /// Inserts the user delete log.
        /// </summary>
        /// <param name="currentLoggedInUserId">The current logged in user identifier.</param>
        /// <param name="previousCompanyId">The previous company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="previousCompanyName">Name of the previous company.</param>
        /// <param name="loggedInUserName">Name of the logged in user.</param>
        /// <param name="loggedInUserCompanyName">Name of the logged in user company.</param>
        /// <param name="changesMade">The changes made.</param>
        private void InsertUserDeleteLog(int currentLoggedInUserId, int previousCompanyId, int subSiteId, string previousCompanyName, string loggedInUserName, string loggedInUserCompanyName, string changesMade)
        {
            var logData = new ApplicationUsageLog
            {
                UserId = currentLoggedInUserId,
                EventId = EventType.UserDeleted,
                ChangesMade = changesMade,
                Timestamp = DateTime.Now,
                ChangesMadeByUserId = currentLoggedInUserId,
                SubSiteId = subSiteId,
                CustomerCompanyId = previousCompanyId,
                CustomerCompanyName = previousCompanyName,
                AdministratorName = loggedInUserName,
                AdministratorCompanyName = loggedInUserCompanyName
            };
            _logger.LogApplicationUsage(logData);
        }

        /// <summary>
        /// Changes the admin options.
        /// </summary>
        /// <param name="userData">The user data.</param>
        /// <param name="userRoles">The user roles.</param>
        /// <param name="changesMade">The changes made.</param>
        private static void ChangeAdminOptions(AppUser userData, IEnumerable<string> userRoles, StringBuilder changesMade)
        {
            changesMade.Append(AuditTrail.CompanyAdministratorOptions);
            var includeInMailings = userData.IncludeInMailings ?? false;
            if (!userData.IsFree && !includeInMailings)
            {
                changesMade.Append("None" + ", ");
            }
            else if (includeInMailings)
            {
                changesMade.Append("mailings" + ", ");
            }

            if (userRoles != null)
            {
                foreach (var userRole in userRoles)
                {
                    changesMade.Append(userRole + ", ");
                }
            }
        }


        #endregion
    }
}
