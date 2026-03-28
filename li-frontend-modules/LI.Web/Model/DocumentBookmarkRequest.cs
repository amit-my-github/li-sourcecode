namespace LI.Web.Model
{
    /// <summary>
    /// Document bookmark request class
    /// </summary>
    public class DocumentBookmarkRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is add.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is add; otherwise, <c>false</c>.
        /// </value>
        public bool IsAdd { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int? SourceId { get; set; }

        #endregion
    }
}