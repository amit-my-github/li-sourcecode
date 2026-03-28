using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Settings;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using Template = LI.Core.Common.Constants.Template;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Interface for the Library book mismatch provider
    /// </summary>
    public class LibraryBookMismatchDataProvider : BusinessBase, ILibraryBookMismatchDataProvider
    {

        #region Member variables

        /// <summary>
        /// The library book data mismatch finder
        /// </summary>
        private readonly ILibraryBookMismatchFinder _libraryBookDataMismatchFinder;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The library book mismatch excel generator
        /// </summary>
        private readonly ILibraryBookDataMismatchExcelGenerator _libraryBookMismatchExcelGenerator;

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
        /// Initializes a new instance of the <see cref="DigibiebManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="libraryBookDataMismatchFinder">The library book data mismatch finder.</param>
        /// <param name="libraryBookMismatchExcelGenerator">The library book mismatch excel generator.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        /// <param name="batchJobReportUploader">The batch job report uploader.</param>
        /// <param name="batchJobRepository">The batch job repository.</param>
#pragma warning disable S107 // Methods should not have too many parameters
        public LibraryBookMismatchDataProvider(string subSiteCode, ILibraryBookMismatchFinder libraryBookDataMismatchFinder, ILibraryBookDataMismatchExcelGenerator libraryBookMismatchExcelGenerator, IMailManager mailManager, IBatchJobProvider batchJobProvider, IBatchJobManager batchJobManager, IBatchJobReportUploader batchJobReportUploader, IBatchJobRepository batchJobRepository)
#pragma warning restore S107 // Methods should not have too many parameters
        {
            _libraryBookDataMismatchFinder = libraryBookDataMismatchFinder;
            _libraryBookMismatchExcelGenerator = libraryBookMismatchExcelGenerator;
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
            _libraryBookDataMismatchFinder.SubSiteCode = subSiteCode;
            _libraryBookMismatchExcelGenerator.SubSiteCode = subSiteCode;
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
            _libraryBookDataMismatchFinder.UiCultureCode = uiCultureCode;
            _libraryBookMismatchExcelGenerator.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
            _batchJobReportUploader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Find the data.
        /// </summary>
        /// <returns>
        /// Return status
        /// </returns>
        public string Find()
        {
            var status = ResponseStatus.Success;
            if (_batchJobProvider.GetStatus(BatchJobCodes.LibraryBookMismatchDataProviderService))
            {
                var batchJobRunData = new BatchJobRunData
                {
                    StartTime = DateTime.Now,
                    BatchJobCode = BatchJobCodes.LibraryBookMismatchDataProviderService
                };
                ApplicationLogManager.Logger.Info("LibraryBookMismatchService process is started");
                batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
                var mismatchData = _libraryBookDataMismatchFinder.Find();
                if (mismatchData.HasItem())
                {
                    var reportData = GenerateReport(mismatchData);
                    if (reportData != null && reportData.Length > 0)
                    {
                        var fileName = string.Format(CultureInfo.InvariantCulture, "{0}{1}", DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), FileExtension.Excel);
                        var isFileUploaded = UploadReport(reportData, fileName);
                        batchJobRunData.FileName = fileName;
                        batchJobRunData.IsFileUploaded = isFileUploaded;
                        var batchJobDetails = _batchJobRepository.GetRecipients(BatchJobCodes.LibraryBookMismatchDataProviderService);
                        if (batchJobDetails != null && !string.IsNullOrEmpty(batchJobDetails.ToRecipients))
                        {
                            SendReportToAdmin(reportData, batchJobDetails);
                        }
                        else
                        {
                            ApplicationLogManager.Logger.Warn("To recipients value can not be null in DB");
                        }
                    }
                }
                else
                {
                    ApplicationLogManager.Logger.Info("No mismatch data is found to send");
                    status = ResponseStatus.NoMismatchFound;
                }
                ApplicationLogManager.Logger.Info("LibraryBookMismatchService process is completed");
                batchJobRunData.Status = BatchJobExecutionStatus.Success;
                batchJobRunData.EndTime = DateTime.Now;
                _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
            }
            else
            {
                var batchJobRunData = new BatchJobRunData
                {
                    StartTime = DateTime.Now,
                    BatchJobCode = BatchJobCodes.LibraryBookMismatchDataProviderService,
                    Status = BatchJobExecutionStatus.Inactive,
                    EndTime = DateTime.Now
                };
                _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
                status = ResponseStatus.BatchJobNotActive;
            }
            return status;

        }

        /// <summary>
        /// Generates the report.
        /// </summary>
        /// <param name="libraryBookMismatches">The library book mismatches.</param>
        /// <returns>
        /// Returns byte array of book data.
        /// </returns>
        private byte[] GenerateReport(ICollection<LibraryBookDataMismatch> libraryBookMismatches)
        {
            _libraryBookMismatchExcelGenerator.Reset();
            _libraryBookMismatchExcelGenerator.Header.Add("BookTitle", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelHeaderBook, UiCultureCode));
            _libraryBookMismatchExcelGenerator.Header.Add("AccessCode", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelHeaderAccessCode, UiCultureCode));
            _libraryBookMismatchExcelGenerator.Header.Add("Company", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelHeaderCompany, UiCultureCode));
            _libraryBookMismatchExcelGenerator.Header.Add("Status", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelHeaderMessage, UiCultureCode));
            _libraryBookMismatchExcelGenerator.Header.Add("Publisher", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelHeaderPublisher, UiCultureCode));
            _libraryBookMismatchExcelGenerator.Header.Add("Isbn", TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelHeaderIsbn, UiCultureCode));
            _libraryBookMismatchExcelGenerator.LibraryBookMismatchData.AddRange(libraryBookMismatches);
            ApplicationLogManager.Logger.Info("Excel worksheet process is stared");
            var reportData = _libraryBookMismatchExcelGenerator.Generate();
            ApplicationLogManager.Logger.Info("Excel worksheet process is completed");
            return reportData;
        }

        /// <summary>
        /// Sends the report to admin.
        /// </summary>
        /// <param name="report">The report.</param>
        /// <param name="batchJobDetails">The batch job details.</param>
        private void SendReportToAdmin(byte[] report, BatchJob batchJobDetails)
        {
            ApplicationLogManager.Logger.Info("Send an e-mail report to LI admin process is stared");
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.NoReplyFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = batchJobDetails.ToRecipients,
                Cc = batchJobDetails.CcRecipients,
                FromName = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.FromEmailName, SubSiteCode)
            };
            _mailManager.TemplateKey = Template.LibraryBookMismatchReport;
            using (var stream = new MemoryStream(report))
            {
                mailData.MailAttachment.Add(new Attachment(stream, TextResourceManager.GetResource(TextResourceKeys.AdminLibraryBookMismatchExcelName, UiCultureCode) + ".xlsx") { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
                ApplicationLogManager.Logger.Info("An e-mail sent to the LI admin");

            }
            ApplicationLogManager.Logger.Info("Send an e-mail report to LI admin process is completed");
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
                    BatchJobCode = BatchJobCodes.LibraryBookMismatchDataProviderService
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
