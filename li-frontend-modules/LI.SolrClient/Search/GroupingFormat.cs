namespace LI.SolrClient.Search
{
    /// <summary>
    /// Grouping format enum
    /// </summary>
    public enum GroupingFormat
    {
        /// <summary>
        /// The documents are presented within their groups
        /// </summary>
        Grouped,
        /// <summary>
        /// The grouped documents are presented in a single flat list. The start and rows parameters refer to numbers of documents instead of numbers of groups
        /// </summary>
        Simple
    }
}
