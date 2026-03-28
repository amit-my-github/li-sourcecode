using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using System;
using System.Globalization;

namespace LI.BusinessLayer.Company.Cleanup
{
    /// <summary>
    ///  CleanupLogger class
    /// </summary>
    public class CleanupLogger : BusinessBase, ICleanupLogger
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The company unit of work
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        #endregion

        #region Constructors and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyLogger"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="companyRepository">The company repository.</param>
        public CleanupLogger(string subSiteCode, ILogger logger, ISubSiteInformation subSiteInformation, ICompanyRepository companyRepository)
        {
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            _companyRepository = companyRepository;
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
        /// Logs for delete user.
        /// </summary>
        /// <param name="usersId">The users identifier.</param>
        /// <param name="deleteType">Type of the delete.</param>
        /// <param name="deleteReason">The delete reason.</param>
        /// <param name="emailAddress">The email address.</param>
        public void LogForDeleteUser(int usersId, string deleteType, string deleteReason,string emailAddress)
        {
            var logData = new ApplicationUsageLog
            {
                EventId = EventType.UserDeleted,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", "Remove User", UsageLoggingControlCharacters.Linefeed, " User EmailId : " + emailAddress),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                UserId = usersId,
                Remarks = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", GetDeleteReason(deleteReason), UsageLoggingControlCharacters.Linefeed, " DeletedType : " + deleteType)
            };
            _logger.LogApplicationUsage(logData);
        }

        /// <summary>
        /// Logs for multiple delete company.
        /// </summary>
        /// <param name="companyId">The users data.</param>
        /// <param name="deleteType">The cleanup deletion type soft/hard.</param>
        /// <param name="deleteReason">The deleted reason</param>
        public void LogForDeleteCompany(int companyId, string deleteType,string deleteReason)
        {

            var logData = new ApplicationUsageLog
            {
                EventId = EventType.CompanyDeleted,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "{0}{1}", "Remove company", UsageLoggingControlCharacters.Linefeed),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                CompanyId = companyId,
                CustomerCompanyName = _companyRepository.GetCompanyNameById(companyId),
                Remarks = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", deleteReason, UsageLoggingControlCharacters.Linefeed, " DeletedType : " + deleteType)
            };
            _logger.LogApplicationUsage(logData);

        }

        /// <summary>
        /// Gets the delete reason.
        /// </summary>
        /// <param name="deleteReasonCode">The deleted reason.</param>
        /// <returns>Return the delete reason</returns>
        private static string GetDeleteReason(string deleteReasonCode)
        {
            switch (deleteReasonCode)
            {
                case CleanupMessageConstants.SoftDeleteUserDeactivated:
                    deleteReasonCode = MessageCleanupConstants.SoftDelUserR1;
                    break;
                case CleanupMessageConstants.SoftDeleteNotLogOnUser:
                    deleteReasonCode = MessageCleanupConstants.SoftDelUserR2;
                    break;
                case CleanupMessageConstants.SoftDeleteSinceYearNotLogOnUser:
                    deleteReasonCode = MessageCleanupConstants.SoftDelUserR3;
                    break;
                case CleanupMessageConstants.SoftDeleteBlockedUser:
                    deleteReasonCode = MessageCleanupConstants.SoftDelUserR4;
                    break;
                case CleanupMessageConstants.SoftDeleteContractExpireUser:
                    deleteReasonCode = MessageCleanupConstants.SoftDelUserR5;
                    break;
                case CleanupMessageConstants.SoftDeleteCompanyDeletedUser:
                    deleteReasonCode = MessageCleanupConstants.SoftDelUserR6;
                    break;
                case CleanupMessageConstants.HardDeleteCompanyUser:
                    deleteReasonCode = MessageCleanupConstants.HardDelCompanyUser;
                    break;
                case CleanupMessageConstants.HardDeleteUser:
                    deleteReasonCode = MessageCleanupConstants.HardDelUser;
                    break;
            }
            return deleteReasonCode;
        }

        #endregion
    }
}
