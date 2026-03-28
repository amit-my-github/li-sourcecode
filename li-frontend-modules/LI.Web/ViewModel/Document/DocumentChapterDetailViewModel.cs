namespace LI.Web.ViewModel.Document
{
    /// <summary>
    /// Document chapter detail view model
    /// </summary>
    public class DocumentChapterDetailViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentChapterDetailViewModel"/> class.
        /// </summary>
        public DocumentChapterDetailViewModel() { }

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