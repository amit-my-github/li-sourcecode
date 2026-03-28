using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.Company;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Settings;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Book purchased reporter class
    /// </summary>
    public class BookPurchasedReporter : BusinessBase, IBookPurchasedReporter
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
        /// The knowhow library system repository
        /// </summary>
        private readonly IKnowhowCustomerIntegrationRepository _knowhowCustomerIntegrationRepository;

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
        /// The book purchased data provider
        /// </summary>
        private readonly IBookPurchasedDataProvider _bookPurchasedDataProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookPurchasedReporter" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="bookshopOrderRepository">The bookshop order repository.</param>
        /// <param name="knowhowCustomerIntegrationRepository">The knowhow customer integration repository.</param>
        /// <param name="bookPurchasedReportGenerator">The book purchased report generator.</param>
        /// <param name="mailSender">The mail sender.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        /// <param name="bookPurchasedDataProvider">The book purchased data provider.</param>
        public BookPurchasedReporter(string subSiteCode, IBatchJobProvider batchJobProvider, IBookshopOrderRepository bookshopOrderRepository, IKnowhowCustomerIntegrationRepository knowhowCustomerIntegrationRepository, IBookPurchasedReportGenerator bookPurchasedReportGenerator, IBookshopMailSender mailSender, IBatchJobManager batchJobManager, IBookPurchasedDataProvider bookPurchasedDataProvider)
        {
            _batchJobProvider = batchJobProvider;
            _bookshopOrderRepository = bookshopOrderRepository;
            _knowhowCustomerIntegrationRepository = knowhowCustomerIntegrationRepository;
            _bookPurchasedReportGenerator = bookPurchasedReportGenerator;
            _mailSender = mailSender;
            _batchJobManager = batchJobManager;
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
            _bookPurchasedDataProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends to publisher.
        /// </summary>
        /// <param name="month">The month.</param>
        /// <param name="year">The year.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public string Send(int month, int year)
        {
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.AcademicBookPurchasedReportService
            };
            batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
            if (!_batchJobProvider.GetStatus(BatchJobCodes.AcademicBookPurchasedReportService))
            {
                UpdateBatchJobExecutionDetails(batchJobRunData, BatchJobExecutionStatus.Inactive);
                ApplicationLogManager.Logger.Info("Academic book purchased report service is not active.");
                return ResponseStatus.BatchJobNotActive;
            }
            ApplicationLogManager.Logger.Info("Academic book purchased report service has been started.");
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
                foreach (var publisher in publishers)
                {
                    try
                    {
                        var publisherList = new List<string> { publisher };
                        _knowhowCustomerIntegrationRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                        var publisherInfo = _knowhowCustomerIntegrationRepository.GetPublisherInfo(publisher);
                        if (publisherInfo.HasData() && !string.IsNullOrWhiteSpace(publisherInfo.Tables[0].Rows[0].Field<string>("BillingEmailAddress")))
                        {
                            var books = _bookPurchasedDataProvider.GetBookData(month, year, publisherList);
                            if (books.HasData("PurchasedBooks") || books.HasData("OpenAccessBooks"))
                            {
                                var defaultLanguage = publisherInfo.Tables[0].Rows[0].Field<string>("DefaultLanguage");
                                var billingEmailAddress = publisherInfo.Tables[0].Rows[0].Field<string>("BillingEmailAddress");
                                var fileName = string.Format(CultureInfo.InvariantCulture, "Academic_eBookshop_Monthly_BookOrder_Report_{0}{1}", DateTime.Now.ToString(DateFormat.TimestampForFile, CultureInfo.InvariantCulture), FileExtension.Excel);
                                var reportData = _bookPurchasedReportGenerator.ExportToExcel(books, defaultLanguage, fileName);
                                if (reportData != null && reportData.Length > 0)
                                {
                                    var mailStatus = _mailSender.SendBookOrderReport(billingEmailAddress, defaultLanguage, reportData, fileName, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AdminOperationReportToEmailAddress, SubSiteCode), Template.AcademicBookshopMonthlyBookOrderReport);
                                    if (mailStatus)
                                    {
                                        ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "E-Mail sent to [Publisher] {0} on [To E-Mail] {1} [Cc E-Mail] {2}", publisher, billingEmailAddress, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AdminOperationReportToEmailAddress, SubSiteCode)));
                                    }
                                    else
                                    {
                                        ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "Unable to send an E-Mail to [Publisher] {0} on [To E-Mail] {1} [Cc E-Mail] {2}", publisher, billingEmailAddress, ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AdminOperationReportToEmailAddress, SubSiteCode)));
                                    }
                                }
                            }
                            else
                            {
                                ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "No data found for {0}-{1}, and the publisher {2}", month, year, publisher));
                            }
                        }
                        else
                        {
                            ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "Billing email address is not set for publisher {0}", publisher));
                        }
                    }
                    catch (Exception ex)
                    {
                        batchJobRunData.Status = BatchJobExecutionStatus.Failed;
                        ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "Exception occured for [Publisher] {0} [ERROR] {1} [StackTrace] {2}", publisher, ex.Message, ex.StackTrace));
                    }
                }
            }
            else
            {
                ApplicationLogManager.Logger.Info("No publisher found for processing.");
            }
            UpdateBatchJobExecutionDetails(batchJobRunData, batchJobRunData.Status ?? BatchJobExecutionStatus.Success);
            ApplicationLogManager.Logger.Info("Academic book purchased report service has been completed.");
            return string.Equals(batchJobRunData.Status, BatchJobExecutionStatus.Failed, StringComparison.OrdinalIgnoreCase) ? ResponseStatus.Failure : ResponseStatus.Success;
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

