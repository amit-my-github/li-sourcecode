namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Library Collection Access Class
    /// </summary>
    public class LibraryCollectionAccess
    {
        #region Properties

        /// <summary>
        /// Gets or sets the publication title identifier.
        /// </summary>
        /// <value>
        /// The publication title identifier.
        /// </value>
        public int PublicationTitleId { get; set; }

        /// <summary>
        /// Gets or sets the site identifier.
        /// </summary>
        /// <value>
        /// The site identifier.
        /// </value>
        public int SiteId { get; set; }

        /// <summary>
        /// Gets or sets the license.
        /// </summary>
        /// <value>
        /// The license.
        /// </value>
        public int License { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is extend license.
        /// </summary>
        /// <value>
        /// The is extend license.
        /// </value>
        public bool IsExtendLicense { get; set; }

        #endregion
    }

}