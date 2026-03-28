using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Documents;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Document
{
    /// <summary>
    /// Document visited provider class
    /// </summary>
    public class DocumentVisitedProvider : BusinessBase, IDocumentVisitedProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentVisitedProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public DocumentVisitedProvider(string subSiteCode, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the visited documents.
        /// </summary>
        /// <param name="documentVisitedRequest">The document visited request.</param>
        /// <returns>Returns list visited documents</returns>
        public ICollection<string> GetVisitedDocuments(DocumentVisitedRequest documentVisitedRequest)
        {
            if (documentVisitedRequest != null && documentVisitedRequest.UserId > 0 && documentVisitedRequest.Documents.HasItem())
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var fieldQuery = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AppUsageIndex.UserId, documentVisitedRequest.UserId.ToString(CultureInfo.InvariantCulture))
                };
                var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(fieldQuery, QueryOperator.And))
                {
                    Rows = 0,
                    Facet = new FacetParameters
                    {
                        Limit = -1,
                        MinCount = 1,
                        Facets = new ISolrFacet[] { new SolrFacetField(AppUsageIndex.DocumentId) }
                    },
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrFieldQuery(AppUsageIndex.EventId, EventType.VisitedDocument.ToString(CultureInfo.InvariantCulture)),
                        new SolrNoCacheQuery(new SolrMultipleValueFieldQuery(AppUsageIndex.DocumentId, documentVisitedRequest.Documents)),
                        new SolrRangeQuery<string>(AppUsageIndex.Timestamp, "NOW/DAY", null)
                    }
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                return result != null && result.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(AppUsageIndex.DocumentId) ? result.FacetFields[AppUsageIndex.DocumentId].Select(item => item.Key).ToList() : new List<string>();
            }
            return new List<string>();
        }

        #endregion
    }
}