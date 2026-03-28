using CustomerSegmentUpdaterTool.Logging;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using MoreLinq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using ApplicationSetting = CustomerSegmentUpdaterTool.Configuration.ApplicationSetting;

namespace CustomerSegmentUpdaterTool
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
        /// <param name="customerSegment">The company segment information.</param>
        public void Process(CustomerSegmentInfo customerSegment)
        {
            _logger.Info(new LogData { Message = "Fetching app usage log's process is started.", CompanyId = customerSegment.CompanyId.ToString(CultureInfo.InvariantCulture), CompanyName = customerSegment.CompanyName, CustomerSegmentName = customerSegment.CustomerSegment, CustomerSegmentUnit = customerSegment.CustomerSegmentUnit });
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrAppUsageMasterUrl, ApplicationSetting.SolrRequestTimeout);
            var start = 0;
            var totalDocuments = 0;
            var fetchedDocuments = 0;
            var solrDocuments = new List<SolrDocument>();
            _applicationUsageLogUpdater.BatchDocumentCount = 0;
            var isReset = false;
            var needToUpdate = 0;
            var solrQueries = new List<ISolrQuery>();
            if (CommandLineArgument.IsSyncMode)
            {
                solrQueries.Add(new SolrFieldQuery(AppUsageIndex.CompanyId, customerSegment.CompanyId.ToString()));
                solrQueries.Add(new SolrHasValueQuery(AppUsageIndex.CustomerSegment));
                solrQueries.Add(new SolrFieldQuery(AppUsageIndex.CustomerSegment, customerSegment.CustomerSegment).Not());
            }
            else
            {
                solrQueries.Add(new SolrFieldQuery(AppUsageIndex.CompanyId, customerSegment.CompanyId.ToString()));
                solrQueries.Add(new SolrHasValueQuery(AppUsageIndex.CustomerSegment).Not());
            }
            var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(solrQueries, QueryOperator.And))
            {
                Rows = ApplicationSetting.RowsSize,
                Fields = new[] { AppUsageIndex.Id }
            };
            do
            {
                try
                {
                    queryBuilder.Start = start;
                    var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                    if (result != null && result.Documents.HasItem() && result.NumberFound > 0)
                    {
                        if (!isReset)
                        {
                            needToUpdate = result.NumberFound;
                            _logger.Info(new LogData { Message = $"Total: [{result.NumberFound}] log's need to be update.", CompanyId = customerSegment.CompanyId.ToString(CultureInfo.InvariantCulture) });
                            isReset = true;
                        }
                        solrDocuments.AddRange(result.Documents);
                        if (solrDocuments.Count >= ApplicationSetting.BunchSize)
                        {
                            UpdateDocumentsInBatch(customerSegment, solrDocuments, needToUpdate);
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
                    _logger.Error(new LogData { Message = ex.ToString(), CompanyId = customerSegment.CompanyId.ToString(CultureInfo.InvariantCulture) });
                }
            } while (totalDocuments > fetchedDocuments);
            if (solrDocuments.HasItem())
            {
                UpdateDocumentsInBatch(customerSegment, solrDocuments, needToUpdate);
            }
            else
            {
                _logger.Info(new LogData { Message = "No record found", CompanyId = customerSegment.CompanyId.ToString(CultureInfo.InvariantCulture), CompanyName = customerSegment.CompanyName, CustomerSegmentName = customerSegment.CustomerSegment, CustomerSegmentUnit = customerSegment.CustomerSegmentUnit });
            }
            _logger.Info(new LogData { Message = "Fetching app usage log's process is complete.", CompanyId = customerSegment.CompanyId.ToString(CultureInfo.InvariantCulture), CompanyName = customerSegment.CompanyName, CustomerSegmentName = customerSegment.CustomerSegment, CustomerSegmentUnit = customerSegment.CustomerSegmentUnit });

        }

        /// <summary>
        /// Updates the documents in batch.
        /// </summary>
        /// <param name="customerSegment">The customer segment.</param>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <param name="totalDocuments">The total documents.</param>
        private void UpdateDocumentsInBatch(CustomerSegmentInfo customerSegment, IEnumerable<SolrDocument> solrDocuments, int totalDocuments)
        {
            foreach (var documents in solrDocuments.Batch(ApplicationSetting.RowsSize))
            {
                try
                {
                    var httpStatus = _applicationUsageLogUpdater.UpdateLog(customerSegment, documents, totalDocuments);
                    if (httpStatus == HttpStatusCode.OK && !IsSolrCommit)
                    {
                        IsSolrCommit = true;
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(new LogData { Message = ex.ToString(), CompanyId = customerSegment.CompanyId.ToString(CultureInfo.InvariantCulture) });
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
            _solrIndexer.Commit(new SolrConfiguration(ApplicationSetting.SolrAppUsageMasterUrl, ApplicationSetting.SolrRequestTimeout));
            _logger.Info(new LogData { Message = "Solr commit process is completed" });
        }

        #endregion
    }
}
