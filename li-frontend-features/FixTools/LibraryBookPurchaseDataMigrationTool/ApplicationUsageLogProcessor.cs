using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LibraryBookPurchaseDataMigrationTool.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using ApplicationSetting = LibraryBookPurchaseDataMigrationTool.Configuration.ApplicationSetting;

namespace LibraryBookPurchaseDataMigrationTool
{
    /// <summary>
    ///  Application usage log processor class.
    /// </summary>
    /// <seealso cref="IApplicationUsageLogProcessor" />
    public class ApplicationUsageLogProcessor : IApplicationUsageLogProcessor
    {
        #region Member variables

        /// <summary>
        /// The tool logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        /// <summary>
        /// The solr document provider
        /// </summary>
        private readonly ISolrDocumentProvider _solrDocumentProvider;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is solr commit.
        /// </summary>
        /// <value>
        /// true if this instance is solr commit otherwise false.
        /// </value>
        public bool IsSolrCommit { get; set; }

        /// <summary>
        /// Gets or sets the invalid licenses.
        /// </summary>
        /// <value>
        /// The invalid licenses.
        /// </value>
        public int InvalidLicenses { get; set; }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationUsageLogProcessor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        /// <param name="solrDocumentProvider">The solr document provider.</param>
        public ApplicationUsageLogProcessor(ILogger logger, ISolrIndexer solrIndexer, ISolrDocumentProvider solrDocumentProvider)
        {
            _logger = logger;
            _solrIndexer = solrIndexer;
            _solrDocumentProvider = solrDocumentProvider;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified library book purchase details.
        /// </summary>
        /// <param name="libraryBookPurchaseDetails">The library book purchase details.</param>
        /// <param name="fetchedRecords">The fetched records.</param>
        /// <param name="totalRecords">The total records.</param>
        public void Process(DataSet libraryBookPurchaseDetails, int fetchedRecords, int totalRecords)
        {
            var solrDocuments = new List<SolrDocument>();
            foreach (DataRow item in libraryBookPurchaseDetails.Tables[0].Rows)
            {
                try
                {
                    if (item.Field<int>("License") > 0)
                    {
                        var publisher = GetPublisher(item);
                        int? userId = null;
                        int? changesMadeByUserId = null;
                        var bookPurchasedFrom = item.Field<string>("BookPurchasedFrom");
                        if (bookPurchasedFrom == DigibiebAddedFromType.Shopping || bookPurchasedFrom == DigibiebAddedFromType.ShoppingCredit)
                        {
                            userId = item.Field<int?>("UserID");
                        }
                        else
                        {
                            changesMadeByUserId = item.Field<int?>("UserID");
                        }
                        var logData = new LibraryBookPurchaseDetail
                        {
                            Timestamp = item.Field<DateTime>("PurchasedDate"),
                            EventId = EventType.LibraryBookPurchase,
                            UserId = userId,
                            ChangesMadeByUserId = changesMadeByUserId,
                            DocumentSource = item.Field<string>("Source"),
                            ApplicationId = 1,
                            Publisher = publisher,
                            CompanyId = item.Field<int>("CompanyId"),
                            BookPurchasedFrom = item.Field<string>("BookPurchasedFrom"),
                            LanguageCode = item.Field<string>("LanguageCode"),
                            Licenses = item.Field<int>("License"),
                            Department = userId != null ? item.Field<string>("Department") : string.Empty,
                            FunctionArea = userId != null ? item.Field<string>("FunctionArea") : string.Empty,
                            CustomerSegment = item.Field<string>("CustomerSegment"),
                            CustomerSegmentUnit = item.Field<string>("CustomerSegmentUnit"),
                            Remarks = "SourceId=" + item.Field<int?>("SourceId")
                        };
                        var solrDocument = _solrDocumentProvider.GetSolrDocument(logData);
                        solrDocuments.Add(solrDocument);
                    }
                    else
                    {
                        InvalidLicenses += 1;
                        _logger.Warning(new LogData { Message = "License is invalid for the particular record. (License = " + item.Field<int>("License") + ", CompanyId = " + item.Field<int>("CompanyId") + ", DocumentSource = " + item.Field<string>("Source") + ")"});
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(new LogData {Message = ex.ToString()});
                }
            }
            if (solrDocuments.HasItem())
            {
                MigrateBookPurchaseDetails(solrDocuments, fetchedRecords, totalRecords);
            }
        }

        /// <summary>
        /// Gets the publisher.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <returns></returns>
        private static string GetPublisher(DataRow item)
        {
            var publisher = item.Field<string>("Publisher") == "Kluwer"
                ? "Wolters Kluwer"
                : item.Field<string>("Publisher");
            return publisher;
        }

        /// <summary>
        /// Migrates the book purchase details.
        /// </summary>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <param name="fetchedRecords">The fetched records.</param>
        /// <param name="totalRecords">The total records.</param>
        private void MigrateBookPurchaseDetails(IList<SolrDocument> solrDocuments, int fetchedRecords, int totalRecords)
        {
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrAppUsageMasterUrl, ApplicationSetting.SolrRequestTimeout);
            try
            {
                if (InvalidLicenses > 0)
                {
                    fetchedRecords -= InvalidLicenses;
                }
                var httpStatus = _solrIndexer.Add(solrConfiguration, solrDocuments);
                _logger.Info(new LogData { Message = $"Total: [{fetchedRecords}/{totalRecords}] records have been migrated successfully." });
                if (httpStatus == HttpStatusCode.OK && !IsSolrCommit)
                {
                    IsSolrCommit = true;
                }
            }
            catch (Exception ex)
            {
                _logger.Error(new LogData { Message = ex.ToString() });
            }
            PerformSolrCommit();
        }

        /// <summary>
        /// Performs the solr commit.
        /// </summary>
        private void PerformSolrCommit()
        {
            if (!IsSolrCommit) return;
            _solrIndexer.Commit(new SolrConfiguration(ApplicationSetting.SolrAppUsageMasterUrl, ApplicationSetting.SolrRequestTimeout));
            _logger.Info(new LogData { Message = "Solr commit process has been completed" });
        }

        #endregion
    }
}

