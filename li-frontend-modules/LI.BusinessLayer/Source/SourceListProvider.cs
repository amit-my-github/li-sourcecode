using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Publisher;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Source
{
    /// <summary>
    /// Source list provider class
    /// </summary>
    public class SourceListProvider : BusinessBase, ISourceListProvider
    {
        #region Member variables

        /// <summary>
        /// The publication titles repository
        /// </summary>
        private readonly IPublicationTitlesRepository _publicationTitlesRepository;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceListProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="publicationTitlesRepository">The publication titles repository.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public SourceListProvider(string subSiteCode, IPublicationTitlesRepository publicationTitlesRepository, ISolrSearcher solrSearcher)
        {
            _publicationTitlesRepository = publicationTitlesRepository;
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the publication display codes.
        /// </summary>
        /// <param name="publicationIds">The publication ids.</param>
        /// <returns>
        /// Returns publication display codes
        /// </returns>
        public ICollection<string> GetPublicationDisplayCodes(ICollection<int> publicationIds)
        {
            var publicationDisplayCodes = new List<string>();
            if (publicationIds != null && publicationIds.Count > 0)
            {
                publicationDisplayCodes.AddRange(_publicationTitlesRepository.GetPublicationDisplayCodes(publicationIds));
            }
            return publicationDisplayCodes;
        }

        /// <summary>
        /// Gets the sources from solr.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns Sources.
        /// </returns>
        public ICollection<string> GetSourcesFromSolr(string publisher)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters { Facets = new ISolrFacet[] { new SolrFacetField(SearchIndex.Source) }, MinCount = 1, Limit = -1, Sort = FacetSortOrder.Index },
                FilterQueries = new List<ISolrQuery> { new SolrFieldQuery(SearchIndex.Publisher, publisher), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source) }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return ParseSearchResult(result);
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>Return the result</returns>
        private static ICollection<string> ParseSearchResult(SolrResult result)
        {
            var sources = new List<string>();
            if (result?.FacetFields != null && result.FacetFields.Count > 0 && result.FacetFields.ContainsKey(SearchIndex.Source))
            {
                var resultSources = result.FacetFields[SearchIndex.Source].Where(item => !string.IsNullOrWhiteSpace(item.Key)).ToList();
                if (resultSources.Count > 0)
                {
                    sources.AddRange(resultSources.Select(x => x.Key).ToList());
                }
            }
            return sources;
        }

        #endregion
    }
}
