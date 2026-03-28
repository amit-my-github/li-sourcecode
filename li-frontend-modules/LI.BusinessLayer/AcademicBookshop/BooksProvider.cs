using LI.BusinessLayer.AcademicBookshop.Navigation;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.Library;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.AcademicBookshop;
using LI.Core.Extensions;
using LI.Core.Globalization;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop;
using LI.Model.BusinessModel.AcademicBookshop.Navigation;
using LI.Resources.Localization;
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

namespace LI.BusinessLayer.AcademicBookshop
{

    /// <summary>
    /// Bookshop provider class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IBooksProvider" />
    public class BooksProvider : BusinessBase, IBooksProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The navigation parser
        /// </summary>
        private readonly INavigationParser _navigationParser;

        /// <summary>
        /// The solr document parser
        /// </summary>
        private readonly ISolrDocumentParser _solrDocumentParser;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly Logging.ILogger _logger;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The filter path
        /// </summary>
        private string _filterPath;

        /// <summary>
        /// The bookshop unit of work
        /// </summary>
        private readonly IBookshopProviderUnitOfWork _bookshopProviderUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebBookshopProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="navigationParser">The academic bookshop navigation parser.</param>
        /// <param name="solrDocumentParser">The solr document parser.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="bookshopProviderUnitOfWork">The bookshop provider unit of work.</param>
        public BooksProvider(string subSiteCode, ISolrSearcher solrSearcher, INavigationParser navigationParser, ISolrDocumentParser solrDocumentParser, ISubSiteInformation subSiteInformation, Logging.ILogger logger, IBookshopProviderUnitOfWork bookshopProviderUnitOfWork)
        {
            _solrSearcher = solrSearcher;
            _navigationParser = navigationParser;
            _solrDocumentParser = solrDocumentParser;
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            _bookshopProviderUnitOfWork = bookshopProviderUnitOfWork;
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
            _navigationParser.SubSiteCode = subSiteCode;
            _solrDocumentParser.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _navigationParser.UiCultureCode = uiCultureCode;
            _solrDocumentParser.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the academic books for sale.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns academic books for university users.
        /// </returns>
        public BooksResponse GetAcademicBooks(BooksRequest request)
        {
            if (request == null) return null;
            var response = new BooksResponse();
            var publishers = _bookshopProviderUnitOfWork.PublisherRepository.GetPublishersForAcademicBookshop();
            if (publishers.HasItem())
            {
                var isbns = new List<string>();
                var userAffiliationData = _bookshopProviderUnitOfWork.AppUserRepository.GetAffiliationTypeOfUser(request.UserId);
                var isUniversityUser = string.Equals(userAffiliationData.CompanyType, CompanyType.University, StringComparison.OrdinalIgnoreCase);
                var isAlumniCompanyUser = string.Equals(userAffiliationData.CompanyType, CompanyType.Alumni, StringComparison.OrdinalIgnoreCase);
                var universityUserType = GetUniversityUserType(userAffiliationData);
                var openAccessBooks = _bookshopProviderUnitOfWork.OpenAccessBookRepository.GetOpenAccessBooks(universityUserType);
                if (openAccessBooks.HasItem())
                {
                    isbns = openAccessBooks.DistinctBy(x => x.Isbn).Select(x => x.Isbn).ToList();
                }
                var filters = GetSolrFilterQueries(request, publishers, isbns);
                var facets = GetSolrFacetsQueries();
                var solrResult = GetSolrResults(request.StartOffset, filters, facets, request.Sort, request.SearchText);
                if (solrResult?.NumberFound > 0)
                {
                    response.TotalCount = solrResult.NumberFound;
                    var books = ParseSolrResult(solrResult.Documents, openAccessBooks, universityUserType, isUniversityUser, isAlumniCompanyUser);
                    if (books.HasItem())
                    {
                        response.Books.AddRange(books);
                        response.Status = BookshopResponseStatus.Success;
                    }
                    SetNavigationFilters(solrResult, response, request, universityUserType);
                }
                if (!string.IsNullOrWhiteSpace(_filterPath) && response.TotalCount > 0 && request.StartOffset == 0 && IsPreventLogEvent(request.Action))
                {
                    LogFilterEvent(request.UserId, request.CompanyId, response.TotalCount);
                }
                if (!string.IsNullOrWhiteSpace(request.SearchText) && response.TotalCount > 0 && request.StartOffset == 0 && IsPreventLogEvent(request.Action))
                {
                    LogSearchEvent(request.UserId, request.CompanyId, response.TotalCount, request.SearchText);
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the academic book.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <returns>
        /// Returns academic book for university users.
        /// </returns>
        public Book GetAcademicBook(string isbn)
        {
            if (string.IsNullOrEmpty(isbn)) return null;
            var book = new Book();
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(SolrQuery.All)
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { SearchIndex.Publisher, SearchIndex.Source, SearchIndex.TitleText, SearchIndex.IsbnIssn, SearchIndex.Authors, SearchIndex.SummaryText, SearchIndex.BookPrice },
                FilterQueries = new List<ISolrQuery>()
            };
            queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb));
            queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source));
            queryBuilder.FilterQueries.Add(new SolrRangeQuery<float?>(SearchIndex.BookPrice, BookPrice.MinimumAcademicBookshopPrice, null));
            queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.IsbnIssn, isbn));
            queryBuilder.ParseQueryString(SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty));
            var solrResult = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (solrResult?.NumberFound > 0)
            {
                var books = ParseSolrResult(solrResult.Documents, null, null, false, false);
                if (books.Count > 0)
                {
                    book = books[0];
                }
            }
            return book;
        }

        /// <summary>
        /// Determines whether the specified isbn is free.
        /// </summary>
        /// <param name="isbn">The isbn.</param>
        /// <param name="openAccessBooks">The open access books.</param>
        /// <param name="universityUserType">Type of the university user.</param>
        /// <param name="isUniversityUser">Set to true, if it is university user.</param>
        /// <param name="isAlumniCompanyUser">Set to true, if it is alumni company user.</param>
        /// <returns>
        /// true instance means that, this isbn book should be consider as free book otherwise not.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "isbn")]
        public static bool IsFree(string isbn, ICollection<OpenAccessBookDTO> openAccessBooks, string universityUserType, bool isUniversityUser, bool isAlumniCompanyUser)
        {
            var isFree = false;
            if (openAccessBooks != null && openAccessBooks.Count > 0 && (isUniversityUser || (isAlumniCompanyUser && string.Equals(universityUserType, OpenAccessType.Student, StringComparison.OrdinalIgnoreCase))))
            {
                isFree = openAccessBooks.Any(x => string.Equals(x.Isbn, isbn, StringComparison.OrdinalIgnoreCase));
            }
            return isFree;
        }

        /// <summary>
        /// Generates the solr filter queries.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="publishers">The publishers.</param>
        /// <param name="isbns">The isbns.</param>
        /// <returns>
        /// Returns solr filter queries
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.SolrClient.Query.SolrStartWithQuery.#ctor(System.String,System.String)")]
        private ICollection<ISolrQuery> GetSolrFilterQueries(BooksRequest request, ICollection<string> publishers, ICollection<string> isbns)
        {
            var solrFilters = new List<ISolrQuery>
            {
                new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb),
                new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source),
                new SolrRangeQuery<float?>(SearchIndex.BookPrice, BookPrice.MinimumAcademicBookshopPrice, null)
            };
            var freeTeacherBooksFilter = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", SearchIndex.IsbnIssn, FilterType.FreeTeacherBooks);
            var navigationFilters = request.NavigationFilters.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            if (navigationFilters.Count > 0 && navigationFilters.Exists(x => x.Contains(freeTeacherBooksFilter)))
            {
                solrFilters.Add(new SolrMultipleValueFieldQuery(SearchIndex.IsbnIssn, isbns) { Operator = QueryOperator.Or });
                navigationFilters = request.NavigationFilters.Where(item => !item.Contains(freeTeacherBooksFilter)).Select(x => x).ToList();
            }
            var filters = Search.Navigation.NavigationUtility.ParseNavigation(navigationFilters);
            if (filters.HasItem())
            {
                foreach (var item in filters.Where(item => item.Value != null).Select(item => item.Value))
                {
                    var navigationFilter = NavigationUtility.GetFilter(item);
                    _filterPath = Search.Navigation.NavigationUtility.GetBreadcrumb(item, null, null);
                    if (navigationFilter != null)
                    {
                        solrFilters.Add(navigationFilter);
                    }
                }
            }
            if (publishers.HasItem())
            {
                solrFilters.Add(new SolrMultipleValueFieldQuery(SearchIndex.Publisher, publishers) { Operator = QueryOperator.Or });
            }
            return solrFilters;
        }

        /// <summary>
        /// Gets the solr facets queries.
        /// </summary>
        /// <returns>
        /// Returns solr facets
        /// </returns>
        private static ICollection<ISolrFacet> GetSolrFacetsQueries()
        {
            var facets = new List<ISolrFacet>();
            facets.AddRange(NavigationUtility.GetAllNavigationFilter());
            return facets;
        }

        /// <summary>
        /// Gets the solr results.
        /// </summary>
        /// <param name="start">The start.</param>
        /// <param name="filters">The filters.</param>
        /// <param name="facets">The facets.</param>
        /// <param name="sortBy">The sort by.</param>
        /// <param name="searchText">The text search.</param>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private SolrResult GetSolrResults(int start, ICollection<ISolrQuery> filters, ICollection<ISolrFacet> facets, string sortBy, string searchText)
        {
            var queryConstructor = new QueryConstructor();
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            if (!string.IsNullOrWhiteSpace(searchText) && !LibraryHelper.IsIsbn(searchText))
            {
                queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = searchText, QueryWithoutRanking = true }, SubSiteCode);
            }
            var queryBuilder = new QueryBuilder(string.IsNullOrWhiteSpace(queryConstructor.Query) ? SolrQuery.All : new SolrMultipleCriteriaQuery(new ISolrQuery[] { new SolrQuery("_query_:\"{!lithes df=$authorField q.op=AND v=$authorQuery}\""), new SolrQuery(queryConstructor.Query) }, QueryOperator.Or))
            {
                Start = start,
                Rows = ConfigurationParameter.PageSizeForAcademicBookshop,
                Fields = new[] { SearchIndex.Publisher, SearchIndex.Source, SearchIndex.TitleText, SearchIndex.IsbnIssn, SearchIndex.Authors, SearchIndex.SummaryText, SearchIndex.BookPrice },
                OrderBy = new List<SortOrder>()
            };
            queryBuilder.OrderBy.AddRange(SortOrderMapper.GetMapping(!string.IsNullOrWhiteSpace(sortBy) ? sortBy : BookshopSortOrder.SourceTitle));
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
                SetExtraParams(queryBuilder, queryConstructor, searchText);
            }
            queryBuilder.ParseQueryString(SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty));
            if (LibraryHelper.IsIsbn(searchText))
            {
                queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.IsbnIssn, searchText));
            }
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result;
        }

        /// <summary>
        /// Sets the extra parameters.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="queryConstructor">The query constructor.</param>
        /// <param name="textSearch">The text search.</param>
        private static void SetExtraParams(QueryBuilder queryBuilder, QueryConstructor queryConstructor, string textSearch)
        {
            if (queryBuilder.ExtraParams == null)
            {
                queryBuilder.ExtraParams = new List<KeyValuePair<string, string>>();
            }
            if (queryConstructor?.QueryParameters?.Count > 0)
            {
                queryConstructor.QueryParameters.Add(new KeyValuePair<string, string>("authorQuery", textSearch));
                queryBuilder.ExtraParams.AddRange(queryConstructor.QueryParameters);
            }
        }

        /// <summary>
        /// Parses the solr result.
        /// </summary>
        /// <param name="solrDocuments">The solr documents.</param>
        /// <param name="openAccessBooks">The open access books.</param>
        /// <param name="universityUserType">Type of the university user.</param>
        /// <param name="isUniversityUser">Set to true, if it is university user.</param>
        /// <param name="isAlumniCompanyUser">Set to true, if it is alumni company user.</param>
        /// <returns>
        /// Returns books
        /// </returns>
        private List<Book> ParseSolrResult(ICollection<SolrDocument> solrDocuments, ICollection<OpenAccessBookDTO> openAccessBooks, string universityUserType, bool isUniversityUser, bool isAlumniCompanyUser)
        {
            var books = new List<Book>();
            if (solrDocuments.HasItem())
            {
                foreach (var solrDocument in solrDocuments)
                {
                    var book = new Book();
                    var price = solrDocument.GetValue<float?>(SearchIndex.BookPrice);
                    book.Source = solrDocument.GetValue<string[]>(SearchIndex.Source).FirstOrDefault();
                    if (price.HasValue)
                    {
                        book.Price = Convert.ToDecimal(price.Value, CultureInfo.InvariantCulture);
                        book.FormattedPrice = CultureHelper.FormatNumber(UiCultureCode, book.Price, 2);
                    }
                    book.Isbn = solrDocument.GetValue<string>(SearchIndex.IsbnIssn);
                    book.Publisher = solrDocument.GetValue<string>(SearchIndex.Publisher);
                    var authors = solrDocument.GetValue<string[]>(SearchIndex.Authors);
                    if (authors.HasItem())
                    {
                        book.Author = string.Join(", ", authors);
                    }
                    book.Title = solrDocument.GetValue<string>(SearchIndex.TitleText);
                    book.Summary = solrDocument.GetValue<string>(SearchIndex.SummaryText);
                    book.IsFree = book.Price == (decimal)BookPrice.MinimumAcademicBookshopPrice || IsFree(book.Isbn, openAccessBooks, universityUserType, isUniversityUser, isAlumniCompanyUser);
                    books.Add(book);
                }
            }
            return books;
        }

        /// <summary>
        /// Logs the search event.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="totalResult">The total result.</param>
        /// <param name="searchText">The search text.</param>
        private void LogSearchEvent(int userId, int companyId, int totalResult, string searchText)
        {
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.PerformSearchFromBookshopOrderPage,
                Timestamp = DateTime.Now,
                UserId = userId,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode,
                CompanyId = companyId,
                SearchText = searchText,
                TotalResult = totalResult
            };
            _logger.LogApplicationUsage(logRequestData);
        }

        /// <summary>
        /// Logs the search event.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="totalResult">The total result.</param>
        private void LogFilterEvent(int userId, int companyId, int totalResult)
        {
            var logRequestData = new ApplicationUsageLog
            {
                EventId = EventType.FilterAppliedFromBookshopOrderPage,
                Timestamp = DateTime.Now,
                UserId = userId,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode,
                CompanyId = companyId,
                FilterPath = _filterPath,
                TotalResult = totalResult
            };
            _logger.LogApplicationUsage(logRequestData);
        }

        /// <summary>
        /// Determines whether [is prevent log event] [the specified search action].
        /// </summary>
        /// <param name="searchAction">The search action.</param>
        /// <returns>
        /// Returns true 
        /// </returns>
        private static bool IsPreventLogEvent(string searchAction)
        {
            return string.Equals(searchAction, BookshopSearchAction.Search, StringComparison.OrdinalIgnoreCase) || string.Equals(searchAction, BookshopSearchAction.AdvanceNavigation, StringComparison.OrdinalIgnoreCase) || string.Equals(searchAction, BookshopSearchAction.SimpleNavigation, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Sets the navigation filters.
        /// </summary>
        /// <param name="solrResult">The solr result.</param>
        /// <param name="response">The response.</param>
        /// <param name="request">The request.</param>
        /// <param name="universityUserType">Type of the university user.</param>
        private void SetNavigationFilters(SolrResult solrResult, BooksResponse response, BooksRequest request, string universityUserType)
        {
            var companyType = _bookshopProviderUnitOfWork.CompanyRepository.GetCompanyType(request.CompanyId);
            var isApplyFreeBookFilter = request.NavigationFilters.Any(x => x.Contains(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", SearchIndex.IsbnIssn, FilterType.FreeTeacherBooks)));
            var navigationParseResult = _navigationParser.Parse(solrResult);
            if (navigationParseResult?.NavigationGroups != null && navigationParseResult.NavigationGroups.Count > 0)
            {
                response.Filters.AddRange(navigationParseResult.NavigationGroups.OrderBy(x => x.SortingPriority).ToList());
            }
            if (string.Equals(companyType, CompanyType.University, StringComparison.OrdinalIgnoreCase) && !isApplyFreeBookFilter && !string.IsNullOrWhiteSpace(universityUserType) && string.Equals(universityUserType, OpenAccessType.Teacher, StringComparison.OrdinalIgnoreCase))
            {
                SetNavigationForFreeBook(response, UiCultureCode);
            }
        }

        /// <summary>
        /// Sets the navigation for free book.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        private static void SetNavigationForFreeBook(BooksResponse response, string uiCultureCode)
        {
            var navigationGroup = new FilterGroup
            {
                Field = SearchIndex.IsbnIssn,
                DisplayText = TextResourceManager.GetResource(TextResourceKeys.Other, uiCultureCode),
            };
            navigationGroup.NavigationItems.Add(new FilterItem
            {
                DisplayText = TextResourceManager.GetResource(TextResourceKeys.BookshopFreeTeacherBooks, uiCultureCode),
                Value = FilterType.FreeTeacherBooks,
                NavigationType = FilterType.FreeTeacherBooks
            });
            if (navigationGroup.NavigationItems.Count > 0)
            {
                var responseFilters = response.Filters.ToList();
                responseFilters.Insert(0, navigationGroup);
                response.Filters.Clear();
                response.Filters.AddRange(responseFilters);
            }
        }

        /// <summary>
        /// Gets the type of the university user.
        /// </summary>
        /// <param name="userAffiliationData">The user affiliation data.</param>
        /// <returns>
        /// Returns university user type
        /// </returns>
        private static string GetUniversityUserType(AppUserDTO userAffiliationData)
        {
            var universityUserType = string.Empty;
            if (userAffiliationData != null && !string.IsNullOrWhiteSpace(userAffiliationData.AffiliationType))
            {
                universityUserType = UniversityUserAffiliationHelper.GetUniversityUserType(userAffiliationData.AffiliationType, userAffiliationData.UniversityEmployeeType);
            }
            return universityUserType;
        }

        #endregion
    }
}