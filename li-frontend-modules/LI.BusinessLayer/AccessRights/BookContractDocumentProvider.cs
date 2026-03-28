using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Book contract document provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IBookContractDocumentProvider" />
    public class BookContractDocumentProvider : BusinessBase, IBookContractDocumentProvider
    {
        #region Member variables
        
        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookContractDocumentProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public BookContractDocumentProvider(string subSiteCode, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the solr documents.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns the solr documents.
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.SolrClient.Query.SolrStartWithQuery.#ctor(System.String,System.String)")]
        public ICollection<SolrDocument> GetSolrDocuments(ICollection<string> accessCodes)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var start = 0;
            var totalDocuments = 0;
            var documentCount = 0;
            var solrDocuments = new List<SolrDocument>();
            do
            {
                var rows = 100;
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Start = start,
                    Rows = rows,
                    Fields = new[] { SearchIndex.Publisher, SearchIndex.AccessCode, SearchIndex.DatePublication, SearchIndex.Source, SearchIndex.BookPrice,SearchIndex.SourceId },
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrMultipleValueFieldQuery(SearchIndex.AccessCode, accessCodes),
                        new SolrStartWithQuery(SearchIndex.AccessCode, DigibiebAccessCode.DigibiebAccessCodePrefix),
                        new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                        new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                        new SolrHasValueQuery(SearchIndex.DatePublication),
                        new SolrRangeQuery<float?>(SearchIndex.BookPrice, 0.01f, null)
                    }
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result?.Documents != null && result.Documents.Count > 0)
                {
                    solrDocuments.AddRange(result.Documents);
                    if (start == 0)
                    {
                        totalDocuments = result.NumberFound;
                    }
                    documentCount = documentCount + result.Documents.Count;
                    start = start + rows;
                }

            } while (totalDocuments > documentCount);
            return solrDocuments;
        }

        #endregion
    }
}
