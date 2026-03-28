using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Data.Repository.Company;
using LI.Data.Repository.Settings;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Mail;
using ContentType = System.Net.Mime.ContentType;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company expiry report sender class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ICompanyExpiryReportSender" />
    public class CompanyExpiryReportSender : BusinessBase, ICompanyExpiryReportSender
    {
        #region Member variables

        /// <summary>
        /// The company report type
        /// </summary>
        private const string CompanyReportType = "Company";

        /// <summary>
        /// The user report type
        /// </summary>
        private const string UserReportType = "User";

        /// <summary>
        /// The publisher report type
        /// </summary>
        private const string PublisherReportType = "Publisher";

        /// <summary>
        /// The publication report type
        /// </summary>
        private const string PublicationReportType = "Publication";

        /// <summary>
        /// The no data found report type
        /// </summary>
        private const string NoDataFoundReportType = "NoDataFound";

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The company expiry report provider
        /// </summary>
        private readonly ICompanyExpiryReportGenerator _companyExpiryReportProvider;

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
        /// Initializes a new instance of the <see cref="CompanyExpiryReportSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="companyExpiryReportProvider">The company expiry report provider.</param>
        /// <param name="mailManager">The mail manager.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        /// <param name="batchJobReportUploader">The batch job report uploader.</param>
        /// <param name="batchJobRepository">The batch job repository.</param>
        public CompanyExpiryReportSender(string subSiteCode, ICompanyRepository companyRepository, ICompanyExpiryReportGenerator companyExpiryReportProvider, IMailManager mailManager, IBatchJobProvider batchJobProvider, IBatchJobManager batchJobManager, IBatchJobReportUploader batchJobReportUploader, IBatchJobRepository batchJobRepository)
        {
            _companyRepository = companyRepository;
            _companyExpiryReportProvider = companyExpiryReportProvider;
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
            _companyExpiryReportProvider.SubSiteCode = subSiteCode;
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
            _companyExpiryReportProvider.UiCultureCode = uiCultureCode;
            _mailManager.UiCultureCode = uiCultureCode;
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
            _batchJobReportUploader.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the specified company type.
        /// </summary>
        /// <param name="companyType">Type of the company.</param>
        /// <param name="days">The days.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        public string Send(string companyType, int days)
        {
            string status;
            var batchJobCode = string.Equals(companyType, CompanyType.Pilot, StringComparison.OrdinalIgnoreCase) ? BatchJobCodes.PilotCustomerExpiryReportService : BatchJobCodes.CustomerExpiryReportService;
            if (_batchJobProvider.GetStatus(batchJobCode))
            {
                var batchJobRunData = new BatchJobRunData
                {
                    StartTime = DateTime.Now,
                    BatchJobCode = batchJobCode
                };
                batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
                _companyRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var company = new Data.Entity.Company
                {
                    CompanyType = companyType,
                    Contract_Start = DateTime.Now,
                    Contract_End = DateTime.Now.AddDays(days),
                };
                var pilotTypes = string.Equals(companyType, CompanyType.Pilot, StringComparison.OrdinalIgnoreCase) ? new List<string> { PilotType.Internal, PilotType.Customer } : null;
                var companyExpiryData = _companyRepository.GetCompanyExpiryReportData(company, pilotTypes);
                var companyExpiryReportData = new List<CompanyExpiryReportData>();
                if (companyExpiryData != null && companyExpiryData.Tables.Count > 3)
                {
                    if (companyExpiryData.Tables[0].HasRow())
                    {
                        GetCompanyExpiryData(companyExpiryData.Tables[0], companyExpiryReportData, CompanyReportType, UiCultureCode);
                    }

                    if (companyExpiryData.Tables[1].HasRow())
                    {
                        GetCompanyExpiryData(companyExpiryData.Tables[1], companyExpiryReportData, UserReportType, UiCultureCode);
                    }

                    if (companyExpiryData.Tables[2].HasRow())
                    {
                        GetCompanyExpiryData(companyExpiryData.Tables[2], companyExpiryReportData, PublisherReportType, UiCultureCode);
                    }

                    if (companyExpiryData.Tables[3].HasRow())
                    {
                        GetCompanyExpiryData(companyExpiryData.Tables[3], companyExpiryReportData, PublicationReportType, UiCultureCode);
                    }
                }

                if (!companyExpiryReportData.HasItem())
                {
                    var data = new CompanyExpiryReportData
                    {
                        MessageText = GetMessage(NoDataFoundReportType, days, UiCultureCode)
                    };
                    companyExpiryReportData.Add(data);
                }
                var fileName = string.Format(CultureInfo.InvariantCulture, "{0}_{1}.xlsx", string.Equals(companyType, CompanyType.Pilot, StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportPilotAccountMailAttachedFilePrefix, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportRegularAccountMailAttachedFilePrefix, UiCultureCode), DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture));
                var reportData = _companyExpiryReportProvider.CompanyExpiryReportFile(companyExpiryReportData, fileName);
                var batchJobDetails = _batchJobRepository.GetBatchJobDetails(batchJobCode);
                if (reportData != null && reportData.Length > 0)
                {
                    if (batchJobDetails != null && !string.IsNullOrWhiteSpace(batchJobDetails.ToRecipients))
                    {
                        SendCompanyExpiryReportToAdmin(reportData, fileName, companyType, batchJobDetails.ToRecipients, batchJobDetails.CcRecipients);
                    }
                    else
                    {
                        ApplicationLogManager.Logger.Warn("E-Mail is not set");
                    }
                    var isFileUploaded = UploadReport(reportData, fileName, companyType);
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
                batchJobRunData.Status = BatchJobExecutionStatus.Success;
                batchJobRunData.EndTime = DateTime.Now;
                _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
                status = ResponseStatus.Success;
            }
            else
            {
                var batchJobRunData = new BatchJobRunData
                {
                    StartTime = DateTime.Now,
                    BatchJobCode = batchJobCode,
                    Status = BatchJobExecutionStatus.Inactive,
                    EndTime = DateTime.Now
                };
                _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
                status = ResponseStatus.BatchJobNotActive;
            }
            return status;
        }

        /// <summary>
        /// Gets the company expiry data.
        /// </summary>
        /// <param name="companyExpiryData">The company expiry data.</param>
        /// <param name="companyExpiryReportData">The company expiry report data.</param>
        /// <param name="reportType">Type of the report.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void GetCompanyExpiryData(DataTable companyExpiryData, List<CompanyExpiryReportData> companyExpiryReportData, string reportType, string uiCultureCode)
        {
            companyExpiryReportData.AddRange(companyExpiryData.Rows.Cast<DataRow>().Select(companyData => new CompanyExpiryReportData
            {
                CompanyName = companyData.Field<string>("CompanyName"),
                EndDate = FormatDate(companyData.Field<DateTime>("EndDate"), uiCultureCode),
                CompanyType = GetCompanyType(companyData.Field<bool>("IsPublisher"), companyData.Field<string>("PilotType"), uiCultureCode),
                UserName = companyData.Field<string>("FullName"),
                UserEmail = companyData.Field<string>("Email"),
                PublisherName = companyData.Field<string>("Publisher"),
                PublicationTitle = companyData.Field<string>("PublicationName"),
                PublicationDisplayCode = companyData.Field<string>("DisplayCode"),
                MessageText = GetMessage(reportType, companyData.Field<int>("ExpiryDays"), uiCultureCode)
            }));
        }

        /// <summary>
        /// Gets the type of the company.
        /// </summary>
        /// <param name="isPublisher">if set to <c>true</c> is publisher.</param>
        /// <param name="pilotType">Type of the pilot.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns company type.
        /// </returns>
        private static string GetCompanyType(bool isPublisher, string pilotType, string uiCultureCode)
        {
            var companyType = isPublisher ? CompanyType.Publisher : CompanyType.Regular;
#pragma warning disable S3358 // Ternary operators should not be nested
            return !string.IsNullOrWhiteSpace(pilotType)
                ? string.Equals(pilotType, PilotType.Customer, StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(TextResourceKeys.CustomerPilot, uiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.InternalPilot, uiCultureCode)
                : companyType;
#pragma warning restore S3358 // Ternary operators should not be nested
        }

        /// <summary>
        /// Gets the message.
        /// </summary>
        /// <param name="reportType">Type of the report.</param>
        /// <param name="days">The days.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns message string.
        /// </returns>
        private static string GetMessage(string reportType, int days, string uiCultureCode)
        {
            var message = string.Empty;
            switch (reportType)
            {
                case CompanyReportType:
                    message = TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportCompanyExpireMessage, uiCultureCode) + " " + days.ToString(CultureInfo.InvariantCulture) + " " + DaysString(days, uiCultureCode);
                    break;
                case UserReportType:
                    message = TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportUserExpireMessage, uiCultureCode) + " " + days.ToString(CultureInfo.InvariantCulture) + " " + DaysString(days, uiCultureCode);
                    break;
                case PublisherReportType:
                    message = TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportPublisherExpireMessage, uiCultureCode) + " " + days.ToString(CultureInfo.InvariantCulture) + " " + DaysString(days, uiCultureCode);
                    break;
                case PublicationReportType:
                    message = TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportPublicationExpireMessage, uiCultureCode) + " " + days.ToString(CultureInfo.InvariantCulture) + " " + DaysString(days, uiCultureCode);
                    break;
                case NoDataFoundReportType:
                    message = TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportNoContractsExpireMessage, uiCultureCode) + " " + days.ToString(CultureInfo.InvariantCulture) + " " + DaysString(days, uiCultureCode);
                    break;
            }
            return message;
        }

        /// <summary>
        /// Day the string.
        /// </summary>
        /// <param name="days">The days.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns days string.
        /// </returns>
        private static string DaysString(int days, string uiCultureCode)
        {
            return days > 1 ? TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportExpireDaysText, uiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportExpireDayText, uiCultureCode);
        }

        /// <summary>
        /// Formats the date.
        /// </summary>
        /// <param name="endDate">The end date.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns date.
        /// </returns>
        private static string FormatDate(DateTime? endDate, string uiCultureCode)
        {
            var date = string.Empty;
            if (endDate.HasValue)
            {
                date = CultureHelper.GetShortDate(uiCultureCode, endDate.Value);
            }
            return date;
        }

        /// <summary>
        /// Sends the company expiry report to admin.
        /// </summary>
        /// <param name="byteArray">The byte array.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="companyType">Type of the company.</param>
        /// <param name="toEmails">To emails.</param>
        /// <param name="ccEmails">The cc emails.</param>
        private void SendCompanyExpiryReportToAdmin(byte[] byteArray, string fileName, string companyType, string toEmails, string ccEmails)
        {
            var mailData = new MailData
            {
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.InfoFromEmailAddress, SubSiteCode),
                IsHtmlBody = true,
                ToEmail = toEmails
            };
            if (!string.IsNullOrWhiteSpace(ccEmails))
            {
                mailData.Cc = ccEmails;
            }
            _mailManager.TemplateText = TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportEmailGreetingText, UiCultureCode) + "," + "<br/><br/>" + TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportEmailBodyText, UiCultureCode) + ": " + CultureHelper.GetLongDateTime(UiCultureCode, DateTime.Now);
            _mailManager.Subject = string.Equals(companyType, CompanyType.Pilot, StringComparison.OrdinalIgnoreCase) ? TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportPilotAccountMailSubject, UiCultureCode) : TextResourceManager.GetResource(TextResourceKeys.CompanyExpiryReportRegularAccountMailSubject, UiCultureCode);
            using (var stream = new MemoryStream(byteArray))
            {
                mailData.MailAttachment.Add(new Attachment(stream, fileName) { ContentType = new ContentType(Core.Common.Constants.ContentType.Excel) });
                _mailManager.SetTemplate();
                _mailManager.SendMail(mailData);
            }
        }

        /// <summary>
        /// Uploads the report.
        /// </summary>
        /// <param name="reportData">The report data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <param name="companyType">Type of the company.</param>
        /// <returns>
        /// Returns the status whether the report has been uploaded or not.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        private bool UploadReport(byte[] reportData, string fileName, string companyType)
        {
            var isFileUploaded = false;
            if (reportData.HasItem())
            {
                var batchReportDetails = new BatchJobReportDetails
                {
                    ReportData = reportData,
                    FileName = fileName,
                    BatchJobCode = string.Equals(companyType, CompanyType.Pilot, StringComparison.OrdinalIgnoreCase) ? BatchJobCodes.PilotCustomerExpiryReportService :BatchJobCodes.CustomerExpiryReportService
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
