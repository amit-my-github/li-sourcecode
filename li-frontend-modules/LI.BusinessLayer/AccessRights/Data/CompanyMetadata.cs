using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights.Data
{
    /// <summary>
    /// Company metadata for access rights deviation
    /// </summary>
    public class CompanyMetadata
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyMetadata"/> class.
        /// </summary>
        public CompanyMetadata()
        {
            SubSitesInformation = new List<CompanySiteAccessDTO>();
            WoltersKluwerAccessRights = new List<WoltersKluwerAccessRight>();
            CompanyAccessRights = new List<CompanyAccessRight>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the customer identifier.
        /// </summary>
        /// <value>
        /// The customer identifier.
        /// </value>
        public string CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the legal intelligence contract.
        /// </summary>
        /// <value>
        /// The legal intelligence contract.
        /// </value>
        public string LegalIntelligenceContract { get; set; }

        /// <summary>
        /// Gets or sets the fallback status.
        /// </summary>
        /// <value>
        /// The fallback status.
        /// </value>
        public string FallbackStatus { get; set; }

        /// <summary>
        /// Gets or sets the sub sites information.
        /// </summary>
        /// <value>
        /// The sub sites information.
        /// </value>
        public ICollection<CompanySiteAccessDTO> SubSitesInformation { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is all access rights already set.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is all access rights already set; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllAccessRightsAlreadySet { get; set; }

        /// <summary>
        /// Gets the wolters kluwer access rights.
        /// </summary>
        /// <value>
        /// The wolters kluwer access rights.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wolters")]
        public ICollection<WoltersKluwerAccessRight> WoltersKluwerAccessRights { get; private set; }

        /// <summary>
        /// Gets the company access rights.
        /// </summary>
        /// <value>
        /// The company access rights.
        /// </value>
        public ICollection<CompanyAccessRight> CompanyAccessRights { get; private set; }

        /// <summary>
        /// Gets or sets the publication title metadata.
        /// </summary>
        /// <value>
        /// The publication title metadata.
        /// </value>
        public PublicationTitleMetadata PublicationTitleMetadata { get; set; }

        #endregion
    }
}
