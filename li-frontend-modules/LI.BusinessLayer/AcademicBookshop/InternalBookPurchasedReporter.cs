using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.Settings;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Settings;
using System;
using System.Globalization;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Internal book purchased reporter class
    /// </summary>
    public class InternalBookPurchasedReporter : BusinessBase, IInternalBookPurchasedReporter
    {
        #region Member variables

        /// <summary>
        /// The batch job provider
        /// </summary>
        private readonly IBatchJobProvider _batchJobProvider;

        /// <summary>
        /// The bookshop order repository
        /// </summary>
        private readonly IBookshopOrderRepository _bookshopOrderRepository;

        /// <summary>
        /// The book purchased report generator
        /// </summary>
        private readonly IBookPurchasedReportGenerator _bookPurchasedReportGenerator;

        /// <summary>
        /// The mail sender
        /// </summary>
        private readonly IBookshopMailSender _mailSender;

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

        /// <summary>
        /// The book purchased data provider
        /// </summary>
        private readonly IBookPurchasedDataProvider _bookPurchasedDataProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="InternalBookPurchasedReporter" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="bookshopOrderRepository">The bookshop order repository.</param>
        /// <param name="bookPurchasedReportGenerator">The book purchased report generator.</param>
        /// <param name="mailSender">The mail sender.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        /// <param name="batchJobReportUploader">The batch job report uploader.</param>
        /// <param name="batchJobRepository">The batch job repository.</param>
        /// <param name="bookPurchasedDataProvider">The book purchased data provider.</param>
        public InternalBookPurchasedReporter(string subSiteCode, IBatchJobProvider batchJobProvider, IBookshopOrderRepository bookshopOrderRepository, IBookPurchasedReportGenerator bookPurchasedReportGenerator, IBookshopMailSender mailSender, IBatchJobManager batchJobManager, IBatchJobReportUploader batchJobReportUploader, IBatchJobRepository batchJobRepository, IBookPurchasedDataProvider bookPurchasedDataProvider)
        {
            _batchJobProvider = batchJobProvider;
            _bookshopOrderRepository = bookshopOrderRepository;
            _bookPurchasedReportGenerator = bookPurchasedReportGenerator;
            _mailSender = mailSender;
            _batchJobManager = batchJobManager;
            _batchJobReportUploader = batchJobReportUploader;
            _batchJobRepository = batchJobRepository;
            _bookPurchasedDataProvider = bookPurchasedDataProvider;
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
            _batchJobProvider.SubSiteCode = subSiteCode;
            _bookPurchasedReportGenerator.SubSiteCode = subSiteCode;
            _mailSender.SubSiteCode = subSiteCode;
            _batchJobManager.SubSiteCode = subSiteCode;
            _batchJobReportUploader.SubSiteCode = subSiteCode;
            _bookPurchasedDataProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _bookPurchasedReportGenerator.UiCultureCode = uiCultureCode;
            _mailSender.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
            _batchJobReportUploader.UiCultureCode = uiCultureCode;
            _bookPurchasedDataProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the report.
        /// </summary>
        /// <param name="month">The month.</param>
        /// <param name="year">The year.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string Send(int month, int year)
        {
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.InternalAcademicBookPurchasedReportService
            };
            batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
            if (!_batchJobProvider.GetStatus(BatchJobCodes.InternalAcademicBookPurchasedReportService))
            {
                UpdateBatchJobExecutionDetails(batchJobRunData, BatchJobExecutionStatus.Inactive);
                ApplicationLogManager.Logger.Info("Internal academic book purchased report service is not active.");
                return ResponseStatus.BatchJobNotActive;
            }
            ApplicationLogManager.Logger.Info("Internal academic book purchased report service has been started.");
            var lastMonth = DateTime.Now.AddMonths(-1);
            if (month <= 0)
            {
                month = lastMonth.Month;
            }
            if (year <= 0)
            {
                year = lastMonth.Year;
            }
            var publishers = _bookshopOrderRepository.GetPublishers(month, year);
            if (publishers.HasItem())
            {
                ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Total number of publisher found: {0}", publishers.Count));
                var batchJobDetails = _batchJobRepository.GetBatchJobDetails(BatchJobCodes.InternalAcademicBookPurchasedReportService);
                if (batchJobDetails != null && !string.IsNullOrWhiteSpace(batchJobDetails.ToRecipients))
                {
                    var books = _bookPurchasedDataProvider.GetBookData(month, year, publishers);
                    if (books.HasData("PurchasedBooks") || books.HasData("OpenAccessBooks"))
                    {
                        var fileName = string.Format(CultureInfo.InvariantCulture, "Internal_Academic_eBookshop_Monthly_BookOrder_Report_{0}{1}", DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), FileExtension.Excel);
                        var reportData = _bookPurchasedReportGenerator.WoltersKluwerExport(books, UiCultureCode, fileName, publishers);
                        if (reportData != null && reportData.Length > 0)
                        {
                            var mailStatus = _mailSender.SendBookOrderReport(batchJobDetails.ToRecipients, UiCultureCode, reportData, fileName, batchJobDetails.CcRecipients, Template.InternalAcademicBookshopMonthlyBookOrderReport);
                            if (mailStatus)
                            {
                                ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "E-Mail sent on [To E-Mail] {0} [Cc E-Mail] {1}", batchJobDetails.ToRecipients, batchJobDetails.CcRecipients));
                            }
                            else
                            {
                                ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "Unable to send an E-Mail on [To E-Mail] {0} [Cc E-Mail] {1}", batchJobDetails.ToRecipients, batchJobDetails.CcRecipients));
                            }
                            var isFileUploaded = UploadReport(reportData, fileName);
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
                        UpdateBatchJobExecutionDetails(batchJobRunData, BatchJobExecutionStatus.Success);
                        ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "No data found for {0}-{1}", month, year));
                        return ResponseStatus.NoDataFound;
                    }
                }
                else
                {
                    ApplicationLogManager.Logger.Warn("E-Mail is not set");
                }
            }
            else
            {
                ApplicationLogManager.Logger.Info("No publisher found for processing.");
            }
            UpdateBatchJobExecutionDetails(batchJobRunData, BatchJobExecutionStatus.Success);
            ApplicationLogManager.Logger.Info("Internal academic book purchased report service has been completed.");
            return ResponseStatus.Success;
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
                    BatchJobCode = BatchJobCodes.InternalAcademicBookPurchasedReportService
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
        /// <param name="status">The status.</param>
        private void UpdateBatchJobExecutionDetails(BatchJobRunData batchJobRunData, string status)
        {
            batchJobRunData.Status = status;
            batchJobRunData.EndTime = DateTime.Now;
            _batchJobManager.UpdateBatchJobExecutionDetails(batchJobRunData);
        }

        #endregion
    }
}

