using LI.Model.BusinessModel.Search.SourceSearch;
using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the source list filter generator.
    /// </summary>
    public interface ISourceListFilterGenerator : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the navigation breadcrumb.
        /// </summary>
        /// <value>
        /// The navigation breadcrumb.
        /// </value>
        ICollection<SourceBreadcrumb> NavigationBreadcrumb { get; }

        /// <summary>
        /// Gets or sets the facets.
        /// </summary>
        /// <value>
        /// The facets.
        /// </value>
        ICollection<ISolrFacet> Facets { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Generates filter from the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns filter queries</returns>
        ICollection<ISolrQuery> Generate(SourceListRequest request);

        #endregion
    }
}
