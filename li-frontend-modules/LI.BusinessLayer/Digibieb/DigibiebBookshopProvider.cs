using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Library;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Library;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Digibieb;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Digibieb
{

    /// <summary>
    /// Digibieb bookshop provider class
    /// </summary>
    public class DigibiebBookshopProvider : BusinessBase, IDigibiebBookshopProvider
    {
        #region Member variables

        /// <summary>
        /// The digibieb unit of work
        /// </summary>
        private readonly IDigibiebUnitOfWork _digibiebUnitOfWork;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The text search
        /// </summary>
        private string _textSearch;

        /// <summary>
        /// The authorize
        /// </summary>
        private readonly IAuthorizer _authorizer;

        /// <summary>
        /// The library book parser
        /// </summary>
        private readonly ILibraryBookParser _libraryBookParser;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly Logging.ILogger _logger;

        /// <summary>
        /// The digibieb navigation parser
        /// </summary>
        private readonly IDigibiebNavigationParser _digibiebNavigationParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebBookshopProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="digibiebUnitOfWork">The digibieb unit of work.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="authorizer">The authorize.</param>
        /// <param name="libraryBookParser">The library book parser.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="digibiebNavigationParser">The digibieb navigation parser.</param>
        public DigibiebBookshopProvider(string subSiteCode, IDigibiebUnitOfWork digibiebUnitOfWork, ISolrSearcher solrSearcher, IAuthorizer authorizer, ILibraryBookParser libraryBookParser, Logging.ILogger logger, IDigibiebNavigationParser digibiebNavigationParser)
        {
            _solrSearcher = solrSearcher;
            _digibiebUnitOfWork = digibiebUnitOfWork;
            _authorizer = authorizer;
            _libraryBookParser = libraryBookParser;
            _logger = logger;
            _digibiebNavigationParser = digibiebNavigationParser;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _libraryBookParser.SubSiteCode = subSiteCode;
            _authorizer.SubSiteCode = subSiteCode;
            _digibiebNavigationParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _libraryBookParser.UiCultureCode = uiCultureCode;
            _authorizer.UiCultureCode = uiCultureCode;
            _digibiebNavigationParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the buy able books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns digibieb navigation and books list
        /// </returns>
        public DigibiebBookshopResponse GetBooks(DigibiebBookshopRequest request)
        {
            if (request == null) return null;
            _digibiebUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            return GetResponse(request);
        }

        /// <summary>
        /// Gets the book.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Gets the book
        /// </returns>
        public DigibiebBookshopResponse GetBook(string isbn, int companyId, int userId)
        {
            DigibiebBookshopResponse response = new DigibiebBookshopResponse();
            if (string.IsNullOrWhiteSpace(isbn)) return null;
            var digibiebAccessCodes = _digibiebUnitOfWork.AccessCodeRepository.GetDigibiebAccessCodes();
            if (!_authorizer.AuthorizeShopOwnerAccess(userId, companyId))
            {
                response = new DigibiebBookshopResponse
                {
                    Status = LibraryBookResponseStatus.NoAccess
                };
                return response;
            }
            _digibiebUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var solrResult = GetBookDetails(isbn);
            if (solrResult.Documents.HasItem())
            {
                var sourceId = solrResult.Documents[0].GetValue<int?>(SearchIndex.SourceId);
                response.TotalCount = solrResult.NumberFound;
                _libraryBookParser.Reset();
                _libraryBookParser.IsSubSiteCheckRequired = true;
                _libraryBookParser.GetBooks(companyId, sourceId);
                var companyAccessCode = _digibiebUnitOfWork.CompanyAccessRepository.GetAssignedDigibiebAccessCodesByCompany(companyId);
                _libraryBookParser.Parse(companyId, solrResult, response, digibiebAccessCodes, companyAccessCode, null);
            }
            return response;
        }

        /// <summary>
        /// Gets the buy able books response.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Digibieb bookshop response
        /// </returns>
        private DigibiebBookshopResponse GetResponse(DigibiebBookshopRequest request)
        {
            var response = new DigibiebBookshopResponse
            {
                CompanyName = _digibiebUnitOfWork.CompanyRepository.GetCompanyNameById(request.CompanyId)
            };
            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                _textSearch = request.SearchText.Trim();
            }
            _libraryBookParser.Reset();
            _libraryBookParser.GetBooks(request.CompanyId, null);
            var filters = GetSolrFilterQueries(request);
            var facets = GetSolrFacetsQueries();
            var solrResult = GetSolrResults(request.StartOffset, filters, facets, request.Sort);
            if (!string.IsNullOrWhiteSpace(_textSearch))
            {
                LogBookSearch(request);
            }
            if (solrResult?.NumberFound > 0)
            {
                response.TotalCount = solrResult.NumberFound;
                var companyAccessCode = _digibiebUnitOfWork.CompanyAccessRepository.GetAssignedDigibiebAccessCodesByCompany(request.CompanyId);
                _libraryBookParser.Parse(request.CompanyId, solrResult, response, null, companyAccessCode, null);
                if (_digibiebNavigationParser.GroupSortingPriority.Count == 0)
                {
                    SetGroupSortingPriority();
                }
                var navigationParseResult = _digibiebNavigationParser.Parse(solrResult);
                if (navigationParseResult?.NavigationGroups != null && navigationParseResult.NavigationGroups.Count > 0)
                {
                    response.NavigationGroup.AddRange(navigationParseResult.NavigationGroups.OrderBy(x => x.SortingPriority).ToList());
                }
            }
            return response;
        }

        /// <summary>
        /// Logs the book title search text.
        /// </summary>
        /// <param name="request">The request.</param>
        private void LogBookSearch(DigibiebBookshopRequest request)
        {
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.TextSearchInLibraryBookshop,
                UserId = request.UserId,
                SearchText = request.SearchText.Trim(),
                Timestamp = DateTime.Now,
                LanguageCode = UiCultureCode
            };
            _logger.LogApplicationUsage(logRequestData);
        }

        /// <summary>
        /// Gets the solr facets queries.
        /// </summary>
        /// <returns>
        /// Returns solr facets
        /// </returns>
        private ICollection<ISolrFacet> GetSolrFacetsQueries()
        {
            var facets = new List<ISolrFacet>();
            facets.AddRange(DigibiebNavigationUtility.GetAllNavigationFilter());
            if (_libraryBookParser.BooksPurchasedFromShop.HasItem())
            {
                facets.Add(new SolrJsonFacet(DigibiebShopFilterType.PurchasedBooks, JsonFacetType.Query)
                {
                    QueryFacetParameters = new JsonQueryFacetParameters(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, _libraryBookParser.BooksPurchasedFromShop.Where(x => x.HasValue).Select(x => x.Value.ToString(CultureInfo.InvariantCulture))))
                });
            }
            return facets;
        }

        /// <summary>
        /// Gets the solr results.
        /// </summary>
        /// <param name="start">The start.</param>
        /// <param name="filters">The filters.</param>
        /// <param name="facets">The facets.</param>
        /// <param name="sortBy">The sort by.</param>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private SolrResult GetSolrResults(int start, ICollection<ISolrQuery> filters, ICollection<ISolrFacet> facets, string sortBy)
        {
            var queryConstructor = new QueryConstructor();
            var solrFixedParameters = SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            if (!string.IsNullOrWhiteSpace(_textSearch) && !LibraryHelper.IsIsbn(_textSearch))
            {
                queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = _textSearch, QueryWithoutRanking = true, Language = UiCultureCode }, SubSiteCode);
            }
            var queryBuilder = new QueryBuilder(string.IsNullOrWhiteSpace(queryConstructor.Query) ? SolrQuery.All : new SolrMultipleCriteriaQuery(new ISolrQuery[] { new SolrQuery("_query_:\"{!lithes df=$authorField q.op=AND v=$authorQuery}\""), new SolrQuery(queryConstructor.Query) }, QueryOperator.Or))
            {
                Start = start,
                Rows = ConfigurationParameter.PageSizeForAdminModule,
                Fields = new[] { SearchIndex.AccessCode, SearchIndex.Publisher, SearchIndex.Source, SearchIndex.TitleText, SearchIndex.IsbnIssn, SearchIndex.Authors, SearchIndex.SummaryText, SearchIndex.BookPrice, SearchIndex.Id, SearchIndex.SourceId },
                OrderBy = new List<SortOrder>()
            };
            queryBuilder.OrderBy.AddRange(SortOrderMapper.GetMapping(!string.IsNullOrWhiteSpace(sortBy) ? sortBy : LibrarySortOrder.SourceTitle));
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
                queryBuilder.Facet = new FacetParameters { Facets = facets, MinCount = 1, Limit = -1 };
            }
            if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
            {
                SetExtraParams(queryBuilder, queryConstructor);
            }
            if (!string.IsNullOrWhiteSpace(solrFixedParameters))
            {
                queryBuilder.ParseQueryString(solrFixedParameters);
            }
            if (LibraryHelper.IsIsbn(_textSearch))
            {
                queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.IsbnIssn, _textSearch));
            }
            queryBuilder.ExcludedFilterQueries = new List<ISolrQuery>
            {
                new SolrQuery("*")
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result;
        }

        /// <summary>
        /// Gets the book information from solr.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private SolrResult GetBookDetails(string isbn)
        {
            SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.AccessCode, SearchIndex.Publisher, SearchIndex.Source, SearchIndex.TitleText, SearchIndex.IsbnIssn, SearchIndex.Authors, SearchIndex.SummaryText, SearchIndex.BookPrice, SearchIndex.SourceId },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(new ISolrQuery[] {new SolrFieldQuery(SearchIndex.IsbnIssn, isbn), new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source), new SolrRangeQuery<float?>(SearchIndex.BookPrice, 0, null)}, QueryOperator.And)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result;
        }

        /// <summary>
        /// Sets the extra parameters.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="queryConstructor">The query constructor.</param>
        private void SetExtraParams(QueryBuilder queryBuilder, QueryConstructor queryConstructor)
        {
            if (queryBuilder.ExtraParams == null)
            {
                queryBuilder.ExtraParams = new List<KeyValuePair<string, string>>();
            }
            if (queryConstructor?.QueryParameters?.Count > 0)
            {
                queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("authorQuery", _textSearch));
                queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
            }
        }

        /// <summary>
        /// Generates the solr filter queries.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns solr filter queries
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.SolrClient.Query.SolrStartWithQuery.#ctor(System.String,System.String)")]
        private ICollection<ISolrQuery> GetSolrFilterQueries(DigibiebBookshopRequest request)
        {
            List<ISolrQuery> solrFilters = !string.IsNullOrWhiteSpace(request.IsbnIssn)
                ? new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(new ISolrQuery[] {new SolrMultipleValueFieldQuery(SearchIndex.IsbnIssn, request.IsbnIssn), new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source), new SolrRangeQuery<float?>(SearchIndex.BookPrice, 0, null)}, QueryOperator.And)
                }
                : new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(new ISolrQuery[] {new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source), new SolrRangeQuery<float?>(SearchIndex.BookPrice, 0, null)}, QueryOperator.And)
                };
            var filters = NavigationUtility.ParseNavigation(request.NavigationFilters);
            if (filters != null && filters.Count > 0)
            {
                foreach (var item in filters.Where(item => item.Value != null))
                {
                    var filter = new List<ISolrQuery>();
                    var navigationFilter = DigibiebNavigationUtility.GetFilter(item.Value, _libraryBookParser.BooksPurchasedFromShop);
                    if (navigationFilter != null)
                    {
                        filter.Add(navigationFilter);
                    }
                    if (filter.Count > 0)
                    {
                        solrFilters.Add(new SolrMultipleCriteriaQuery(filter, QueryOperator.Or));
                    }
                }
            }
            return solrFilters;
        }

        /// <summary>
        /// Sets the navigation group sorting priority.
        /// </summary>
        private void SetGroupSortingPriority()
        {
            _digibiebNavigationParser.GroupSortingPriority.Add(DigibiebShopFilterType.PurchasedBooks, 1);
            _digibiebNavigationParser.GroupSortingPriority.Add(SearchIndex.Publisher, 2);
            _digibiebNavigationParser.GroupSortingPriority.Add(SearchIndex.LawArea, 3);
            _digibiebNavigationParser.GroupSortingPriority.Add(CustomNavigations.PublicationDate, 4);
            _digibiebNavigationParser.GroupSortingPriority.Add(DigibiebShopFilterType.RecentlyAdded, 5);
            _digibiebNavigationParser.GroupSortingPriority.Add(CustomNavigations.PublicationYearGroup, 6);
            _digibiebNavigationParser.GroupSortingPriority.Add(CustomNavigations.PublicationDateYear, 7);
        }

        #endregion
    }
}


