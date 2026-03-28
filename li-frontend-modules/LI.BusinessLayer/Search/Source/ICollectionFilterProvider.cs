using LI.SolrClient.Query;
using LI.SolrClient.Search.Facet;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Source
{
    /// <summary>
    /// Interface for the collection filter provider.
    /// </summary>
    public interface ICollectionFilterProvider : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the name of the collection.
        /// </summary>
        /// <value>
        /// The name of the collection.
        /// </value>
        ICollection<string> CollectionNames { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Generates facet query filter.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="filteredCollectionId">The filtered collection identifier.</param>
        /// <returns>
        /// Returns collection of query facet filters
        /// </returns>
        ICollection<ISolrFacet> GenerateFacetQueryFilter(int userId, ICollection<long> filteredCollectionId);

        /// <summary>
        /// Generates navigation filter.
        /// </summary>
        /// <param name="collectionIds">The collection identifier.</param>
        /// <returns>
        /// Returns navigation filter query
        /// </returns>
        ISolrQuery GenerateNavigationFilter(ICollection<long> collectionIds);

        #endregion
    }
}
