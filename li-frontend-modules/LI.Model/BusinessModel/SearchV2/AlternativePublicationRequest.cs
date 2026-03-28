namespace LI.Model.BusinessModel.SearchV2
{
    /// <summary>
    /// Alternative publication request class
    /// </summary>
    public class AlternativePublicationRequest
    {
        #region Properties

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
        /// Gets or sets the search number.
        /// </summary>
        /// <value>
        /// The search number.
        /// </value>
        public string SearchNumber { get; set; }

        #endregion
    }
}
