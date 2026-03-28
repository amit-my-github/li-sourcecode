using LI.Core.Extensions;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using MoreLinq;
using PublisherCorrectionTool.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using ApplicationSetting = PublisherCorrectionTool.Configuration.ApplicationSetting;

namespace PublisherCorrectionTool
{
    /// <summary>
    /// Application Usage Logger Provider Class.
    /// </summary>
    /// <seealso cref="IApplicationUsageLogProcessor" />
    public class ApplicationUsageLogProcessor : IApplicationUsageLogProcessor
    {
        #region Member variables

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The application usage logger updater
        /// </summary>
        private readonly IApplicationUsageLogUpdater _applicationUsageLogUpdater;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is solr commit.
        /// </summary>
        /// <value>
        /// true if this instance is solr commit otherwise false.
        /// </value>
        public bool IsSolrCommit { get; set; }

        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationUsageLogProcessor" /> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="applicationUsageLogUpdater">The application usage logger updater.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        public ApplicationUsageLogProcessor(ILogger logger, ISolrSearcher solrSearcher, IApplicationUsageLogUpdater applicationUsageLogUpdater, ISolrIndexer solrIndexer)
        {
            _logger = logger;
            _solrSearcher = solrSearcher;
            _solrIndexer = solrIndexer;
            _applicationUsageLogUpdater = applicationUsageLogUpdater;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified company segment information.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <param name="month">The month.</param>
        /// <param name="documentCounts">The document counts.</param>
        public void Process(string year, string month, int documentCounts)
        {
            _logger.Info(new LogData { Message = "Fetching app usage log's process is started for ." });
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.LoggingMasterSolrInstanceUrl, ApplicationSetting.SolrRequestTimeout);
            var start = 0;
            var totalDocuments = 0;
            var fetchedDocuments = 0;
            var solrDocuments = new List<SolrDocument>();
            _applicationUsageLogUpdater.BatchDocumentCount = 0;
            var isCountSet = false;
            var needToUpdate = 0;
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Rows = ApplicationSetting.RowsSize,
                Fields = new[] {AppUsageIndex.Id},
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AppUsageIndex.Publisher, ApplicationSetting.OldPublisherName),
                    new SolrFieldQuery(AppUsageIndex.Year, year),
                    new SolrFieldQuery(AppUsageIndex.Month, month)
                }
            };
            do
            {
                try
                {
                    queryBuilder.Start = start;
                    var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                    if (result != null && result.Documents.HasItem() && result.NumberFound > 0)
                    {
                        if (!isCountSet)
                        {
                            needToUpdate = result.NumberFound;
                            _logger.Info(new LogData { Message = $"Total: [{result.NumberFound}] log's need to be update for Year:[{year}] and Month [{month}]." });
                            isCountSet = true;
                        }
                        solrDocuments.AddRange(result.Documents);
                        if (solrDocuments.Count >= ApplicationSetting.BunchSize)
                        {
                            UpdateDocumentsInBatch(solrDocuments, needToUpdate);
                            solrDocuments.Clear();
                            start = 0;
                            fetchedDocuments = 0;
                        }
                        else
                        {
                            if (start == 0)
                            {
                                totalDocuments = result.NumberFound;
                            }
                            start += ApplicationSetting.RowsSize;
                            fetchedDocuments += result.Documents.Count;
                        }
                    }
                    else
                    {
                        break;
                    }

                }
                catch (Exception ex)
                {
                    _logger.Error(new LogData { Message = ex.ToString() });
                }
            } while (totalDocuments > fetchedDocuments);
            if (solrDocuments.HasItem())
            {
                UpdateDocumentsInBatch(solrDocuments, needToUpdate);
            }
            else
            {
                _logger.Info(new LogData { Message = "No record found" });
            }
            _logger.Info(new LogData { Message = "Fetching app usage log's process is complete." });
        }

        /// <summary>
        /// Updates the documents in batch.
        /// </summary>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <param name="totalDocuments">The total documents.</param>
        private void UpdateDocumentsInBatch(IEnumerable<SolrDocument> solrDocuments, int totalDocuments)
        {
            foreach (var documents in solrDocuments.Batch(ApplicationSetting.RowsSize))
            {
                try
                {
                    var httpStatus = _applicationUsageLogUpdater.UpdateLog(documents, totalDocuments);
                    if (httpStatus == HttpStatusCode.OK && !IsSolrCommit)
                    {
                        IsSolrCommit = true;
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(new LogData { Message = ex.ToString() });
                }
            }
            PerformSolrCommit();
        }

        /// <summary>
        /// Performs the solr commit.
        /// </summary>
        private void PerformSolrCommit()
        {
            if (!IsSolrCommit) return;
            _solrIndexer.Commit(new SolrConfiguration(ApplicationSetting.LoggingMasterSolrInstanceUrl, ApplicationSetting.SolrRequestTimeout));
            _logger.Info(new LogData { Message = "Solr commit process is completed" });
        }

        #endregion
    }
}
