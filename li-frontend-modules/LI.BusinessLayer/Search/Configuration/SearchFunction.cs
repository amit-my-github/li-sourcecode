namespace LI.BusinessLayer.Search.Configuration
{
    /// <summary>
    /// Search function class
    /// </summary>
    public static class SearchFunction
    {
        #region Member variables

        /// <summary>
        /// All
        /// </summary>
        public const string All = "all";

        /// <summary>
        /// All citation index
        /// </summary>
        public const string AllCitationIndex = "all-with-citation-boost";

        /// <summary>
        /// The simple search
        /// </summary>
        public const string SimpleSearch = "simple-search";

        /// <summary>
        /// The simple search without ranking
        /// </summary>
        public const string SimpleSearchWithoutRanking = "simple-search-without-ranking";

        /// <summary>
        /// The advanced search
        /// </summary>
        public const string AdvancedSearch = "advanced-search";

        /// <summary>
        /// The not search
        /// </summary>
        public const string NotSearch = "not-search";

        /// <summary>
        /// The author search
        /// </summary>
        public const string AuthorSearch = "author-search";

        /// <summary>
        /// The title search
        /// </summary>
        public const string TitleSearch = "title-search";

        /// <summary>
        /// The personal filter simple search
        /// </summary>
        public const string PersonalFilterSimpleSearch = "personalfilter-simple-search";

        /// <summary>
        /// The personal filter advanced search
        /// </summary>
        public const string PersonalFilterAdvancedSearch = "personalfilter-advanced-search";

        /// <summary>
        /// The personal filter not search
        /// </summary>
        public const string PersonalFilterNotSearch = "personalfilter-not-search";

        /// <summary>
        /// The boost without filter
        /// </summary>
        public const string BoostWithoutFilter = "boost-without-filter";

        /// <summary>
        /// The boost with filter
        /// </summary>
        public const string BoostWithFilter = "boost-with-filter";

        #endregion
    }
}
