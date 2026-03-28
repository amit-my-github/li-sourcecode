using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Alternative publication searcher class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAlternativePublicationSearcher" />
    public class AlternativePublicationSearcher : BusinessBase, IAlternativePublicationSearcher
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlternativePublicationSearcher" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public AlternativePublicationSearcher(string subSiteCode, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the excluded document identifier.
        /// </summary>
        /// <value>
        /// The excluded document identifier.
        /// </value>
        public string ExcludedDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the search number query.
        /// </summary>
        /// <value>
        /// The search number query.
        /// </value>
        public string SearchNumberQuery { get; set; }

        #endregion

        #region Methods
        
        /// <summary>
        /// Resets this instance.
        /// </summary>
        public void Reset()
        {
            ExcludedDocumentId = null;
            SearchNumberQuery = null;
        }

        /// <summary>
        /// Executes this instance.
        /// </summary>
        /// <returns>Returns alternative publications.</returns>
        public ICollection<AlternativePublication> Execute()
        {
            List<AlternativePublication> alternativePublication = null;
            if (!string.IsNullOrWhiteSpace(SearchNumberQuery))
            {
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Fields = new[] {SearchIndex.PublicationNumber},
                    OrderBy = new[] {new SortOrder(SearchIndex.PublicationNumber, SortingDirection.Asc)},
                    FilterQueries = new List<ISolrQuery> {new SolrQuery(ConfigurationParameter.SearchVisibilityFilter), new SolrQuery(SearchNumberQuery)}
                };
                if (!string.IsNullOrWhiteSpace(ExcludedDocumentId))
                {
                    queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.Id, ExcludedDocumentId).Not());
                }
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var result = GetAlternativePublications(solrConfiguration, queryBuilder);
                alternativePublication = result.HasItem() ? result.Select(item => new AlternativePublication { PublicationNumber = item.GetValue<string>(SearchIndex.PublicationNumber) }).ToList() :
                null;
            }
            return alternativePublication;
        }

        /// <summary>
        /// Gets the alternative publications.
        /// </summary>
        /// <param name="solrConfiguration">The solr configuration.</param>
        /// <param name="queryBuilder">The query builder.</param>
        /// <returns>
        /// Returns alternative publication document
        /// </returns>
        private List<SolrDocument> GetAlternativePublications(SolrConfiguration solrConfiguration, QueryBuilder queryBuilder)
        {
            var start = 0;
            const int rows = 20;
            var currentCount = 0;
            var totalCount = 0;
            var documents = new List<SolrDocument>();
            do
            {
                queryBuilder.Start = start;
                queryBuilder.Rows = rows;
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result != null && result.Documents.HasItem())
                {
                    documents.AddRange(result.Documents);
                    if (start == 0)
                    {
                        totalCount = result.NumberFound;
                    }
                    currentCount = currentCount + result.Documents.Count;
                    start = start + rows;
                }
                else
                {
                    break;
                }
            } while (totalCount > currentCount);
            return documents;
        }

        #endregion
    }
}