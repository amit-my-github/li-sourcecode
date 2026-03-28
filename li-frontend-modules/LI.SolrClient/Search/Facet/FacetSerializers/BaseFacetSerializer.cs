using System;
using System.Collections.Generic;

namespace LI.SolrClient.Search.Facet.FacetSerializers
{
    /// <summary>
    /// Base facet serializer class
    /// </summary>
    /// <typeparam name="T">Solr facet type</typeparam>
    public abstract class BaseFacetSerializer<T> : ISolrFacetSerializer
    {
        #region Methods

        /// <summary>
        /// Determines whether this instance [can handle type] the specified facet type.
        /// </summary>
        /// <param name="facetType">Type of the facet.</param>
        /// <returns>
        /// Returns true if handle; otherwise false
        /// </returns>
        public bool CanHandleType(Type facetType)
        {
            return facetType == typeof(T);
        }

        /// <summary>
        /// Serializes the specified facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>
        /// Return serialize form of facet
        /// </returns>
        public IEnumerable<KeyValuePair<string, string>> Serialize(object facet)
        {
            return Serialize((T)facet);
        }

        /// <summary>
        /// Serializes the specified facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>Return serialize form of facet</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public abstract IEnumerable<KeyValuePair<string, string>> Serialize(T facet);

        #endregion

    }
}
