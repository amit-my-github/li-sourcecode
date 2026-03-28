using FixSearchSuggestionLogTool.Logging;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System.Collections.Generic;
using ApplicationSetting = FixSearchSuggestionLogTool.Configuration.ApplicationSetting;

namespace FixSearchSuggestionLogTool.Support
{
    /// <summary>
    /// Application usage log provider class
    /// </summary>
    /// <seealso cref="IApplicationUsageLogProvider" />
    public class ApplicationUsageLogProvider : IApplicationUsageLogProvider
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

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationUsageLogProvider"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public ApplicationUsageLogProvider(ILogger logger, ISolrSearcher solrSearcher)
        {
            _logger = logger;
            _solrSearcher = solrSearcher;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Provides the specified category.
        /// </summary>
        /// <param name="category">The category.</param>
        /// <returns>
        /// Returns usage log identifiers based on the category
        /// </returns>
        public ICollection<string> Provide(string category)
        {
            var usageLogIdentifiers = new List<string>();
            _logger.Info(new LogData { Message = $"Fetching application usage log(s) for [CATEGORY={category}] process start." });
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.LoggingMasterSolrInstanceUrl, ApplicationSetting.SolrRequestTimeout);
            var documents = new List<SolrDocument>();
            var start = 0;
            var totalDocuments = 0;
            var fetchedDocuments = 0;
            var queries = new List<ISolrQuery> {new SolrFieldQuery(AppUsageIndex.EventId, EventType.AutoCompleteUsageLog.ToString()), string.IsNullOrWhiteSpace(category) ? new SolrHasValueQuery("Category_AC").Not() : new SolrFieldQuery("Category_AC", category)};
            var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(queries, QueryOperator.And))
            {
                Rows = ApplicationSetting.BunchSize,
                Fields = new[] { AppUsageIndex.Id }
            };
            do
            {
                queryBuilder.Start = start;
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result?.Documents == null || result.Documents.Count == 0 || result.NumberFound == 0)
                {
                    break;
                }
                documents.AddRange(result.Documents);
                if (start == 0)
                {
                    totalDocuments = result.NumberFound;
                }
                fetchedDocuments += result.Documents.Count;
                start += ApplicationSetting.BunchSize;
            } while (totalDocuments > fetchedDocuments);
            
            if (documents.Count > 0)
            {
                documents.ForEach(x => usageLogIdentifiers.Add(x.GetValue<string>(AppUsageIndex.Id)));
                _logger.Info(new LogData { Message = $"Total {documents.Count} application usage log(s) found of [CATEGORY={category}] to update." });
            }
            else
            {
                _logger.Info(new LogData { Message = $"No record found for [CATEGORY={category}]" });
            }
            _logger.Info(new LogData { Message = $"Fetching application usage log(s) for [CATEGORY={category}] complete." });
            return usageLogIdentifiers;
        }
        
        #endregion
    }
}
