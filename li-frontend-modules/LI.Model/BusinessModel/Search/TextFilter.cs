namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Text filter class
    /// </summary>
    public class TextFilter
    {
        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the not text.
        /// </summary>
        /// <value>
        /// The not text.
        /// </value>
        public string NotText { get; set; }

        /// <summary>
        /// Gets or sets the thesaurus option.
        /// </summary>
        /// <value>
        /// The thesaurus option.
        /// </value>
        public string ThesaurusOption { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is extended search.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is extended search; otherwise, <c>false</c>.
        /// </value>
        public bool IsExtendedSearch { get; set; }
    }
}
