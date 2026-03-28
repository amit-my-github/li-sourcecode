using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    ///  SourceProvider class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISourceProvider" />
    public class SourceProvider : BusinessBase, ISourceProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public SourceProvider(string subSiteCode, ISolrSearcher solrSearcher)
        {
            SubSiteCode = subSiteCode;
            _solrSearcher = solrSearcher;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="publisherName">Name of the publisher.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return the sources</returns>
        public ICollection<string> GetSources(string publisherName, int userId)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters { Facets = new ISolrFacet[] { new SolrFacetField(SearchIndex.Source) }, MinCount = 1, Limit = -1 },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                    new SolrFieldQuery(SearchIndex.Publisher, publisherName),
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return ParseResult(result);
        }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="sourceTypes">The source types.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Return the sources
        /// </returns>
        public ICollection<string> GetSources(ICollection<string> sourceTypes, int userId, ICollection<string> accessCodes)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 0,
                Facet = new FacetParameters { Facets = new ISolrFacet[] { new SolrFacetField(SearchIndex.Source) }, MinCount = 1, Limit = -1 },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                }
            };
            if (sourceTypes.HasItem())
            {
                queryBuilder.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceType, sourceTypes) { Operator = QueryOperator.Or });
            }
            if (accessCodes.HasItem())
            {
                queryBuilder.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, accessCodes) { Operator = QueryOperator.Or });
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return ParseResult(result);
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>Return the result</returns>
        private static ICollection<string> ParseResult(SolrResult result)
        {
            var parseResult = new List<string>();
            if (result != null && result.FacetFields != null && result.FacetFields.Count > 0 && result.FacetFields.ContainsKey(SearchIndex.Source))
            {
                var sources = result.FacetFields[SearchIndex.Source].Where(item => !string.IsNullOrWhiteSpace(item.Key)).ToList();
                if (sources.Any())
                {
                    return sources.Select(keyValuePair => keyValuePair.Key).ToList();
                }
            }
            return parseResult;
        }
        
        #endregion
    }
}
