using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.TextSearch;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search.SpecialFeature;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Results;
using System;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature search class.
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="ISearchExecutor" />
    public class SpecialFeatureSearchExecutor : BusinessBase, ISearchExecutor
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
        /// The special feature search helper
        /// </summary>
        private readonly ISpecialFeatureSearchHelper _specialFeatureSearchHelper;
        
        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;
        
        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The special feature search data
        /// </summary>
        private SpecialFeatureSearchData _specialFeatureSearchData;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureSearchExecutor" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="textSearcher">The text searcher.</param>
        /// <param name="solrDocumentParser">The solr document parser.</param>
        /// <param name="specialFeatureSearchHelper">The special feature search helper.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public SpecialFeatureSearchExecutor(string subSiteCode, ITextSearcher textSearcher, ISolrDocumentParser solrDocumentParser, ISpecialFeatureSearchHelper specialFeatureSearchHelper, ILogger logger, IAppUserRepository appUserRepository)
        {
            _textSearcher = textSearcher;
            _solrDocumentParser = solrDocumentParser;
            _specialFeatureSearchHelper = specialFeatureSearchHelper;
            _logger = logger;
            _appUserRepository = appUserRepository;
            _specialFeatureSearchData = null;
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
            _specialFeatureSearchHelper.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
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
            _specialFeatureSearchHelper.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Executes this instance.
        /// </summary>
        /// <returns>Returns result of search</returns>
        public SearchResponse Execute(SearchRequest request)
        {
            SearchResponse response = null;
            if (request != null)
            {   
                response = new SearchResponse();
                var userData = _appUserRepository.GetBasicInformation(request.UserId);
                if (string.IsNullOrWhiteSpace(request.SpecialFeatureSearch?.DocumentId) || userData == null || IsSearchPerformedWithNonSearchableSpecialFeatureViaApi(request)) return response;

                Reset();
                _textSearcher.UserId = request.UserId;
                _textSearcher.CompanyId = userData.CompID;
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
                request.Sort = !string.IsNullOrWhiteSpace(request.SearchText) || !string.IsNullOrWhiteSpace(request.RankingSearchText) ? SpecialFeatureSearchSortOrder.DefaultWithScore : SpecialFeatureSearchSortOrder.Default;
                var preventMetadata = request.StartOffset > 0;
                _specialFeatureSearchData = _specialFeatureSearchHelper.GetSpecialFeatureSearchData(request, userData.CompID, preventMetadata);
                if (_specialFeatureSearchData?.Query != null)
                {
                    _textSearcher.SpecialFeatureQuery = _specialFeatureSearchData.Query;
                    _textSearcher.ShowParliamentDossierFacet = _specialFeatureSearchData.ShowParliamentDossierNumberNavigation;
                    response = Execute(request, response, userData);
                    SetNavigation(request, response);
                }
                SetSpecialFeatureMetadata(request, response);
            }
            return response;
        }

        /// <summary>
        /// Executes the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="userData">The user data.</param>
        /// <returns>Returns result of search</returns>
        private SearchResponse Execute(SearchRequest request, SearchResponse response, AppUserDTO userData)
        {
            _textSearcher.Caller = SolrQueryCaller.ParliamentHistorySearch;
            var result = _textSearcher.Search(request);
            response.Count = result.NumberFound;
            if (!(request.SearchOption != null && request.SearchOption.PreventLogging))
            {
                Log(request, result, userData);
            }
            if (result.NumberFound > 0)
            {
                SetDocumentParserProperties(request, result);
                response.Documents.Clear();
                response.Documents.AddRange(_solrDocumentParser.Parse(result.Documents));
                ParseNavigation(result, response, request.UserId);
            }
            return response;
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
            _solrDocumentParser.CompanyId = _textSearcher.CompanyId;
            _solrDocumentParser.UserId = request.UserId;
            _solrDocumentParser.ExtendedResult = result.ExtendedResult;
        }
        
        /// <summary>
        /// Parses the navigation.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="response">The response.</param>
        /// <param name="userId">The user identifier.</param>
        private void ParseNavigation(SolrResult result, SearchResponse response, int? userId)
        {
            response.NavigationGroups.Clear();
            var navigationParseResult = _specialFeatureSearchHelper.ParseNavigation(result, userId);
            if (navigationParseResult != null)
            {
                response.NavigationGroups.AddRange(navigationParseResult.NavigationGroups);
            }
        }

        /// <summary>
        /// Sets the navigation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void SetNavigation(SearchRequest request, SearchResponse response)
        {
            if (request.SearchOption.PreventNavigation) return;
            if (response.Count > 0)
            {
                var navigationGroups = _specialFeatureSearchHelper.GetNavigation(_specialFeatureSearchData, response.NavigationGroups);
                response.NavigationGroups.Clear();
                response.NavigationGroups.AddRange(navigationGroups);
            }
        }

        /// <summary>
        /// Logs the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="result">The result.</param>
        /// <param name="userData">The user data.</param>
        private void Log(SearchRequest request, SolrResult result, AppUserDTO userData)
        {
            _logger.TotalResult = result.NumberFound;
            _logger.ResponseTime = result.Header?.QueryTime;
            _logger.NavigationFilters.Clear();
            if (request.Filters != null && request.Filters.Count > 0)
            {
                _logger.NavigationFilters.AddRange(request.Filters);
            }
            _logger.UserId = request.UserId;
            _logger.SearchText = request.SearchText;
            _logger.SearchType = request.SearchType;
            _logger.UserData = userData;
            _logger.DocumentId = request.SpecialFeatureSearch.DocumentId;
            _logger.SpecialFeatureName = request.SpecialFeatureSearch.SpecialFeatureName;
            if (request.SearchLogging != null)
            {
                _logger.ApplicationName = request.SearchLogging.ApplicationName;
                _logger.SearchAction = request.SearchLogging.SearchAction;                
                if (request.StartOffset == 0 && !string.IsNullOrWhiteSpace(request.SearchLogging.SearchAction))
                {
                    _logger.LogUsage();
                }
            }
        }
        
        /// <summary>
        /// Resets this instance.
        /// </summary>
        private void Reset()
        {
            _textSearcher.Reset();
            _specialFeatureSearchData = null;
        }

        /// <summary>
        /// Sets the special feature metadata.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private void SetSpecialFeatureMetadata(SearchRequest request, SearchResponse response)
        {
            if (_specialFeatureSearchData != null)
            {
                response.SpecialFeatureMetadata = new SpecialFeatureMetadata
                {
                    DocumentId = _specialFeatureSearchData.DocumentId,
                    SpecialFeatureName = _specialFeatureSearchData.CurrentSpecialFeatureLink?.Name,
                    SpecialFeatureLabel = _specialFeatureSearchData.CurrentSpecialFeatureLink?.LabelOnFilterPanel,
                    DocumentTitle = _specialFeatureSearchData.DocumentTitle,
                    DocumentUrl = _specialFeatureSearchData.DocumentUrl,
                    ShowLawLink = _specialFeatureSearchData.ShowLawLink,
                    DocumentIdOfLaw = _specialFeatureSearchData.DocumentIdOfLaw,
                    SpecialFeatureNameOfLaw = _specialFeatureSearchData.SpecialFeatureNameOfLaw,
                    ShowParliamentSummaryLink = _specialFeatureSearchData.ShowParliamentSummaryLink,
                    ParliamentSummaryLinkLabel = _specialFeatureSearchData.ParliamentSummaryLinkLabel,
                    ParliamentSummarySpecialFeatureName = _specialFeatureSearchData.ParliamentSummarySpecialFeatureName,
                    ShowSpecialFeatureInBreadcrumb = !string.IsNullOrWhiteSpace(request.SpecialFeatureSearch?.SpecialFeatureName) && _specialFeatureSearchData.SpecialFeatureLinks != null && _specialFeatureSearchData.SpecialFeatureLinks.Count > 1,
                    ShowReferenceMessage = string.Equals(_specialFeatureSearchData.CurrentSpecialFeatureLink?.Name, SpecialFeatureLinkType.Ecli, StringComparison.OrdinalIgnoreCase)
                };
                response.SpecialFeatureMetadata.AlternativePublications.AddRange(_specialFeatureSearchData.AlternativePublications);
            }
        }

        /// <summary>
        /// Determines whether is cross reference search performed with non searchable special feature via API with the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///   <c>true</c> if is cross reference search performed with non searchable special feature via API with the specified request; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsSearchPerformedWithNonSearchableSpecialFeatureViaApi(SearchRequest request)
        {
            var isNonSearchableSpecialFeature = false;
            if (string.Equals(request.SearchType, SearchType.ParliamentHistory, StringComparison.OrdinalIgnoreCase) && request.SearchLogging != null && string.Equals(request.SearchLogging.ApplicationName, Application.Api, StringComparison.OrdinalIgnoreCase))
            {
                var searchableSpecialFeatures = SpecialFeatureLinkGenerator.GetSearchableSpecialFeaturesName();
                if (request.SpecialFeatureSearch != null && !searchableSpecialFeatures.Contains(request.SpecialFeatureSearch.SpecialFeatureName))
                {
                    isNonSearchableSpecialFeature = true;
                }
            }
            return isNonSearchableSpecialFeature;
        }

        #endregion
    }
}
