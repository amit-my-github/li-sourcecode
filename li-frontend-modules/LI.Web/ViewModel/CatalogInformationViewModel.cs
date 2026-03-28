namespace LI.Web.ViewModel
{
    /// <summary>
    /// Catalog information view model class
    /// </summary>
    public class CatalogInformationViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [book borrowed by current user].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [book borrowed by current user]; otherwise, <c>false</c>.
        /// </value>
        public bool BookBorrowedByCurrentUser { get; set; }

        /// <summary>
        /// Gets or sets the borrowed by user identifier.
        /// </summary>
        /// <value>
        /// The borrowed by user identifier.
        /// </value>
        public int BorrowedByUserId { get; set; }

        #endregion
    }
}