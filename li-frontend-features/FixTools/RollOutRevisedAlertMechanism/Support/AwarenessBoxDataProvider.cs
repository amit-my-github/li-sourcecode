using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using RollOutRevisedAlertMechanism.Data;
using RollOutRevisedAlertMechanism.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ApplicationSetting = RollOutRevisedAlertMechanism.Configuration.ApplicationSetting;

namespace RollOutRevisedAlertMechanism.Support
{
    /// <summary>
    /// Awareness box data provider class
    /// </summary>
    /// <seealso cref="RollOutRevisedAlertMechanism.Support.IAwarenessBoxDataProvider" />
    public class AwarenessBoxDataProvider : IAwarenessBoxDataProvider
    {
        #region Member variables
        
        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessBoxDataProvider"/> class.
        /// </summary>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="logger">The logger.</param>
        public AwarenessBoxDataProvider(ISolrSearcher solrSearcher, ILogger logger)
        {
            _solrSearcher = solrSearcher;
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the user identifiers.
        /// </summary>
        /// <returns>
        /// Returns user identifiers
        /// </returns>
        public ICollection<int> GetUserIds()
        {
            _logger.Info(new LogData { Message = "Getting user identifiers for migration." });
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrAwarenessBoxUrlMaster, ApplicationSetting.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters
                {
                    Facets = new ISolrFacet[] {new SolrFacetField(AwarenessBoxIndex.UserId)},
                    Sort = FacetSortOrder.Index,
                    MinCount = 1,
                    Limit = -1
                },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                    new SolrHasValueQuery(AwarenessBoxIndex.ViewId).Not()
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            var userIds = result?.FacetFields != null && result.FacetFields.Count > 0 && result.FacetFields.ContainsKey(AwarenessBoxIndex.UserId) ? result.FacetFields[AwarenessBoxIndex.UserId].Select(item => Convert.ToInt32(item.Key, CultureInfo.InvariantCulture)).ToList() : new List<int>();
            _logger.Info(new LogData { Message = $"Total {userIds.Count} user(s) found for migration. " });
            return userIds;
        }

        /// <summary>
        /// Gets the unsent awareness box documents.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns unsent awareness box documents
        /// </returns>
        public ICollection<AwarenessBoxDocument> GetUnsentAwarenessBoxDocuments(int userId)
        {
            _logger.Info(new LogData { Message = "Fetching unsent awareness-box documents process start.", UserId = userId});
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.SolrAwarenessBoxUrlMaster, ApplicationSetting.SolrRequestTimeout);
            var documents = new List<SolrDocument>();
            var start = 0;
            var totalDocuments = 0;
            var fetchedDocuments = 0;
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(AwarenessBoxIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)))
            {
                Rows = ApplicationSetting.BunchSize,
                Fields = new[] { AwarenessBoxIndex.Id, AwarenessBoxIndex.AwarenessId, AwarenessBoxIndex.UserId, AwarenessBoxIndex.Source },
                FilterQueries = new List<ISolrQuery> {
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                    new SolrHasValueQuery(AwarenessBoxIndex.ViewId).Not()
                }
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
                _logger.Info(new LogData {Message = $"Fetching unsent awareness-box documents process : {fetchedDocuments} / {totalDocuments} = {fetchedDocuments * 100 / totalDocuments}%.", UserId = userId});
            } while (totalDocuments > fetchedDocuments);

            _logger.Info(new LogData {Message = "Fetching unsent awareness-box documents process complete.", UserId = userId});
            return ParseAwarenessBoxDocuments(documents);
        }

        /// <summary>
        /// Parses the awareness box documents.
        /// </summary>
        /// <param name="documents">The documents.</param>
        /// <returns>
        /// Returns unsent awareness box documents
        /// </returns>
        private static ICollection<AwarenessBoxDocument> ParseAwarenessBoxDocuments(ICollection<SolrDocument> documents)
        {
            var unsentDocuments = new List<AwarenessBoxDocument>();
            if (documents.Count > 0)
            {
                var validDocuments = documents.Select(
                    document => new AwarenessBoxDocument
                    {
                        Id = document.GetValue<string>(AwarenessBoxIndex.Id),
                        UserId = document.GetValue<int?>(AwarenessBoxIndex.UserId) ?? 0,
                        AlertId = document.GetValue<int?>(AwarenessBoxIndex.AwarenessId) ?? 0,
                        Source = document.GetValue<string>(AwarenessBoxIndex.Source)
                    }).Where(awarenessItems => awarenessItems.UserId > 0 && awarenessItems.AlertId > 0).ToList();
                if (validDocuments.Any())
                {
                    unsentDocuments.AddRange(validDocuments);
                }
            }
            return unsentDocuments;
        }

        #endregion
    }
}
