using LI.BusinessLayer.Document.HighlightedAnnotation;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Search.Navigation;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Navigation request processor class
    /// </summary>
    public class NavigationRequestProcessor : BusinessBase, INavigationRequestProcessor
    {
        #region Member variables

        /// <summary>
        /// The navigation selection parser
        /// </summary>
        private readonly INavigationSelectionParser _navigationSelectionParser;

        /// <summary>
        /// The collection filter provider
        /// </summary>
        private readonly ICollectionFilterProvider _collectionFilterProvider;

        /// <summary>
        /// The feature access provider
        /// </summary>
        private readonly IFeatureAccessProvider _featureAccessProvider;

        /// <summary>
        /// The document annotation highlighted text provider
        /// </summary>
        private readonly IDocumentAnnotationHighlightedTextProvider _documentAnnotationHighlightedTextProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationRequestProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="navigationSelectionParser">The navigation selection parser.</param>
        /// <param name="collectionFilterProvider">The collection filter provider.</param>
        /// <param name="featureAccessProvider">The feature access provider.</param>
        /// <param name="documentAnnotationHighlightedTextProvider">The document annotation highlighted text provider.</param>
        public NavigationRequestProcessor(string subSiteCode, INavigationSelectionParser navigationSelectionParser, ICollectionFilterProvider collectionFilterProvider, IFeatureAccessProvider featureAccessProvider, IDocumentAnnotationHighlightedTextProvider documentAnnotationHighlightedTextProvider)
        {
            NavigationRequestData = new List<string>();
            Filters = new List<ISolrQuery>();
            Facets = new List<ISolrFacet>();
            Breadcrumb = new List<SourceBreadcrumb>();
            _navigationSelectionParser = navigationSelectionParser;
            _collectionFilterProvider = collectionFilterProvider;
            _featureAccessProvider = featureAccessProvider;
            _documentAnnotationHighlightedTextProvider = documentAnnotationHighlightedTextProvider;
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
        /// Gets or sets the navigation request data.
        /// </summary>
        /// <value>
        /// The navigation request data.
        /// </value>
        public ICollection<string> NavigationRequestData { get; private set; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<ISolrQuery> Filters { get; private set; }

        /// <summary>
        /// Gets or sets the facets.
        /// </summary>
        /// <value>
        /// The facets.
        /// </value>
        public ICollection<ISolrFacet> Facets { get; private set; }

        /// <summary>
        /// Gets or sets the breadcrumb.
        /// </summary>
        /// <value>
        /// The breadcrumb.
        /// </value>
        public ICollection<SourceBreadcrumb> Breadcrumb { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent faceting.
        /// </summary>
        /// <value>
        /// Returns <c>true</c> if prevent faceting; otherwise, <c>false</c>.
        /// </value>
        public bool PreventFaceting { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _navigationSelectionParser.SubSiteCode = subSiteCode;
            _collectionFilterProvider.SubSiteCode = subSiteCode;
            _featureAccessProvider.SubSiteCode = subSiteCode;
            _documentAnnotationHighlightedTextProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _navigationSelectionParser.UiCultureCode = uiCultureCode;
            _collectionFilterProvider.UiCultureCode = uiCultureCode;
            _featureAccessProvider.UiCultureCode = uiCultureCode;
            _documentAnnotationHighlightedTextProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes this instance.
        /// </summary>
        public void Process()
        {
            Filters = new List<ISolrQuery>();
            Facets = new List<ISolrFacet>();
            Breadcrumb = new List<SourceBreadcrumb>();
            _navigationSelectionParser.Navigations.Clear();
            _navigationSelectionParser.Navigations.AddRange(NavigationRequestData);
            _navigationSelectionParser.UserId = UserId;
            _navigationSelectionParser.CalculateBreadcrumb = true;
            _navigationSelectionParser.Parse();
            Filters.AddRange(_navigationSelectionParser.Filters);
            if (_navigationSelectionParser.Breadcrumbs != null && _navigationSelectionParser.Breadcrumbs.Count > 0)
            {
                Breadcrumb.AddRange(_navigationSelectionParser.Breadcrumbs.Select(x => new SourceBreadcrumb { Index = x.Key, Text = x.Value?.Text, IsNegative = x.Value?.IsNegative ?? false, Type = BreadcrumbType.Navigation }).ToList());
            }
            if (!PreventFaceting)
            {
                SetFacets(_navigationSelectionParser.HierarchicalFacets);
            }
        }

        /// <summary>
        /// Sets the facets.
        /// </summary>
        /// <param name="hierarchicalFacets">The hierarchical facets.</param>
        private void SetFacets(ICollection<RawFilter> hierarchicalFacets)
        {
            Facets.Add(new SolrFacetField(LanguageField.GetLawAreaField(UiCultureCode)));
            var sourceHierarchicalFacets = NavigationUtility.GetFacetPrefixes(LanguageField.GetSourceHfField(UiCultureCode), hierarchicalFacets);
            var facet = new SolrFacetField(LanguageField.GetSourceHfField(UiCultureCode)) { Prefix = sourceHierarchicalFacets != null && sourceHierarchicalFacets.Count > 0 ? sourceHierarchicalFacets as List<string> : new List<string> { "0|" } };
            Facets.Add(facet);
            Facets.Add(new SolrFacetField(SearchIndex.Publisher));
            Facets.Add(new SolrFacetField(SearchIndex.Series));
            if (UserId.HasValue)
            {
                var collectionFacetFilter = _collectionFilterProvider.GenerateFacetQueryFilter(UserId.Value, _navigationSelectionParser.FilteredCollectionId);
                if (collectionFacetFilter != null && collectionFacetFilter.Count > 0)
                {
                    ((List<ISolrFacet>)Facets).AddRange(collectionFacetFilter);
                }
                if (_featureAccessProvider.IsEnable(UserId.Value, FeatureCode.ShowDocumentHighlightedAnnotation))
                {
                    var sourceIds = _documentAnnotationHighlightedTextProvider.GetSourceIdsByUserId(UserId.Value);
                    foreach (var sourceId in sourceIds)
                    {
                        var sourceIdQuery = new SolrFacetQuery(new SolrMultipleValueFieldQuery(SearchIndex.SourceId, sourceId.ToString(CultureInfo.InvariantCulture)) { Operator = QueryOperator.Or }, string.Format(CultureInfo.InvariantCulture, "{0}|{1}", CustomNavigations.SourceHighlightAnnotation, sourceId));
                        sourceIdQuery.ExcludedTags.Add(SolrTag.FieldCollapsing);
                        Facets.Add(sourceIdQuery);
                    }
                }
            }
        }

        #endregion
    }
}
