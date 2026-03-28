using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.Query;
using LI.BusinessLayer.Search.ScenarioSearch;
using LI.BusinessLayer.Search.Source;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using AutoFilter = LI.Model.BusinessModel.Search.AutoFilter;
using ICustomFilterProvider = LI.BusinessLayer.Search.CustomFilter.ICustomFilterProvider;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;
using TopResult = LI.BusinessLayer.Search.Data.TopResult;

namespace LI.BusinessLayer.Search.TextSearch
{
    /// <summary>
    /// Text search executor class
    /// </summary>
    public class TextSearchExecutor : BusinessBase, ISearchExecutor
    {
        #region Member variables

        /// <summary>
        /// The text searcher
        /// </summary>
        private readonly ITextSearcher _textSearcher;

        /// <summary>
        /// The solr document parser
        /// </summary>
        private readonly ISolrDocumentParser _solrDocumentParser;

        /// <summary>
        /// The navigation parser
        /// </summary>
        private readonly INavigationParser _navigationParser;

        /// <summary>
        /// The power filter generator
        /// </summary>
        private readonly IPowerFilterGenerator _powerFilterGenerator;

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The custom filter provider
        /// </summary>
        private readonly ICustomFilterProvider _customFilterProvider;

        /// <summary>
        /// The auto click count
        /// </summary>
        private int _autoClickCount;

        /// <summary>
        /// The search count
        /// </summary>
        private int _searchCount;

        /// <summary>
        /// The auto click navigation
        /// </summary>
        private ICollection<string> _autoClickNavigations;

        /// <summary>
        /// The scenario search analyzer
        /// </summary>
        private readonly IScenarioSearchAnalyzer _scenarioSearchAnalyzer;

        /// <summary>
        /// The source information provider
        /// </summary>
        private readonly ISourceInformationProvider _sourceInformationProvider;

        /// <summary>
        /// The transactions
        /// </summary>
        private readonly ICollection<TransactionInformation> _transactions;

        /// <summary>
        /// The automatic click response time
        /// </summary>
        private int _autoClickResponseTime;

        /// <summary>
        /// The response time
        /// </summary>
        private int? _responseTime;

        /// <summary>
        /// The logging transaction time
        /// </summary>
        private long _loggingTransactionTime;

