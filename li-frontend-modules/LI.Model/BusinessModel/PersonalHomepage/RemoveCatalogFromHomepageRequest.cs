namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Remove catalog from homepage request class
    /// </summary>
    public class RemoveCatalogFromHomepageRequest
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
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        #endregion
    }
}
