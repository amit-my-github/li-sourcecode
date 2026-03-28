using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using System;
using System.Globalization;
using System.Text;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Remove user log manager class
    /// </summary>
    public class RemoveUserLogger : BusinessBase, IRemoveUserLogger
    {
        #region Memeber variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="RemoveUserLogger"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="logger">The logger.</param>
        public RemoveUserLogger(string subSiteCode, IAppUserRepository appUserRepository, ICompanyRepository companyRepository, ISubSiteInformation subSiteInformation, ILogger logger)
        {
            _appUserRepository = appUserRepository;
            _companyRepository = companyRepository;
            _subSiteInformation = subSiteInformation;
            _logger = logger;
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
        /// Inserts the log.
        /// </summary>
        /// <param name="currentLoggedInUserId">The current logged in user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void Log(int currentLoggedInUserId, int companyId, int userId)
        {
            var loggedInUserDetails = _appUserRepository.GetBasicInformation(currentLoggedInUserId);
            var loggedInUserName = loggedInUserDetails.FullName;
            var loggedInUserCompanyName = _companyRepository.GetCompanyNameById(loggedInUserDetails.CompID);

            var userDetails = _appUserRepository.GetBasicInformation(userId);
            var freeUsersCount = _appUserRepository.GetFreeUserCountByCompany(companyId);
            var paidUsersCount = _appUserRepository.GetUserCountByCompany(companyId);

            var logData = new ApplicationUsageLog
            {
                UserId = currentLoggedInUserId,
                EventId = EventType.UserDeleted,
                ChangesMadeByUserId = currentLoggedInUserId,
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                CustomerCompanyId = companyId,
                CustomerCompanyName = _companyRepository.GetCompanyNameById(companyId),
                AdministratorName = loggedInUserName,
                AdministratorCompanyName = loggedInUserCompanyName,
                ChangesMade = AddUserDetailsForDeleteLog(userDetails, freeUsersCount, paidUsersCount)
            };
            _logger.LogApplicationUsage(logData);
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
        private static string AddUserDetailsForDeleteLog(LI.Data.Entity.AppUser userData, int freeUsersCountForOldCompany, int paidUsersCountForOldCompany)
        {
            var changesMade = new StringBuilder();
            changesMade.Append(UserLoggingInfo.RemoveUser);
            changesMade.Append(UsageLoggingControlCharacters.Linefeed);
            changesMade.Append(UserLoggingInfo.UserId + userData.UserID.ToString(CultureInfo.InvariantCulture) + ", ");
            changesMade.Append(UserLoggingInfo.UserName + userData.FullName + ", ");
            changesMade.Append(UserLoggingInfo.EmailAddress + userData.Email + ", ");
            changesMade.Append(UsageLoggingControlCharacters.Linefeed);
            changesMade.Append(UserLoggingInfo.TotalPaidAccounts + paidUsersCountForOldCompany.ToString(CultureInfo.InvariantCulture));
            changesMade.Append(UsageLoggingControlCharacters.Linefeed);
            changesMade.Append(UserLoggingInfo.TotalFreeAccounts + freeUsersCountForOldCompany.ToString(CultureInfo.InvariantCulture));
            return changesMade.ToString();
        }

        #endregion
    }
}
