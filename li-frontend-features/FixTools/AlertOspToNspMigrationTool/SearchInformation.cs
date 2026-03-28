namespace AlertOspToNspMigrationTool
{
    /// <summary>
    /// Search information class
    /// </summary>
    public class SearchInformation
    {
        #region Properties

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the breadcrumb.
        /// </summary>
        /// <value>
        /// The breadcrumb.
        /// </value>
        public string Breadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string SortBy { get; set; }

        /// <summary>
        /// Gets or sets the is exclude thesaurus.
        /// </summary>
        /// <value>
        /// The is exclude thesaurus.
        /// </value>
        public string IsExcludeThesaurus { get; set; }

        /// <summary>
        /// Gets or sets the is boolean wildcard.
        /// </summary>
        /// <value>
        /// The is boolean wildcard.
        /// </value>
        public string IsBooleanWildcard { get; set; }

        /// <summary>
        /// Gets or sets the not text.
        /// </summary>
        /// <value>
        /// The not text.
        /// </value>
        public string NotText { get; set; }

        /// <summary>
        /// Gets or sets the title text.
        /// </summary>
        /// <value>
        /// The title text.
        /// </value>
        public string TitleText { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search breadcrumb.
        /// </summary>
        /// <value>
        /// The comprehensive search breadcrumb.
        /// </value>
        public string ComprehensiveSearchBreadcrumb { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is extended.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is extended; otherwise, <c>false</c>.
        /// </value>
        public bool IsExtended { get; set; }

        /// <summary>
        /// Gets or sets the author text.
        /// </summary>
        /// <value>
        /// The author text.
        /// </value>
        public string AuthorText { get; set; }

        /// <summary>
        /// Gets or sets the date filter option.
        /// </summary>
        /// <value>
        /// The date filter option.
        /// </value>
        public string DateFilterOption { get; set; }

        /// <summary>
        /// Gets or sets the from date.
        /// </summary>
        /// <value>
        /// The cs from date.
        /// </value>
        public string FromDate { get; set; }

        /// <summary>
        /// Gets or sets the to date.
        /// </summary>
        /// <value>
        /// The to date.
        /// </value>
        public string ToDate { get; set; }


        #endregion
    }
}
