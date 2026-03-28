using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Awareness;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert sender searcher class
    /// </summary>
    public class AlertSenderSearcher : BusinessBase, IAlertSenderSearcher
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The awareness sent repository
        /// </summary>
        private readonly IAwarenessSentRepository _awarenessSentRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AlertSenderSearcher class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="awarenessSentRepository">The awareness sent repository.</param>
        public AlertSenderSearcher(string subSiteCode, ISolrSearcher solrSearcher, IAwarenessSentRepository awarenessSentRepository)
        {
            _awarenessSentRepository = awarenessSentRepository;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion
        
        #region Methods
        
        /// <summary>
        /// Gets the latest awareness run date of alert type.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sources">The sources.</param>
        /// <returns>
        ///  Returns the latest awareness run date of alert type.
        /// </returns>
        public DateTime? GetLatestAwarenessRunDateOfAlertType(int awarenessId, int userId, ICollection<string> sources)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queries = new List<ISolrQuery> { new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, awarenessId.ToString(CultureInfo.InvariantCulture)), new SolrFieldQuery(AwarenessBoxIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)) };
            if (sources.HasItem())
            {
                queries.Add(new SolrMultipleValueFieldQuery(AwarenessBoxIndex.Source, sources));
            }
            var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(queries, QueryOperator.And))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { AwarenessBoxIndex.TimeCreated },
                OrderBy = new[] { new SortOrder(AwarenessBoxIndex.TimeCreated, SortingDirection.Desc) },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return (result?.Documents != null && result.Documents.Count > 0) ? result.Documents[0].GetValue<DateTime?>(AwarenessBoxIndex.TimeCreated) : null;
        }

        /// <summary>
        /// Gets the title information from solr.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <returns>
        /// Returns list of title information.
        /// </returns>
        public ICollection<string> GetTitleInformationFromSolr(int userId, int awarenessId)
        {
            var titles = new List<string>();
            var viewIds = new List<string>();
            var awarenessSentLookupRequest = new AwarenessSentLookupRequest { AlertId = awarenessId, UserId = userId };
            var unsentAwarenessSentViews = _awarenessSentRepository.GetUnsentViewIds(awarenessSentLookupRequest);
            if (unsentAwarenessSentViews != null && unsentAwarenessSentViews.Count > 0)
            {
                viewIds.AddRange(unsentAwarenessSentViews);
            }

            if (viewIds.Count > 0)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queries = new List<ISolrQuery> { new SolrFieldQuery(AwarenessBoxIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)), new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, awarenessId.ToString(CultureInfo.InvariantCulture)) };
                var filterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                    new SolrMultipleValueFieldQuery(AwarenessBoxIndex.ViewId, viewIds) { Operator = QueryOperator.Or }
                };
                var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(queries, QueryOperator.And))
                {
                    Start = 0,
                    Rows = 0,
                    Facet = new FacetParameters
                    {
                        Facets = new ISolrFacet[]
                        {
                            new SolrFacetField(AwarenessBoxIndex.Source)
                        },
                        MinCount = 1,
                        Limit = -1
                    },
                    FilterQueries = filterQueries
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result?.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(AwarenessBoxIndex.Source))
                {
                    titles.AddRange(result.FacetFields[AwarenessBoxIndex.Source].Select(item => item.Key));
                }
            }
            return titles;
        }

        #endregion
    }
}