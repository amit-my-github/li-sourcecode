namespace LI.BusinessLayer.Library.Metadata
{
    /// <summary>
    /// Book metadata class
    /// </summary>
    public class BookMetadata
    {
        #region Properties

        /// <summary>
        /// Gets or sets the authors.
        /// </summary>
        /// <value>
        /// The authors.
        /// </value>
        public string Authors { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        public string PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the issue year.
        /// </summary>
        /// <value>
        /// The issue year.
        /// </value>
        public string IssueYear { get; set; }

        #endregion
    }
}
