namespace LI.Web.ViewModel.Document
{
    /// <summary>
    /// Pdf Document view model
    /// </summary>
    public class PdfDocumentViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        public string Documents { get; set; }

        /// <summary>
        /// Gets or sets the document header.
        /// </summary>
        /// <value>
        /// The document header.
        /// </value>
        public string DocumentHeader { get; set; }

        /// <summary>
        /// Gets or sets the law date.
        /// </summary>
        /// <value>
        /// The law date.
        /// </value>
        public string LawDate { get; set; }

        #endregion
    }
}