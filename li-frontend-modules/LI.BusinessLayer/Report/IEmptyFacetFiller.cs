using System.Collections.Generic;
using LI.SolrClient.Results;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Interface for fill empty facet
    /// </summary>
    public interface IEmptyFacetFiller : IBusinessBase
    {
        /// <summary>
        /// Fills the empty periods.
        /// </summary>
        /// <returns>
        /// returns empty facets
        /// </returns>
        List<JsonFacetBucket> FillEmptySubFacets(FillEmptyFacetRequest request);

        /// <summary>
        /// Refills the facets.
        /// </summary>
        /// <param name="startPoint">The start point.</param>
        /// <param name="endPoint">The end point.</param>
        /// <param name="key">The key.</param>
        /// <param name="facets">The facets.</param>
        /// <param name="periodData">The period data.</param>
        /// <param name="parentData">The parent data.</param>
        /// <param name="pivotFields">The pivot fields.</param>
        /// <returns>
        /// Returns refilled facets
        /// </returns>
        ICollection<JsonFacetBucket> RefillFacets(int startPoint, int endPoint, string key, Dictionary<string, JsonFacet> facets, Dictionary<string, int> periodData, Dictionary<string, int> parentData, string pivotFields);
    }
}