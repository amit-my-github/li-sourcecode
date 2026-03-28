namespace LI.Model.BusinessModel.Library
{
    /// <summary>
    /// Library catalog checkIn checkOut request class
    /// </summary>
    public class LibraryCatalogCheckInCheckoutRequest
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
        /// Gets or sets the action.
        /// </summary>
        /// <value>
        /// The action.
        /// </value>
        public string Action { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the current user identifier.
        /// </summary>
        /// <value>
        /// The current user identifier.
        /// </value>
        public int CurrentUserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        #endregion
    }
}
