using LI.Model.BusinessModel.Search;
using LI.SolrClient.Query;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Collection filter request processor interface
    /// </summary>
    public interface ICollectionFilterRequestProcessor : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets the applied collection filters.
        /// </summary>
        /// <value>
        /// The applied collection filters.
        /// </value>
        ICollection<CollectionFilterDetail> AppliedCollectionFilters { get; }

        /// <summary>
        /// Gets or sets the filter query.
        /// </summary>
        /// <value>
        /// The filter query.
        /// </value>
        ISolrQuery FilterQuery { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the collection filter.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="collectionFilterIds">The collection filter ids.</param>
        void ProcessCollectionFilter(int userId, ICollection<long> collectionFilterIds);

        #endregion
    }
}
