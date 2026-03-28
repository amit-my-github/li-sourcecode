using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the navigation request processor.
    /// </summary>
    public interface INavigationRequestProcessor : IBusinessBase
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
        /// Gets or sets the navigation request data.
        /// </summary>
        /// <value>
        /// The navigation request data.
        /// </value>
        ICollection<string> NavigationRequestData { get; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        ICollection<ISolrQuery> Filters { get; }

        /// <summary>
        /// Gets or sets the facets.
        /// </summary>
        /// <value>
        /// The facets.
        /// </value>
        ICollection<ISolrFacet> Facets { get; }

        /// <summary>
        /// Gets or sets the breadcrumb.
        /// </summary>
        /// <value>
        /// The breadcrumb.
        /// </value>
        ICollection<SourceBreadcrumb> Breadcrumb { get; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent faceting.
        /// </summary>
        /// <value>
        /// Returns <c>true</c> if prevent faceting; otherwise, <c>false</c>.
        /// </value>
        bool PreventFaceting { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Processes this instance.
        /// </summary>
        void Process();

        #endregion
    }
}
