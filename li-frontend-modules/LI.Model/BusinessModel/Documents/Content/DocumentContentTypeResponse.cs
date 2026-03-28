namespace LI.Model.BusinessModel.Documents.Content
{
    /// <summary>
    /// Document content type response class
    /// </summary>
    public class DocumentContentTypeResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the type of the content.
        /// </summary>
        /// <value>
        /// The type of the content.
        /// </value>
        public string ContentType { get; set; }

        /// <summary>
        /// Gets or sets the size of the document.
        /// </summary>
        /// <value>
        /// The size of the document.
        /// </value>
        public long? DocumentSize { get; set; }

        #endregion
    }
}