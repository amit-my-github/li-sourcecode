namespace LI.BusinessLayer.Search.Configuration
{
    /// <summary>
    /// Application parameter class
    /// </summary>
    public class ApplicationParameter
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user query.
        /// </summary>
        /// <value>
        /// The user query.
        /// </value>
        public string UserQuery { get; set; }

        /// <summary>
        /// Gets or sets the author query.
        /// </summary>
        /// <value>
        /// The author query.
        /// </value>
        public string AuthorQuery { get; set; }

        /// <summary>
        /// Gets or sets the title query.
        /// </summary>
        /// <value>
        /// The title query.
        /// </value>
        public string TitleQuery { get; set; }

        /// <summary>
        /// Gets or sets the not query.
        /// </summary>
        /// <value>
        /// The not query.
        /// </value>
        public string NotQuery { get; set; }

        /// <summary>
        /// Gets or sets the query operator.
        /// </summary>
        /// <value>
        /// The query operator.
        /// </value>
        public string QueryOperator { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether boolean wildcard search.
        /// </summary>
        /// <value>
        /// <c>true</c> if boolean wildcard search; otherwise, <c>false</c>.
        /// </value>
        public bool BooleanWildcardSearch { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether generate query without ranking.
        /// </summary>
        /// <value>
        /// <c>true</c> if generate query without ranking; otherwise, <c>false</c>.
        /// </value>
        public bool QueryWithoutRanking { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether use citation index.
        /// </summary>
        /// <value>
        ///   <c>true</c> if use citation index; otherwise, <c>false</c>.
        /// </value>
        public bool UseCitationIndex { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is boost without filter.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is boost without filter; otherwise, <c>false</c>.
        /// </value>
        public bool IsBoostWithoutFilter { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is boost with filter.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is boost with filter; otherwise, <c>false</c>.
        /// </value>
        public bool IsBoostWithFilter { get; set; }

        /// <summary>
        /// Gets or sets the language.
        /// </summary>
        /// <value>
        /// The language.
        /// </value>
        public string Language { get; set; }

        #endregion
    }
}
