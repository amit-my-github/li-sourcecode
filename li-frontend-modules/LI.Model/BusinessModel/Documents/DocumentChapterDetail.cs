namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Document chapter detail
    /// </summary>
    public class DocumentChapterDetail
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentChapterDetail"/> class.
        /// </summary>
        public DocumentChapterDetail() { }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the page no.
        /// </summary>
        /// <value>
        /// The page no.
        /// </value>
        public int PageNo { get; set; }

        #endregion
    }
}
