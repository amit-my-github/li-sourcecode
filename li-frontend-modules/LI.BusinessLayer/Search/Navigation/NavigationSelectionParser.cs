using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Search.Query;
using LI.BusinessLayer.Search.Source;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.SolrClient.Query;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Navigation
{
    /// <summary>
    /// Navigation selection parser class
    /// </summary>
    public class NavigationSelectionParser : BusinessBase, INavigationSelectionParser
    {
        #region Member variables

        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        /// <summary>
        /// The collection filter provider
        /// </summary>
        private readonly ICollectionFilterProvider _collectionFilterProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationSelectionParser" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        /// <param name="collectionFilterProvider">The collection filter provider.</param>
        public NavigationSelectionParser(string subSiteCode, IAppUserRepository appUserRepository, ICollectionFilterProvider collectionFilterProvider)
        {
            Navigations = new List<string>();
            AutoClickNavigations = new List<string>();
            FilteredCollectionId = new List<long>();
            Filters = new List<ISolrQuery>();
            Breadcrumbs = new Dictionary<int, BreadcrumbItem>();
            HierarchicalFacets = new List<RawFilter>();
            SingleSelectionFields = new List<string>();
            _appUserRepository = appUserRepository;
            _collectionFilterProvider = collectionFilterProvider;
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
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the navigations.
        /// </summary>
        /// <value>
        /// The navigations.
        /// </value>
        public ICollection<string> Navigations { get; }

        /// <summary>
        /// Gets or sets the automatic click navigations.
        /// </summary>
        /// <value>
        /// The automatic click navigations.
        /// </value>
        public ICollection<string> AutoClickNavigations { get; }
        
        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<ISolrQuery> Filters { get; private set; }

        /// <summary>
        /// Gets or sets the breadcrumbs.
        /// </summary>
        /// <value>
        /// The breadcrumbs.
        /// </value>
        public IDictionary<int, BreadcrumbItem> Breadcrumbs { get; private set; }

        /// <summary>
        /// Gets or sets the hierarchical facets.
        /// </summary>
        /// <value>
        /// The hierarchical facets.
        /// </value>
        public ICollection<RawFilter> HierarchicalFacets { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether calculate breadcrumb.
        /// </summary>
        /// <value>
        ///   <c>true</c> if calculate breadcrumb; otherwise, <c>false</c>.
        /// </value>
        public bool CalculateBreadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the filtered collection identifier.
        /// </summary>
        /// <value>
        /// The filtered collection identifier.
        /// </value>
        public ICollection<long> FilteredCollectionId { get; private set; }

        /// <summary>
        /// Gets the single selection fields.
        /// </summary>
        /// <value>
        /// The single selection fields.
        /// </value>
        public ICollection<string> SingleSelectionFields { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _collectionFilterProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _collectionFilterProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Parses this instance.
        /// </summary>
        public void Parse()
        {
            Filters = new List<ISolrQuery>();
            Breadcrumbs = new Dictionary<int, BreadcrumbItem>();
            HierarchicalFacets = new List<RawFilter>();
            FilteredCollectionId = new List<long>();
            SingleSelectionFields = new List<string>();
            IDictionary<int, ICollection<RawFilter>> groupedData = null;
            if (Navigations != null && Navigations.Count > 0)
            {
                var companyName = string.Empty;
                if (UserId.HasValue && CalculateBreadcrumb)
                {
                    companyName = _appUserRepository.GetCompanyNameByUser(UserId.Value);
                }
                FilterComplexNavigationSelection();
                groupedData = NavigationUtility.ParseNavigation(Navigations);
                if (groupedData != null && groupedData.Count > 0)
                {
                    foreach (var item in groupedData.Where(item => item.Value != null).Select(item => item.Value))
                    {
                        var filter = new List<ISolrQuery>();
                        var breadcrumbData = ParseSourceCollectionNavigation(item, filter);
                        var navigationFilter = NavigationUtility.GetFilter(item);
                        if (navigationFilter != null)
                        {
                            filter.Add(navigationFilter);
                        }
                        if (CalculateBreadcrumb)
                        {
                            var breadcrumbString = NavigationUtility.GetBreadcrumb(item, ConfigurationParameter.InternalContentTopLevelNavigationGroupName, companyName);
                            if (!string.IsNullOrWhiteSpace(breadcrumbString))
                            {
                                breadcrumbData = string.IsNullOrWhiteSpace(breadcrumbData) ? breadcrumbString : string.Join(", ", new List<string> { breadcrumbData, breadcrumbString });
                            }
                            Breadcrumbs.Add(Breadcrumbs.Count + 1, new BreadcrumbItem { Text = breadcrumbData, IsNegative = item.First().IsNegative });
                        }
                        if (filter.Count > 0)
                        {
                            Filters.Add(new SolrMultipleCriteriaQuery(filter, QueryOperator.Or));
                        }
                    }
                }
            }

            if (AutoClickNavigations != null && AutoClickNavigations.Count > 0)
            {
                var combineData = new List<string>();
                if (Navigations != null)
                {
                    combineData.AddRange(Navigations);
                }
                combineData.AddRange(AutoClickNavigations);
                groupedData = NavigationUtility.ParseNavigation(combineData);
            }

            if (groupedData != null && groupedData.Count > 0)
            {
                HierarchicalFacets = NavigationUtility.GetLastHierarchicalFacetSelection(groupedData);
                SetSingleSelectionField(groupedData);
            }
        }

        /// <summary>
        /// Filters the complex navigation selection.
        /// </summary>
        private void FilterComplexNavigationSelection()
        {
            var complexFilters = Navigations.Where(SolrQueryComment.HasComment).Select(x => x).ToList();
            if (complexFilters.Count > 0)
            {
                foreach (var filter in complexFilters)
                {
                    var result = SolrQueryComment.Extract(filter);
                    if (!string.IsNullOrWhiteSpace(result?.Query) && result.Query.IndexOf(CustomNavigations.DossierTags + ":", StringComparison.OrdinalIgnoreCase) == -1)
                    {
                        var negative = NavigationUtility.IsNegativeFilter(result.Query);
                        var parsedFilter = NavigationUtility.ParseFilter(NavigationUtility.RemoveNegativeOperator(result.Query));
                        if (parsedFilter != null && string.Equals(parsedFilter.Item1, SearchIndex.Annotated, StringComparison.Ordinal))
                        {
                            Filters.Add(negative ? new SolrMultipleValueFieldQuery(parsedFilter.Item1, parsedFilter.Item2).Not() : new SolrMultipleValueFieldQuery(parsedFilter.Item1, parsedFilter.Item2));
                        }
                        else
                        {
                            Filters.Add(new SolrQuery(result.Query));
                        }
                        if (!string.IsNullOrWhiteSpace(parsedFilter?.Item1) && !SingleSelectionFields.Contains(parsedFilter.Item1) && parsedFilter.Item2.Count == 1 && !negative)
                        {
                            SingleSelectionFields.Add(parsedFilter.Item1);
                        }
                    }
                    Navigations.Remove(filter);
                }
            }
        }

        /// <summary>
        /// Parses the source collection navigation.
        /// </summary>
        /// <param name="navigationItems">The navigation items.</param>
        /// <param name="filters">The filters.</param>
        private string ParseSourceCollectionNavigation(ICollection<RawFilter> navigationItems, ICollection<ISolrQuery> filters)
        {
            string breadcrumb = null;
            if (navigationItems != null && navigationItems.Count > 0)
            {
                foreach (var filterItem in navigationItems.Where(x => string.Equals(x.Field, CustomNavigations.SourceCollection, StringComparison.Ordinal)).Select(x => x))
                {
                    var collectionIds = filterItem.Values.Select(collectionId => Convert.ToInt64(collectionId, CultureInfo.InvariantCulture)).ToList();
                    if (collectionIds.HasItem())
                    {
                        FilteredCollectionId.AddRange(collectionIds.Distinct().ToList());
                        filters.Add(_collectionFilterProvider.GenerateNavigationFilter(collectionIds));
                        if (CalculateBreadcrumb)
                        {
                            breadcrumb = _collectionFilterProvider.CollectionNames.ToSeparateString(", ");
                        }
                    }
                }
            }
            return breadcrumb;
        }

        /// <summary>
        /// Sets the single selection field.
        /// </summary>
        /// <param name="groupedData">The grouped data.</param>
        private void SetSingleSelectionField(IDictionary<int, ICollection<RawFilter>> groupedData)
        {
            if (groupedData != null && groupedData.Count > 0)
            {
                foreach (var keyValuePair in groupedData.Where(item => item.Value != null).Select(item => item.Value.Select(f => f).ToList()).Where(facets => facets.Count > 0).SelectMany(facets => facets))
                {
                    if (!keyValuePair.IsNegative && keyValuePair.Values?.Count == 1 && !SingleSelectionFields.Contains(keyValuePair.Field))
                    {
                        SingleSelectionFields.Add(keyValuePair.Field);
                    }
                }
            }
        }

        #endregion
    }
}