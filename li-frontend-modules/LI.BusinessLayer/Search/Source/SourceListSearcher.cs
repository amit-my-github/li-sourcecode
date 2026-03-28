using AutoMapper;
using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Configuration;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Source;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using static System.FormattableString;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Source list searcher class
    /// </summary>
    public class SourceListSearcher : BusinessBase, ISourceListSearcher
    {
        #region Member variables

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private readonly ISolrIndexSearcher _solrIndexSearcher;

        /// <summary>
        /// The source list filter generator
        /// </summary>
        private readonly ISourceListFilterGenerator _sourceListFilterGenerator;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The source and catalog alert filter provider
        /// </summary>
        private readonly ISourceAndCatalogAlertFilterProvider _sourceAndCatalogAlertFilterProvider;

        /// <summary>
        /// The source list searcher unit of work
        /// </summary>
        private readonly ISourceListSearcherUnitOfWork _sourceListSearcherUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceListSearcher" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        /// <param name="sourceListFilterGenerator">The source list filter generator.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="sourceAndCatalogAlertFilterProvider">The source and catalog alert filter provider.</param>
        /// <param name="sourceListSearcherUnitOfWork">The source list searcher unit of work.</param>
        public SourceListSearcher(string subSiteCode, ISolrIndexSearcher solrIndexSearcher, ISourceListFilterGenerator sourceListFilterGenerator, IAccessCodeFilterProvider accessCodeFilterProvider, ISubSiteInformation subSiteInformation, ISourceAndCatalogAlertFilterProvider sourceAndCatalogAlertFilterProvider, ISourceListSearcherUnitOfWork sourceListSearcherUnitOfWork)
        {
            NavigationBreadcrumb = new List<SourceBreadcrumb>();
            _solrIndexSearcher = solrIndexSearcher;
            _sourceListFilterGenerator = sourceListFilterGenerator;
            _accessCodeFilterProvider = accessCodeFilterProvider;
            _subSiteInformation = subSiteInformation;
            _sourceListSearcherUnitOfWork = sourceListSearcherUnitOfWork;
            _sourceAndCatalogAlertFilterProvider = sourceAndCatalogAlertFilterProvider;
            SubSiteCode = subSiteCode;
        }

        #endregion 

        #region Properties

        /// <summary>
        /// Gets or sets the navigation breadcrumb.
        /// </summary>
        /// <value>
        /// The navigation breadcrumb.
        /// </value>
        public ICollection<SourceBreadcrumb> NavigationBreadcrumb { get; }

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
            _sourceListFilterGenerator.SubSiteCode = subSiteCode;
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
            _sourceAndCatalogAlertFilterProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _solrIndexSearcher.UiCultureCode = uiCultureCode;
            _sourceListFilterGenerator.UiCultureCode = uiCultureCode;
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
            _sourceAndCatalogAlertFilterProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Searches the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return source list
        /// </returns>
        public SolrResult Search(SourceListRequest request)
        {
            _solrIndexSearcher.FilterQueries.Clear();
            _solrIndexSearcher.ExtraParams.Clear();
            _solrIndexSearcher.ExtraQueries.Clear();
            _solrIndexSearcher.ExcludedFilterQueries.Clear();
            NavigationBreadcrumb.Clear();
            if (request == null) return null;
            _solrIndexSearcher.SolrFixedParameters = SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
            var companyId = 0;
            if (request.UserId > 0)
            {
                companyId = _sourceListSearcherUnitOfWork.AppUserRepository.GetCompanyId(request.UserId) ?? 0;
            }
            if (request.UserId > 0 && companyId > 0)
            {
                var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(request.UserId, companyId);
                if (!string.IsNullOrWhiteSpace(accessCodeFilter))
                {
                    _solrIndexSearcher.FilterQueries.Add(new SolrQuery(accessCodeFilter));
                }
                //NOTE: No need to add excluded sources filter because BE doesn't load disabled sources in solr.
            }
            _solrIndexSearcher.Start = request.StartOffset;
            _solrIndexSearcher.Rows = request.Rows ?? ConfigurationParameter.PageSizeForSearchResults;
            _solrIndexSearcher.OrderBy.Clear();
            _solrIndexSearcher.OrderBy.AddRange(GetSorting(request));
            _solrIndexSearcher.Fields.Clear();
            _solrIndexSearcher.Fields.AddRange(new[] { SearchIndex.Source, LanguageField.GetPrimaryTitleField(UiCultureCode), SearchIndex.SourceType, SearchIndex.Url, SearchIndex.SourceId, SearchIndex.IssueNumber, SearchIndex.DatePublication, SearchIndex.Publisher, LanguageField.GetSourceHfField(UiCultureCode), SearchIndex.Id, SearchIndex.Authors, SearchIndex.DocumentVisibility, SearchIndex.SpecialFeatures, SearchIndex.IsbnIssn });
            var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = request.SearchText, QueryWithoutRanking = true, Language = UiCultureCode }, SubSiteCode);
            _solrIndexSearcher.Query = GetQuery(queryConstructor.Query, request.SortBy);
            if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
            {
                _solrIndexSearcher.ExtraParams.AddRange(queryConstructor.QueryParameters);
            }
            var filters = _sourceListFilterGenerator.Generate(request);
            if (string.Equals(request.ExecutionMode, AwarenessExecutionMode.New, StringComparison.OrdinalIgnoreCase) || string.Equals(request.ExecutionMode, AwarenessExecutionMode.NewSinceLastAlertSent, StringComparison.OrdinalIgnoreCase) || string.Equals(request.ExecutionMode, AwarenessExecutionMode.Days, StringComparison.OrdinalIgnoreCase))
            {
                var alertInfo = GetAlertInfo(request.AlertId, request.UserId);
                var alertSearch = new Model.BusinessModel.Search.AlertSearch
                {
                    ExecutionMode = request.ExecutionMode,
                    AlertId = request.AlertId,
                    LastSearchDate = request.LastSearchDate,
                    IsCallFromPhp = string.Equals(request.InitiatedFrom, RequestInitiator.PersonalHomepage),
                    Days = request.Days
                };
                var filterQueries = _sourceAndCatalogAlertFilterProvider.GetFilters(alertInfo, alertSearch, request.UserId);
                if (filterQueries != null && filterQueries.Count > 0)
                {
                    filters.AddRange(filterQueries);
                }
                UpdateLastSearchDate(request, alertInfo);
            }
            if (filters.Count > 0)
            {
                ((List<ISolrQuery>)_solrIndexSearcher.FilterQueries).AddRange(filters);
            }
            SetAlphabeticalFilters(request);
            SetLanguageFilter(string.IsNullOrWhiteSpace(request.ExecutionMode));
            _solrIndexSearcher.Facet = new FacetParameters
            {
                Facets = _sourceListFilterGenerator.Facets
            };
            NavigationBreadcrumb.AddRange(_sourceListFilterGenerator.NavigationBreadcrumb);
            _solrIndexSearcher.ExcludedFilterQueries.Add(new SolrQuery("*"));
            return _solrIndexSearcher.Execute();
        }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns sources
        /// </returns>
        public SolrResult GetSources(SourceRequest request)
        {
            _solrIndexSearcher.FilterQueries.Clear();
            _solrIndexSearcher.ExtraParams.Clear();
            _solrIndexSearcher.ExtraQueries.Clear();
            if (request == null) return null;
            SetAccessFilterData(request);
            SetLanguageFilter(request.SetLanguageFilter);
            _solrIndexSearcher.Start = request.StartOffset;
            _solrIndexSearcher.Rows = request.Rows;
            if (!request.PreventSorting)
            {
                _solrIndexSearcher.OrderBy.Clear();
                _solrIndexSearcher.OrderBy.Add(new SortOrder(SearchIndex.SortNumber, SortingDirection.Asc));
            }
            var fields = new List<string> { SearchIndex.Source, SearchIndex.SourceId, SearchIndex.Publisher, SearchIndex.SourceType, SearchIndex.IsbnIssn, SearchIndex.IssueYear, SearchIndex.LanguageCode };
            fields.AddRange(LanguageField.GetFields(SearchIndex.PrimaryTitle));
            _solrIndexSearcher.Fields.Clear();
            _solrIndexSearcher.Fields.AddRange(fields);
            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                _solrIndexSearcher.SolrFixedParameters = SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
                var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = request.SearchText, QueryWithoutRanking = true, Language = UiCultureCode }, SubSiteCode);
                _solrIndexSearcher.Query = string.IsNullOrWhiteSpace(queryConstructor.Query) ? SolrQuery.All : new SolrQuery(queryConstructor.Query);
                if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
                {
                    _solrIndexSearcher.ExtraParams.AddRange(queryConstructor.QueryParameters);
                }
                _solrIndexSearcher.ExcludedFilterQueries.Add(new SolrQuery("*"));
            }
            else
            {
                _solrIndexSearcher.SolrFixedParameters = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode);
                _solrIndexSearcher.Query = SolrQuery.All;
            }
            var sourceListRequest = Mapper.Map<SourceRequest, SourceListRequest>(request);
            var filters = _sourceListFilterGenerator.Generate(sourceListRequest);
            if (filters.Count > 0)
            {
                ((List<ISolrQuery>)_solrIndexSearcher.FilterQueries).AddRange(filters);
            }
            if (!request.PreventFaceting)
            {
                _solrIndexSearcher.Facet = new FacetParameters
                {
                    Facets = _sourceListFilterGenerator.Facets
                };
            }
            return _solrIndexSearcher.Execute();
        }

        /// <summary>
        /// Gets the reference books.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns reference books
        /// </returns>
        public SolrResult GetReferenceBooks(SourceRequest request)
        {
            _solrIndexSearcher.FilterQueries.Clear();
            _solrIndexSearcher.ExtraParams.Clear();
            _solrIndexSearcher.ExtraQueries.Clear();
            if (request == null) return null;

            SetAccessFilterData(request);
            SetLanguageFilter(request.SetLanguageFilter);
            _solrIndexSearcher.Start = request.StartOffset;
            _solrIndexSearcher.Rows = request.Rows;
            _solrIndexSearcher.OrderBy.Clear();
            _solrIndexSearcher.OrderBy.Add(new SortOrder(SearchIndex.SortNumber, SortingDirection.Asc));
            _solrIndexSearcher.FilterQueries.Add(new SolrFieldQuery(SearchIndex.SourceType, SourceType.ReferenceGuide));
            var fields = new List<string> { SearchIndex.Source, SearchIndex.SourceId, SearchIndex.LanguageCode };
            fields.AddRange(LanguageField.GetFields(SearchIndex.PrimaryTitle));
            _solrIndexSearcher.Fields.Clear();
            _solrIndexSearcher.Fields.AddRange(fields);
            var sourceListRequest = Mapper.Map<SourceRequest, SourceListRequest>(request);
            var filters = _sourceListFilterGenerator.Generate(sourceListRequest);
            if (filters.Count > 0)
            {
                ((List<ISolrQuery>)_solrIndexSearcher.FilterQueries).AddRange(filters);
            }
            _solrIndexSearcher.Facet = new FacetParameters
            {
                Facets = _sourceListFilterGenerator.Facets
            };
            _solrIndexSearcher.SolrFixedParameters = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode);
            return _solrIndexSearcher.Execute();
        }

        /// <summary>
        /// Sets the access filter data.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetAccessFilterData(SourceRequest request)
        {
            if (request.IsCompanyAccessRequested && request.CompanyId.HasValue)
            {
                if (request.SubSiteId.HasValue && request.SubSiteId.Value != 0)
                {
                    var subSiteInfo = _subSiteInformation.GetSiteById(request.SubSiteId.Value);
                    _accessCodeFilterProvider.SubSiteCode = subSiteInfo != null ? subSiteInfo.Code : SubSiteCode;
                }
                var accessCodeFilter = request.IsAllSubSiteAccessRequested ? _accessCodeFilterProvider.GetAllSubSiteFilterByCompany(request.CompanyId.Value) : _accessCodeFilterProvider.GetFilterByCompany(request.CompanyId.Value);
                if (!string.IsNullOrWhiteSpace(accessCodeFilter))
                {
                    _solrIndexSearcher.FilterQueries.Add(new SolrQuery(accessCodeFilter));
                }
                _accessCodeFilterProvider.SubSiteCode = SubSiteCode;
            }
            else if (request.UserId.HasValue)
            {
                int companyId = request.CompanyId ?? 0;
                if (companyId == 0)
                {
                    var userData = _sourceListSearcherUnitOfWork.AppUserRepository.GetBasicInformation(request.UserId.Value);
                    companyId = userData?.CompID ?? 0;
                }
                var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(request.UserId.Value, companyId);
                if (!string.IsNullOrWhiteSpace(accessCodeFilter))
                {
                    _solrIndexSearcher.FilterQueries.Add(new SolrQuery(accessCodeFilter));
                }
            }
        }

        /// <summary>
        /// Gets the sorting.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns sorting order list
        /// </returns>
        private ICollection<SortOrder> GetSorting(SourceListRequest request)
        {
            return SortOrderMapper.GetMapping(request.SortBy, UiCultureCode, request.AlphabeticalFilters != null && request.AlphabeticalFilters.Count > 0);
        }

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="sortBy">The sort by.</param>
        /// <returns>
        /// Returns query
        /// </returns>
        private ISolrQuery GetQuery(string query, string sortBy)
        {
            var rankQuery = string.Empty;
            if (string.Equals(sortBy, SourceSortOrder.CurrentContent, StringComparison.OrdinalIgnoreCase))
            {
                rankQuery = "_query_:\"{!func}map(query($highRankSourceQ),0,0,0.00001,100)\"";
                _solrIndexSearcher.ExtraQueries.Add(new KeyValuePair<string, ISolrQuery>("highRankSourceQ", new SolrFieldQuery(SearchIndex.SourceType, SourceType.Journal) && new SolrHasValueQuery(SearchIndex.IssueNumber)));
            }
            return string.IsNullOrWhiteSpace(rankQuery) ? GetQueryWithoutRanking(query) : GetQueryWithRanking(query, rankQuery);
        }

        /// <summary>
        /// Gets the query with ranking.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="rankQuery">The rank query.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        private static ISolrQuery GetQueryWithRanking(string query, string rankQuery)
        {
            return new SolrQuery(string.IsNullOrWhiteSpace(query) ? Invariant($"*:* {rankQuery}") : Invariant($"{rankQuery} {QueryOperator.And} {query}"));
        }

        /// <summary>
        /// Gets the query without ranking.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        private static ISolrQuery GetQueryWithoutRanking(string query)
        {
            return string.IsNullOrWhiteSpace(query) ? SolrQuery.All : new SolrQuery(query);
        }

        /// <summary>
        /// Sets the alphabetical filters.
        /// </summary>
        /// <param name="request">The request.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        private void SetAlphabeticalFilters(SourceListRequest request)
        {
            if (request.AlphabeticalFilters != null && request.AlphabeticalFilters.Count > 0)
            {
                var alphabeticalFilterQuery = new List<ISolrQuery>();
                foreach (var alphabeticalFilter in request.AlphabeticalFilters)
                {
                    if (string.Equals(alphabeticalFilter, AlphabeticalFilter.NonAlphabet, StringComparison.OrdinalIgnoreCase))
                    {
                        alphabeticalFilterQuery.Add(new SolrMultipleCriteriaQuery(new List<ISolrQuery>
                            {
                                new SolrQuery("*:*"),
                                new SolrQuery(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", LanguageField.GetLowercaseTitleField(UiCultureCode), "/[A-Za-z].*/")).Not()
                            },
                            QueryOperator.And));
                    }
                    else
                    {
                        alphabeticalFilterQuery.Add(new SolrStartWithQuery(LanguageField.GetLowercaseTitleField(UiCultureCode), alphabeticalFilter.ToLowerInvariant()));
                    }
                }
                _solrIndexSearcher.FilterQueries.Add(new SolrMultipleCriteriaQuery(alphabeticalFilterQuery, QueryOperator.Or));
            }
        }

        /// <summary>
        /// Gets the library sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library source.
        /// </returns>
        public SolrResult GetLibrarySources(LibrarySourceRequest request)
        {
            if (request == null) return null;
            _solrIndexSearcher.FilterQueries.Clear();
            _solrIndexSearcher.ExtraParams.Clear();
            _solrIndexSearcher.ExtraQueries.Clear();
            _solrIndexSearcher.OrderBy.Clear();
            _solrIndexSearcher.Fields.Clear();
            _solrIndexSearcher.SolrFixedParameters = SearchConfigurationManager.GetKey(SearchParameter.FixedSolrQueryParameters, SubSiteCode, string.Empty);
            _solrIndexSearcher.Start = request.StartOffset;
            _solrIndexSearcher.Rows = request.Rows ?? ConfigurationParameter.PageSizeForSearchResults;
            _solrIndexSearcher.OrderBy.Add(new SortOrder(SearchIndex.SortNumber, SortingDirection.Asc));
            _solrIndexSearcher.Fields.AddRange(new[] { SearchIndex.DateAdd, SearchIndex.Publisher, SearchIndex.SourceId, SearchIndex.Source, SearchIndex.IsbnIssn, SearchIndex.IssueYear });
            _solrIndexSearcher.FilterQueries.AddRange(new List<ISolrQuery> { new SolrMultipleCriteriaQuery(new ISolrQuery[] { new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb), new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source) }, QueryOperator.And) });
            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                var queryConstructor = SearchConfigurationManager.GetQueryConstructor(new ApplicationParameter { UserQuery = request.SearchText, QueryWithoutRanking = true, Language = UiCultureCode }, SubSiteCode);
                _solrIndexSearcher.Query = string.IsNullOrWhiteSpace(queryConstructor.Query) ? SolrQuery.All : new SolrQuery(queryConstructor.Query);
                if (queryConstructor.QueryParameters != null && queryConstructor.QueryParameters.Count > 0)
                {
                    _solrIndexSearcher.ExtraParams.AddRange(queryConstructor.QueryParameters);
                }
            }
            _solrIndexSearcher.Facet = new FacetParameters
            {
                Facets = _sourceListFilterGenerator.Facets
            };
            _solrIndexSearcher.ExcludedFilterQueries.Add(new SolrQuery("*"));
            return _solrIndexSearcher.Execute();
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Retrieve alert information from database and returns alert object
        /// </returns>
        private Alert GetAlertInfo(int alertId, int userId)
        {
            var alert = new Alert();
            _sourceListSearcherUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            if (alertId > 0 && userId > 0)
            {
                var alertInfo = _sourceListSearcherUnitOfWork.AlertRepository.GetAlertDetailWithAccessData(alertId, userId);
                if (alertInfo.HasData())
                {
                    alert = AlertDataRowToObjectConvertor.Convert(alertInfo.Tables[0].Rows[0]);
                }
            }
            return alert;
        }

        /// <summary>
        /// Updates the last search date.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="alertInfo">The alert information.</param>
        private void UpdateLastSearchDate(SourceListRequest request, Alert alertInfo)
        {
            if (!request.PreventLastSearchUpdate)
            {
                if (alertInfo.UserId == request.UserId)
                {
                    _sourceListSearcherUnitOfWork.AlertRepository.UpdateLastSearchDate(request.AlertId);
                }
                else
                {
                    _sourceListSearcherUnitOfWork.SharedAlertRepository.UpdateLastSearchDate(request.AlertId, request.UserId);
                }
            }
        }

        /// <summary>
        /// Sets the language filter.
        /// </summary>
        /// <param name="setFilter">if set to <c>true</c> set filter.</param>
        private void SetLanguageFilter(bool setFilter)
        {
            if (setFilter)
            {
                var filterQuery = LanguageHelper.GetLanguageCodeFilterForSource(UiCultureCode);
                if (filterQuery != null)
                {
                    _solrIndexSearcher.FilterQueries.Add(filterQuery);
                }
            }
        }

        #endregion
    }
}
