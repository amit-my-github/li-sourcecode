using System;
using System.Collections.Generic;

namespace LI.SolrClient.Search.Facet.FacetSerializers
{
    /// <summary>
    /// Interface for the solr facet serializer.
    /// </summary>
    public interface ISolrFacetSerializer
    {
        #region Methods

        /// <summary>
        /// Determines whether this instance [can handle type] the specified facet type.
        /// </summary>
        /// <param name="facetType">Type of the facet.</param>
        /// <returns>Returns true if handle; otherwise false</returns>
        bool CanHandleType(Type facetType);

        /// <summary>
        /// Serializes the specified facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>Return serialize form of facet</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        IEnumerable<KeyValuePair<string, string>> Serialize(object facet);

        #endregion
    }
}
