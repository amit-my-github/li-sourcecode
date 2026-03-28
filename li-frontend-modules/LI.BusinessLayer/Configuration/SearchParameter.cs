namespace LI.BusinessLayer.Configuration
{
    /// <summary>
    /// Search parameter class
    /// </summary>
    public static class SearchParameter
    {
        #region Member variables

        /// <summary>
        /// The fixed solr query parameters
        /// </summary>
        public const string FixedSolrQueryParameters = "FixedSolrQueryParameters";
        
        /// <summary>
        /// The solr cloud spellcheck URL
        /// </summary>
        public const string SolrCloudSpellcheckUrl = "SolrCloudSpellcheckUrl";

        /// <summary>
        /// The spell check maximum word frequency
        /// </summary>
        public const string SpellcheckMaxWordFrequency = "SpellcheckMaxWordFrequency";

        /// <summary>
        /// The spell check minimum alternate frequency
        /// </summary>
        public const string SpellcheckMinAlternateFrequency = "SpellcheckMinAlternateFrequency";

        /// <summary>
        /// The top result boost
        /// </summary>
        public const string TopResultBoost = "TopResultBoost";

        #endregion
    }
}
