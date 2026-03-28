namespace LI.Web.ViewModel
{
    /// <summary>
    /// Check in confirmation view model class
    /// </summary>
    public class CheckInConfirmationViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the library catalog information identifier.
        /// </summary>
        /// <value>
        /// The library catalog information identifier.
        /// </value>
        public long LibraryCatalogInformationId { get; set; }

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
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the action.
        /// </summary>
        /// <value>
        /// The action.
        /// </value>
        public string Action { get; set; }

        /// <summary>
        /// Gets or sets the book code.
        /// </summary>
        /// <value>
        /// The book code.
        /// </value>
        public string BookCode { get; set; }

        #endregion
    }
}