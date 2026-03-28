using LI.BusinessLayer.Search.Awareness;
using LI.BusinessLayer.Search.Navigation;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Extensions;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Source list provider class
    /// </summary>
    public class SourceListProvider : BusinessBase, ISourceListProvider
    {
        #region Member variables

        /// <summary>
        /// The source list searcher
        /// </summary>
        private readonly ISourceListSearcher _sourceListSearcher;

        /// <summary>
        /// The result parser
        /// </summary>
        private readonly IResultParser _resultParser;

        /// <summary>
        /// The breadcrumb
        /// </summary>
        private List<SourceBreadcrumb> _navigationBreadcrumb;

        /// <summary>
        /// The rows
        /// </summary>
        private const int Rows = 200;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly Logging.ILogger _logger;

        /// <summary>
        /// The breadcrumb text generator
        /// </summary>
        private readonly IBreadcrumbTextGenerator _breadcrumbTextGenerator;

        /// <summary>
        /// The source and catalog alert replay executor
        /// </summary>
        private readonly ISourceAndCatalogAlertReplayExecutor _sourceAndCatalogAlertReplayExecutor;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceListProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="sourceListSearcher">The source list searcher.</param>
        /// <param name="resultParser">The result parser.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="breadcrumbTextGenerator">The breadcrumb text generator.</param>
        /// <param name="sourceAndCatalogAlertReplayExecutor">The source and catalog alert replay executor.</param>
        public SourceListProvider(string subSiteCode, ISourceListSearcher sourceListSearcher, IResultParser resultParser, Logging.ILogger logger, IBreadcrumbTextGenerator breadcrumbTextGenerator, ISourceAndCatalogAlertReplayExecutor sourceAndCatalogAlertReplayExecutor)
        {
            _sourceListSearcher = sourceListSearcher;
            _resultParser = resultParser;
            _logger = logger;
            _breadcrumbTextGenerator = breadcrumbTextGenerator;
            _sourceAndCatalogAlertReplayExecutor = sourceAndCatalogAlertReplayExecutor;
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
            _sourceListSearcher.SubSiteCode = subSiteCode;
            _resultParser.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
            _breadcrumbTextGenerator.SubSiteCode = subSiteCode;
            _sourceAndCatalogAlertReplayExecutor.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _sourceListSearcher.UiCultureCode = uiCultureCode;
            _resultParser.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
            _breadcrumbTextGenerator.UiCultureCode = uiCultureCode;
            _sourceAndCatalogAlertReplayExecutor.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Searches the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return source list
        /// </returns>
        public SourceListResponse Search(SourceListRequest request)
        {
            var response = new SourceListResponse { Status = ResponseStatus.Success };
            if (request != null)
            {
                var result = _sourceListSearcher.Search(request);
                _navigationBreadcrumb = new List<SourceBreadcrumb>();
                _navigationBreadcrumb.AddRange(_sourceListSearcher.NavigationBreadcrumb);
                ParseResult(result, response, request.UserId);
                response.Breadcrumb.AddRange(GetBreadcrumb(request.SearchText, request.SearchTextIndex, request.AlphabeticalFilters));
                LogSourceSearch(request, result.NumberFound);
            }
            return response;
        }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns sources 
        /// </returns>
        public SourceResponse GetSources(SourceRequest request)
        {
            return GetSources(request, false);
        }

        /// <summary>
        /// Gets the reference books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns reference books
        /// </returns>
        public SourceResponse GetReferenceBooks(SourceRequest request)
        {
            return GetSources(request, true);
        }

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="response">The response.</param>
        /// <param name="userId">The user identifier.</param>
        private void ParseResult(SolrResult result, SourceListResponse response, int? userId)
        {
            _resultParser.Parse(result, userId);
            response.Count = _resultParser.Count;
            response.Sources.AddRange(_resultParser.Sources);
            response.Navigation.AddRange(_resultParser.Navigation);
        }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="retrieveReferenceBooksOnly">if set to <c>true</c> then retrieve reference books only.</param>
        /// <returns>
        /// Returns sources
        /// </returns>
        private SourceResponse GetSources(SourceRequest request, bool retrieveReferenceBooksOnly)
        {
            var response = new SourceResponse();
            var sources = new List<SourceItem>();
            var start = 0;
            var totalResult = 0;
            var fetchedRecord = 0;
            do
            {
                request.StartOffset = start;
                request.Rows = Rows;
                var result = retrieveReferenceBooksOnly ? _sourceListSearcher.GetReferenceBooks(request) : _sourceListSearcher.GetSources(request);
                if (result == null || result.NumberFound == 0 || result.Documents == null || result.Documents.Count == 0) break;
                if (start == 0)
                {
                    totalResult = result.NumberFound;
                }
                _resultParser.Parse(result, request.UserId);
                var parsedSources = _resultParser.Sources;
                if (parsedSources != null && parsedSources.Count > 0)
                {
                    sources.AddRange(parsedSources);
                }
                start += Rows;
                fetchedRecord += result.Documents.Count;
            } while (totalResult > fetchedRecord);
            response.Sources = sources.Count > 0 ? sources.OrderBy(x => x.Title).ToList() : sources;
            return response;
        }

        /// <summary>
        /// Gets the library sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library source response.
        /// </returns>
        public LibrarySourceResponse GetLibrarySources(LibrarySourceRequest request)
        {
            var response = new LibrarySourceResponse { Status = ResponseStatus.Success };
            if (request != null)
            {
                var result = _sourceListSearcher.GetLibrarySources(request);
                ParseSolrResult(result, response);
            }
            return response;
        }

        /// <summary>
        /// Sources the and catalog alert replay.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns source and catalog replay response
        /// </returns>
        public SourceAndCatalogAlertReplayResponse SourceAndCatalogAlertReplay(SourceAndCatalogAlertReplayRequest request)
        {
            var response = new SourceAndCatalogAlertReplayResponse();
            if (request != null)
            {
                var searchResponse = _sourceAndCatalogAlertReplayExecutor.Execute(request);
                if (searchResponse != null)
                {
                    if (!string.IsNullOrWhiteSpace(searchResponse.Status))
                    {
                        response.Status = searchResponse.Status;
                    }
                    if (searchResponse.AlertDetail != null)
                    {
                        response.AlertDetail = searchResponse.AlertDetail;
                    }
                    _navigationBreadcrumb = new List<SourceBreadcrumb>();
                    _navigationBreadcrumb.AddRange(searchResponse.Breadcrumb);
                    response.Breadcrumb.AddRange(GetBreadcrumb(request.SearchText, request.SearchTextIndex, null));
                    if (searchResponse.Count <= 0) return response;
                    response.Count = searchResponse.Count;
                    if (searchResponse.Sources.HasItem())
                    {
                        response.Sources.AddRange(searchResponse.Sources);
                    }
                    if (searchResponse.Navigation.HasItem())
                    {
                        response.Navigation.AddRange(searchResponse.Navigation);
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Parses the solr result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="response">The response.</param>
        private static void ParseSolrResult(SolrResult result, LibrarySourceResponse response)
        {
            if (result == null) return;
            response.Count = result.NumberFound;
            ParseDocuments(result, response);
        }

        /// <summary>
        /// Parses the documents.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="response">The response.</param>
        private static void ParseDocuments(SolrResult result, LibrarySourceResponse response)
        {
            if (result.Documents == null || result.Documents.Count == 0) return;
            foreach (var document in result.Documents)
            {
                var source = new LibrarySource
                {
                    SourceId = document.GetValue<int?>(SearchIndex.SourceId) ?? 0,
                    Publisher = document.GetValue<string>(SearchIndex.Publisher),
                    Source = document.GetValue<string[]>(SearchIndex.Source)[0],
                    IsbnIssn = document.GetValue<string>(SearchIndex.IsbnIssn),
                    IssueYear = document.GetValue<string>(SearchIndex.IssueYear)
                };
                var dateAdded = document.GetValue<DateTime?>(SearchIndex.DateAdd);
                if (dateAdded.HasValue)
                {
                    source.NumericDateAdded = Convert.ToInt32(dateAdded.Value.ToUniversalTime().ToString(DateFormat.YearMonthDay, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
                }
                response.Sources.Add(source);
            }
        }

        /// <summary>
        /// Logs the source search text.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="totalResult">The total result.</param>
        private void LogSourceSearch(SourceListRequest request, int totalResult)
        {
            if (!string.IsNullOrWhiteSpace(request.SearchText) && request.StartOffset == 0 && !string.Equals(request.ApplicationName, Application.Api, StringComparison.OrdinalIgnoreCase))
            {
                var logRequestData = new AppUsageLogRequest
                {
                    EventId = EventType.LogSourceSearchText,
                    UserId = request.UserId,
                    SearchText = request.SearchText,
                    FilterPath = GetFilterPath(request),
                    TotalResult = totalResult,
                    LanguageCode = UiCultureCode
                };
                _logger.LogApplicationUsage(logRequestData);
            }
        }

        /// <summary>
        /// Gets the filter path.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns filter path
        /// </returns>
        private string GetFilterPath(SourceListRequest request)
        {
            var filters = new List<string>();
            if (request.AlphabeticalFilters != null && request.AlphabeticalFilters.Count > 0)
            {
                filters.Add(BreadcrumbType.Alphabet + ": " + string.Join(", ", request.AlphabeticalFilters));
            }
            if (request.NavigationFilters != null && request.NavigationFilters.Count > 0)
            {
                _breadcrumbTextGenerator.Filters.Clear();
                _breadcrumbTextGenerator.Filters.AddRange(request.NavigationFilters);
                _breadcrumbTextGenerator.UserId = request.UserId;
                var navigationFilterPath = _breadcrumbTextGenerator.GetBreadcrumbText();
                if (!string.IsNullOrWhiteSpace(navigationFilterPath))
                {
                    filters.Add(BreadcrumbType.Navigation + ": " + navigationFilterPath);
                }
            }
            return string.Join(", ", filters);
        }

        /// <summary>
        /// Gets the breadcrumb.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="index">The index.</param>
        /// <param name="alphabeticalFilters">The alphabetical filters.</param>
        /// <returns>
        /// Returns breadcrumbs
        /// </returns>
        private ICollection<SourceBreadcrumb> GetBreadcrumb(string searchText, int? index, ICollection<string> alphabeticalFilters)
        {
            var breadcrumbs = new List<SourceBreadcrumb>();
            if (alphabeticalFilters != null && alphabeticalFilters.Count > 0)
            {
                breadcrumbs.Add(new SourceBreadcrumb { Index = breadcrumbs.Count + 1, Text = string.Join(", ", alphabeticalFilters), Type = BreadcrumbType.Alphabet });
            }
            if ((_navigationBreadcrumb != null && _navigationBreadcrumb.Count > 0) || !string.IsNullOrWhiteSpace(searchText))
            {
                var searchTextIndex = index ?? 0;
                if (!string.IsNullOrWhiteSpace(searchText) && searchTextIndex == 0)
                {
                    breadcrumbs.Add(new SourceBreadcrumb { Index = breadcrumbs.Count + 1, Text = searchText, Type = BreadcrumbType.SearchText });
                }
                if (_navigationBreadcrumb != null && _navigationBreadcrumb.Count > 0)
                {
                    for (var i = 0; i < _navigationBreadcrumb.Count; i++)
                    {
                        breadcrumbs.Add(_navigationBreadcrumb[i]);
                        if (!string.IsNullOrWhiteSpace(searchText) && (i + 1) == searchTextIndex)
                        {
                            breadcrumbs.Add(new SourceBreadcrumb { Index = breadcrumbs.Count + 1, Text = searchText, Type = BreadcrumbType.SearchText });
                        }
                    }
                }
            }
            return breadcrumbs;
        }

        #endregion
    }
}