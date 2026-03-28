namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Document access check response class
    /// </summary>
    public class DocumentAccessCheckResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the document data.
        /// </summary>
        /// <value>
        /// The document data.
        /// </value>
        public DocumentData DocumentData { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        #endregion

    }
}