        /// <summary>
        /// The result count
        /// </summary>
        private int _resultCount;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TextSearchExecutor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="textSearcher">The text searcher.</param>
        /// <param name="solrDocumentParser">The solr document parser.</param>
        /// <param name="navigationParser">The navigation parser.</param>
        /// <param name="powerFilterGenerator">The power filter generator.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="customFilterProvider">The custom filter provider.</param>
        /// <param name="scenarioSearchAnalyzer">The scenario search analyzer.</param>
        /// <param name="sourceInformationProvider">The source information provider.</param>
        public TextSearchExecutor(string subSiteCode, ITextSearcher textSearcher, ISolrDocumentParser solrDocumentParser, INavigationParser navigationParser, IPowerFilterGenerator powerFilterGenerator, IAppUserRepository appUserRepository, ILogger logger, ICustomFilterProvider customFilterProvider, IScenarioSearchAnalyzer scenarioSearchAnalyzer, ISourceInformationProvider sourceInformationProvider)
        {
            _textSearcher = textSearcher;
            _solrDocumentParser = solrDocumentParser;
            _navigationParser = navigationParser;
            _powerFilterGenerator = powerFilterGenerator;
            _appUserRepository = appUserRepository;
            _autoClickCount = 0;
            _searchCount = 0;
            _autoClickNavigations = new List<string>();
            _transactions = new List<TransactionInformation>();
            _logger = logger;
            _customFilterProvider = customFilterProvider;
            _scenarioSearchAnalyzer = scenarioSearchAnalyzer;
            _sourceInformationProvider = sourceInformationProvider;
            _autoClickResponseTime = 0;
            _responseTime = 0;
            _loggingTransactionTime = 0;
            _resultCount = 0;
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
            _textSearcher.SubSiteCode = subSiteCode;
            _solrDocumentParser.SubSiteCode = subSiteCode;
            _navigationParser.SubSiteCode = subSiteCode;
            _powerFilterGenerator.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
            _customFilterProvider.SubSiteCode = subSiteCode;
            _scenarioSearchAnalyzer.SubSiteCode = subSiteCode;
            _sourceInformationProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _textSearcher.UiCultureCode = uiCultureCode;
            _solrDocumentParser.UiCultureCode = uiCultureCode;
            _navigationParser.UiCultureCode = uiCultureCode;
            _powerFilterGenerator.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
            _customFilterProvider.UiCultureCode = uiCultureCode;
            _scenarioSearchAnalyzer.UiCultureCode = uiCultureCode;
            _sourceInformationProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns result of search
        /// </returns>
        public SearchResponse Execute(SearchRequest request)
        {
            var timer = Stopwatch.StartNew();
            var response = new SearchResponse();
            if (request == null) return response;
            _autoClickCount = 0;
            _searchCount = 0;
            _autoClickNavigations = new List<string>();
            _transactions.Clear();
            _textSearcher.Reset();
            _textSearcher.UserId = request.UserId;
            _autoClickResponseTime = 0;
            _responseTime = 0;
            var userData = _appUserRepository.GetBasicInformation(request.UserId);
            if (userData != null)
            {
                _textSearcher.CompanyId = userData.CompID;
            }
            if (request.SearchOption != null)
            {
                _textSearcher.PreventFaceting = request.SearchOption.PreventNavigation;
                _solrDocumentParser.PreventCustomTitle = request.SearchOption.PreventCustomTitle;
                _solrDocumentParser.IncludeSearchTypeInUrl = request.SearchOption.IncludeSearchTypeInUrl;
                _solrDocumentParser.PreventDocumentLinks = request.SearchOption.PreventDocumentLinks;
                _solrDocumentParser.PreventAlternativePublications = request.SearchOption.PreventAlternativePublications;
            }
            else
            {
                request.SearchOption = new SearchOption();
            }
            request.SearchOption.PreventScenarioSearch = request.SearchOption.PreventDocumentLinks || request.SearchOption.PreventScenarioSearch;
            if (request.Sources?.Count > 0)
            {
                request.SearchOption.PreventGrouping = true;
                request.SearchOption.PreventScenarioSearch = true;
            }
            var result = Execute(request, response, userData);
            Log(request, userData);
            timer.Stop();
            if (request.ShowTransactionInformation)
            {
                result.Transactions.Add(new TransactionInformation { TransactionType = SearchTransactionType.TotalSearch, Duration = timer.ElapsedMilliseconds });
                result.Transactions.AddRange(_transactions);
            }
            return result;
        }

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="userData">The user data.</param>
        /// <returns>
        /// Returns result of search
        /// </returns>
        private SearchResponse Execute(SearchRequest request, SearchResponse response, AppUserDTO userData)
        {
            _textSearcher.AutoClickNavigations.Clear();
            _textSearcher.AutoClickNavigations.AddRange(_autoClickNavigations);
            _textSearcher.Transactions.Clear();
            _textSearcher.Caller = GetCaller(request);
            var result = _textSearcher.Search(request);
            _transactions.AddRange(_textSearcher.Transactions);
            if (_autoClickCount == 0 && _searchCount == 0 && HasZeroResultWithAutoFilter(result))
            {
                var autoFilters = result.ExtendedResult.AutoFilters.Select(x => x.Filter).ToList();
                request.ExcludedFilters.AddRange(autoFilters);
                response.ExcludedFilters.AddRange(autoFilters);
                _searchCount++;
                response = Execute(request, response, userData);
            }
            else
            {
                if (_autoClickCount != 0)
                {
                    _autoClickResponseTime += result.Header?.QueryTime ?? 0;
                }
                response.SearchRequestId = request.SearchRequestId;
                response.Count = result.NumberFound;
                LogResponse(request, result, userData);
                if (request.StartOffset == 0 && !(request.SearchOption != null && request.SearchOption.PreventScenarioSearch))
                {
                    var scenarioSearchResult = ValidateScenarioSearch(result, request);
                    if (scenarioSearchResult != null)
                    {
                        response.ScenarioSearch = scenarioSearchResult;
                        return response;
                    }
                }
                if (_textSearcher.AppliedCustomFilters.HasItem())
                {
                    response.AppliedCustomFilters.Clear();
                    response.AppliedCustomFilters.AddRange(_textSearcher.AppliedCustomFilters);
                }
                if (_textSearcher.AppliedCollectionFilters.HasItem())
                {
                    response.AppliedCollectionFilters.Clear();
                    response.AppliedCollectionFilters.AddRange(_textSearcher.AppliedCollectionFilters);
                }
                ParseAutoFilter(result, response);
                SetSourceInformation(request, response);
                if (result.NumberFound > 0)
                {
                    if (_autoClickCount == 0)
                    {
                        SetDocumentParserProperties(request, result);
                        response.Documents.Clear();
                        response.Documents.AddRange(_solrDocumentParser.Parse(result.Documents));
                        _transactions.AddRange(_solrDocumentParser.Transactions);
                        ParsePowerFilter(result, request, response);
                        if (!request.Filters.HasItem() && !(request.SearchOption != null && (request.SearchOption.IsInternalContentSearch || request.SearchOption.IsLibraryCatalogSearch)) && request.Sources?.Count == 0)
                        {
                            response.IsShowCustomFilter = true;
                            response.IsShowCollectionFilter = true;
                        }
                    }
                    ParseNavigation(result, request.UserId, response);
                    response = ApplyAutoClick(request, response, userData, result);
                }
            }
            return response;
        }

        /// <summary>
        /// Applies the automatic click.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="userData">The user data.</param>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns Search response
        /// </returns>
        private SearchResponse ApplyAutoClick(SearchRequest request, SearchResponse response, AppUserDTO userData, SolrResult result)
        {
            var autoClickFilters = NavigationUtility.GetAutoClickFilters(response.NavigationGroups, result.NumberFound, out var autoClickFields);
            var autoFilters = result.ExtendedResult != null && result.ExtendedResult.AutoFilters != null ? result.ExtendedResult.AutoFilters.Select(x => x.Filter).ToList() : new List<string>();

            var isParlDossierFilterApplied = IsParliamentaryDossierFilterApplied(request);
            var isInternalDocumentSearch = autoClickFields.Contains(SearchIndex.SourceHf) && (string.Equals(request.SearchType, SearchType.InternalContents, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, SearchType.LibraryCatalogs, StringComparison.OrdinalIgnoreCase));


            var allowAutoClick = isParlDossierFilterApplied || isInternalDocumentSearch || (autoClickFields.Contains(SearchIndex.SourceHf) && (request.Sources?.Count > 0 || NavigationUtility.HasFilter(request.Filters, SearchIndex.Source) || NavigationUtility.HasFilter(autoFilters, SearchIndex.Sources)));
            if (allowAutoClick && autoClickFilters != null && autoClickFilters.Count > 0 && request.StartOffset == 0 && _autoClickCount < ConfigurationParameter.AutoClickThreshold)
            {
                ((List<string>)_autoClickNavigations).AddRange(autoClickFilters);
                _autoClickCount++;
                response = Execute(request, response, userData);
            }
            return response;
        }

        /// <summary>
        /// Determines whether the specified request has zero result with automatic filter.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// True, if the specified request has zero result with automatic filter; otherwise, false.
        /// </returns>
        public static bool HasZeroResultWithAutoFilter(SolrResult result)
        {
            return result != null && result.NumberFound == 0 && result.ExtendedResult?.AutoFilters != null && result.ExtendedResult.AutoFilters.Count > 0;
        }

        /// <summary>
        /// Sets the document parser properties.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="result">The result.</param>
        private void SetDocumentParserProperties(SearchRequest request, SolrResult result)
        {
            _solrDocumentParser.SearchType = request.SearchType;
            _solrDocumentParser.ExpandedResults.Clear();
            _solrDocumentParser.ExpandedResults.AddRange(result.ExpandedResults);
            _solrDocumentParser.TopResults.Clear();
            _solrDocumentParser.TopResults.AddRange(GetTopResults(result.ExtendedResult));
            _solrDocumentParser.CompanyId = _textSearcher.CompanyId;
            _solrDocumentParser.UserId = request.UserId;
            _solrDocumentParser.ExtendedResult = result.ExtendedResult;
            _solrDocumentParser.SearchFrom = request.SimilarCaseSearch != null ? DocumentOpenFrom.ParallelPrecedentsSearch : null;
        }

        /// <summary>
        /// Logs the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="result">The result.</param>
        /// <param name="userData">The user data.</param>
        private void LogResponse(SearchRequest request, SolrResult result, AppUserDTO userData)
        {
            if (_autoClickCount != 0 && !(request.SearchOption != null && request.SearchOption.PreventLogging)) return;
            var timer = Stopwatch.StartNew();
            _resultCount = result.NumberFound;
            _responseTime = result.Header?.QueryTime;
            _logger.UserId = request.UserId;
            _logger.UserData = userData;
            _logger.SearchRequestId = request.SearchRequestId;
            _logger.SimilarCaseSearch = request.SimilarCaseSearch;
            if (string.Equals(request.SearchType, SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, SearchType.QueryAssistantSearch, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogResponse(result);
            }
            timer.Stop();
            _loggingTransactionTime = timer.ElapsedMilliseconds;
        }

        /// <summary>
        /// Logs the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="userData">The user data.</param>
        private void Log(SearchRequest request, AppUserDTO userData)
        {

            var timer = Stopwatch.StartNew();
            _logger.TotalResult = _resultCount;
            _logger.ResponseTime = _responseTime + _autoClickResponseTime;
            _logger.AutoClickResponseTime = _autoClickResponseTime;
            _logger.NavigationFilters.Clear();
            _logger.NavigationFilters.AddRange(request.Filters);
            _logger.UserId = request.UserId;
            _logger.SearchText = request.SearchText;
            _logger.SearchType = request.SearchType;
            _logger.UserData = userData;
            _logger.AdvanceSearch = request.AdvanceSearch;
            _logger.SearchRequestId = request.SearchRequestId;
            _logger.LawAreas.Clear();
            _logger.LawAreas.AddRange(request.LawAreas);
            _logger.SimilarCaseSearch = request.SimilarCaseSearch;
            if (request.SearchLogging != null)
            {
                _logger.ApplicationName = request.SearchLogging.ApplicationName;
                _logger.SearchAction = request.SearchLogging.SearchAction;                
                if (request.StartOffset == 0 && !string.IsNullOrWhiteSpace(request.SearchLogging.SearchAction))
                {
                    _logger.LogUsage();
                }
            }
            timer.Stop();
            _transactions.Add(new TransactionInformation { TransactionType = SearchTransactionType.Logging, ParentTransactionType = SearchTransactionType.TotalSearch, Duration = _loggingTransactionTime + timer.ElapsedMilliseconds, Level = 1 });
        }

        /// <summary>
        /// Parses the navigation.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="response">The response.</param>
        private void ParseNavigation(SolrResult result, int? userId, SearchResponse response)
        {
            var timer = Stopwatch.StartNew();
            if (_navigationParser.GroupSortingPriority.Count == 0)
            {
                _navigationParser.GroupSortingPriority.AddRange(NavigationUtility.GetGroupSortingPriority());
            }
            response.NavigationGroups.Clear();
            var navigationParseResult = _navigationParser.Parse(result, userId);
            if (navigationParseResult != null)
            {
                response.NavigationGroups.AddRange(navigationParseResult.NavigationGroups);
            }
            timer.Stop();
            _transactions.Add(new TransactionInformation { TransactionType = SearchTransactionType.SetNavigation, ParentTransactionType = SearchTransactionType.TotalSearch, Duration = timer.ElapsedMilliseconds, Level = 1 });
        }

        /// <summary>
        /// Gets the top results.
        /// </summary>
        /// <param name="extendedResult">The extended result.</param>
        /// <returns>
        /// Returns top results
        /// </returns>
        public static ICollection<TopResult> GetTopResults(ExtendedResult extendedResult)
        {
            var result = new List<TopResult>();
            if (extendedResult != null && extendedResult.TopResults != null && extendedResult.TopResults.Count > 0)
            {
                result = extendedResult.TopResults.Where(t => !string.IsNullOrWhiteSpace(t?.Filter)).Select(t => new TopResult(t.Filter) { Id = t.Id }).ToList();
            }
            return result;
        }

        /// <summary>
        /// Parses the automatic filter.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="response">The response.</param>
        private void ParseAutoFilter(SolrResult result, SearchResponse response)
        {
            if (_autoClickCount == 0 && result.ExtendedResult?.AutoFilters != null && result.ExtendedResult.AutoFilters.Count > 0)
            {
                response.AutoFilters.Clear();
                response.AutoFilters.AddRange(result.ExtendedResult.AutoFilters.Where(a => a != null).Select(a => new AutoFilter { Filter = a.Filter, DisplayText = a.Value, IsNegative = Profile.Parser.IsNegativeOccur(a.Occur) }).ToList());
            }
        }

        /// <summary>
        /// Parses the power filter.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void ParsePowerFilter(SolrResult result, SearchRequest request, SearchResponse response)
        {
            response.PowerFilters.Clear();
            _powerFilterGenerator.AppliedFilters.Clear();
            _powerFilterGenerator.AppliedFilters.AddRange(request.Filters);
            response.PowerFilters.AddRange(_powerFilterGenerator.Generate(result));
        }

        /// <summary>
        /// Validates the scenario search.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns scenario search result
        /// </returns>
        private Model.BusinessModel.Search.ScenarioSearch ValidateScenarioSearch(SolrResult result, SearchRequest request)
        {
            if (result.ExtendedResult?.QueryTerms != null && result.ExtendedResult.QueryTerms.Count > 0 && result.Documents.HasItem())
            {
                _scenarioSearchAnalyzer.Document = result.Documents.FirstOrDefault();
                _scenarioSearchAnalyzer.CompanyId = _textSearcher.CompanyId;
                _scenarioSearchAnalyzer.UserId = request.UserId;
                _scenarioSearchAnalyzer.SearchText = request.SearchText;
                _scenarioSearchAnalyzer.TopResults.Clear();
                _scenarioSearchAnalyzer.TopResults.AddRange(GetTopResults(result.ExtendedResult));
                return _scenarioSearchAnalyzer.Analyze(result.ExtendedResult.QueryTerms, result.ExtendedResult.TopScenarios);
            }
            return null;
        }

        /// <summary>
        /// Gets the caller.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns caller
        /// </returns>
        private static string GetCaller(SearchRequest request)
        {
            string caller = SolrQueryCaller.BasicSearch;
            if (request.Sources.Count > 0)
            {
                caller = SolrQueryCaller.SourceSearch;
            }
            else if (request.AdvanceSearch != null && (request.AdvanceSearch.IsBooleanWildcardSearch || !string.IsNullOrWhiteSpace(request.AdvanceSearch.TitleSearchText) || !string.IsNullOrWhiteSpace(request.AdvanceSearch.AuthorSearchText) || !string.IsNullOrWhiteSpace(request.AdvanceSearch.NotSearchText) || !string.IsNullOrWhiteSpace(request.AdvanceSearch.QueryOperator) || !string.IsNullOrWhiteSpace(request.AdvanceSearch.DateFilterField) || request.AdvanceSearch.AdvanceFilters != null))
            {
                caller = SolrQueryCaller.ComprehensiveSearch;
            }
            else if (string.Equals(request.SearchType, SearchType.LibraryCatalogs, StringComparison.OrdinalIgnoreCase))
            {
                caller = SolrQueryCaller.LibraryCatalogSearch;
            }
            else if (string.Equals(request.SearchType, SearchType.QueryAssistantSearch, StringComparison.OrdinalIgnoreCase))
            {
                caller = SolrQueryCaller.QueryAssistantSearch;
            }
            return caller;
        }

        /// <summary>
        /// Sets the source information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void SetSourceInformation(SearchRequest request, SearchResponse response)
        {
            if (_autoClickCount == 0 && request.Sources?.Count > 0 && request.StartOffset == 0)
            {
                _sourceInformationProvider.UserId = _textSearcher.UserId;
                _sourceInformationProvider.CompanyId = _textSearcher.CompanyId;
                _sourceInformationProvider.Sources.AddRange(request.Sources);
                var sourceItems = _sourceInformationProvider.GetSourceInformation();
                response.SourceDetails.AddRange(sourceItems.Select(s => new SourceData { Title = s.Title, DisplayCode = s.DisplayCode }).ToList());
            }
        }

        /// <summary>
        /// Determines whether is parliamentary dossier filter applied in this specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///   <c>true</c> if is parliamentary dossier filter applied in this specified request; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsParliamentaryDossierFilterApplied(SearchRequest request)
        {
            var isFilterApplied = false;
            var parliamentaryDossierFilters = request.Filters?.Where(x => x.Contains(SearchIndex.ParlDossierNumber));
            if (parliamentaryDossierFilters != null && parliamentaryDossierFilters.Any())
            {
                var parliamentaryDossierNumberFilters = parliamentaryDossierFilters.Select(x => SolrQueryComment.Extract(x).Query).ToList();
                isFilterApplied = NavigationUtility.HasFilter(parliamentaryDossierNumberFilters, SearchIndex.ParlDossierNumber);
            }
            return isFilterApplied;
        }

        #endregion
    }
}
