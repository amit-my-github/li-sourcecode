namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Text highlight term details class
    /// </summary>
    public class TextHighlightingTermsDetail
    {

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [boolean wildcard search].
        /// </summary>
        /// <value>
        /// True, If boolean wildcard search; otherwise, False.
        /// </value>
        public bool IsBooleanWildcardSearch { get; set; }

    }
}
