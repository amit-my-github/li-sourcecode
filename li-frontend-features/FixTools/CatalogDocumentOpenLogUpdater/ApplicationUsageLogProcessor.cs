using AutoMapper;
using CatalogDocumentOpenLogUpdater.Logging;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using MoreLinq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using ApplicationSetting = CatalogDocumentOpenLogUpdater.Configuration.ApplicationSetting;

namespace CatalogDocumentOpenLogUpdater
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
        /// Processes the specified catalog document information.
        /// </summary>
        /// <param name="catalogDocumentInformation">The catalog document information.</param>
        public void Process(DataSet catalogDocumentInformation)
        {
            _logger.Info(new LogData { Message = "Fetching app usage log's process is started." });
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrAppUsageMasterUrl, ApplicationSetting.SolrRequestTimeout);
            var start = 0;
            var totalDocuments = 0;
            var fetchedDocuments = 0;
            _applicationUsageLogUpdater.BatchDocumentCount = 0;
            var isReset = false;
            var needToUpdate = 0;
            var solrQueries = new List<ISolrQuery> { new SolrFieldQuery(AppUsageIndex.EventId, EventType.LibraryCatalog.ToString(CultureInfo.InvariantCulture)), new SolrHasValueQuery(AppUsageIndex.Publisher).Not() };
            var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(solrQueries, QueryOperator.And))
            {
                Rows = ApplicationSetting.RowsSize,
                Fields = new[] { AppUsageIndex.Id, AppUsageIndex.CompanyId, AppUsageIndex.DocumentId }
            };
            var catalogDocuments = new List<CatalogDocumentInformation>();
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
                            _logger.Info(new LogData { Message = $"Total: [{result.NumberFound}] log's need to be update." });
                            isReset = true;
                        }

                        foreach (var solrDocument in result.Documents)
                        {
                            var catalogDocument = catalogDocumentInformation.Tables[0].AsEnumerable().FirstOrDefault(dr => dr.Field<int>("CompanyId") == solrDocument.GetValue<int?>(AppUsageIndex.CompanyId) &&
                                                                                                                            string.Equals(dr.Field<string>("DocumentId"),
                                                                                                                                solrDocument.GetValue<string>(AppUsageIndex.DocumentId), StringComparison.OrdinalIgnoreCase));
                            if (catalogDocument != null)
                            {
                                var catalogInformation = new CatalogDocumentInformation
                                {
                                    Department = catalogDocument.Field<string>("Department"),
                                    FunctionArea = catalogDocument.Field<string>("FunctionArea"),
                                    Publisher = catalogDocument.Field<string>("Publisher"),
                                    UserId = catalogDocument.Field<int?>("UserID"),
                                    LanguageCode = catalogDocument.Field<string>("LanguageCode"),
                                    CompanyId = catalogDocument.Field<int>("CompanyId"),
                                    Id = solrDocument.GetValue<string>(AppUsageIndex.Id)
                                };
                                catalogDocuments.Add(catalogInformation);
                            }
                        }
                        if (catalogDocuments.Count >= ApplicationSetting.BunchSize)
                        {
                            UpdateDocumentsInBatch(catalogDocuments, needToUpdate);
                            catalogDocuments.Clear();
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
            if (catalogDocuments.HasItem())
            {
                UpdateDocumentsInBatch(catalogDocuments, needToUpdate);
            }
            _logger.Info(new LogData { Message = "Fetching app usage log's process is complete." });
        }

        /// <summary>
        /// Updates the documents in batch.
        /// </summary>
        /// <param name="catalogDocuments">The catalogDocuments.</param>
        /// <param name="totalDocuments">The total documents.</param>
        private void UpdateDocumentsInBatch(IEnumerable<CatalogDocumentInformation> catalogDocuments, int totalDocuments)
        {
            foreach (var documents in catalogDocuments.Batch(ApplicationSetting.RowsSize))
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
            _solrIndexer.Commit(new SolrConfiguration(ApplicationSetting.SolrAppUsageMasterUrl, ApplicationSetting.SolrRequestTimeout));
            _logger.Info(new LogData { Message = "Solr commit process is completed" });
        }

        #endregion
    }
}