using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.TextSearch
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
        /// Gets or sets the excluded filter queries.
        /// </summary>
        /// <value>
        /// The excluded filter queries.
        /// </value>
        ICollection<ISolrQuery> ExcludedFilterQueries { get; }

        /// <summary>
        /// Gets or sets the facets.
        /// </summary>
        /// <value>
        /// The facets.
        /// </value>
        ICollection<ISolrFacet> Facets { get; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent faceting.
        /// </summary>
        /// <value>
        /// Returns <c>true</c> if prevent faceting; otherwise, <c>false</c>.
        /// </value>
        bool PreventFaceting { get; set; }

        /// <summary>
        /// Gets or sets the excluded filters.
        /// </summary>
        /// <value>
        /// The excluded filters.
        /// </value>
        ICollection<string> ExcludedFilters { get; }

        /// <summary>
        /// Gets or sets a value indicating whether to show authors facet.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show authors facet; otherwise, <c>false</c>.
        /// </value>
        bool ShowAuthorsFacet { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show parliament dossier facet.
        /// </summary>
        /// <value>
        /// <c>true</c> if show parliament dossier facet; otherwise, <c>false</c>.
        /// </value>
        bool ShowParliamentDossierFacet { get; set; }

        /// <summary>
        /// Gets the facet queries.
        /// </summary>
        /// <value>
        /// The facet queries.
        /// </value>
        ICollection<SolrFacetQuery> FacetQueries { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Processes this instance.
        /// </summary>
        void Process();

        #endregion
    }
}
