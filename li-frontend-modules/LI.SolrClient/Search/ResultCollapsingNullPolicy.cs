namespace LI.SolrClient.Search
{
    /// <summary>
    /// Result collapsing null policy enum
    /// </summary>
    public enum ResultCollapsingNullPolicy
    {
        /// <summary>
        /// Removes documents with a null value in the collapse field. This is the default policy.
        /// </summary>
        Ignore,
        /// <summary>
        /// Treats each document with a null value in the collapse field as a separate group.
        /// </summary>
        Expand,
        /// <summary>
        /// Collapses all documents with a null value into a single group using either highest score, or minimum/maximum.
        /// </summary>
        Collapse
    }
}
