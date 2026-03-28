using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.Search.CustomFilter;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.SimilarCase;
using LI.BusinessLayer.Search.SimilarCase.Data;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Search;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Library;
using LI.Model.BusinessModel.Search;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.BusinessLayer.Search.TextSearch
{
    /// <summary>
    /// Text searcher class
    /// </summary>
    public class TextSearcher : BusinessBase, ITextSearcher
    {
        #region Member variables

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private readonly ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The navigation request processor
        /// </summary>
        private readonly INavigationRequestProcessor _navigationRequestProcessor;

        /// <summary>
        /// The custom filter request processor
        /// </summary>
        private readonly ICustomFilterRequestProcessor _customFilterRequestProcessor;

        /// <summary>
        /// The library catalog information repository
        /// </summary>
        private readonly ILibraryCatalogInformationRepository _libraryCatalogInformationRepository;

        /// <summary>
        /// The document boost query format
        /// </summary>
        private const string DocumentBoostQueryFormat = "map(query($d{0}),0,0,0,{1}),";

        /// <summary>
        /// The collection filter request processor
        /// </summary>
        private readonly ICollectionFilterRequestProcessor _collectionFilterRequestProcessor;

        /// <summary>
        /// The similar case provider
        /// </summary>
        private readonly ISimilarCaseProvider _similarCaseProvider;

        /// <summary>
        /// The total similar documents
        /// </summary>
        private int? _totalSimilarDocuments;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="TextSearcher" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="navigationRequestProcessor">The navigation request processor.</param>
        /// <param name="customFilterRequestProcessor">The custom filter request processor.</param>
        /// <param name="libraryCatalogInformationRepository">The library catalog information repository.</param>
        /// <param name="collectionFilterRequestProcessor">The collection filter request processor.</param>
        /// <param name="similarCaseProvider">The similar case provider.</param>
#pragma warning disable S107 // Methods should not have too many parameters
        public TextSearcher(string subSiteCode, ISolrIndexSearcher solrIndexSearcher, IAccessCodeFilterProvider accessCodeFilterProvider, INavigationRequestProcessor navigationRequestProcessor, ICustomFilterRequestProcessor customFilterRequestProcessor, ILibraryCatalogInformationRepository libraryCatalogInformationRepository, ICollectionFilterRequestProcessor collectionFilterRequestProcessor, ISimilarCaseProvider similarCaseProvider)
#pragma warning restore S107 // Methods should not have too many parameters
        {
            AppliedCustomFilters = new List<CustomFilterDetail>();
            AppliedCollectionFilters = new List<CollectionFilterDetail>();
            AutoClickNavigations = new List<string>();
            Filters = new List<ISolrQuery>();
            Fields = new List<string>();
            ExtraParams = new List<KeyValuePair<string, string>>();
            FacetQueries = new List<SolrFacetQuery>();
            DossierDocuments = new List<DossierDocument>();
            DocumentHavingAttachedNotes = new List<DossierDocument>();
            DossierType = string.Empty;
            Transactions = new List<TransactionInformation>();
            _solrIndexSearcher = solrIndexSearcher;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _navigationRequestProcessor = navigationRequestProcessor;
            _customFilterRequestProcessor = customFilterRequestProcessor;
            _libraryCatalogInformationRepository = libraryCatalogInformationRepository;
            _collectionFilterRequestProcessor = collectionFilterRequestProcessor;
            _similarCaseProvider = similarCaseProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent faceting.
        /// </summary>
        /// <value>
        /// Returns <c>true</c> if prevent faceting; otherwise, <c>false</c>.
        /// </value>
        public bool PreventFaceting { get; set; }

        /// <summary>
        /// Gets or sets the automatic click navigations.
        /// </summary>
        /// <value>
        /// The automatic click navigations.
        /// </value>
        public ICollection<string> AutoClickNavigations { get; }

        /// <summary>
        /// Gets or sets the applied custom filters.
        /// </summary>
        /// <value>
        /// The applied custom filters.
        /// </value>
        public ICollection<CustomFilterDetail> AppliedCustomFilters { get; }

        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<ISolrQuery> Filters { get; }

        /// <summary>
        /// Gets or sets the special feature query.
        /// </summary>
        /// <value>
        /// The special feature query.
        /// </value>
        public ISolrQuery SpecialFeatureQuery { get; set; }

        /// <summary>
        /// Gets the fields.
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        public ICollection<string> Fields { get; }

        /// <summary>
        /// Gets or sets the extra parameters.
        /// </summary>
        /// <value>
        /// The extra parameters.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<KeyValuePair<string, string>> ExtraParams { get; }

        /// <summary>
        /// Gets or sets the caller.
        /// </summary>
        /// <value>
        /// The caller.
        /// </value>
        public string Caller { get; set; }

        /// <summary>
        /// Gets the facet queries.
        /// </summary>
        /// <value>
        /// The facet queries.
        /// </value>
        public ICollection<SolrFacetQuery> FacetQueries { get; }

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <value>
        /// The dossier documents.
        /// </value>
        public ICollection<DossierDocument> DossierDocuments { get; }

        /// <summary>
        /// Gets the document having attached notes.
        /// </summary>
        /// <value>
        /// The document having attached notes.
        /// </value>
        public ICollection<DossierDocument> DocumentHavingAttachedNotes { get; }

        /// <summary>
        /// Gets the type of the dossier.
        /// </summary>
        /// <value>
        /// The type of the dossier.
        /// </value>
        public string DossierType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show parliament dossier facet.
        /// </summary>
        /// <value>
        /// <c>true</c> if show parliament dossier facet; otherwise, <c>false</c>.
        /// </value>
        public bool ShowParliamentDossierFacet { get; set; }

        /// <summary>
        /// Gets the transactions.
        /// </summary>
        /// <value>
        /// The transactions.
        /// </value>
        public ICollection<TransactionInformation> Transactions { get; }

        /// <summary>
        /// Gets or sets a value indicating whether use search configuration.
        /// </summary>
        /// <value>
        ///   <c>true</c> if use search configuration; otherwise, <c>false</c>.
        /// </value>
        public bool UseSearchConfiguration { get; set; }

        /// <summary>
        /// Gets the applied collection filters.
        /// </summary>
        /// <value>
        /// The applied collection filters.
        /// </value>
        public ICollection<CollectionFilterDetail> AppliedCollectionFilters { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _solrIndexSearcher.SubSiteCode = subSiteCode;
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
            _navigationRequestProcessor.SubSiteCode = subSiteCode;
            _customFilterRequestProcessor.SubSiteCode = subSiteCode;
            _similarCaseProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _solrIndexSearcher.UiCultureCode = uiCultureCode;
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
            _navigationRequestProcessor.UiCultureCode = uiCultureCode;
            _customFilterRequestProcessor.UiCultureCode = uiCultureCode;
            _similarCaseProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Searches using specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns result of search
        /// </returns>
        public SolrResult Search(SearchRequest request)
        {
            if (request == null) return new SolrResult();
            if (request.DossierId.HasValue && DossierDocuments.Count == 0) return new SolrResult();
            var timer = Stopwatch.StartNew();
            _solrIndexSearcher.FilterQueries.Clear();
            _solrIndexSearcher.Fields.Clear();
            _solrIndexSearcher.ExtraParams.Clear();
            _solrIndexSearcher.SolrFixedParameters = SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
            _solrIndexSearcher.Start = request.StartOffset;
            _solrIndexSearcher.Rows = AutoClickNavigations != null && AutoClickNavigations.Count > 0 ? 0 : request.Rows ?? ConfigurationParameter.PageSizeForSearchResults;
            _solrIndexSearcher.Fields.AddRange(Fields.Count > 0 ? Fields : GetSearchFields(request));
            _totalSimilarDocuments = null;
            SetSortOrder(request);
            GetSearchQuery(request);
            ParseNavigationSelection(request);
            SetLanguageFilter(request);
            _solrIndexSearcher.FilterQueries.AddRange(Filters);
            if (request.SearchOption != null && request.SearchOption.IsInternalContentSearch)
            {
                _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.AccessCode, AccessCodeProvider.GetInternalContentAccessCode(CompanyId, SubSiteCode)));
                _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.InternalContent));
            }
            else if (request.SearchOption != null && request.SearchOption.IsLibraryCatalogSearch)
            {
                _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Catalog));
                _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.AccessCode, AccessCodeProvider.GetLibraryCatalogAccessCode(CompanyId, SubSiteCode)));
                if (request.SearchOption.IsLibraryCatalogBorrowerSearch)
                {
                    var catalogDocumentIds = _libraryCatalogInformationRepository.GetLibraryCatalogDocumentIds(request.SearchText, CompanyId);
                    _solrIndexSearcher.FilterQueries.Add(catalogDocumentIds?.Count > 0 ? new SolrMultipleValueFieldQuery(SearchIndex.Id, catalogDocumentIds) { Operator = QueryOperator.Or } : new SolrMultipleValueFieldQuery(SearchIndex.Id, Guid.NewGuid().ToString()));
                }
            }
            else
            {
                ParseCustomFiltersSelection(request);
                ParseCollectionFilterSelection(request);
                AddAdvanceSearchFilters(request);
                SetAccessCodeFilter(request);
                SetSourceFilter(request);
                SetLawAreaFilter(request);
            }
            SetDateFilter(request);
            SetGrouping(request);
            _solrIndexSearcher.ExtraParams.AddRange(ExtraParams);
            _solrIndexSearcher.Caller = Caller;
            var result = _solrIndexSearcher.Execute();
            SetSimilarDocumentTotal(request, result);
            Transactions.AddRange(_solrIndexSearcher.Transactions);
            timer.Stop();
            Transactions.Insert(0, new TransactionInformation { TransactionType = SearchTransactionType.PerformSearch, ParentTransactionType = SearchTransactionType.TotalSearch, Duration = timer.ElapsedMilliseconds, Level = 1 });
            return result;
        }

        /// <summary>
        /// Resets this instance.
        /// </summary>
        public void Reset()
        {
            SpecialFeatureQuery = null;
            Filters.Clear();
            ExtraParams.Clear();
            Fields.Clear();
            FacetQueries.Clear();
            AutoClickNavigations.Clear();
            DossierDocuments.Clear();
            DocumentHavingAttachedNotes.Clear();
            ShowParliamentDossierFacet = false;
            Caller = null;
            AppliedCustomFilters.Clear();
            AppliedCollectionFilters.Clear();
            Transactions.Clear();
            UseSearchConfiguration = false;
            _totalSimilarDocuments = null;
        }

        /// <summary>
        /// Sets the shard parameter.
        /// </summary>
        public void SetShardParameter()
        {
            var shards = SolrUrlProvider.GetSolrShardsForAlertProcess(SubSiteCode);
            if (shards.Count > 0)
            {
                _solrIndexSearcher.ShardParameters = new ShardParameters(ShardSeparator.LoadBalance, shards);
            }
        }

        /// <summary>
        /// Sets the date filter.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetDateFilter(SearchRequest request)
        {
            if (request.DateFilters == null) return;
            if (request.DateFilters.TimestampFilters?.Count > 0)
            {
                _solrIndexSearcher.FilterQueries.AddRange(GetTimestampFilters(request.DateFilters.TimestampFilters));
            }
            if (request.DateFilters.DateAddedFilters?.Count > 0)
            {
                _solrIndexSearcher.FilterQueries.AddRange(GetDateAddedFilters(request.DateFilters.DateAddedFilters));
            }
        }

        /// <summary>
        /// Gets the timestamp filters.
        /// </summary>
        /// <param name="dateFilters">The date filters.</param>
        /// <returns>Returns timestamp filters</returns>
        private static ICollection<ISolrQuery> GetTimestampFilters(ICollection<DateFilter> dateFilters)
        {
            var filters = new List<ISolrQuery>();
            if (dateFilters?.Count > 0)
            {
                foreach (var dateFilter in dateFilters.Where(dateFilter => dateFilter != null))
                {
                    if (dateFilter.IsRange)
                    {
                        filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.Timestamp, dateFilter.From.HasValue ? new SolrDate(dateFilter.From.Value) : (SolrDate?)null, dateFilter.To.HasValue ? new SolrDate(dateFilter.To.Value) : (SolrDate?)null)));
                    }
                    else if (dateFilter.From.HasValue)
                    {
                        filters.Add(new SolrNoCacheQuery(new SolrFieldQuery(SearchIndex.Timestamp, new SolrDate(dateFilter.From.Value).ToString())));
                    }
                }
            }
            return filters;
        }

        /// <summary>
        /// Gets the date added filters.
        /// </summary>
        /// <param name="dateFilters">The date filters.</param>
        /// <returns>Returns date added filters</returns>
        private static ICollection<ISolrQuery> GetDateAddedFilters(ICollection<DateFilter> dateFilters)
        {
            var filters = new List<ISolrQuery>();
            if (dateFilters?.Count > 0)
            {
                foreach (var dateFilter in dateFilters.Where(dateFilter => dateFilter != null))
                {
                    if (dateFilter.IsRange)
                    {
                        filters.Add(new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, dateFilter.From.HasValue ? new SolrDate(dateFilter.From.Value.Date, true) : (SolrDate?)null, dateFilter.To.HasValue ? new SolrDate(dateFilter.To.Value.Date, true) : (SolrDate?)null)));
                    }
                    else if (dateFilter.From.HasValue)
                    {
                        filters.Add(new SolrNoCacheQuery(new SolrFieldQuery(SearchIndex.DateAdd, new SolrDate(dateFilter.From.Value.Date, true).ToString())));
                    }
                }
            }
            return filters;
        }

        /// <summary>
        /// Gets the application parameter.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns application parameter</returns>
        private ApplicationParameter GetApplicationParameter(SearchRequest request)
        {
            var useCitationIndex = (string.Equals(request.SearchType, SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase)) && string.Equals(request.Sort, TextSearchSortOrder.RelevanceDesc, StringComparison.OrdinalIgnoreCase);
            var applicationParameter = new ApplicationParameter
            {
                UserQuery = request.SearchText,
                UseCitationIndex = useCitationIndex,
                Language = UiCultureCode
            };
            if (request.AdvanceSearch != null)
            {
                applicationParameter.TitleQuery = request.AdvanceSearch.TitleSearchText;
                applicationParameter.AuthorQuery = request.AdvanceSearch.AuthorSearchText;
                applicationParameter.NotQuery = request.AdvanceSearch.NotSearchText;
                applicationParameter.BooleanWildcardSearch = request.AdvanceSearch.IsBooleanWildcardSearch;
                applicationParameter.QueryOperator = request.AdvanceSearch.QueryOperator;
            }
            if (string.Equals(request.SearchType, SearchType.QueryAssistantSearch, StringComparison.OrdinalIgnoreCase))
            {
                applicationParameter.BooleanWildcardSearch = true;
            }
            return applicationParameter;
        }

        /// <summary>
        /// Parses the navigation selection.
        /// </summary>
        /// <param name="request">The request.</param>
        private void ParseNavigationSelection(SearchRequest request)
        {
            var timer = Stopwatch.StartNew();
            _navigationRequestProcessor.UserId = request.UserId;
            _navigationRequestProcessor.Navigations.Clear();
            _navigationRequestProcessor.Navigations.AddRange(request.Filters);
            _navigationRequestProcessor.AutoClickNavigations.Clear();
            _navigationRequestProcessor.AutoClickNavigations.AddRange(AutoClickNavigations);
            _navigationRequestProcessor.PreventFaceting = request.StartOffset != 0 || PreventFaceting;
            _navigationRequestProcessor.ExcludedFilters.Clear();
            _navigationRequestProcessor.ExcludedFilters.AddRange(request.ExcludedFilters);
            _navigationRequestProcessor.ShowAuthorsFacet = IsAuthorSearchTextExist(request);
            _navigationRequestProcessor.FacetQueries.Clear();
            _navigationRequestProcessor.FacetQueries.AddRange(FacetQueries);
            _navigationRequestProcessor.ShowParliamentDossierFacet = ShowParliamentDossierFacet;
            _navigationRequestProcessor.Process();
            if (_navigationRequestProcessor.Filters != null)
            {
                ((List<ISolrQuery>)_solrIndexSearcher.FilterQueries).AddRange(_navigationRequestProcessor.Filters);
            }
            _solrIndexSearcher.Facet = new FacetParameters
            {
                Facets = _navigationRequestProcessor.Facets
            };
            _solrIndexSearcher.ExcludedFilterQueries.Clear();
            _solrIndexSearcher.ExcludedFilterQueries.AddRange(_navigationRequestProcessor.ExcludedFilterQueries);
            timer.Stop();
            Transactions.Add(new TransactionInformation { TransactionType = SearchTransactionType.NavigationSelectionParsing, ParentTransactionType = SearchTransactionType.PerformSearch, Duration = timer.ElapsedMilliseconds, Level = 2 });
        }

        /// <summary>
        /// Sets the grouping.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetGrouping(SearchRequest request)
        {
            var groupField = SearchIndex.Search2Fc;
            if (!ConfigurationParameter.EnableResultsGroupingForBooks || (request.SearchOption != null && request.SearchOption.PreventGrouping) || (request.Filters != null && request.Filters.Any(DocumentGroupHelper.IsGroupFilter))) return;
            _solrIndexSearcher.ResultCollapsing = new ResultCollapsingParameters(groupField)
            {
                NullPolicy = ResultCollapsingNullPolicy.Expand
            };
            _solrIndexSearcher.ResultExpanding = new ResultExpandingParameters
            {
                Rows = 2
            };
            var topResultBoost = SearchConfigurationManager.GetKey(SearchParameter.TopResultBoost, SubSiteCode, string.Empty);
            if (!string.IsNullOrWhiteSpace(topResultBoost))
            {
                ExtraParams.Add(new KeyValuePair<string, string>(QueryStringParameter.TopResultBoost, topResultBoost));
            }
        }

        /// <summary>
        /// Parses the custom filters selection.
        /// </summary>
        /// <param name="request">The request.</param>
        private void ParseCustomFiltersSelection(SearchRequest request)
        {
            AppliedCustomFilters.Clear();
            if (request.Filters.HasItem())
            {
                var timer = Stopwatch.StartNew();
                var customFilterValue = request.Filters.FirstOrDefault(item => !string.IsNullOrWhiteSpace(item) && item.Contains(CustomNavigations.CustomFilters + ":"));
                if (!string.IsNullOrWhiteSpace(customFilterValue))
                {
                    var customFilter = NavigationUtility.ParseFilter(customFilterValue);
                    var appliedCustomFilterIds = customFilter.Item2.Select(item => Convert.ToInt32(item, CultureInfo.InvariantCulture)).ToList();
                    _customFilterRequestProcessor.UserId = request.UserId;
                    _customFilterRequestProcessor.CompanyId = CompanyId;
                    _customFilterRequestProcessor.Process(appliedCustomFilterIds);
                    if (_customFilterRequestProcessor.FilterQuery != null)
                    {
                        _solrIndexSearcher.FilterQueries.Add(_customFilterRequestProcessor.FilterQuery);
                    }
                    if (_customFilterRequestProcessor.AppliedCustomFilters.HasItem())
                    {
                        AppliedCustomFilters.AddRange(_customFilterRequestProcessor.AppliedCustomFilters);
                    }
                    if (_customFilterRequestProcessor.QueryParameters != null && _customFilterRequestProcessor.QueryParameters.Count > 0)
                    {
                        _solrIndexSearcher.ExtraParams.AddRange(_customFilterRequestProcessor.QueryParameters);
                    }
                }
                timer.Stop();
                Transactions.Add(new TransactionInformation { TransactionType = SearchTransactionType.CustomFilterSelectionParsing, ParentTransactionType = SearchTransactionType.PerformSearch, Duration = timer.ElapsedMilliseconds, Level = 2 });
            }
        }

        /// <summary>
        /// Determines whether the specified request has custom filter selection.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///   <c>true</c> if the specified request has custom filter selection; otherwise, <c>false</c>.
        /// </returns>
        private static bool HasCustomFilterSelection(SearchRequest request)
        {
            return request.Filters != null && request.Filters.Any(item => !string.IsNullOrWhiteSpace(item) && item.Contains(CustomNavigations.CustomFilters + ":"));
        }

        /// <summary>
        /// Adds the advance search filters.
        /// </summary>
        /// <param name="request">The request.</param>
        private void AddAdvanceSearchFilters(SearchRequest request)
        {
            if (request.AdvanceSearch != null)
            {
                if (!string.IsNullOrWhiteSpace(request.AdvanceSearch.DateFilterField))
                {
                    var filter = DateRangeFilterGenerator.GetFilter(AdvanceSearchDateFilterFieldMapper.GetMapping(request.AdvanceSearch.DateFilterField), request.AdvanceSearch.DateFilterStartValue, request.AdvanceSearch.DateFilterEndValue);
                    if (filter != null)
                    {
                        _solrIndexSearcher.FilterQueries.Add(filter);
                    }
                }
                if (request.AdvanceSearch.AdvanceFilters != null && request.AdvanceSearch.AdvanceFilters.Count > 0)
                {
                    var filter = _customFilterRequestProcessor.GetAdvanceFilterQuery(request.AdvanceSearch.AdvanceFilters);
                    if (filter != null)
                    {
                        _solrIndexSearcher.FilterQueries.Add(filter);
                    }
                }
            }
        }

        /// <summary>
        /// Determines whether author search text exist in the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        ///   <c>true</c> if author search text exist; otherwise, <c>false</c>.
        /// </returns>
        private static bool IsAuthorSearchTextExist(SearchRequest request)
        {
            return !string.IsNullOrWhiteSpace(request?.AdvanceSearch?.AuthorSearchText);
        }

        /// <summary>
        /// Gets the search query.
        /// </summary>
        /// <param name="request">The request.</param>
        private void GetSearchQuery(SearchRequest request)
        {
            if (request != null)
            {
                var timer = Stopwatch.StartNew();
                if (request.DossierId.HasValue && request.DossierId.Value > 0)
                {
                    GetDossierSearchQuery(request);
                }
                else if (SpecialFeatureQuery != null)
                {
                    _solrIndexSearcher.Query = SolrQuery.All;
                    if (!string.IsNullOrWhiteSpace(request.SearchText))
                    {
                        var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = request.SearchText, IsBoostWithFilter = true, Language = UiCultureCode }, SubSiteCode);
                        SetExtraParameters(queryConstructor);
                        _solrIndexSearcher.Query = new SolrQuery(queryConstructor.Query);
                    }
                    else if (!string.IsNullOrWhiteSpace(request.RankingSearchText))
                    {
                        var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = request.RankingSearchText, IsBoostWithoutFilter = true, Language = UiCultureCode }, SubSiteCode);
                        SetExtraParameters(queryConstructor);
                        _solrIndexSearcher.Query = new SolrQuery(queryConstructor.Query);
                    }
                    _solrIndexSearcher.FilterQueries.Add(SpecialFeatureQuery);
                    _solrIndexSearcher.FilterQueries.Add(new SolrQuery(ConfigurationParameter.SearchVisibilityFilter));
                }
                else if (request.SimilarCaseSearch != null)
                {
                    SetSimilarCaseSearchQuery(request);
                }
                else
                {
                    if (((string.Equals(request.SearchType, SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) || string.Equals(Caller, SolrQueryCaller.FilterSearch, StringComparison.OrdinalIgnoreCase)) && SearchTextValidator.IsAllSearchText(request.SearchText) && !HasCustomFilterSelection(request) && !UseSearchConfiguration) || (request.SearchOption != null && request.SearchOption.IsLibraryCatalogBorrowerSearch))
                    {
                        _solrIndexSearcher.Query = SolrQuery.All;
                    }
                    else if (request.SearchOption != null && request.SearchOption.IsTitleSearch)
                    {
                        var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { TitleQuery = request.SearchText, Language = UiCultureCode }, SubSiteCode);
                        SetExtraParameters(queryConstructor);
                        _solrIndexSearcher.Query = new SolrQuery(queryConstructor.Query);
                    }
                    else
                    {
                        var queryConstructor = SearchConfigurationManager.GetQueryConstructor(GetApplicationParameter(request), SubSiteCode);
                        _solrIndexSearcher.Query = string.IsNullOrWhiteSpace(queryConstructor.Query) ? SolrQuery.All : new SolrQuery(queryConstructor.Query);
                        SetExtraParameters(queryConstructor);
                    }
                    _solrIndexSearcher.FilterQueries.Add(new SolrQuery(ConfigurationParameter.SearchVisibilityFilter));
                }
                timer.Stop();
                Transactions.Add(new TransactionInformation { TransactionType = SearchTransactionType.GenerateSearchQuery, ParentTransactionType = SearchTransactionType.PerformSearch, Duration = timer.ElapsedMilliseconds, Level = 2 });
            }
        }

        /// <summary>
        /// Sets the extra parameters.
        /// </summary>
        /// <param name="queryConstructor">The query constructor.</param>
        private void SetExtraParameters(QueryConstructor queryConstructor)
        {
            if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
            {
                _solrIndexSearcher.ExtraParams.AddRange(queryConstructor.QueryParameters);
            }
        }

        /// <summary>
        /// Gets the dossier search query.
        /// </summary>
        /// <param name="request">The request.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity")]
        private void GetDossierSearchQuery(SearchRequest request)
        {
            if (DossierDocuments.Count > 0 || DocumentHavingAttachedNotes.Count > 0)
            {
                var allDocuments = DossierDocuments;
                if (!string.IsNullOrWhiteSpace(request.SearchText))
                {
                    var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = request.SearchText, QueryWithoutRanking = true, Language = UiCultureCode }, SubSiteCode);
                    if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
                    {
                        _solrIndexSearcher.ExtraParams.AddRange(queryConstructor.QueryParameters);
                    }
                    var queryFilter = SolrMultipleCriteriaQuery.Create(QueryOperator.And, new SolrQuery(queryConstructor.Query), new SolrMultipleValueFieldQuery(SearchIndex.Id, DossierDocuments.Select(x => x.DocumentId)));
                    if (DocumentHavingAttachedNotes.Count > 0)
                    {
                        allDocuments = DossierDocuments.Union(DocumentHavingAttachedNotes).GroupBy(x => x.DocumentId).Select(x => new DossierDocument { DocumentId = x.Key, SortingPriority = x.First().SortingPriority, DateAdded = x.First().DateAdded }).ToList();
                        var queryFilterWithNote = SolrMultipleCriteriaQuery.Create(QueryOperator.Or, queryFilter, new SolrMultipleValueFieldQuery(SearchIndex.Id, DocumentHavingAttachedNotes.Select(x => x.DocumentId)));
                        _solrIndexSearcher.FilterQueries.Add(queryFilterWithNote);
                    }
                    else
                    {
                        _solrIndexSearcher.FilterQueries.Add(queryFilter);
                    }
                }
                else
                {
                    _solrIndexSearcher.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.Id, DossierDocuments.Select(x => x.DocumentId)));
                }
                if ((request.SearchOption == null || !request.SearchOption.IsSubDossierDocumentCountCall) && (string.IsNullOrWhiteSpace(request.Sort) || string.Equals(request.Sort, TextSearchSortOrder.RelevanceDesc, StringComparison.OrdinalIgnoreCase) || string.Equals(request.Sort, DossierSortOrder.DateAddedDesc, StringComparison.OrdinalIgnoreCase)))
                {
                    allDocuments = string.Equals(request.Sort, DossierSortOrder.DateAddedDesc, StringComparison.OrdinalIgnoreCase) ? allDocuments.OrderByDescending(x => x.DateAdded).ToList() : allDocuments.OrderBy(x => x.SortingPriority).ToList();
                    _solrIndexSearcher.Query = new SolrQuery("_query_:{!func}$sortFunc");
                    _solrIndexSearcher.ExtraParams.Add(new KeyValuePair<string, string>("sortFunc", string.Format(CultureInfo.InvariantCulture, "sum({0})", GetSearchBoostQuery(allDocuments.Count, ConfigurationParameter.MaxDossierDocuments))));
                    _solrIndexSearcher.ExtraParams.AddRange(GetMappingParameters(allDocuments.Select(x => x.DocumentId).ToList()));
                }
            }
        }

        /// <summary>
        /// Sets the similar case search Query.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetSimilarCaseSearchQuery(SearchRequest request)
        {
            var similarCaseServiceResponse = GetSimilarCases(request);
            var documentIds = similarCaseServiceResponse != null && similarCaseServiceResponse.DocumentsIds.Count > 0 ? similarCaseServiceResponse.DocumentsIds : new List<string> { Guid.NewGuid().ToString() };
            _totalSimilarDocuments = similarCaseServiceResponse != null ? (int?)similarCaseServiceResponse.TotalDocuments : null;
            _solrIndexSearcher.Start = 0;
            _solrIndexSearcher.Query = new SolrQuery("_query_:{!func}$sortFunc");
            _solrIndexSearcher.ExtraParams.Add(new KeyValuePair<string, string>("sortFunc", string.Format(CultureInfo.InvariantCulture, "sum({0})", GetSearchBoostQuery(documentIds.Count, ConfigurationParameter.PageSizeForSearchResults))));
            _solrIndexSearcher.ExtraParams.AddRange(GetMappingParameters(documentIds));
            _solrIndexSearcher.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.Id, documentIds));
        }

        /// <summary>
        /// Gets the similar cases.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Similar case service response
        /// </returns>
        private SimilarCaseServiceResponse GetSimilarCases(SearchRequest request)
        {
            var rows = ConfigurationParameter.PageSizeForSearchResults;
            var similarCaseServiceRequest = new SimilarCaseServiceRequest
            {
                PageNumber = request.StartOffset / rows,
                Rows = rows,
                SourceDocumentId = request.SimilarCaseSearch.SourceDocumentId
            };
            similarCaseServiceRequest.ChunkIds.AddRange(request.SimilarCaseSearch.ChunkIds);
            return _similarCaseProvider.GetSimilarCases(similarCaseServiceRequest);
        }

        /// <summary>
        /// Gets the access code.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns access code.</returns>
        private string GetAccessCode(SearchRequest request)
        {
            return request.DossierId.HasValue && request.DossierId > 0 ? _accessCodeFilterProvider.GetAllSubSiteFilterForDossierByUser(UserId, CompanyId, request.DossierId.Value) : _accessCodeFilterProvider.GetFilterByUser(UserId, CompanyId);
        }

        /// <summary>
        /// Gets the search boost query.
        /// </summary>
        /// <param name="documentCount">The document count.</param>
        /// <param name="maxDocument">The maximum document.</param>
        /// <returns>
        /// Returns boost query for document search.
        /// </returns>
        private static string GetSearchBoostQuery(int documentCount, int maxDocument)
        {
            var functionalQuery = new StringBuilder();
            if (documentCount > 0)
            {
                var max = maxDocument + 1;
                for (var count = 1; count <= documentCount; count++)
                {
                    functionalQuery.Append(string.Format(CultureInfo.InvariantCulture, DocumentBoostQueryFormat, count, max - count));
                }
            }
            return !string.IsNullOrWhiteSpace(Convert.ToString(functionalQuery, CultureInfo.InvariantCulture)) ? Convert.ToString(functionalQuery, CultureInfo.InvariantCulture)?.Substring(0, functionalQuery.Length - 1) : Convert.ToString(functionalQuery, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Gets the mapping parameters.
        /// </summary>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        /// Returns the mapping id for query boost
        /// </returns>
        private static ICollection<KeyValuePair<string, string>> GetMappingParameters(ICollection<string> documentIds)
        {
            var mappingIds = new List<KeyValuePair<string, string>>();
            if (documentIds != null && documentIds.Count > 0)
            {
                int count = 1;
                foreach (var documentId in documentIds)
                {
                    var mappingId = new KeyValuePair<string, string>(string.Format(CultureInfo.InvariantCulture, "d{0}", count.ToString(CultureInfo.InvariantCulture)), string.Format(CultureInfo.InvariantCulture, "ID:{0}", documentId));
                    mappingIds.Add(mappingId);
                    count++;
                }
            }
            return mappingIds;
        }

        /// <summary>
        /// Sets the sort order.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetSortOrder(SearchRequest request)
        {
            _solrIndexSearcher.OrderBy.Clear();
            if (request.SearchOption == null || !request.SearchOption.IsSubDossierDocumentCountCall)
            {
                _solrIndexSearcher.OrderBy.AddRange(SortOrderMapper.GetMapping(request.Sort, UiCultureCode));
            }
        }

        /// <summary>
        /// Gets the search fields.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns search field list
        /// </returns>
        private ICollection<string> GetSearchFields(SearchRequest request)
        {
            var searchFields = SearchField.GetFields(UiCultureCode);
            if (request.AlertSearch == null && !SearchTextValidator.IsAllSearchText(request.SearchText) && string.Equals(TextSearchSortOrder.RelevanceDesc, request.Sort, StringComparison.OrdinalIgnoreCase) && (string.Equals(request.SearchType, SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase)))
            {
                searchFields.AddRange(new List<string> { SearchIndex.TextQueryWeightDynamicFunction, SearchIndex.DateBoostDynamicFunction, SearchIndex.BibliometricBoostDynamicFunction });
            }
            return searchFields;
        }

        /// <summary>
        /// Sets the language filter.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetLanguageFilter(SearchRequest request)
        {
            if (string.Equals(request.SearchType, SearchType.Basic, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, SearchType.Comprehensive, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, SearchType.DocumentBrowserWithBron, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, SearchType.CurrentContent, StringComparison.OrdinalIgnoreCase) || string.Equals(Caller, SolrQueryCaller.FilterSearch, StringComparison.OrdinalIgnoreCase) || string.Equals(request.SearchType, SearchType.QueryAssistantSearch, StringComparison.OrdinalIgnoreCase))
            {
                var filterQuery = LanguageHelper.GetLanguageCodeFilterForDocumentSearch(UiCultureCode);
                if (filterQuery != null)
                {
                    _solrIndexSearcher.FilterQueries.Add(filterQuery);
                }
            }
        }

        /// <summary>
        /// Sets the access code filter.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetAccessCodeFilter(SearchRequest request)
        {
            if (request.SimilarCaseSearch != null) return;
            var accessCodeTimer = Stopwatch.StartNew();
            var accessCodeFilter = GetAccessCode(request);
            var excludedSourcesSolrFilter = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
            if (!string.IsNullOrWhiteSpace(accessCodeFilter))
            {
                if (string.Equals(Core.Common.Constants.DossierType.Citation, DossierType, StringComparison.OrdinalIgnoreCase))
                {
                    _solrIndexSearcher.Fields.Add(string.Format(CultureInfo.InvariantCulture, "{0}:if(gt(query({{!lucene v=${1}}}),0), true,false)", SearchIndex.HasAccess, QueryStringParameter.HasAccessCodes));
                    ExtraParams.Add(new KeyValuePair<string, string>(QueryStringParameter.HasAccessCodes, accessCodeFilter));
                }
                else
                {
                    _solrIndexSearcher.FilterQueries.Add(new SolrQuery(accessCodeFilter));
                }
            }

            if (!string.IsNullOrWhiteSpace(excludedSourcesSolrFilter))
            {
                _solrIndexSearcher.FilterQueries.Add(new SolrQuery(excludedSourcesSolrFilter));
            }
            accessCodeTimer.Stop();
            Transactions.Add(new TransactionInformation { TransactionType = SearchTransactionType.SetAccessCodeFilter, ParentTransactionType = SearchTransactionType.PerformSearch, Duration = accessCodeTimer.ElapsedMilliseconds, Level = 2 });
        }

        /// <summary>
        /// Parses the collection filter selection.
        /// </summary>
        /// <param name="request">The request.</param>
        private void ParseCollectionFilterSelection(SearchRequest request)
        {
            AppliedCollectionFilters.Clear();
            if (request.Filters.HasItem())
            {
                var timer = Stopwatch.StartNew();
                var collectionFilterValue = request.Filters.FirstOrDefault(item => !string.IsNullOrWhiteSpace(item) && item.Contains(CustomNavigations.CollectionFilter + ":"));
                if (!string.IsNullOrWhiteSpace(collectionFilterValue))
                {
                    var collectionFilter = NavigationUtility.ParseFilter(collectionFilterValue);
                    var appliedCollectionFilterIds = collectionFilter.Item2.Select(item => Convert.ToInt64(item, CultureInfo.InvariantCulture)).ToList();
                    _collectionFilterRequestProcessor.ProcessCollectionFilter(request.UserId, appliedCollectionFilterIds);
                    if (_collectionFilterRequestProcessor.FilterQuery != null)
                    {
                        _solrIndexSearcher.FilterQueries.Add(_collectionFilterRequestProcessor.FilterQuery);
                    }
                    if (_collectionFilterRequestProcessor.AppliedCollectionFilters.HasItem())
                    {
                        AppliedCollectionFilters.AddRange(_collectionFilterRequestProcessor.AppliedCollectionFilters);
                    }
                }
                timer.Stop();
                Transactions.Add(new TransactionInformation { TransactionType = SearchTransactionType.CollectionFilterSelectionParsing, ParentTransactionType = SearchTransactionType.PerformSearch, Duration = timer.ElapsedMilliseconds, Level = 2 });
            }
        }

        /// <summary>
        /// Sets the source filter.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetSourceFilter(SearchRequest request)
        {
            if (request.Sources?.Count > 0)
            {
                _solrIndexSearcher.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.Source, request.Sources) { Operator = QueryOperator.Or });
            }
        }

        /// <summary>
        /// Sets the law area filter.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetLawAreaFilter(SearchRequest request)
        {
            if (string.Equals(request.SearchType, SearchType.QueryAssistantSearch, StringComparison.OrdinalIgnoreCase) && request.LawAreas?.Count > 0)
            {
                _solrIndexSearcher.FilterQueries.Add(new SolrMultipleValueFieldQuery(SearchIndex.LawArea, request.LawAreas) { Operator = QueryOperator.Or });
            }
        }

        /// <summary>
        /// Sets the similar document total.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="result">The result.</param>
        private void SetSimilarDocumentTotal(SearchRequest request, SolrResult result)
        {
            if (request.SimilarCaseSearch != null && _totalSimilarDocuments.HasValue)
            {
                result.NumberFound = _totalSimilarDocuments.Value;
            }
        }

        #endregion
    }
}
