using AutoMapper;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.IO;
using LI.Data.Repository.Publisher;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Publisher;
using LI.Model.BusinessModel.Settings;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Publisher contract handler class
    /// </summary>
    public class PublisherContractHandler : BusinessBase, IPublisherContractHandler
    {
        #region Member variables

        /// <summary>
        /// The publisher unit of work
        /// </summary>
        private readonly IPublisherUnitOfWork _publisherUnitOfWork;

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;

        /// <summary>
        /// The batch job provider
        /// </summary>
        private readonly IBatchJobProvider _batchJobProvider;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The publisher contract report generator
        /// </summary>
        private readonly IPublisherContractReportGenerator _publisherContractReportGenerator;

        /// <summary>
        /// The publisher contract management
        /// </summary>
        private readonly IPublisherContractManagement _publisherContractManagement;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The directory wrapper
        /// </summary>
        private readonly IDirectoryWrapper _directoryWrapper;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private readonly IFileWrapper _fileWrapper;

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
        /// Initializes a new instance of the PublisherContractHandler class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publisherUnitOfWork">The publisher unit of work.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="publisherContractReportGenerator">The publisher contract report generator.</param>
        /// <param name="publisherContractManagement">The publisher contract management.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="directoryWrapper">The directory wrapper.</param>
        /// <param name="fileWrapper">The file wrapper.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        /// <param name="batchJobReportUploader">The batch job report uploader.</param>
        public PublisherContractHandler(string subSiteCode, IPublisherUnitOfWork publisherUnitOfWork, IAccessCodeCache accessCodeCache, IBatchJobProvider batchJobProvider, ISubSiteInformation subSiteInformation, IMailManager mailManager, IPublisherContractReportGenerator publisherContractReportGenerator, IPublisherContractManagement publisherContractManagement, ILogger logger, IDirectoryWrapper directoryWrapper, IFileWrapper fileWrapper, IBatchJobManager batchJobManager, IBatchJobReportUploader batchJobReportUploader)
        {
            _publisherUnitOfWork = publisherUnitOfWork;
            _accessCodeCache = accessCodeCache;
            _batchJobProvider = batchJobProvider;
            _subSiteInformation = subSiteInformation;
            _mailManager = mailManager;
            _publisherContractReportGenerator = publisherContractReportGenerator;
            _publisherContractManagement = publisherContractManagement;
            _logger = logger;
            _directoryWrapper = directoryWrapper;
            _fileWrapper = fileWrapper;
            _batchJobReportUploader = batchJobReportUploader;
            _batchJobManager = batchJobManager;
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
            _accessCodeCache.SubSiteCode = subSiteCode;
            _batchJobProvider.SubSiteCode = subSiteCode;
            _mailManager.SubSiteCode = subSiteCode;
            _publisherContractReportGenerator.SubSiteCode = subSiteCode;
            _publisherContractManagement.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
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
            _accessCodeCache.UiCultureCode = uiCultureCode;
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _publisherContractReportGenerator.UiCultureCode = uiCultureCode;
            _publisherContractManagement.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
            _batchJobReportUploader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Initializes the data base connection.
        /// </summary>
        /// <param name="connection">The connection.</param>
        private void InitializeDatabaseConnection(string connection)
        {
            _publisherUnitOfWork.CompanyAccessRepository.ConnectionString = connection;
            _publisherUnitOfWork.PublisherContractRepository.ConnectionString = connection;
            _publisherUnitOfWork.UserAccessRepository.ConnectionString = connection;
            _publisherUnitOfWork.PublicationTitleContractRepository.ConnectionString = connection;
            _publisherUnitOfWork.AppUserRepository.ConnectionString = connection;
            _publisherUnitOfWork.PublicationTitlesRepository.ConnectionString = connection;
        }

        /// <summary>
        /// Applies the publisher contract.
        /// </summary>
        /// <returns>
        /// Return response status.
        /// </returns>
        public string ApplyPublisherContract()
        {
            if (_batchJobProvider.GetStatus(BatchJobCodes.PublisherContractService))
            {
                ApplicationLogManager.Logger.Info("ApplyPublisherContract service process is started");
                var batchJobRunData = new BatchJobRunData { StartTime = DateTime.Now, BatchJobCode = BatchJobCodes.PublisherContractService };
                batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
                InitializeDatabaseConnection(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                var response = ProcessPublisherContract();
                if (response.PublisherContractItems.HasItem())
                {
                    batchJobRunData.FileName = string.Format(CultureInfo.InvariantCulture, "PublisherContractCheckReport_{0}{1}", DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), FileExtension.BinaryExcel);
                    var reportData = _publisherContractReportGenerator.GeneratePublisherContractReport(response.PublisherContractItems, batchJobRunData.FileName);
                    if (reportData != null && reportData.Length > 0)
                    {
                        var batchJobDetails = _publisherUnitOfWork.BatchJobRepository.GetBatchJobDetails(BatchJobCodes.PublisherContractService);
                        if (batchJobDetails != null && !string.IsNullOrWhiteSpace(batchJobDetails.ToRecipients))
                        {
                            var status = SendMail(reportData, batchJobRunData.FileName, batchJobDetails.ToRecipients, batchJobDetails.CcRecipients);
                            ApplicationLogManager.Logger.Info(status ? "ApplyPublisherContract service report email has been sent with file." : "ApplyPublisherContract service report email has been not sent.");
                        }
                        else
                        {
                            ApplicationLogManager.Logger.Warn("E-Mail is not set");
                        }
                    }
                    batchJobRunData.IsFileUploaded = UploadReport(reportData, batchJobRunData.FileName);
                    if (batchJobRunData.IsFileUploaded)
                    {
                        ApplicationLogManager.Logger.Info(FormattableString.Invariant($"Report has been uploaded on OwnCloud successfully. [FileName] {batchJobRunData.FileName}"));
                    }
                    else
                    {
                        ApplicationLogManager.Logger.Warn(FormattableString.Invariant($"Unable to upload report on OwnCloud. [FileName] {batchJobRunData.FileName}"));
                    }
                }
                ApplicationLogManager.Logger.Info("ApplyPublisherContract service process has ended.");
                batchJobRunData.Status = BatchJobExecutionStatus.Success;
                batchJobRunData.EndTime = DateTime.Now;
                _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
                return ResponseStatus.Success;
            }
            _batchJobManager.AddBatchJobExecutionDetails(new BatchJobRunData { StartTime = DateTime.Now, BatchJobCode = BatchJobCodes.PublisherContractService, Status = BatchJobExecutionStatus.Inactive, EndTime = DateTime.Now });
            return ResponseStatus.BatchJobNotActive;
        }

        /// <summary>
        /// Processes the publisher contract.
        /// </summary>
        /// <returns>
        /// Returns Publisher contract response
        /// </returns>
        private PublisherContractResponse ProcessPublisherContract()
        {
            var response = new PublisherContractResponse();
            var affectedCompanyAccessRights = new List<AffectedCompanyAccessRight>();
            var publisherContractsRequest = new List<PublisherContractRequest>();
            var publisherContractDetail = _publisherUnitOfWork.PublisherContractRepository.GetPublisherContractDetail();
            if (publisherContractDetail.HasData())
            {
                foreach (DataRow publisherContract in publisherContractDetail.Tables[0].Rows)
                {
                    var publisherContractRequest = publisherContractsRequest.Find(x => x.CompanyId == publisherContract.Field<int>("CompId") && x.SubSiteId == publisherContract.Field<int>("SiteID"));
                    if (publisherContractRequest == null)
                    {
                        publisherContractRequest = new PublisherContractRequest { CompanyId = publisherContract.Field<int>("CompId"), SubSiteId = publisherContract.Field<int>("SiteID"), SiteName = publisherContract.Field<string>("SiteName"), CompanyName = publisherContract.Field<string>("CompanyName"), SiteCode = publisherContract.Field<string>("SiteCode") };
                        publisherContractRequest.PublishersIds.Add(publisherContract.Field<int>("PublisherID"));
                        publisherContractsRequest.Add(publisherContractRequest);
                    }
                    else
                    {
                        publisherContractRequest.PublishersIds.Add(publisherContract.Field<int>("PublisherID"));
                    }
                }
                foreach (var item in publisherContractsRequest)
                {
                    ApplicationLogManager.Logger.Debug(string.Format(CultureInfo.InvariantCulture, "ApplyPublisherContract service started process for companyId = {0} and subSiteId = {1}.", item.CompanyId, item.SubSiteId));
                    if (item.PublishersIds.HasItem())
                    {
                        var publicationCompanyAccess = ProcessToInsertAccessCodeIntoCompanyAccess(item);
                        affectedCompanyAccessRights.AddRange(publicationCompanyAccess);
                    }
                    ApplicationLogManager.Logger.Debug(string.Format(CultureInfo.InvariantCulture, "ApplyPublisherContract service completed process of the companyId = {0} and subSiteId = {1}.", item.CompanyId, item.SubSiteId));
                }
                SetPublisherContractResponse(response, affectedCompanyAccessRights);
            }
            RemoveContractExpireAccessCodes(response, "Remove access as contract not yet started or expired");
            ExpireAllAccessCode();
            return response;
        }

        /// <summary>
        /// Sets the publisher contract response.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="affectedCompanyAccessRights">The affected company access rights.</param>
        private static void SetPublisherContractResponse(PublisherContractResponse response, ICollection<AffectedCompanyAccessRight> affectedCompanyAccessRights)
        {
            if (affectedCompanyAccessRights.HasItem())
            {
                response.PublisherContractItems.AddRange(affectedCompanyAccessRights.Select(x => new PublisherContractItem
                {
                    CompanyName = x.CompanyName,
                    PublicationTitle = x.PubTitle,
                    AccessCode = x.AccessCode,
                    AccessCodeId = x.AccessCodeId,
                    SiteName = x.SiteName,
                    Remarks = "Access added (All-In subscription)"
                }).ToList());
            }
        }


        /// <summary>
        /// Removes the contract expire access codes.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="remarks">The remarks.</param>
        private void RemoveContractExpireAccessCodes(PublisherContractResponse response, string remarks)
        {
            var affectedAccess = _publisherContractManagement.RemoveContractExpireAccessCodes(null);
            if (affectedAccess.HasData())
            {
                foreach (DataRow access in affectedAccess.Tables[0].Rows)
                {
                    var startDate = access.Field<DateTime?>("StartDate");
                    var endDate = access.Field<DateTime?>("EndDate");
                    response.PublisherContractItems.Add(new PublisherContractItem
                    {
                        CompanyName = access.Field<string>("CompanyName")?.Trim(),
                        PublicationTitle = access.Field<string>("Title")?.Trim(),
                        AccessCode = access.Field<string>("AccessCode")?.Trim(),
                        AccessCodeId = access.Field<int>("AccessCodeID"),
                        SiteName = access.Field<string>("SiteName")?.Trim(),
                        StartDate = startDate.HasValue ? CultureHelper.GetShortDate(UiCultureCode, startDate.Value) : null,
                        EndDate = endDate.HasValue ? CultureHelper.GetShortDate(UiCultureCode, endDate.Value) : null,
                        Remarks = remarks
                    });
                }
            }
        }

        /// <summary>
        /// Expires all access code.
        /// </summary>
        private void ExpireAllAccessCode()
        {
            _accessCodeCache.ExpireAllAccessCodeCaches();
            _accessCodeCache.ExpireAllAccessCodeSolrFilterCaches();
            _accessCodeCache.ExpireAllExcludedAccessCodeCaches();
            _accessCodeCache.ExpireExcludedSourcesSolrFilterCache();
        }

        /// <summary>
        /// Processes to insert access code into company access.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns apply publisher contract collection
        /// </returns>
        private ICollection<AffectedCompanyAccessRight> ProcessToInsertAccessCodeIntoCompanyAccess(PublisherContractRequest request)
        {
            var impressedCompanyAccessRights = new List<AffectedCompanyAccessRight>();
            var saveRequest = Mapper.Map<PublisherContractRequest, SavePublisherContractRequest>(request);
            var changedAccessCodeIds = _publisherContractManagement.ProcessAllInContractType(saveRequest, false);
            if (changedAccessCodeIds.HasItem())
            {
                var publicationCompanyAccess = _publisherUnitOfWork.PublicationTitlesRepository.GetPublicationTitleDetailsByPublisher(request.PublishersIds, changedAccessCodeIds);
                if (publicationCompanyAccess.HasData())
                {
                    SetAffectedCompanyAccessRights(publicationCompanyAccess, request, impressedCompanyAccessRights);
                }
            }
            return impressedCompanyAccessRights;
        }

        /// <summary>
        /// Sets the affected company access rights.
        /// </summary>
        /// <param name="publicationCompanyAccess">The publication company access.</param>
        /// <param name="request">The request.</param>
        /// <param name="impressedCompanyAccessRights">The impressed company access rights.</param>
        private void SetAffectedCompanyAccessRights(DataSet publicationCompanyAccess, PublisherContractRequest request, ICollection<AffectedCompanyAccessRight> impressedCompanyAccessRights)
        {
            foreach (DataRow companyAccess in publicationCompanyAccess.Tables[0].Rows)
            {
                var uniquePublicationTitles = _publisherUnitOfWork.PublicationTitlesRepository.GetUniquePublicationTitlesByPublisher(request.PublishersIds, companyAccess.Field<int>("AccessCodeID"), companyAccess.Field<string>("Displaycode"));
                if (uniquePublicationTitles.HasData())
                {
                    foreach (DataRow drItem in uniquePublicationTitles.Tables[0].Rows)
                    {
                        impressedCompanyAccessRights.Add(new AffectedCompanyAccessRight
                        {
                            CompanyName = request.CompanyName,
                            CompId = request.CompanyId,
                            PublisherName = !string.IsNullOrWhiteSpace(drItem.Field<string>("PubName")) ? drItem.Field<string>("PubName") : string.Empty,
                            PubTitle = !string.IsNullOrWhiteSpace(drItem.Field<string>("Name")) ? drItem.Field<string>("Name") : string.Empty,
                            PublisherId = drItem.Field<int>("PublisherID") > 0 ? drItem.Field<int>("PublisherID") : 0,
                            AccessCode = companyAccess.Field<string>("AccessCode").Trim(),
                            AccessCodeId = companyAccess.Field<int>("AccessCodeID"),
                            SiteId = request.SubSiteId,
                            SiteName = request.SiteName
                        });
                    }
                }
            }
            LogChangeCompanyAccessRights(request, impressedCompanyAccessRights);
        }

        /// <summary>
        /// Logs the change company access rights.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="impressedCompanyAccessRights">The impressed company access rights.</param>
        private void LogChangeCompanyAccessRights(PublisherContractRequest request, ICollection<AffectedCompanyAccessRight> impressedCompanyAccessRights)
        {
            if (impressedCompanyAccessRights.HasItem())
            {
                var adminUserId = _publisherUnitOfWork.AppUserRepository.GetLiAdmin().UserID;
                var adminCompanyName = _subSiteInformation.GetSiteNameByCode(SubSiteCode);
                var getCompanySiteAccessCount = _publisherUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessCount(request.CompanyId);
                foreach (var publisherId in request.PublishersIds)
                {
                    var publishers = impressedCompanyAccessRights.Where(x => x.PublisherId == publisherId && x.CompId == request.CompanyId && x.SiteId == request.SubSiteId).Select(x => x).ToList();
                    if (publishers.HasItem())
                    {
                        var changePublisherName = string.Empty;
                        var changesMade = new StringBuilder();
                        const int batchSize = 30;
                        var batchCount = publishers.Count > batchSize ? publishers.Count / batchSize : 0;
                        do
                        {
                            var publisherChangesMade = publishers.Skip(batchCount * batchSize).Take(batchSize).ToList();
                            foreach (var changes in publisherChangesMade)
                            {
                                var subSiteCode = getCompanySiteAccessCount > 1 ? AuditTrail.SubSiteCode + request.SiteCode + TextSymbol.Linefeed : string.Empty;
                                changesMade.Append(changesMade.Length > 0 ? TextSymbol.Linefeed : AuditTrail.CompanyAccessToSource + TextSymbol.Linefeed + subSiteCode);
                                changePublisherName = !string.IsNullOrWhiteSpace(changes.PublisherName) ? changes.PublisherName : string.Empty;
                                changesMade.Append(AuditTrail.PublisherName + changePublisherName + ", " + AuditTrail.PublicationTitleName + (!string.IsNullOrWhiteSpace(changes.PubTitle) ? changes.PubTitle : string.Empty) + ", " + CompanyLoggingInfo.AccessIndicator + CompanyLoggingInfo.UserAccessOn + ", " + AuditTrail.AccessExcludedIndicator + AuditTrail.AccessExcludedOff + ", " + CompanyLoggingInfo.UserDefaultIndicator + CompanyLoggingInfo.UserDefaultOn);
                            }
                            var logRequestData = new ApplicationUsageLog { EventId = EventType.ChangeCompanyAccessRights, ChangesMade = changesMade.ToString(), AdministratorName = "(" + changePublisherName + ")" + " All-In", AdministratorCompanyName = adminCompanyName, CustomerCompanyName = request.CompanyName, CompanyId = request.CompanyId, SubSiteId = request.SubSiteId, UserId = adminUserId, CustomerCompanyId = request.CompanyId, Timestamp = DateTime.Now };
                            _logger.LogApplicationUsage(logRequestData);
                            batchCount--;
                        } while (batchCount >= 0);
                    }
                }
            }
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="toEmails">To emails.</param>
        /// <param name="ccEmails">The cc emails.</param>
        /// <returns>
        /// Returns email send status.
        /// </returns>
        private bool SendMail(byte[] reportData, string fileName, string toEmails, string ccEmails)
        {
            var mailData = new MailData
            {
                ToEmail = toEmails,
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AdminOperationReportFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                Cc = !string.IsNullOrWhiteSpace(ccEmails) ? ccEmails : null
            };
            SaveReport(fileName, reportData);
            _mailManager.TemplateText = "Hi,<br/><br/>Report generated on: " + CultureHelper.GetShortDateTime(UiCultureCode, DateTime.Now);
            _mailManager.Subject = AdminOperationConfiguration.PublisherContractMailSubject;
            _mailManager.TemplateKey = string.Empty;
            _mailManager.TemplatePlaceholders = null;
            using (var stream = new MemoryStream(reportData))
            {
                mailData.MailAttachment.Add(new Attachment(stream, fileName) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                _mailManager.SetTemplate();
                return _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Saves the report.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="byteArray">The byte array.</param>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        [ExcludeFromCodeCoverage]
        private void SaveReport(string fileName, byte[] byteArray)
        {
            try
            {
                var savePath = ApplicationConfigurationManager.GetKey(ConfigKeys.AdminOperationReportSavePath, SubSiteCode, string.Empty);
                if (!string.IsNullOrWhiteSpace(savePath))
                {
                    if (!savePath.EndsWith(@"\", StringComparison.Ordinal))
                    {
                        savePath += @"\";
                    }
                    if (!_directoryWrapper.Exists(savePath))
                    {
                        _directoryWrapper.CreateDirectory(savePath);
                    }
                    _fileWrapper.WriteAllBytes(savePath + fileName, byteArray);
                }
            }
            catch (Exception ex)
            {
                ApplicationLogManager.Logger.Error("Error while saving the report of ApplyPublisherContract service: ERROR: " + ex);
            }
        }

        /// <summary>
        /// Uploads the report.
        /// </summary>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns the status whether the report has been uploaded or not.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private bool UploadReport(byte[] reportData, string fileName)
        {
            var isFileUploaded = false;
            if (reportData.HasItem())
            {
                try
                {
                    isFileUploaded = _batchJobReportUploader.Upload(new BatchJobReportDetails { ReportData = reportData, FileName = fileName, BatchJobCode = BatchJobCodes.PublisherContractService });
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
