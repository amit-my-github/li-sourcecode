using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Library.Data;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Library;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Library
{
    /// <summary>
    /// Document searcher class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ILibraryBookTitleSearcher" />
    public class LibraryBookTitleSearcher : BusinessBase, ILibraryBookTitleSearcher
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LibraryBookTitleSearcher" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public LibraryBookTitleSearcher(string subSiteCode, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the library book title ids.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        public ICollection<int?> GetLibraryBookTitleIds(LibraryBookTitleSearchRequest request)
        {
            var sourceIds = new List<int?>();
            var filters = GetSolrFilterQueries(request, string.Empty);
            var solrResult = GetSolrResults(filters, request, null, false);
            if (solrResult?.Documents != null && solrResult.Documents.Count > 0)
            {
                sourceIds = solrResult.Documents.Select(x => x.GetValue<int?>(SearchIndex.SourceId)).ToList();
            }
            return sourceIds;
        }

        /// <summary>
        /// Gets the library book titles.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="publisher"></param>
        /// <returns>
        /// Returns library books details
        /// </returns>
        public ICollection<LibraryBook> GetLibraryBookTitles(LibraryBookTitleSearchRequest request, string publisher)
        {
            var libraryBooks = new List<LibraryBook>();
            var filters = GetSolrFilterQueries(request, publisher);
            var solrResult = GetSolrResults(filters, request, null, false);
            if (solrResult?.Documents != null && solrResult.Documents.Count > 0)
            {
                libraryBooks.AddRange(from document in solrResult.Documents
                                      select new LibraryBook
                                      {
                                          SourceId = document.GetValue<int?>(SearchIndex.SourceId),
                                          Source = document.GetValue<string[]>(SearchIndex.Source)[0],
                                          Publisher = document.GetValue<string>(SearchIndex.Publisher),
                                          Isbn = document.GetValue<string>(SearchIndex.IsbnIssn),
                                          Title = document.GetValue<string>(SearchIndex.TitleText),
                                          Author = document.GetValue<string[]>(SearchIndex.Authors).HasItem() ? string.Join(",", document.GetValue<string[]>(SearchIndex.Authors)) : ""
                                      });
            }
            return libraryBooks;
        }

        /// <summary>
        /// Gets the library books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="publisher">The publisher.</param>
        /// <param name="queryFilters">The query filters.</param>
        /// <param name="facets">The facets.</param>
        /// <param name="isExport">if set to <c>true</c> then is export.</param>
        /// <returns>
        /// Returns the library books.
        /// </returns>
        public SolrResult GetLibraryBooks(LibraryBookTitleSearchRequest request, string publisher, ICollection<ISolrQuery> queryFilters, ICollection<ISolrFacet> facets, bool isExport)
        {
            var filters = GetSolrFilterQueries(request, publisher);
            if (queryFilters.HasItem())
            {
                filters.AddRange(queryFilters);
            }
            return GetSolrResults(filters, request, facets, isExport);
        }

        /// <summary>
        /// Gets the solr results.
        /// </summary>
        /// <param name="filters">The filters.</param>
        /// <param name="request">The request.</param>
        /// <param name="facets">The facets.</param>
        /// <param name="isExport">if set to <c>true</c> then is export.</param>
        /// <returns>Returns the solr results.</returns>
        private SolrResult GetSolrResults(ICollection<ISolrQuery> filters, LibraryBookTitleSearchRequest request, ICollection<ISolrFacet> facets, bool isExport)
        {
            var queryConstructor = new QueryConstructor();
            var solrFixedParameters = SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            if (!string.IsNullOrWhiteSpace(request.SearchText) && !LibraryHelper.IsIsbn(request.SearchText))
            {
                queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = request.SearchText, QueryWithoutRanking = true, Language = UiCultureCode }, SubSiteCode);
            }
            var queryBuilder = new QueryBuilder(string.IsNullOrWhiteSpace(queryConstructor.Query) ? SolrQuery.All : new SolrMultipleCriteriaQuery(new ISolrQuery[] { new SolrQuery("_query_:\"{!lithes df=$authorField q.op=AND v=$authorQuery}\""), new SolrQuery(queryConstructor.Query) }, QueryOperator.Or))
            {
                Start = request.StartOffset,
                Rows = isExport ? request.SourceIds.Count : ConfigurationParameter.PageSizeForAdminModule,
                OrderBy = new[] { new SortOrder(SearchIndex.SortNumber) },
                Fields = new[] { SearchIndex.SourceId, SearchIndex.Source, SearchIndex.Publisher, SearchIndex.IsbnIssn, SearchIndex.Authors, SearchIndex.TitleText }
            };
            if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
            {
                SetExtraParams(request.SearchText, queryBuilder, queryConstructor);
            }
            if (!string.IsNullOrWhiteSpace(solrFixedParameters))
            {
                queryBuilder.ParseQueryString(solrFixedParameters);
            }
            queryBuilder.ExcludedFilterQueries = new List<ISolrQuery>
            {
                new SolrQuery("*")
            };
            if (filters.HasItem())
            {
                if (queryBuilder.FilterQueries == null)
                {
                    queryBuilder.FilterQueries = new List<ISolrQuery>();
                }
                queryBuilder.FilterQueries.AddRange(filters);
            }
            if (facets.HasItem())
            {
                queryBuilder.Facet = new FacetParameters { Facets = new List<ISolrFacet>() };
                queryBuilder.Facet.Facets.AddRange(facets);
                queryBuilder.Facet.MinCount = 1;
                queryBuilder.Facet.Limit = -1;
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result;
        }

        /// <summary>
        /// Sets the extra parameters.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="queryConstructor">The query constructor.</param>
        private static void SetExtraParams(string searchText, QueryBuilder queryBuilder, QueryConstructor queryConstructor)
        {
            if (queryBuilder.ExtraParams == null)
            {
                queryBuilder.ExtraParams = new List<KeyValuePair<string, string>>();
            }
            if (queryConstructor?.QueryParameters?.Count > 0)
            {
                queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("authorQuery", searchText));
                queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
            }
        }

        /// <summary>
        /// Generates the solr filter queries.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="publisher"></param>
        /// <returns>
        /// Returns solr filter queries
        /// </returns>
        private static ICollection<ISolrQuery> GetSolrFilterQueries(LibraryBookTitleSearchRequest request, string publisher)
        {
            List<ISolrQuery> solrFilters = new List<ISolrQuery>()
            {
                new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
            };
            if (LibraryHelper.IsIsbn(request.SearchText))
            {
                solrFilters.Add(new SolrFieldQuery(SearchIndex.IsbnIssn, request.SearchText));
            }
            if (request.Titles.Count > 0)
            {
                solrFilters.Add(new SolrMultipleValueFieldQuery(SearchIndex.Source, request.Titles) { Operator = QueryOperator.Or });
            }
            if (request.SourceIds.Count > 0)
            {
                solrFilters.Add(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, request.SourceIds.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture)).ToList()) { Operator = QueryOperator.Or });
            }
            if (!string.IsNullOrWhiteSpace(publisher))
            {
                solrFilters.Add(new SolrFieldQuery(SearchIndex.Publisher, publisher));
            }
            return solrFilters;
        }

        #endregion
    }
}
