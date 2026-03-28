namespace LI.SolrClient.Search.Facet
{
    /// <summary>
    /// Json facet type enum
    /// </summary>
    public enum JsonFacetType
    {
        /// <summary>
        /// The terms facet, or field facet, produces buckets from the unique values of a field. The field needs to be indexed or have docValues.
        /// </summary>
        Terms,

        /// <summary>
        /// The query facet produces a single bucket that matches the specified query.
        /// </summary>
        Query,

        /// <summary>
        /// The range facet produces multiple range buckets over numeric fields or date fields.
        /// </summary>
        Range,

        /// <summary>
        /// The solr facet functions Ref: http://yonik.com/solr-facet-functions/
        /// </summary>
        Function
    }
}
