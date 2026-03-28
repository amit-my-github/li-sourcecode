namespace LI.SolrClient.Search
{
    /// <summary>
    /// Query parser class
    /// </summary>
    public static class QueryParser
    {
        #region Member variables
        
        /// <summary>
        /// The standard parser (default parser ff no defType param is specified)
        /// </summary>
        public const string Standard = "lucene";

        /// <summary>
        /// The DisMax query parser
        /// </summary>
        public const string DisMax = "dismax";

        /// <summary>
        /// The Extended DisMax query parser
        /// </summary>
        public const string ExtendedDisMax = "edismax";

        #endregion
    }
}
