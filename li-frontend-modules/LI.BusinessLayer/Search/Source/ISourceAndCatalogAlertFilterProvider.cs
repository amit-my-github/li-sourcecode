using LI.Model.BusinessModel.Search;
using LI.SolrClient.Query;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the source URL provider.
    /// </summary>
    public interface ISourceAndCatalogAlertFilterProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="alertSearch">The alert search.</param>
        /// <returns>
        /// Returns solr filters queries
        /// </returns>
        ICollection<ISolrQuery> GetFilters(int userId, int companyId, Model.BusinessModel.Awareness.Alert alertInfo, AlertSearch alertSearch);

        /// <summary>
        /// Applies the filters.
        /// </summary>
        /// <param name="alertInfo">The alert information.</param>
        /// <param name="alertSearch">The alert search.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Filters for source and catalog alert
        /// </returns>
        ICollection<ISolrQuery> GetFilters(Model.BusinessModel.Awareness.Alert alertInfo, AlertSearch alertSearch, int userId);

        #endregion
    }
}
