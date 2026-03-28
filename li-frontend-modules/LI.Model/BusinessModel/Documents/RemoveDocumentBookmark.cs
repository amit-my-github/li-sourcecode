namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// RemoveDocumentBookmarkRequest class.
    /// </summary>
    public class RemoveDocumentBookmark
    {
        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

    }
}
