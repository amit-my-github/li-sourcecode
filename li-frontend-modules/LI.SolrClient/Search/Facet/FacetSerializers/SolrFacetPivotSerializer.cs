using LI.SolrClient.Core;
using System.Collections.Generic;
using System.Linq;

namespace LI.SolrClient.Search.Facet.FacetSerializers
{
    /// <summary>
    /// Solr facet pivot serializer class
    /// </summary>
    public class SolrFacetPivotSerializer : BaseFacetSerializer<SolrFacetPivot>
    {
        #region Methods

        /// <summary>
        /// Serializes the specified facet.
        /// </summary>
        /// <param name="facet">The facet.</param>
        /// <returns>Return serialize form of facet</returns>
        public override IEnumerable<KeyValuePair<string, string>> Serialize(SolrFacetPivot facet)
        {
            foreach (var pivotQ in facet.Fields)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.FacetPivot, string.Join(",", pivotQ.ToArray()));
            }

            if (facet.MinCount.HasValue)
            {
                yield return KeyValuePairHelper.Create(QueryStringParameter.FacetPivotMinimumCount, facet.MinCount.ToString());
            }
        }

        #endregion

    }
}
