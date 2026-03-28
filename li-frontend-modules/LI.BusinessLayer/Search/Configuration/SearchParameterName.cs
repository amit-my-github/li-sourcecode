namespace LI.BusinessLayer.Search.Configuration
{
    /// <summary>
    /// Search parameter name class
    /// </summary>
    public static class SearchParameterName
    {
        #region Member variables

        /// <summary>
        /// The query
        /// </summary>
        public const string Query = "q";

        /// <summary>
        /// The filter query
        /// </summary>
        public const string FilterQuery = "fq";

        /// <summary>
        /// The user advance query
        /// </summary>
        public const string UserAdvanceQuery = "userAdvanceQuery";

        /// <summary>
        /// The title query
        /// </summary>
        public const string TitleQuery = "titleQuery";

        /// <summary>
        /// The author query
        /// </summary>
        public const string AuthorQuery = "authorQuery";

        /// <summary>
        /// The not query
        /// </summary>
        public const string NotQuery = "notQuery";

        /// <summary>
        /// The scale query
        /// </summary>
        public const string ScaleQuery = "scaleQuery";

        /// <summary>
        /// The rechtspraak query
        /// </summary>
        public const string RechtspraakQuery = "rechtspraakQ";

        /// <summary>
        /// The news query
        /// </summary>
        public const string NewsQuery = "newsQ";

        /// <summary>
        /// The annotated query
        /// </summary>
        public const string AnnotatedQuery = "annotatedQ";

        /// <summary>
        /// The high court query
        /// </summary>
        public const string HighCourtQuery = "highCourtQ";

        /// <summary>
        /// The low rank query
        /// </summary>
        public const string LowRankQuery = "lowRankQ";

        /// <summary>
        /// The legislation query
        /// </summary>
        public const string LegislationQuery = "legislationQ";

        /// <summary>
        /// The legislation boost query
        /// </summary>
        public const string LegislationBoostQuery = "legislationBoostQ";

        /// <summary>
        /// The expired query
        /// </summary>
        public const string ExpiredQuery = "expiredQ";

        /// <summary>
        /// The text query weight function
        /// </summary>
        public const string TextQueryWeightFunction = "textQueryWeightFunction";

        /// <summary>
        /// The date boost function
        /// </summary>
        public const string DateBoostFunction = "dateBoostFunction";

        /// <summary>
        /// The bibliometric boost function
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibliometric")]
        public const string BibliometricBoostFunction = "bibliometricBoostFunction";

        #endregion
    }
}
