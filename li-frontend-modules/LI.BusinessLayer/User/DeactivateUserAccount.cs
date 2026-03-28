using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Settings;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Deactivate user account class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IDeactivateUserAccount" />
    public class DeactivateUserAccount : BusinessBase, IDeactivateUserAccount
    {
        #region Member variables

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The batch job provider
        /// </summary>
        private readonly IBatchJobProvider _batchJobProvider;

        /// <summary>
        /// The batch job manager
        /// </summary>
        private readonly IBatchJobManager _batchJobManager;

        /// <summary>
        /// The batch job report uploader
        /// </summary>
        private readonly IBatchJobReportUploader _batchJobReportUploader;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DeactivateUserAccount" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        /// <param name="batchJobReportUploader">The batch job report uploader.</param>
        public DeactivateUserAccount(string subSiteCode, IAppUserRepository appUserRepository, ISubSiteInformation subSiteInformation, ILogger logger, IBatchJobProvider batchJobProvider, IBatchJobManager batchJobManager, IBatchJobReportUploader batchJobReportUploader)
        {
            _appUserRepository = appUserRepository;
            _subSiteInformation = subSiteInformation;
            _logger = logger;
            _batchJobProvider = batchJobProvider;
            _batchJobManager = batchJobManager;
            _batchJobReportUploader = batchJobReportUploader;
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
            _batchJobProvider.SubSiteCode = subSiteCode;
            _batchJobManager.SubSiteCode = subSiteCode;
            _batchJobReportUploader.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
            _batchJobReportUploader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the deactivated user response.
        /// </summary>
        /// <returns>
        /// Returns Deactivated user response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Model.BusinessModel.User.DeactivatedUserResponse.set_Message(System.String)")]
        public DeactivatedUserResponse GetDeactivatedUserResponse()
        {
            var deactivatedUserAccount = new DeactivatedUserResponse();
            if (_batchJobProvider.GetStatus(BatchJobCodes.DeactivateSsoUserService))
            {
                var batchJobRunData = new BatchJobRunData
                {
                    StartTime = DateTime.Now,
                    BatchJobCode = BatchJobCodes.DeactivateSsoUserService
                };
                batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
                var deactivatedUserAccounts = Deactivate();
                if (deactivatedUserAccounts != null && deactivatedUserAccounts.Count > 0)
                {
                    deactivatedUserAccount.DeactivatedUsers.AddRange(deactivatedUserAccounts);
                    var reportData = GenerateReport(deactivatedUserAccounts);
                    var fileName = string.Format(CultureInfo.InvariantCulture, "{0}{1}", DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), FileExtension.Txt);
                    var isFileUploaded = UploadReport(reportData, fileName);
                    batchJobRunData.FileName = fileName;
                    batchJobRunData.IsFileUploaded = isFileUploaded;
                }
                else
                {
                    deactivatedUserAccount.Message = ResponseStatus.UserNotFound;
                }
                batchJobRunData.Status = BatchJobExecutionStatus.Success;
                batchJobRunData.EndTime = DateTime.Now;
                _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
            }
            else
            {
                var batchJobRunData = new BatchJobRunData
                {
                    StartTime = DateTime.Now,
                    BatchJobCode = BatchJobCodes.DeactivateSsoUserService,
                    Status = BatchJobExecutionStatus.Inactive,
                    EndTime = DateTime.Now
                };
                deactivatedUserAccount.Message = ResponseStatus.BatchJobNotActive;
                _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
            }
            return deactivatedUserAccount;
        }

        /// <summary>
        /// Deactivates users.
        /// </summary>
        /// <returns>
        /// Returns deactivated user accounts.
        /// </returns>
        private ICollection<DeactivatedUser> Deactivate()
        {
             var deactivatedUsers = new List<DeactivatedUser>();
            _appUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var users = _appUserRepository.GetUsersForDeactivated(DateTime.Now.AddDays(-90), DateTime.Now.AddDays(-180));
            var deactivateUsers = new List<DeactivateUser>();
            if (users.HasData())
            {
                deactivateUsers.AddRange(users.Tables[0].Rows.Cast<DataRow>().Select(data => new DeactivateUser
                {
                    UserId = data.Field<int>("UserId"),
                    CompanyName = data.Field<string>("CompanyName"),
                    Email = !string.IsNullOrWhiteSpace(data.Field<string>("VerifiedEmail")) ? data.Field<string>("VerifiedEmail") : data.Field<string>("AlternativeUserId")
                }));
                deactivatedUsers.AddRange(DeactivateUserAccounts(deactivateUsers));
            }
            return deactivatedUsers;
        }

        /// <summary>
        /// Deactivates the user accounts.
        /// </summary>
        /// <param name="deactivatedUsers">The deactivated users.</param>
        /// <returns>
        /// Returns deactivated user accounts.
        /// </returns>
        private ICollection<DeactivatedUser> DeactivateUserAccounts(ICollection<DeactivateUser> deactivatedUsers)
        {
            var deactivateUsers = new Collection<DeactivatedUser>();
            var userIds = deactivatedUsers.Select(deactivatedUser => deactivatedUser.UserId).ToList();
            if (_appUserRepository.UpdateUserStatusForDeactivation(userIds))
            {
                foreach (var deactivatedUser in deactivatedUsers)
                {
                    SecurityLog(deactivatedUser.UserId);
                    deactivateUsers.Add(new DeactivatedUser
                    {
                        CompanyName = deactivatedUser.CompanyName,
                        Email = deactivatedUser.Email
                    });
                }
            }
            return deactivateUsers;
        }

        /// <summary>
        /// Security log.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        private void SecurityLog(int userId)
        {
            var log = new SecurityLog
            {
                EventId = EventType.DeactivateAccount,
                UserId = userId,
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID
            };
            _logger.LogSecurity(log);
        }

        /// <summary>
        /// Generates the report.
        /// </summary>
        /// <param name="deactivatedUsers">The deactivated users.</param>
        /// <returns>
        /// Returns the report data.
        /// </returns>
        private byte[] GenerateReport(ICollection<DeactivatedUser> deactivatedUsers)
        {
            byte[] reportData = null;
            using (var memoryStream = new MemoryStream())
            {
                var writer = new StreamWriter(memoryStream);
                if (deactivatedUsers.HasItem())
                {
                    writer.Write(TextResourceManager.GetResource(TextResourceKeys.DeactivatedUsersCountText, UiCultureCode) + deactivatedUsers.Count.ToString(CultureInfo.InvariantCulture));
                    foreach (var deactivatedUser in deactivatedUsers)
                    {
                        writer.Write(Environment.NewLine);
                        writer.Write(string.Format(CultureInfo.InvariantCulture, "{0}: {1}, ", TextResourceManager.GetResource(TextResourceKeys.Company, UiCultureCode), deactivatedUser.CompanyName));
                        writer.Write(string.Format(CultureInfo.InvariantCulture, "{0}: {1}", TextResourceManager.GetResource(TextResourceKeys.Email, UiCultureCode), deactivatedUser.Email));
                    }
                    writer.Flush();
                    reportData = memoryStream.ToArray();
                }
            }
            return reportData;
        }

        /// <summary>
        /// Uploads the report.
        /// </summary>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns the status whether the report has been uploaded or not.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private bool UploadReport(byte[] reportData, string fileName)
        {
            var isFileUploaded = false;
            if (reportData.HasItem())
            {
                var batchReportDetails = new BatchJobReportDetails
                {
                    ReportData = reportData,
                    FileName = fileName,
                    BatchJobCode = BatchJobCodes.DeactivateSsoUserService
                };
                try
                {
                    isFileUploaded = _batchJobReportUploader.Upload(batchReportDetails);
                }
                catch (Exception ex)
                {
                    ApplicationLogManager.Logger.Error(ex);
                }
            }
            return isFileUploaded;
        }

        #endregion
    }
}
