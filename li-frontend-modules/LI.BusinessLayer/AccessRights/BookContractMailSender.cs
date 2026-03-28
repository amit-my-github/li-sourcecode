using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Data.Repository.Settings;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Net.Mail;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Book contract management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IBookContractManagement" />
    public class BookContractMailSender : BusinessBase, IBookContractMailSender
    {
        #region Member variables

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        /// <summary>
        /// The batch job repository
        /// </summary>
        private readonly IBatchJobRepository _batchJobRepository;

        /// <summary>
        /// The batch job report uploader
        /// </summary>
        private readonly IBatchJobReportUploader _batchJobReportUploader;

        /// <summary>
        /// The book contract report generator
        /// </summary>
        private readonly IBookContractReportGenerator _bookContractReportGenerator;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookContractManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="bookContractReportGenerator">The book contract report generator.</param>
        /// <param name="batchJobRepository">The batch job repository.</param>
        /// <param name="batchJobReportUploader">The batch job report uploader.</param>
        public BookContractMailSender(string subSiteCode, IMailManager mailManager, IBookContractReportGenerator bookContractReportGenerator, IBatchJobRepository batchJobRepository, IBatchJobReportUploader batchJobReportUploader)
        {
            _mailManager = mailManager;
            _batchJobRepository = batchJobRepository;
            _batchJobReportUploader = batchJobReportUploader;
            _bookContractReportGenerator = bookContractReportGenerator;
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
            _batchJobReportUploader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the mail.
        /// </summary>
        /// <param name="bookContractDocuments">The book contract documents.</param>
        /// <param name="batchJobRunData">The batch job run data.</param>
        /// <returns>
        /// Returns mail status
        /// </returns>
        public string SendMail(ICollection<BookContractDocument> bookContractDocuments, BatchJobRunData batchJobRunData)
        {
            string status = ResponseStatus.NoDataFound;
            if (bookContractDocuments.HasItem())
            {
                var batchJobDetails = _batchJobRepository.GetBatchJobDetails(BatchJobCodes.BookContract);
                if (batchJobDetails != null && !string.IsNullOrWhiteSpace(batchJobDetails.ToRecipients))
                {
                    var mailData = new MailData
                    {
                        ToEmail = batchJobDetails.ToRecipients,
                        FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AdminOperationReportFromEmailAddress, SubSiteCode),
                        IsHtmlBody = true,
                        Cc = !string.IsNullOrWhiteSpace(batchJobDetails.CcRecipients) ? batchJobDetails.CcRecipients : null
                    };
                    _mailManager.TemplateText = "Hi,<br/><br/>Report generated on: " + CultureHelper.GetShortDateTime(UiCultureCode, DateTime.Now);
                    _mailManager.Subject = TextResourceManager.GetResource(TextResourceKeys.BookContractReportSubject, UiCultureCode);
                    _mailManager.TemplateKey = string.Empty;
                    _mailManager.TemplatePlaceholders = null;
                    string fileName = string.Format(CultureInfo.InvariantCulture, "{0}_{1}{2}", "LILibrary_Contract_Report", DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), ".xlsx");
                    byte[] byteArray = _bookContractReportGenerator.GetReportFile(bookContractDocuments, fileName);
                    using (var stream = new MemoryStream(byteArray))
                    {
                        mailData.MailAttachment.Add(new Attachment(stream, fileName) { ContentType = new System.Net.Mime.ContentType(ContentType.Excel) });
                        _mailManager.SetTemplate();
                        var mailStatus = _mailManager.SendMail(mailData);
                        status = mailStatus ? ResponseStatus.Success : ResponseStatus.Fail;
                    }
                    var isFileUploaded = UploadReport(byteArray, fileName);
                    if (isFileUploaded)
                    {
                        ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Report has been uploaded on OwnCloud successfully. [FileName] {0}", fileName));
                    }
                    else
                    {
                        status = ResponseStatus.FailedToUploadFile;
                        ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "Unable to upload report on OwnCloud. [FileName] {0}", fileName));
                    }

                    batchJobRunData.FileName = fileName;
                    batchJobRunData.IsFileUploaded = isFileUploaded;
                }
                else
                {
                    status = ResponseStatus.FailedToSendEmail;
                    ApplicationLogManager.Logger.Warn("To recipients value can not be null in DB");
                }
            }
            else
            {
                ApplicationLogManager.Logger.Info("No data to send email.");
            }
            return status;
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
                    BatchJobCode = BatchJobCodes.BookContract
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