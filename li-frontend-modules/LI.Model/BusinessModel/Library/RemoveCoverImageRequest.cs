namespace LI.Model.BusinessModel.Library
{
    /// <summary>
    /// Remove cover image request class
    /// </summary>
    public class RemoveCoverImageRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long CatalogId { get; set; }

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
