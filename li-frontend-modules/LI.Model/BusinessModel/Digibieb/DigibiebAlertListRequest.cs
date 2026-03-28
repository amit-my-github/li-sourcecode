namespace LI.Model.BusinessModel.Digibieb
{
    /// <summary>
    /// Digibieb booklist request class
    /// </summary>
    public class DigibiebAlertListRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the admin user identifier.
        /// </summary>
        /// <value>
        /// The admin user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string SortBy { get; set; }

        #endregion
    }
}