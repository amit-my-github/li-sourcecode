using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights.Data
{
    /// <summary>
    /// Publication title metadata for access rights deviation report.
    /// </summary>
    public class PublicationTitleMetadata
    {
        #region Constructor and Finalizer

        /// <summary>
        /// Initializes a new instance of the <see cref="PublicationTitleMetadata"/> class.
        /// </summary>
        public PublicationTitleMetadata()
        {
            ExternalCodes = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the publication title access code identifier.
        /// </summary>
        /// <value>
        /// The publication title access code identifier.
        /// </value>
        public int PublicationTitleAccessCodeId { get; set; }

        /// <summary>
        /// Gets or sets the external codes.
        /// </summary>
        /// <value>
        /// The external codes.
        /// </value>
        public ICollection<string> ExternalCodes { get; set; }

        /// <summary>
        /// Gets or sets the publication title external code.
        /// </summary>
        /// <value>
        /// The publication title external code.
        /// </value>
        public string PublicationTitleExternalCode { get; set; }

        /// <summary>
        /// Gets or sets the site wise access right metadata.
        /// </summary>
        /// <value>
        /// The site wise access right metadata.
        /// </value>
        public SiteWiseAccessRightMetadata SiteWiseAccessRightMetadata { get; set; }

        #endregion

    }
}
