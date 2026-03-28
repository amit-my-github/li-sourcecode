namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Auto complete suggestion request class
    /// </summary>
    public class AutoCompleteSuggestionRequest
    {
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
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is source request.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is source request; otherwise, <c>false</c>.
        /// </value>
        public bool IsSourceRequest { get; set; }

    }
}
