namespace LI.Web.ViewModel
{
    /// <summary>
    /// Scoped searcher request view model class
    /// </summary>
    public class ScopedSearcherRequestViewModel
    {
        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the law identifier.
        /// </summary>
        /// <value>
        /// The law identifier.
        /// </value>
        public string LawId { get; set; }

        /// <summary>
        /// Gets or sets the search from.
        /// </summary>
        /// <value>
        /// The search from.
        /// </value>
        public string SearchFrom { get; set; }
    }
}