using LI.BusinessLayer.Company.Cleanup;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Settings;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Settings;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company cleanup class
    /// </summary>
    public class CleanupCompanies : BusinessBase, ICleanupCompanies
    {
        #region Member variables

        /// <summary>
        /// The company cleanup
        /// </summary>
        private readonly ICompanyCleanup _companyCleanup;

        /// <summary>
        /// The user cleanup
        /// </summary>
        private readonly IUserCleanup _userCleanup;

        /// <summary>
        /// The company notification mail
        /// </summary>
        private readonly ICleanupNotification _companyNotificationMail;

        /// <summary>
        /// The ownership changer
        /// </summary>
        private readonly IOwnershipChanger _ownershipChanger;

        /// <summary>
        /// The cleanup provider
        /// </summary>
        private readonly ICleanupProvider _cleanupProvider;

        /// <summary>
        /// The email status report provider
        /// </summary>
        private readonly ICompanyStatusReportProvider _companyStatusReportProvider;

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

        /// <summary>
        /// The batch job repository
        /// </summary>
        private readonly IBatchJobRepository _batchJobRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CleanupCompanies" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyCleanup">The company cleanup.</param>
        /// <param name="userCleanup">The user cleanup.</param>
        /// <param name="companyNotificationMail">The company notification mail.</param>
        /// <param name="ownershipChanger">The ownership changer.</param>
        /// <param name="cleanupProvider">The cleanup provider.</param>
        /// <param name="userStatusReportProvider">The user status report provider.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        /// <param name="batchJobReportUploader">The batch job report uploader.</param>
        /// <param name="batchJobRepository">The batch job repository.</param>
        public CleanupCompanies(string subSiteCode, ICompanyCleanup companyCleanup, IUserCleanup userCleanup, ICleanupNotification companyNotificationMail, IOwnershipChanger ownershipChanger, ICleanupProvider cleanupProvider, ICompanyStatusReportProvider userStatusReportProvider, IBatchJobProvider batchJobProvider, IBatchJobManager batchJobManager, IBatchJobReportUploader batchJobReportUploader, IBatchJobRepository batchJobRepository)
        {
            _companyCleanup = companyCleanup;
            _userCleanup = userCleanup;
            _companyNotificationMail = companyNotificationMail;
            _ownershipChanger = ownershipChanger;
            _cleanupProvider = cleanupProvider;
            _companyStatusReportProvider = userStatusReportProvider;
            _batchJobProvider = batchJobProvider;
            _batchJobManager = batchJobManager;
            _batchJobReportUploader = batchJobReportUploader;
            _batchJobRepository = batchJobRepository;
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
            _companyStatusReportProvider.SubSiteCode = subSiteCode;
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
            _companyStatusReportProvider.UiCultureCode = uiCultureCode;
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
            _batchJobReportUploader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Cleanups the company.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        public string CleanupCompany(string mode)
        {
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.GDPRDataCleanupService
            };
            batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
            if (_batchJobProvider.GetStatus(BatchJobCodes.GDPRDataCleanupService))
            {
                var status = ResponseStatus.Success;
                if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase) || string.Equals(mode, CleanupMode.Report, StringComparison.OrdinalIgnoreCase))
                {
                    ApplicationLogManager.Logger.Info("Companies cleanup service is started with mode: " + mode + " " + CleanupConstants.Mode);
                    var softDeleteCompanyDetails = _companyCleanup.SoftDelete(mode);
                    var softDeleteUserIds = _userCleanup.SoftDelete(mode);
                    var softDeleteCompanyUserIds = _companyCleanup.GetSoftDeleteUserData(softDeleteUserIds, softDeleteCompanyDetails);
                    ICollection<CompanyCleanupDetail> dossiers = null, alerts = null, customFilters = null, dossierNotes = null;
                    if (softDeleteCompanyUserIds.Any())
                    {
                        var users = softDeleteCompanyUserIds.Select(x => x.Id).ToList();
                        ApplicationLogManager.Logger.Info("Dossier ownership processing is started");
                        dossiers = _ownershipChanger.ChangeOwnerOfDossier(users, mode);
                        ApplicationLogManager.Logger.Info("Dossier ownership is completed");

                        var sharedUsers = dossiers != null ? users.Except(dossiers.Select(x => x.OldOwnerId)).ToList() : users;
                        ApplicationLogManager.Logger.Info("Shared user's dossier note ownership change process has been started");
                        dossierNotes = _ownershipChanger.AssignSharedUserDossierNotesToDossierOwner(sharedUsers, mode);
                        ApplicationLogManager.Logger.Info("Shared user's dossier note ownership change process has completed");

                        ApplicationLogManager.Logger.Info("Alert ownership processing is started");
                        alerts = _ownershipChanger.ChangeOwnerOfAlert(users, mode);
                        ApplicationLogManager.Logger.Info("Alert ownership processing is completed");

                        ApplicationLogManager.Logger.Info("Custom filter ownership is started");
                        customFilters = _ownershipChanger.ChangeOwnerOfCustomFilter(users, mode);
                        ApplicationLogManager.Logger.Info("Custom filter ownership is completed");
                    }
                    var hardDeleteCompanyUser = _companyCleanup.HardDelete(mode);
                    var hardDeleteUsers = _userCleanup.HardDelete(mode);
                    var usersData = _cleanupProvider.GetUserInformation(softDeleteUserIds, softDeleteCompanyDetails, hardDeleteCompanyUser, hardDeleteUsers);
                    var companies = _cleanupProvider.GetCompanyInformation(softDeleteCompanyDetails, hardDeleteCompanyUser);
                    var cleanupNotifications = new CleanupEmailNotification { Dossiers = dossiers, Alerts = alerts, CustomFilters = customFilters, Users = usersData, Company = companies };
                    if (dossierNotes != null)
                    {
                        cleanupNotifications.DossierNotes.AddRange(dossierNotes);
                    }

                    ApplicationLogManager.Logger.Info("Sending notification processing is started");
                    if (!(cleanupNotifications.Alerts == null && cleanupNotifications.Dossiers == null && cleanupNotifications.CustomFilters == null && cleanupNotifications.Users?.Count == 0 && cleanupNotifications.Company?.Count == 0 && cleanupNotifications.DossierNotes.Count == 0))
                    {
                        var report = GenerateReport(cleanupNotifications);
                        if (report != null && report.Length > 0)
                        {
                            const string attachFileNamePrefix = EmailNotification.AttachedFileName + "_";
                            var fileName = attachFileNamePrefix + "_" + mode + CleanupConstants.Mode + "_" + DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture) + ".xlsx";
                            var batchJobDetails = _batchJobRepository.GetRecipients(BatchJobCodes.GDPRDataCleanupService);
                            if (batchJobDetails != null && !string.IsNullOrEmpty(batchJobDetails.ToRecipients))
                            {
                                if (!_companyNotificationMail.SendCompanyCleanupNotification(report, mode, fileName, batchJobDetails))
                                {
                                    status = ResponseStatus.FailedToSendEmail;
                                    ApplicationLogManager.Logger.Warn("Mail could not be send.");
                                }
                            }
                            else
                            {
                                status = ResponseStatus.FailedToSendEmail;
                                ApplicationLogManager.Logger.Warn("TO email address is not available in database.");
                            }
                            var isFileUploaded = UploadReport(report, fileName);
                            if (isFileUploaded)
                            {
                                ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Report has been uploaded on OwnCloud successfully. [FileName] {0}", fileName));
                            }
                            else
                            {
                                ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "Unable to upload report on OwnCloud. [FileName] {0}", fileName));
                            }
                            batchJobRunData.FileName = fileName;
                            batchJobRunData.IsFileUploaded = isFileUploaded;
                        }
                    }
                    else
                    {
                        status = ResponseStatus.NotFound;
                    }
                    ApplicationLogManager.Logger.Info("Sending notification processing is completed");
                    ApplicationLogManager.Logger.Info("Companies cleanup service is completed");
                }
                else
                {
                    ApplicationLogManager.Logger.Warn("Invalid mode.");
                    status = ResponseStatus.Failure;
                }
                batchJobRunData.Status = string.Equals(status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase) || string.Equals(status, ResponseStatus.NotFound, StringComparison.OrdinalIgnoreCase) ? BatchJobExecutionStatus.Success : BatchJobExecutionStatus.Failed;
                UpdateBatchJobExecutionDetails(batchJobRunData);
                return !string.IsNullOrWhiteSpace(status) ? status : ResponseStatus.Success;
            }

            ApplicationLogManager.Logger.Info("Companies cleanup service is not active.");
            batchJobRunData.Status = BatchJobExecutionStatus.Inactive;
            UpdateBatchJobExecutionDetails(batchJobRunData);
            return ResponseStatus.BatchJobNotActive;
        }

        /// <summary>
        /// Generates the report.
        /// </summary>
        /// <param name="emailNotification">The email notification.</param>
        /// <returns>
        /// Returns report
        /// </returns>
        private byte[] GenerateReport(CleanupEmailNotification emailNotification)
        {
            return _companyStatusReportProvider.CleanUpReportFile(emailNotification);
        }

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
                    BatchJobCode = BatchJobCodes.GDPRDataCleanupService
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

        /// <summary>
        /// Updates the batch job execution details.
        /// </summary>
        /// <param name="batchJobRunData">The batch job run data.</param>
        private void UpdateBatchJobExecutionDetails(BatchJobRunData batchJobRunData)
        {
            batchJobRunData.EndTime = DateTime.Now;
            _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
        }

        #endregion
    }
}
