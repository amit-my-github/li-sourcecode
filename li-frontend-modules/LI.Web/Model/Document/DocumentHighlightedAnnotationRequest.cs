namespace LI.Web.Model.Document
{
    /// <summary>
    /// Document highlighted annotation request class
    /// </summary>
    public class DocumentHighlightedAnnotationRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int SourceId { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the highlighted text.
        /// </summary>
        /// <value>
        /// The highlighted text.
        /// </value>
        public string HighlightedText { get; set; }

        /// <summary>
        /// Gets or sets the annotation identifier.
        /// </summary>
        /// <value>
        /// The annotation identifier.
        /// </value>
        public string AnnotationId { get; set; }

        #endregion
    }
}