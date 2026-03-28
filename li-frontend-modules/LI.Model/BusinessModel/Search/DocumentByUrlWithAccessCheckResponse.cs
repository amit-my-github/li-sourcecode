namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Document by URL with access check response class
    /// </summary>
    public class DocumentByUrlWithAccessCheckResponse
    {
        /// <summary>
        /// Gets or sets the access status.
        /// </summary>
        /// <value>
        /// The access status.
        /// </value>
        public string AccessStatus { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }
    }
}
