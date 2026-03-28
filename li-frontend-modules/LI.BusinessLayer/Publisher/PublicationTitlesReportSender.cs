using CsvHelper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Document;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.Settings;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Publication Titles Report Sender class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IPublicationTitlesReportSender" />
    public class PublicationTitlesReportSender : BusinessBase, IPublicationTitlesReportSender
    {
        #region Member variables

        /// <summary>
        /// The publication title repository
        /// </summary>
        private readonly IPublicationTitlesRepository _publicationTitlesRepository;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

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
        /// Initializes a new instance of the <see cref="PublicationTitlesReportSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        /// <param name="batchJobReportUploader">The batch job report uploader.</param>
        /// <param name="batchJobRepository">The batch job repository.</param>
        public PublicationTitlesReportSender(string subSiteCode, IPublicationTitlesRepository publicationTitlesRepository, IMailManager mailManager, IBatchJobProvider batchJobProvider, IBatchJobManager batchJobManager, IBatchJobReportUploader batchJobReportUploader, IBatchJobRepository batchJobRepository)
        {
            _publicationTitlesRepository = publicationTitlesRepository;
            _mailManager = mailManager;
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
            _mailManager.SubSiteCode = subSiteCode;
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
            _mailManager.UiCultureCode = uiCultureCode;
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
            _batchJobReportUploader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends report to publisher 
        /// </summary>
        /// <returns>
        /// Returns response status.
        /// </returns>
        public string Send()
        {
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.SduPublicationTitlesInformationReportService
            };
            batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
            if (_batchJobProvider.GetStatus(BatchJobCodes.SduPublicationTitlesInformationReportService))
            {
                ApplicationLogManager.Logger.Info("SDU publication titles information report service has been started");
                _publicationTitlesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var publisherIds = new List<int>();
                var sduPublisherIds = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SduPublisherIds, SubSiteCode);
                if (!string.IsNullOrWhiteSpace(sduPublisherIds))
                {
                    publisherIds = sduPublisherIds.Split(',').Select(int.Parse).ToList();
                }

                if (publisherIds.Count == 0)
                {
                    batchJobRunData.Status = BatchJobExecutionStatus.Failed;
                    UpdateBatchJobExecutionDetails(batchJobRunData);
                    return ResponseStatus.PublisherRequired;
                }

                var publicationTitlesData = _publicationTitlesRepository.GetPublicationTitlesDetails(publisherIds);
                if (!publicationTitlesData.HasData())
                {
                    ApplicationLogManager.Logger.Info("No data to send email.");
                    batchJobRunData.Status = BatchJobExecutionStatus.Success;
                    UpdateBatchJobExecutionDetails(batchJobRunData);
                    return ResponseStatus.NoDataFound;
                }

                var monthlyReport = GenerateMonthlyReport(publicationTitlesData);
                if (monthlyReport != null && monthlyReport.Length > 0)
                {
                    var fileName = string.Format(CultureInfo.InvariantCulture, "{0}_{1}{2}", TextResourceManager.GetResource(TextResourceKeys.SduPublicationTitlesInformationReportName, UiCultureCode), DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), ContentTypeHelper.GetExtension(ContentType.Csv));
                    var isFileUploaded = UploadReport(monthlyReport, fileName);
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
                    var batchJobDetails = _batchJobRepository.GetRecipients(BatchJobCodes.SduPublicationTitlesInformationReportService);
                    if (batchJobDetails != null && !string.IsNullOrEmpty(batchJobDetails.ToRecipients))
                    {
                        var isMailSent = SendReportToPublisher(monthlyReport, fileName, batchJobDetails);
                        if (!isMailSent)
                        {
                            ApplicationLogManager.Logger.Warn("Mail could not be send.");
                            batchJobRunData.Status = BatchJobExecutionStatus.Failed;
                            UpdateBatchJobExecutionDetails(batchJobRunData);
                            return ResponseStatus.FailedToSendEmail;
                        }
                    }
                    else
                    {
                        ApplicationLogManager.Logger.Warn("To recipients value can not be null in DB");
                    }
                }
                batchJobRunData.Status = BatchJobExecutionStatus.Success;
                UpdateBatchJobExecutionDetails(batchJobRunData);
                ApplicationLogManager.Logger.Info("SDU publication titles information report service has been completed");
                return ResponseStatus.Success;
            }
            ApplicationLogManager.Logger.Info("SDU publication titles information report service is not active.");
            batchJobRunData.Status = BatchJobExecutionStatus.Inactive;
            UpdateBatchJobExecutionDetails(batchJobRunData);
            return ResponseStatus.BatchJobNotActive;
        }

        /// <summary>
        /// Generates monthly report
        /// </summary>
        /// <param name="publicationTitlesData"></param>
        /// <returns>
        /// Returns monthly report
        /// </returns>
        private byte[] GenerateMonthlyReport(DataSet publicationTitlesData)
        {
            byte[] reportData = null;
            if (publicationTitlesData.HasData())
            {
                using (var memoryStream = new MemoryStream())
                {
                    var writer = new StreamWriter(memoryStream);
                    var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                    csv.WriteField(TextResourceManager.GetResource(TextResourceKeys.Name, UiCultureCode));
                    csv.WriteField(TextResourceManager.GetResource(TextResourceKeys.AccessCode, UiCultureCode));
                    csv.WriteField(TextResourceManager.GetResource(TextResourceKeys.PublisherCode, UiCultureCode));
                    csv.WriteField(TextResourceManager.GetResource(TextResourceKeys.Type, UiCultureCode));
                    csv.NextRecord();
                    foreach (DataRow record in publicationTitlesData.Tables[0].Rows)
                    {
                        csv.WriteField(record.Field<string>("Name"));
                        csv.WriteField(record.Field<string>("AccessCode"));
                        csv.WriteField(record.Field<string>("PublisherCode"));
                        csv.WriteField(record.Field<string>("Type"));
                        csv.NextRecord();
                    }
                    writer.Flush();
                    reportData = memoryStream.ToArray();
                }
            }

            return reportData;
        }

        /// <summary>
        /// Sends report to publisher.
        /// </summary>
        /// <param name="monthlyReport">The monthly report.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="batchJobDetails">The batch job details.</param>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        private bool SendReportToPublisher(byte[] monthlyReport, string fileName, BatchJob batchJobDetails)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = batchJobDetails.ToRecipients,
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            if (!string.IsNullOrWhiteSpace(batchJobDetails.CcRecipients))
            {
                mailData.Cc = batchJobDetails.CcRecipients;
            }
            _mailManager.UiCultureCode = UiCultureCode;
            _mailManager.TemplateKey = Template.SduPublicationTitlesInformationReport;
            using (var stream = new MemoryStream(monthlyReport))
            {
                mailData.MailAttachment.Add(new Attachment(stream, fileName) { ContentType = new System.Net.Mime.ContentType(ContentType.Csv) });
                _mailManager.SetTemplate();
                return _mailManager.SendMail(mailData);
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
                var batchReportDetails = new BatchJobReportDetails
                {
                    ReportData = reportData,
                    FileName = fileName,
                    BatchJobCode = BatchJobCodes.SduPublicationTitlesInformationReportService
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
