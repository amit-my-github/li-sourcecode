using DocumentSourceTypeUpdaterTool.Logging;
using DocumentSourceTypeUpdaterTool.Model;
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
using System.Net;
using ApplicationSetting = DocumentSourceTypeUpdaterTool.Configuration.ApplicationSetting;

namespace DocumentSourceTypeUpdaterTool
{
    /// <summary>
    /// Application Usage Log Processor class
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
        /// Gets or sets a value indicating whether this instance is solr commit.
        /// </summary>
        /// <value>
        /// true if this instance is solr commit otherwise false.
        /// </value>
        public bool IsSolrCommit { get; set; }

        /// <summary>
        /// The application usage log updater
        /// </summary>
        private readonly IApplicationUsageLogUpdater _applicationUsageLogUpdater;

        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationUsageLogProcessor"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="applicationUsageLogUpdater">The application usage log updater.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        public ApplicationUsageLogProcessor(ILogger logger, ISolrSearcher solrSearcher, IApplicationUsageLogUpdater applicationUsageLogUpdater, ISolrIndexer solrIndexer )
        {
            _logger = logger;
            _solrSearcher = solrSearcher;
            _applicationUsageLogUpdater = applicationUsageLogUpdater;
            _solrIndexer = solrIndexer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified sources.
        /// </summary>
        public void Process(SourceData sourceData)
        {
            _logger.Info(new LogData { Message = "Fetching app usage log's process is started.", Source = sourceData.Source, SourceType = sourceData.SourceType });
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrAppUsageMasterUrl, ApplicationSetting.SolrRequestTimeout);
            var start = 0;
            var totalDocuments = 0;
            var fetchedDocuments = 0;
            var solrDocuments = new List<SolrDocument>();
            _applicationUsageLogUpdater.BatchDocumentCount = 0;
            var isReset = false;
            var needToUpdate = 0;
            var solrQueries = new List<ISolrQuery> { new SolrFieldQuery(AppUsageIndex.DocumentSource, sourceData.Source), new SolrHasValueQuery(AppUsageIndex.SourceType).Not() };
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
                            _logger.Info(new LogData { Message = $"Total: [{result.NumberFound}] log's need to be update.", Source = sourceData.Source });
                            isReset = true;
                        }
                        solrDocuments.AddRange(result.Documents);
                        if (solrDocuments.Count >= ApplicationSetting.BunchSize)
                        {
                            UpdateSourceDetailsInBatch(sourceData, solrDocuments, needToUpdate);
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
                    _logger.Error(new LogData { Message = ex.ToString(), Source = sourceData.Source });
                }
            } while (totalDocuments > fetchedDocuments);
            if (solrDocuments.HasItem())
            {
                UpdateSourceDetailsInBatch(sourceData, solrDocuments, needToUpdate);
            }
            else
            {
                _logger.Info(new LogData { Message = "No record found", Source = sourceData.Source, SourceType = sourceData.SourceType });
            }
            _logger.Info(new LogData { Message = "Fetching app usage log's process is complete.", Source = sourceData.Source, SourceType = sourceData.SourceType });
        }

        /// <summary>
        /// Updates the email domains in batch.
        /// </summary>
        /// <param name="sourceDetails">The source details.</param>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <param name="totalDocuments">The total documents.</param>
        private void UpdateSourceDetailsInBatch(SourceData sourceDetails, IEnumerable<SolrDocument> solrDocuments, int totalDocuments)
        {
            foreach (var documents in solrDocuments.Batch(ApplicationSetting.RowsSize))
            {
                try
                {
                    var httpStatus = _applicationUsageLogUpdater.UpdateLog(sourceDetails, documents, totalDocuments);
                    if (httpStatus == HttpStatusCode.OK && !IsSolrCommit)
                    {
                        IsSolrCommit = true;
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(new LogData { Message = ex.ToString(), Source = sourceDetails.Source });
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
