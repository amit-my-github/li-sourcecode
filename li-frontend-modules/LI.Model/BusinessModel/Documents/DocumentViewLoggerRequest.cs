namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Document view logger request class
    /// </summary>
    public class DocumentViewLoggerRequest
    {
        #region Properties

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
        /// Gets or sets a value indicating whether this instance is library book open event.
        /// </summary>
        /// <value>
        ///   true, if this instance is library book open event; otherwise, false.
        /// </value>
        public bool IsLibraryBookOpenEvent { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is library document open from chapter.
        /// </summary>
        /// <value>
        ///   true , if this instance is library document open from chapter; otherwise, false.
        /// </value>
        public bool IsLibraryDocumentOpenFromChapter { get; set; }

        #endregion
    }
}