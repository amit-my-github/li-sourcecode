namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Group metadata class
    /// </summary>
    public class GroupMetadata
    {
        #region Properties

        /// <summary>
        /// Gets or sets the group key.
        /// </summary>
        /// <value>
        /// The group key.
        /// </value>
        public string GroupKey { get; set; }

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the subtitle.
        /// </summary>
        /// <value>
        /// The subtitle.
        /// </value>
        public string Subtitle { get; set; }

        /// <summary>
        /// Gets or sets the primary document identifier.
        /// </summary>
        /// <value>
        /// The primary document identifier.
        /// </value>
        public string PrimaryDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the primary document source.
        /// </summary>
        /// <value>
        /// The primary document source.
        /// </value>
        public string PrimaryDocumentSource { get; set; }

        /// <summary>
        /// Gets or sets the primary document source identifier.
        /// </summary>
        /// <value>
        /// The primary document source identifier.
        /// </value>
        public int? PrimaryDocumentSourceId { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the publication year.
        /// </summary>
        /// <value>
        /// The type of the publication year.
        /// </value>
        public string PublicationYear { get; set; }

        /// <summary>
        /// Gets or sets the author text.
        /// </summary>
        /// <value>
        /// The author text.
        /// </value>
        public string AuthorText { get; set; }

        #endregion
    }
}
