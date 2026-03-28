namespace LI.BusinessLayer.AccessRights.Data
{
    /// <summary>
    /// Site wise access right metadata for access rights deviation report.
    /// </summary>
    public class SiteWiseAccessRightMetadata
    {

        #region Properties

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the publication title contract.
        /// </summary>
        /// <value>
        /// The publication title contract.
        /// </value>
        public PublicationTitleContract PublicationTitleContract { get; set; }

        /// <summary>
        /// Gets or sets the available company access right.
        /// </summary>
        /// <value>
        /// The available company access right.
        /// </value>
        public CompanyAccessRight AvailableCompanyAccessRight { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is legal intelligence access.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is legal intelligence access; otherwise, <c>false</c>.
        /// </value>
        public bool IsLegalIntelligenceAccess { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is legal intelligence access excluded.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is legal intelligence access excluded; otherwise, <c>false</c>.
        /// </value>
        public bool IsLegalIntelligenceAccessExcluded { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is access code deviation.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is access code deviation; otherwise, <c>false</c>.
        /// </value>
        public bool IsAccessCodeDeviation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is wolters kluwer access.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is wolters kluwer access; otherwise, <c>false</c>.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
        public bool IsWoltersKluwerAccess { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is company already having access.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is company already having access; otherwise, <c>false</c>.
        /// </value>
        public bool IsCompanyAlreadyHavingAccess { get; set; }

        #endregion
    }
}
