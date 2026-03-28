using LI.SolrClient.Query;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Navigation
{
    /// <summary>
    /// Interface for the navigation selection parser.
    /// </summary>
    public interface INavigationSelectionParser : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the navigations.
        /// </summary>
        /// <value>
        /// The navigations.
        /// </value>
        ICollection<string> Navigations { get; }

        /// <summary>
        /// Gets or sets the automatic click navigations.
        /// </summary>
        /// <value>
        /// The automatic click navigations.
        /// </value>
        ICollection<string> AutoClickNavigations { get; }
        
        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        ICollection<ISolrQuery> Filters { get; }

        /// <summary>
        /// Gets or sets the breadcrumbs.
        /// </summary>
        /// <value>
        /// The breadcrumbs.
        /// </value>
        IDictionary<int, BreadcrumbItem> Breadcrumbs { get; }

        /// <summary>
        /// Gets or sets the hierarchical facets.
        /// </summary>
        /// <value>
        /// The hierarchical facets.
        /// </value>
        ICollection<RawFilter> HierarchicalFacets { get; }

        /// <summary>
        /// Gets or sets a value indicating whether calculate breadcrumb.
        /// </summary>
        /// <value>
        ///   <c>true</c> if calculate breadcrumb; otherwise, <c>false</c>.
        /// </value>
        bool CalculateBreadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the filtered collection identifier.
        /// </summary>
        /// <value>
        /// The filtered collection identifier.
        /// </value>
        ICollection<long> FilteredCollectionId { get; }

        /// <summary>
        /// Gets the single selection fields.
        /// </summary>
        /// <value>
        /// The single selection fields.
        /// </value>
        ICollection<string> SingleSelectionFields { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Parses this instance.
        /// </summary>
        void Parse();

        #endregion
    }
}
