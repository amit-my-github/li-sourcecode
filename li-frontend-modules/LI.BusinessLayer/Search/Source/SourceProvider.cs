using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Source provider class
    /// </summary>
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
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the source details.
        /// </summary>
        /// <param name="sourceIds">The source ids.</param>
        /// <returns>
        /// Returns the source details from solr.
        /// </returns>
        public ICollection<SolrDocument> GetSourceDetails(ICollection<int> sourceIds)
        {
            var solrDocuments = new List<SolrDocument>();
            if (sourceIds != null && sourceIds.Count > 0)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var start = 0;
                var totalDocuments = 0;
                var documentCount = 0;
                do
                {
                    var queryBuilder = new QueryBuilder(SolrQuery.All)
                    {
                        Start = start,
                        Rows = 100,
                        Fields = new[] { SearchIndex.Source, SearchIndex.SourceId },
                        FilterQueries = new List<ISolrQuery>
                        {
                            new SolrMultipleValueFieldQuery(SearchIndex.SourceId, sourceIds.Select(x => x.ToString(CultureInfo.InvariantCulture))),
                            new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                            new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source)
                        }
                    };
                    var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                    if (result != null && result.Documents != null && result.Documents.Count > 0)
                    {
                        solrDocuments.AddRange(result.Documents);
                        if (start == 0)
                        {
                            totalDocuments = result.NumberFound;
                        }
                        documentCount += result.Documents.Count;
                        start += queryBuilder.Rows.Value;
                    }
                    else
                    {
                        break;
                    }
                } while (totalDocuments > documentCount);
            }
            return solrDocuments;
        }

        /// <summary>
        /// Gets the source identifier by source.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns the source id.
        /// </returns>
        public int? GetSourceIdBySource(string source)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(SearchIndex.Source, source))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.SourceId }
            };
            queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
            queryBuilder.FilterQueries = new Collection<ISolrQuery> { new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source), new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb) };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result.Documents.HasItem() ? result.Documents.FirstOrDefault().GetValue<int?>(SearchIndex.SourceId) : null;
        }

        #endregion
    }
}
