using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Ftp;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Settings;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Digibieb book purchased reporter class
    /// </summary>
    public class DigibiebBookPurchasedReporter : BusinessBase, IDigibiebBookPurchasedReporter
    {
        #region Member variables

        /// <summary>
        /// The mail sender
        /// </summary>
        private readonly IDigibiebMailSender _mailSender;

        /// <summary>
        /// The book purchase repository
        /// </summary>
        private readonly IBookPurchaseRepository _bookPurchaseRepository;

        /// <summary>
        /// The knowhow library system repository
        /// </summary>
        private readonly IKnowhowCustomerIntegrationRepository _knowhowCustomerIntegrationRepository;

        /// <summary>
        /// The digibieb book purchased report generator
        /// </summary>
        private readonly IDigibiebBookPurchasedReportGenerator _digibiebBookPurchasedReportGenerator;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The batch job provider
        /// </summary>
        private readonly IBatchJobProvider _batchJobProvider;

        /// <summary>
        /// The SFTP uploader
        /// </summary>
        private readonly ISftpUploader _sftpUploader;

        /// <summary>
        /// The batch job manager
        /// </summary>
        private readonly IBatchJobManager _batchJobManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebBookPurchasedReporter" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="bookPurchaseRepository">The book purchase repository.</param>
        /// <param name="mailSender">The mail sender.</param>
        /// <param name="knowhowCustomerIntegrationRepository">The knowhow customer integration repository.</param>
        /// <param name="digibiebBookPurchasedReportGenerator">The digibieb book purchased report generator.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="batchJobProvider">The batch job provider.</param>
        /// <param name="sftpUploader">The SFTP uploader.</param>
        /// <param name="batchJobManager">The batch job manager.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "sftp")]
        public DigibiebBookPurchasedReporter(string subSiteCode, IBookPurchaseRepository bookPurchaseRepository, IDigibiebMailSender mailSender, IKnowhowCustomerIntegrationRepository knowhowCustomerIntegrationRepository, IDigibiebBookPurchasedReportGenerator digibiebBookPurchasedReportGenerator, ISolrSearcher solrSearcher, IBatchJobProvider batchJobProvider, ISftpUploader sftpUploader, IBatchJobManager batchJobManager)
        {
            _bookPurchaseRepository = bookPurchaseRepository;
            _mailSender = mailSender;
            _knowhowCustomerIntegrationRepository = knowhowCustomerIntegrationRepository;
            _digibiebBookPurchasedReportGenerator = digibiebBookPurchasedReportGenerator;
            _solrSearcher = solrSearcher;
            _batchJobProvider = batchJobProvider;
            _sftpUploader = sftpUploader;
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
            _digibiebBookPurchasedReportGenerator.SubSiteCode = subSiteCode;
            _mailSender.SubSiteCode = subSiteCode;
            _sftpUploader.SubSiteCode = subSiteCode;
            _batchJobProvider.SubSiteCode = subSiteCode;
            _batchJobManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _digibiebBookPurchasedReportGenerator.UiCultureCode = uiCultureCode;
            _mailSender.UiCultureCode = uiCultureCode;
            _sftpUploader.UiCultureCode = uiCultureCode;
            _batchJobProvider.UiCultureCode = uiCultureCode;
            _batchJobManager.UiCultureCode = uiCultureCode;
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
        public string SendToPublisher(int month, int year)
        {
            var batchJobRunData = new BatchJobRunData
            {
                StartTime = DateTime.Now,
                BatchJobCode = BatchJobCodes.BooksPurchasedReportService
            };
            batchJobRunData.Id = _batchJobManager.AddBatchJobExecutionDetails(batchJobRunData);
            if (_batchJobProvider.GetStatus(BatchJobCodes.BooksPurchasedReportService))
            {
                var isRequiredToUpload = false;
                var kluwerData = new DataTable { Locale = CultureInfo.InvariantCulture };
                ApplicationLogManager.Logger.Info("SendPurchasedBookReport service process is started");
                var lastMonth = DateTime.Now.AddMonths(-1);
                if (month <= 0)
                {
                    month = lastMonth.Month;
                }
                if (year <= 0)
                {
                    year = lastMonth.Year;
                }
                _bookPurchaseRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _knowhowCustomerIntegrationRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var publishers = _bookPurchaseRepository.GetPublishers();
                if (!publishers.HasItem())
                {
                    UpdateBatchJobExecutionDetails(batchJobRunData, BatchJobExecutionStatus.Success);
                    ApplicationLogManager.Logger.Warn("No publisher found for processing");
                    return ResponseStatus.PublisherNotFound;
                }
                ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0}{1}", "Number of publisher found:", publishers.Count));
                foreach (var publisher in publishers)
                {
                    try
                    {
                        var purchasedBooks = _bookPurchaseRepository.GetBooksByPublisher(month, year, publisher);
                        if (!(purchasedBooks.HasData(0)|| purchasedBooks.HasData(1) || purchasedBooks.HasData(2)))
                        {
                            ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "No data found of {0}-{1}, for the publisher {2} ", month, year, publisher));
                            continue;
                        }
                        FillBookIsbnNumber(purchasedBooks);
                        var publisherInfo = _knowhowCustomerIntegrationRepository.GetPublisherInfo(publisher);
                        SendReportToPublisher(publisherInfo, publisher, ref isRequiredToUpload, purchasedBooks, ref kluwerData);
                    }
                    catch (Exception ex)
                    {
                        batchJobRunData.Status = BatchJobExecutionStatus.Failed;
                        ApplicationLogManager.Logger.Error(string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}", "Exception occured for [Publisher] " + publisher, "  [ERROR] " + ex.Message, " [StackTrace] " + ex.StackTrace));
                    }
                }
                if (isRequiredToUpload)
                {
                    var filePath = ExportToCsv(kluwerData);
                    if (!string.IsNullOrWhiteSpace(filePath))
                    {
                        UploadFile(filePath);
                    }
                }
                UpdateBatchJobExecutionDetails(batchJobRunData, batchJobRunData.Status ?? BatchJobExecutionStatus.Success);
                ApplicationLogManager.Logger.Info("SendPurchasedBookReport service process is completed");
                return string.Equals(batchJobRunData.Status, BatchJobExecutionStatus.Failed, StringComparison.OrdinalIgnoreCase) ? ResponseStatus.Failure : ResponseStatus.Success;
            }
            UpdateBatchJobExecutionDetails(batchJobRunData, BatchJobExecutionStatus.Inactive);
            ApplicationLogManager.Logger.Info("SendPurchasedBookReport service is not active.");
            return ResponseStatus.BatchJobNotActive;
        }

        /// <summary>
        /// Gets the isbn from solr.
        /// </summary>
        /// <param name="sourceIds">The sources ids.</param>
        /// <returns>
        /// Returns book titles details from solr.
        /// </returns>
        private SolrResult GetSourceDetails(ICollection<int?> sourceIds)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = sourceIds.Count,
                Fields = new[] { SearchIndex.Source, SearchIndex.IsbnIssn, SearchIndex.PublicationNumber, SearchIndex.SourceId },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(new ISolrQuery[] {new SolrMultipleValueFieldQuery(SearchIndex.SourceId, sourceIds.Where(x=>x.HasValue).Select(x=>x.Value.ToString(CultureInfo.InvariantCulture))), new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)}, QueryOperator.And)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result;
        }

        /// <summary>
        /// Uploads to FTP.
        /// </summary>
        /// <param name="kluwerPurchasedBooks">The kluwer purchased books.</param>
        /// <returns></returns>
        private string ExportToCsv(DataTable kluwerPurchasedBooks)
        {
            string filePath = string.Empty;
            if (kluwerPurchasedBooks != null && kluwerPurchasedBooks.Rows.Count > 0)
            {
                var kluwerPurchasedDetails = new List<LibraryBookPurchasedReportDetails>();
                foreach (DataRow bookRow in kluwerPurchasedBooks.Rows)
                {
                    kluwerPurchasedDetails.Add(Mapper.Map<DataRow, LibraryBookPurchasedReportDetails>(bookRow));
                }
                filePath = _digibiebBookPurchasedReportGenerator.ExportToCsv(kluwerPurchasedDetails);
            }
            return filePath;
        }

        /// <summary>
        /// Uploads to FTP.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        private void UploadFile(string filePath)
        {
            _sftpUploader.Url = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.LibraryBookshopSftpUrl, SubSiteCode);
            _sftpUploader.Username = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.LibraryBookshopSftpUserName, SubSiteCode);
            _sftpUploader.Password = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.LibraryBookshopSftpPassword, SubSiteCode);
            _sftpUploader.Upload(filePath);
        }

        /// <summary>
        /// Fill isbn number.
        /// </summary>
        /// <param name="purchasedBooks">The purchased books.</param>
        private void FillBookIsbnNumber(DataSet purchasedBooks)
        {
            foreach (DataTable dataTable in purchasedBooks.Tables)
            {
                var sourcesIds = dataTable.AsEnumerable().Select(x => x.Field<int?>("SourceId")).Distinct().ToList();
                if (sourcesIds.HasItem())
                {
                    var result = GetSourceDetails(sourcesIds);
                    if (result != null && result.Documents.HasItem())
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            var document = result.Documents.FirstOrDefault(x => x.GetValue<int?>(SearchIndex.SourceId) == row.Field<int?>("SourceId"));
                            if (document != null)
                            {
                                var isbn = document.GetValue<string>(SearchIndex.IsbnIssn);
                                var source = document.GetValue<string[]>(SearchIndex.Source).FirstOrDefault();
                                var publicationNumber = document.GetValue<string>(SearchIndex.PublicationNumber);
                                if (isbn != null)
                                {
                                    row["Isbn"] = isbn;
                                }

                                if (publicationNumber != null)
                                {
                                    row["PublicationNumber"] = publicationNumber;
                                }
                                if (source != null)
                                {
                                    row["Source"] = source;
                                }

                            }
                            
                        }
                    }
                    purchasedBooks.AcceptChanges();
                }
            }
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

        /// <summary>
        /// Sends the report to publisher.
        /// </summary>
        /// <param name="publisherInfo">The publisher information.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="isRequiredToUpload">if set to true then is required to upload.</param>
        /// <param name="purchasedBooks">The purchased books.</param>
        /// <param name="kluwerData">The kluwer data.</param>
        private void SendReportToPublisher(DataSet publisherInfo, string publisher, ref bool isRequiredToUpload, DataSet purchasedBooks, ref DataTable kluwerData)
        {
            if (publisherInfo.HasData() && string.Equals(publisherInfo.Tables[0].Rows[0].Field<string>("BillingMethod"), KnowhowBillingMethodType.Monthly) && !string.IsNullOrWhiteSpace(publisherInfo.Tables[0].Rows[0].Field<string>("BillingEmailAddress")))
            {
                if (PublisherName.GetKluwerPublisherNames().Any(x => string.Equals(x, publisher, StringComparison.OrdinalIgnoreCase)))
                {
                    isRequiredToUpload = true;
                    kluwerData = purchasedBooks.Tables[0];
                }
                var reportData = _digibiebBookPurchasedReportGenerator.ExportToExcel(purchasedBooks, publisherInfo.Tables[0].Rows[0].Field<string>("DefaultLanguage"));
                if (reportData != null && reportData.Length > 0)
                {
                    _mailSender.SendReportToPublisher(publisherInfo.Tables[0].Rows[0].Field<string>("BillingEmailAddress"), publisherInfo.Tables[0].Rows[0].Field<string>("DefaultLanguage"), reportData);
                    ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0}", "E-Mail sent to [Publisher] " + publisher + " on [E-Mail] " + publisherInfo.Tables[0].Rows[0].Field<string>("BillingEmailAddress")));
                }
            }
            else
            {
                ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "{0}", "Monthly billing option is not set for [Publisher] " + publisher));
            }
        }

        #endregion
    }
}

