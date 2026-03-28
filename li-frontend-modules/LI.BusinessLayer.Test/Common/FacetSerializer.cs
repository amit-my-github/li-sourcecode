using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;
using LI.SolrClient.Search.Facet.FacetSerializers;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Common
{
    /// <summary>
    /// Facet serializer class
    /// </summary>
    public static class FacetSerializer
    {
        /// <summary>
        /// Serializes the specified facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>Returns list of query string</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static IList<KeyValuePair<string, string>> Serialize(object facet)
        {
            var fieldSerializer = new DefaultFieldSerializer();
            var serializer = new DefaultFacetSerializer(new DefaultQuerySerializer(fieldSerializer), fieldSerializer);
            return serializer.Serialize(facet).ToList();
        }
    }
}
