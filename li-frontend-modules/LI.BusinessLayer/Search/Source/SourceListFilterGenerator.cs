using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Source list filter generator class
    /// </summary>
    public class SourceListFilterGenerator : BusinessBase, ISourceListFilterGenerator
    {
        #region Member variables

        /// <summary>
        /// The navigation request processor
        /// </summary>
        private readonly INavigationRequestProcessor _navigationRequestProcessor;

        /// <summary>
        /// The filters
        /// </summary>
        private readonly List<ISolrQuery> _filters;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceListFilterGenerator"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="navigationRequestProcessor">The navigation request processor.</param>
        public SourceListFilterGenerator(string subSiteCode, INavigationRequestProcessor navigationRequestProcessor)
        {
            _filters = new List<ISolrQuery>();
            NavigationBreadcrumb = new List<SourceBreadcrumb>();
            Facets = new List<ISolrFacet>();
            _navigationRequestProcessor = navigationRequestProcessor;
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

        /// <summary>
        /// Gets or sets the facets.
        /// </summary>
        /// <value>
        /// The facets.
        /// </value>
        public ICollection<ISolrFacet> Facets { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _navigationRequestProcessor.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _navigationRequestProcessor.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Generates filter from the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns filter queries
        /// </returns>
        public ICollection<ISolrQuery> Generate(SourceListRequest request)
        {
            _filters.Clear();
            NavigationBreadcrumb.Clear();
            Facets.Clear();
            _filters.Add(request != null && request.IsAdvanceSearchPageCall && !request.IncludeCatalog ? (ISolrQuery)new SolrFieldQuery(SearchIndex.DocumentVisibility, DocumentVisibility.Source) : new SolrMultipleValueFieldQuery(SearchIndex.DocumentVisibility, new List<string> { DocumentVisibility.Source, DocumentVisibility.Catalog }));
            _filters.Add(new SolrNotQuery(new SolrMultipleValueFieldQuery(SearchIndex.Source, ExcludedSources.Sources) { Operator = QueryOperator.Or }));
            if (request == null) return _filters;
            ParseNavigationSelection(request);
            if(request.IsAdvanceSearchPageCall && !request.IncludeLibraryBook)
            {
                _filters.Add(new SolrFieldQuery(SearchIndex.SourceType, SourceType.Digibieb).Not());
            }
            return _filters;
        }

        /// <summary>
        /// Parses the navigation selection.
        /// </summary>
        /// <param name="request">The request.</param>
        private void ParseNavigationSelection(SourceListRequest request)
        {
            _navigationRequestProcessor.UserId = request.UserId;
            _navigationRequestProcessor.NavigationRequestData.Clear();
            _navigationRequestProcessor.NavigationRequestData.AddRange(request.NavigationFilters);
            _navigationRequestProcessor.PreventFaceting = request.StartOffset != 0;
            _navigationRequestProcessor.Process();
            if (_navigationRequestProcessor.Filters != null)
            {
                _filters.AddRange(_navigationRequestProcessor.Filters);
            }
            Facets.AddRange(_navigationRequestProcessor.Facets);
            NavigationBreadcrumb.AddRange(_navigationRequestProcessor.Breadcrumb);
        }

        #endregion
    }
}
