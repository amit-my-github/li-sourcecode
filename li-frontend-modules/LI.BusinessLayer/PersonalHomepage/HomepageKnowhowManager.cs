using AutoMapper;
using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.PersonalHomepage;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.Company;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Resources.Localization;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Core.DataType;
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
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Homepage knowhow manager class.
    /// </summary>
    public class HomepageKnowhowManager : BusinessBase, IHomepageKnowhowManager
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The access code filter provider
        /// </summary>
        private readonly IAccessCodeFilterProvider _accessCodeFilterProvider;

        /// <summary>
        /// The homepage knowhow filter repository
        /// </summary>
        private readonly IHomepageKnowhowFilterRepository _homepageKnowhowFilterRepository;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The subsite information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The application user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The sourcehf prefix
        /// </summary>
        private const string SourceHfPrefix = "1|100_Intern|";

        /// <summary>
        /// The source hf key
        /// </summary>
        private const string SourceHfKey = SearchIndex.SourceHf + NavigationSeparator.FieldValueSeparator;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageKnowhowManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="accessCodeFilterProvider">The access code filter provider.</param>
        /// <param name="homepageKnowhowFilterRepository">The homepage knowhow filter repository.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public HomepageKnowhowManager(string subSiteCode, ISolrSearcher solrSearcher, ICompanyRepository companyRepository, IAccessCodeFilterProvider accessCodeFilterProvider, IHomepageKnowhowFilterRepository homepageKnowhowFilterRepository, ILogger logger, ISubSiteInformation subSiteInformation, IAppUserRepository appUserRepository)
        {
            _solrSearcher = solrSearcher;
            _companyRepository = companyRepository;
            _accessCodeFilterProvider = accessCodeFilterProvider;

            _homepageKnowhowFilterRepository = homepageKnowhowFilterRepository;
            _logger = logger;
            _subSiteInformation = subSiteInformation;
            _appUserRepository = appUserRepository;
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
            _accessCodeFilterProvider.SubSiteCode = subSiteCode;
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeFilterProvider.UiCultureCode = uiCultureCode;
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the user knowhow filters.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns user knowhow filters.</returns>
        public ICollection<HomepageKnowhowFilterGroup> GetUserKnowhowFilters(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            if (homepageKnowhowFilterRequest != null && homepageKnowhowFilterRequest.UserId > 0)
            {
                var companyId = _appUserRepository.GetCompanyId(homepageKnowhowFilterRequest.UserId);
                if (companyId.HasValue && companyId.Value > 0 && IsDisplayKnowhowOnPhp(companyId.Value))
                {
                    homepageKnowhowFilterRequest.CompanyId = companyId.Value;
                    var homepageKnowhowFilterGroups = GetHomepageKnowhowFilterGroups(homepageKnowhowFilterRequest);
                    if (homepageKnowhowFilterGroups.Count > 0)
                    {
                        return SortFilters(homepageKnowhowFilterGroups.OrderBy(x => x.Title).ToList());
                    }
                }
            }
            return new List<HomepageKnowhowFilterGroup>();
        }

        /// <summary>
        /// Gets the knowhow filters.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns knowhow filters.</returns>
        public ICollection<KnowhowNavigationGroup> GetKnowhowFilters(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            if (homepageKnowhowFilterRequest != null)
            {
                var navigationData = new List<KnowhowNavigationGroup>();
                if (string.IsNullOrWhiteSpace(homepageKnowhowFilterRequest.Filter) && string.IsNullOrWhiteSpace(homepageKnowhowFilterRequest.FilterType))
                {
                    navigationData.AddRange(ContentSearch(homepageKnowhowFilterRequest));
                }
                if (!string.IsNullOrWhiteSpace(homepageKnowhowFilterRequest.Filter) && string.Equals(homepageKnowhowFilterRequest.FilterType, KnowhowFilterType.InternalContent, StringComparison.OrdinalIgnoreCase))
                {
                    navigationData.AddRange(ContentSearch(homepageKnowhowFilterRequest));
                }
                return navigationData;
            }
            return new List<KnowhowNavigationGroup>();
        }

        /// <summary>
        /// Saves the filter.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns status of saving filter.</returns>
        public string SaveFilter(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            if (homepageKnowhowFilterRequest != null && homepageKnowhowFilterRequest.UserId > 0 && !string.IsNullOrWhiteSpace(homepageKnowhowFilterRequest.Filter))
            {
                var filterId = homepageKnowhowFilterRequest.FilterId ?? 0;
                homepageKnowhowFilterRequest.Filter = homepageKnowhowFilterRequest.Filter.Replace(SourceHfKey, "");
                if (!_homepageKnowhowFilterRepository.IsAlreadyExist(homepageKnowhowFilterRequest.UserId, homepageKnowhowFilterRequest.Filter, filterId))
                {
                    if (_homepageKnowhowFilterRepository.GetFilterCountByUserId(homepageKnowhowFilterRequest.UserId) < ConfigurationParameter.MaxKnowhowFilters)
                    {
                        var filterDetail = Mapper.Map<HomepageKnowhowFilterRequest, Data.Entity.HomepageKnowhowFilter>(homepageKnowhowFilterRequest);
                        _homepageKnowhowFilterRepository.Save(filterDetail);
                        UsageLog(homepageKnowhowFilterRequest.UserId, EventType.PhpAddNewItem, string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype><itemid>{1}</itemid></phpdetails>", ItemType.Knowhow, homepageKnowhowFilterRequest.Filter));
                        return ResponseStatus.Success;
                    }
                    return ResponseStatus.MaxKnowhowFilterReached;
                }
                return ResponseStatus.AlreadyExist;
            }
            return null;
        }

        /// <summary>
        /// Gets the document count.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns the number of newly document added.</returns>
        public KnowhowFilterNewDocumentsResponse GetNewlyAddedDocumentCount(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            if (homepageKnowhowFilterRequest != null && homepageKnowhowFilterRequest.FilterId.HasValue && homepageKnowhowFilterRequest.FilterId.Value > 0 && homepageKnowhowFilterRequest.UserId > 0)
            {
                var filterDetail = _homepageKnowhowFilterRepository.GetFilter(homepageKnowhowFilterRequest.FilterId.Value, homepageKnowhowFilterRequest.UserId);
                if (filterDetail != null)
                {
                    var lastVisitedDate = filterDetail.DateVisited ?? filterDetail.DateAdded;
                    var documentsCount = GetDocumentCount(filterDetail.Filter, lastVisitedDate, homepageKnowhowFilterRequest.UserId);
                    return new KnowhowFilterNewDocumentsResponse { Count = documentsCount ?? 0, NewDocumentsSinceDate = lastVisitedDate };
                }
            }
            return null;
        }

        /// <summary>
        /// Deletes the filter.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns status after deleting the filter.</returns>
        public bool DeleteFilter(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            var status = false;
            if (homepageKnowhowFilterRequest != null && homepageKnowhowFilterRequest.FilterId.HasValue && homepageKnowhowFilterRequest.UserId > 0)
            {
                _homepageKnowhowFilterRepository.DeleteByFilterId(homepageKnowhowFilterRequest.FilterId ?? 0, homepageKnowhowFilterRequest.UserId);
                UsageLog(homepageKnowhowFilterRequest.UserId, EventType.PhpRemoveItem, string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype><itemid>{1}</itemid></phpdetails>", ItemType.Knowhow, Convert.ToString(homepageKnowhowFilterRequest.FilterId, CultureInfo.InvariantCulture)));
                status = true;
            }
            return status;
        }

        /// <summary>
        /// Updates the visited date.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns status after updating visited date.</returns>
        public bool UpdateVisitedDate(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            var status = false;
            if (homepageKnowhowFilterRequest != null && homepageKnowhowFilterRequest.FilterId.HasValue && homepageKnowhowFilterRequest.UserId > 0)
            {
                _homepageKnowhowFilterRepository.UpdateVisitedDate(homepageKnowhowFilterRequest.UserId, homepageKnowhowFilterRequest.FilterId ?? 0);
                status = true;
            }
            return status;
        }

        /// <summary>
        /// Gets the total document count by filter identifier.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns total number of documents by filter.</returns>
        public int? GetTotalDocumentCountByFilter(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            if (homepageKnowhowFilterRequest != null && homepageKnowhowFilterRequest.FilterId.HasValue && homepageKnowhowFilterRequest.FilterId.Value > 0 && homepageKnowhowFilterRequest.UserId > 0)
            {
                var filterDetail = _homepageKnowhowFilterRepository.GetFilter(homepageKnowhowFilterRequest.FilterId.Value, homepageKnowhowFilterRequest.UserId);
                if (filterDetail != null)
                {
                    return GetDocumentCount(filterDetail.Filter, null, homepageKnowhowFilterRequest.UserId);
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the homepage knowhow filter groups.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Return homepage knowhow filter groups</returns>
        private ICollection<HomepageKnowhowFilterGroup> GetHomepageKnowhowFilterGroups(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            var homepageKnowhowFilterGroups = new List<HomepageKnowhowFilterGroup>();
            SetupInternalContentGroup(homepageKnowhowFilterRequest, homepageKnowhowFilterGroups);
            SetupLibraryCatalogGroup(homepageKnowhowFilterRequest, homepageKnowhowFilterGroups);
            return homepageKnowhowFilterGroups;
        }

        /// <summary>
        /// Setups the internal content group.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <param name="homepageKnowhowFilterGroups">The homepage knowhow filter groups.</param>
        private void SetupInternalContentGroup(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest, ICollection<HomepageKnowhowFilterGroup> homepageKnowhowFilterGroups)
        {
            var mainFilters = GetKnowhowFilters(homepageKnowhowFilterRequest);
            if (mainFilters != null && mainFilters.Count > 0)
            {
                foreach (var mainFilter in mainFilters.Where(mainFilter => mainFilter.NavigationItems != null && mainFilter.NavigationItems.Count > 0))
                {
                    homepageKnowhowFilterGroups.AddRange(mainFilter.NavigationItems.Select(x => new HomepageKnowhowFilterGroup
                    {
                        Title = x.DisplayText,
                        Value = x.Value,
                        FilterType = x.FilterType
                    }).ToList());
                }

                if (homepageKnowhowFilterGroups.Count > 0)
                {
                    var homepageFilters = _homepageKnowhowFilterRepository.GetHomepageFilters(homepageKnowhowFilterRequest.UserId);
                    if (homepageFilters != null && homepageFilters.Count > 0)
                    {
                        foreach (var knowhowFilter in homepageFilters)
                        {
                            ParseFilter(knowhowFilter, homepageKnowhowFilterGroups);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Setups the library catalog group.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <param name="homepageKnowhowFilterGroups">The homepage knowhow filter groups.</param>
        private void SetupLibraryCatalogGroup(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest, ICollection<HomepageKnowhowFilterGroup> homepageKnowhowFilterGroups)
        {
            var libraryCatalogFilterGroup = GetLibraryCatalogKnowhowFilterGroup(homepageKnowhowFilterRequest);
            if (libraryCatalogFilterGroup != null && libraryCatalogFilterGroup.NavigationItems.Count > 0)
            {
                var navigationItem = libraryCatalogFilterGroup.NavigationItems.FirstOrDefault();
                if (navigationItem != null && string.Equals(navigationItem.FilterType, KnowhowFilterType.Catalog, StringComparison.OrdinalIgnoreCase))
                {
                    homepageKnowhowFilterGroups.Add(new HomepageKnowhowFilterGroup { Title = string.Format(CultureInfo.InvariantCulture, "{0} {1}", TextResourceManager.GetResource(TextResourceKeys.PersonalHomepageInternalContentWidgetCatalogLabel, UiCultureCode), _appUserRepository.GetCompanyNameByUser(homepageKnowhowFilterRequest.UserId)), Value = navigationItem.Value, FilterType = KnowhowFilterType.Catalog });
                }
            }
        }

        /// <summary>
        /// Contents the search.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Return content search</returns>
        private ICollection<KnowhowNavigationGroup> ContentSearch(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            var navigationData = new List<KnowhowNavigationGroup>();
            var internalContentResult = InternalContentSearch(homepageKnowhowFilterRequest);
            if (internalContentResult != null)
            {
                navigationData.AddRange(ParseNavigation(internalContentResult, KnowhowFilterType.InternalContent));
            }
            return navigationData;
        }

        /// <summary>
        /// Gets the library catalog knowhow filter group.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>
        /// Return library catalog knowhow filter group
        /// </returns>
        private KnowhowNavigationGroup GetLibraryCatalogKnowhowFilterGroup(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            KnowhowNavigationGroup catalogNavigationGroup = null;
            var libraryCatalogSearchResult = CatalogSearch(homepageKnowhowFilterRequest);
            if (libraryCatalogSearchResult != null && libraryCatalogSearchResult.NumberFound > 0)
            {
                var navigationGroups = ParseNavigation(libraryCatalogSearchResult, KnowhowFilterType.Catalog);
                if (navigationGroups.Count > 0)
                {
                    catalogNavigationGroup = navigationGroups.FirstOrDefault(x => string.Equals(x.FilterType, KnowhowFilterType.Catalog, StringComparison.OrdinalIgnoreCase));
                }
            }
            return catalogNavigationGroup;
        }

        /// <summary>
        /// Searches this instance.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns the search result.</returns>
        private SolrResult InternalContentSearch(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            var companyId = homepageKnowhowFilterRequest.CompanyId > 0 ? homepageKnowhowFilterRequest.CompanyId : _appUserRepository.GetCompanyId(homepageKnowhowFilterRequest.UserId);
            if (companyId.HasValue && companyId.Value > 0 && IsDisplayKnowhowOnPhp(companyId.Value))
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Start = 0,
                    Rows = 0,
                    FilterQueries = new List<ISolrQuery>()
                };
                SetAccessFilters(homepageKnowhowFilterRequest.UserId, companyId.Value, queryBuilder);
                GetFacets(queryBuilder, homepageKnowhowFilterRequest.Filter, SourceHfPrefix);
                queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Default));
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                queryBuilder.Caller = SolrQueryCaller.PersonalHomepageKnowhowSearch;
                return _solrSearcher.Search(solrConfiguration, queryBuilder);
            }
            return null;
        }

        /// <summary>
        /// Perform catalog search
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>
        /// Returns the search result.
        /// </returns>
        private SolrResult CatalogSearch(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            SolrResult result = null;
            if (homepageKnowhowFilterRequest != null && homepageKnowhowFilterRequest.CompanyId > 0 && homepageKnowhowFilterRequest.UserId > 0)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(SolrQuery.All)
                {
                    Start = 0,
                    Rows = 0,
                    FilterQueries = new List<ISolrQuery>()
                };
                SetAccessFilters(homepageKnowhowFilterRequest.UserId, homepageKnowhowFilterRequest.CompanyId, queryBuilder);
                GetFacets(queryBuilder, null, SourceHfPrefix);
                queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Catalog));
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                queryBuilder.Caller = SolrQueryCaller.PersonalHomepageKnowhowSearch;
                result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            }
            return result;
        }

        /// <summary>
        /// Parses the navigation.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="filterType">Type of the filter.</param>
        /// <returns>
        /// Returns knowhow category for navigation.
        /// </returns>
        private static ICollection<KnowhowNavigationGroup> ParseNavigation(SolrResult result, string filterType)
        {
            if (result?.JsonFacet != null && result.JsonFacet.Facets.HasItem())
            {
                var navigationGroups = new List<KnowhowNavigationGroup>();
                foreach (var facets in result.JsonFacet.Facets.Where(facet => string.Equals(SearchIndex.SourceHf, facet.Key, StringComparison.OrdinalIgnoreCase)))
                {
                    navigationGroups.AddRange(facets.Value.Buckets.Select(bucket =>
                    {
                        var navigationGroup = new KnowhowNavigationGroup
                        {
                            Field = SearchIndex.SourceHf,
                            FilterType = filterType
                        };
                        navigationGroup.NavigationItems.AddRange(new List<KnowhowNavigationItem>
                        {
                            new KnowhowNavigationItem
                            {
                                DisplayText = GetTitle(bucket.Value),
                                Value = SourceHfKey + bucket.Value,
                                FilterType = filterType
                            }
                        });
                        return navigationGroup;
                    }));
                }
                return navigationGroups;
            }
            return new List<KnowhowNavigationGroup>();
        }

        /// <summary>
        /// Gets the title.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns>Returns title</returns>
        private static string GetTitle(string filter)
        {
            var parsedData = NavigationUtility.ParseFilterValue(filter);
            return parsedData != null ? parsedData.Value : string.Empty;
        }

        /// <summary>
        /// Sets the access filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="queryBuilder">The query builder.</param>
        private void SetAccessFilters(int userId, int companyId, QueryBuilder queryBuilder)
        {
            var accessCodeFilter = _accessCodeFilterProvider.GetFilterByUser(userId, companyId);
            if (!string.IsNullOrWhiteSpace(accessCodeFilter))
            {
                queryBuilder.FilterQueries.Add(new SolrQuery(accessCodeFilter));
            }
            var excludedSources = _accessCodeFilterProvider.GetExcludedSourcesSolrFilter();
            if (!string.IsNullOrWhiteSpace(excludedSources))
            {
                queryBuilder.FilterQueries.Add(new SolrQuery(excludedSources));
            }
        }

        /// <summary>
        /// Gets the facets.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="filter">The filter.</param>
        /// <param name="prefix">The prefix.</param>
        private static void GetFacets(QueryBuilder queryBuilder, string filter, string prefix)
        {
            if (!string.IsNullOrWhiteSpace(filter))
            {
                queryBuilder.FilterQueries.Add(new SolrFieldQuery(SearchIndex.SourceHf, filter.Replace(SourceHfKey, "")));
                var index = filter.IndexOf(SourceHfKey, StringComparison.Ordinal);
                if (index > -1)
                {
                    var filterValue = filter.Substring(SourceHfKey.Length);
                    var hierarchicalFacets = new List<RawFilter>
                        {
                            new RawFilter(SearchIndex.SourceHf)
                            {
                                Field = SearchIndex.SourceHf,
                                IsNegative = false
                            }
                        };
                    hierarchicalFacets[0].Values.Add(filterValue);
                    var sourceHierarchicalFacets = NavigationUtility.GetFacetPrefixes(SearchIndex.SourceHf, hierarchicalFacets);
                    if (sourceHierarchicalFacets != null && sourceHierarchicalFacets.Count > 0)
                    {
                        prefix = sourceHierarchicalFacets.ElementAt(0);
                    }
                }
            }
            queryBuilder.Facet = new FacetParameters
            {
                Facets = new ISolrFacet[]
                {
                        new SolrJsonFacet(SearchIndex.SourceHf, JsonFacetType.Terms)
                        {
                            TermsFacetParameters = new JsonTermsFacetParameters(SearchIndex.SourceHf)
                            {
                                Prefix = prefix,
                                Limit = -1
                            }
                        }
                }
            };
        }

        /// <summary>
        /// Save the application usage log after deleting knowhow filter.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="evenId">The even identifier.</param>
        /// <param name="changesMade">The changes made.</param>
        private void UsageLog(int userId, int evenId, string changesMade)
        {
            var userDetail = _appUserRepository.GetBasicInformation(userId);
            var applicationUsageLog = new ApplicationUsageLog
            {
                EventId = evenId,
                UserId = userId,
                CompanyId = userDetail.CompID,
                ChangesMade = changesMade,
                Timestamp = DateTime.Now,
                Department = userDetail.Department,
                FunctionArea = userDetail.FunctionArea,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            _logger.LogApplicationUsage(applicationUsageLog);
        }

        /// <summary>
        /// Gets the document count.
        /// </summary>
        /// <param name="filterValue">The filter value.</param>
        /// <param name="lastVisitedDate">The last visited date.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns total number of documents.</returns>
        private int? GetDocumentCount(string filterValue, DateTime? lastVisitedDate, int userId)
        {
            var companyId = _appUserRepository.GetCompanyId(userId);
            if (companyId.HasValue && companyId.Value > 0)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queryBuilder = new QueryBuilder(lastVisitedDate.HasValue ? new SolrMultipleCriteriaQuery(new List<ISolrQuery> { new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, new SolrDate(lastVisitedDate.Value.Date, true), null), new SolrRangeQuery<SolrDate?>(SearchIndex.Timestamp, new SolrDate(lastVisitedDate.Value), null) }, QueryOperator.And) : SolrQuery.All)
                {
                    Start = 0,
                    Rows = 0,
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrFieldQuery(SearchIndex.SourceHf, filterValue)
                    }
                };
                SetAccessFilters(userId, companyId.Value, queryBuilder);
                queryBuilder.ParseQueryString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode));
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result != null)
                {
                    return result.NumberFound;
                }
            }
            return null;
        }

        /// <summary>
        /// Determines whether display knowhow on PHP to the specified user identifier.
        /// </summary>
        /// <param name="compId">The comp identifier.</param>
        /// <returns>True, if display knowhow is set to on; otherwise, false</returns>
        private bool IsDisplayKnowhowOnPhp(int compId)
        {
            return _companyRepository.DisplayKnowhowOnPhp(compId);
        }

        /// <summary>
        /// Parses the filter.
        /// </summary>
        /// <param name="homepageKnowhowFilter">The homepage knowhow filter.</param>
        /// <param name="homepageKnowhowFilterGroups">The homepage know how filter groups.</param>
        private static void ParseFilter(Data.Entity.HomepageKnowhowFilter homepageKnowhowFilter, ICollection<HomepageKnowhowFilterGroup> homepageKnowhowFilterGroups)
        {
            if (homepageKnowhowFilterGroups != null)
            {
                var index = homepageKnowhowFilter.Filter.IndexOf(SourceHfPrefix.Substring(1), StringComparison.OrdinalIgnoreCase);
                var data = homepageKnowhowFilter.Filter.Split('|').ToArray();
                var parent = string.Empty;
                if (string.Equals(homepageKnowhowFilter.FilterType, KnowhowFilterType.InternalContent, StringComparison.OrdinalIgnoreCase))
                {
                    if (data.Length >= index + 1)
                    {
                        parent = data[index + 1];
                    }
                }
                else
                {
                    if (data.Length >= index)
                    {
                        parent = data[index];
                    }
                }
                if (!string.IsNullOrWhiteSpace(parent))
                {
                    var parentValue = string.Concat(SourceHfKey, SourceHfPrefix, parent);
                    var navigationGroup = homepageKnowhowFilterGroups.FirstOrDefault(x => x.Value == parentValue);
                    if (navigationGroup != null)
                    {
                        GetFilters(navigationGroup, homepageKnowhowFilter);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <param name="homepageKnowhowFilterGroup">The homepage knowhow filter group.</param>
        /// <param name="homepageKnowhowFilter">The homepage knowhow filter.</param>
        private static void GetFilters(HomepageKnowhowFilterGroup homepageKnowhowFilterGroup, Data.Entity.HomepageKnowhowFilter homepageKnowhowFilter)
        {
            var parsedFilter = NavigationUtility.ParseFilterValue(homepageKnowhowFilter.Filter);
            if (parsedFilter != null)
            {
                var knowhowFilter = new HomepageKnowhowFilter
                {
                    Id = homepageKnowhowFilter.Id,
                    Value = homepageKnowhowFilter.Filter,
                    Title = parsedFilter.Value,
                    FilterType = homepageKnowhowFilter.FilterType
                };
                homepageKnowhowFilterGroup.Filters.Add(knowhowFilter);
            }
        }

        /// <summary>
        /// Sorts the filters.
        /// </summary>
        /// <param name="homepageKnowhowFilterGroups">The homepage knowhow filter groups.</param>
        /// <returns>Returns navigation groups after sorting its filters.</returns>
        private static ICollection<HomepageKnowhowFilterGroup> SortFilters(ICollection<HomepageKnowhowFilterGroup> homepageKnowhowFilterGroups)
        {
            foreach (var homepageKnowhowFilters in homepageKnowhowFilterGroups.Select(x => x.Filters))
            {
                if (homepageKnowhowFilters.Count > 0)
                {
                    var filters = homepageKnowhowFilters.OrderBy(x => x.Title).ToList();
                    homepageKnowhowFilters.Clear();
                    homepageKnowhowFilters.AddRange(filters);
                }
            }
            return homepageKnowhowFilterGroups;
        }

        #endregion
    }
}