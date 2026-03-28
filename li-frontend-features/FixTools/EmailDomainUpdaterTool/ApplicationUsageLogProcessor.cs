using EmailDomainUpdaterTool.Logging;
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
using ApplicationSetting = EmailDomainUpdaterTool.Configuration.ApplicationSetting;

namespace EmailDomainUpdaterTool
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
        /// Processes the specified email domain information.
        /// </summary>
        /// <param name="emailDomainInfo">The email domain information.</param>
        public void Process(EmailDomainInfo emailDomainInfo)
        {
            _logger.Info(new LogData { Message = "Fetching app usage log's process is started.", UserId = emailDomainInfo.UserId.ToString(CultureInfo.InvariantCulture), Email = emailDomainInfo.Email });
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrAppUsageMasterUrl, ApplicationSetting.SolrRequestTimeout);
            var start = 0;
            var totalDocuments = 0;
            var fetchedDocuments = 0;
            var solrDocuments = new List<SolrDocument>();
            _applicationUsageLogUpdater.BatchDocumentCount = 0;
            var isReset = false;
            var needToUpdate = 0;
            var solrQueries = new List<ISolrQuery> { new SolrFieldQuery(AppUsageIndex.UserId, emailDomainInfo.UserId.ToString()), new SolrHasValueQuery(AppUsageIndex.UserEmailAddress).Not() };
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
                            _logger.Info(new LogData { Message = $"Total: [{result.NumberFound}] log's need to be update.", UserId = emailDomainInfo.UserId.ToString(CultureInfo.InvariantCulture) });
                            isReset = true;
                        }
                        solrDocuments.AddRange(result.Documents);
                        if (solrDocuments.Count >= ApplicationSetting.BunchSize)
                        {
                            UpdateEmailDomainsInBatch(emailDomainInfo, solrDocuments, needToUpdate);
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
                    _logger.Error(new LogData { Message = ex.ToString(), UserId = emailDomainInfo.UserId.ToString(CultureInfo.InvariantCulture) });
                }
            } while (totalDocuments > fetchedDocuments);
            if (solrDocuments.HasItem())
            {
                UpdateEmailDomainsInBatch(emailDomainInfo, solrDocuments, needToUpdate);
            }
            else
            {
                _logger.Info(new LogData { Message = "No record found", UserId = emailDomainInfo.UserId.ToString(CultureInfo.InvariantCulture), Email = emailDomainInfo.Email });
            }
            _logger.Info(new LogData { Message = "Fetching app usage log's process is complete.", UserId = emailDomainInfo.UserId.ToString(CultureInfo.InvariantCulture), Email = emailDomainInfo.Email });
        }

        /// <summary>
        /// Updates the email domains in batch.
        /// </summary>
        /// <param name="emailDomainInfo">The email domain information.</param>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <param name="totalDocuments">The total documents.</param>
        private void UpdateEmailDomainsInBatch(EmailDomainInfo emailDomainInfo, IEnumerable<SolrDocument> solrDocuments, int totalDocuments)
        {
            foreach (var documents in solrDocuments.Batch(ApplicationSetting.RowsSize))
            {
                try
                {
                    var httpStatus = _applicationUsageLogUpdater.UpdateLog(emailDomainInfo, documents, totalDocuments);
                    if (httpStatus == HttpStatusCode.OK && !IsSolrCommit)
                    {
                        IsSolrCommit = true;
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(new LogData { Message = ex.ToString(), UserId = emailDomainInfo.UserId.ToString(CultureInfo.InvariantCulture) });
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
