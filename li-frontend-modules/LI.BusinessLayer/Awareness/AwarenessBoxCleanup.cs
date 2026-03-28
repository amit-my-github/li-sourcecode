using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.Data.Repository.Awareness;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using System.Collections.Generic;
using System.Globalization;
using System.Net;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Awareness box cleanup class
    /// </summary>
    public class AwarenessBoxCleanup : BusinessBase, IAwarenessBoxCleanup
    {
        #region Member variables

        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        /// <summary>
        /// The awareness sent repository
        /// </summary>
        private readonly IAwarenessSentRepository _awarenessSentRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessBoxCleanup" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        /// <param name="awarenessSentRepository">The awareness sent repository.</param>
        public AwarenessBoxCleanup(string subSiteCode, ISolrIndexer solrIndexer, IAwarenessSentRepository awarenessSentRepository)
        {
            _solrIndexer = solrIndexer;
            _awarenessSentRepository = awarenessSentRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion
        
        #region Methods

        /// <summary>
        /// Clean unsent documents entries from awareness-box based on user id.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns HTTP status code
        /// </returns>
        public HttpStatusCode RemoveByUserId(int userId)
        {
            HttpStatusCode status;
            var viewIds = new List<string>();
            var alertViewIds = _awarenessSentRepository.GetUnsentViewIds(new AwarenessSentLookupRequest { UserId = userId });
            if (alertViewIds != null && alertViewIds.Count > 0)
            {
                viewIds.AddRange(alertViewIds);
            }

            if (viewIds.Count > 0)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                    new SolrFieldQuery(AwarenessBoxIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)),
                    new SolrMultipleValueFieldQuery(AwarenessBoxIndex.ViewId, viewIds) { Operator = QueryOperator.Or }
                };
                status = _solrIndexer.Delete(solrConfiguration, null, new List<ISolrQuery> { new SolrMultipleCriteriaQuery(queries, QueryOperator.And) });
                if (status == HttpStatusCode.OK)
                {
                    _awarenessSentRepository.RemoveAwarenessSentByUserId(userId);
                }
            }
            else
            {
                status = HttpStatusCode.OK;
            }
            return status;
        }

        /// <summary>
        /// Clean unsent documents entries from awareness-box based on alertId and source.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns HTTP status code
        /// </returns>
        public HttpStatusCode RemoveByAlertId(int alertId, int? userId, string source)
        {
            HttpStatusCode status;
            var viewIds = new List<string>();
            var awarenessSentLookupRequest = new AwarenessSentLookupRequest { AlertId = alertId, UserId = userId };
            if (!string.IsNullOrWhiteSpace(source))
            {
                awarenessSentLookupRequest.Sources.Add(source);
            }
            var alertViewIds = _awarenessSentRepository.GetUnsentViewIds(awarenessSentLookupRequest);
            if (alertViewIds != null && alertViewIds.Count > 0)
            {
                viewIds.AddRange(alertViewIds);
            }

            if (viewIds.Count > 0)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, alertId.ToString(CultureInfo.InvariantCulture)),
                    new SolrMultipleValueFieldQuery(AwarenessBoxIndex.ViewId, viewIds) { Operator = QueryOperator.Or }
                };
                if (userId.HasValue)
                {
                    queries.Add(new SolrFieldQuery(AwarenessBoxIndex.UserId, userId.Value.ToString(CultureInfo.InvariantCulture)));
                }
                if (!string.IsNullOrWhiteSpace(source))
                {
                    queries.Add(new SolrFieldQuery(AwarenessBoxIndex.Source, source));
                }
                status = _solrIndexer.Delete(solrConfiguration, null, new List<ISolrQuery> { new SolrMultipleCriteriaQuery(queries, QueryOperator.And) });
                if (status == HttpStatusCode.OK)
                {
                    _awarenessSentRepository.RemoveAwarenessSentByViewIds(viewIds);
                }
            }
            else
            {
                status = HttpStatusCode.OK;
            }
            return status;
        }
        
        #endregion
    }
}