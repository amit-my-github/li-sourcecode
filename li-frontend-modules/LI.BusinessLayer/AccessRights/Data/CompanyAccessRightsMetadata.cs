using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights.Data
{
    /// <summary>
    /// Company access rights metadata for deviation process
    /// </summary>
    public class CompanyAccessRightsMetadata
    {
        #region Constructor and Finalizer
        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyAccessRightsMetadata"/> class.
        /// </summary>
        public CompanyAccessRightsMetadata()
        {
            SiteAccessCodeMappings = new List<SiteAccessCodeMapping>();
            PublicationTitles = new List<PublicationTitleDTO>();
            ExcludedPublisherCodes = new List<string>();
            PublicationContract = new List<PublicationTitleContract>();
            PublicationTitlesExternalCodes = new Dictionary<long, ICollection<string>>();
        } 
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the admin user identifier.
        /// </summary>
        /// <value>
        /// The admin user identifier.
        /// </value>
        public int AdminUserId { get; set; }

        /// <summary>
        /// Gets or sets the site access code mappings.
        /// </summary>
        /// <value>
        /// The site access code mappings.
        /// </value>
        public ICollection<SiteAccessCodeMapping> SiteAccessCodeMappings { get; private set; }

        /// <summary>
        /// Gets or sets the publication titles.
        /// </summary>
        /// <value>
        /// The publication titles.
        /// </value>
        public ICollection<PublicationTitleDTO> PublicationTitles { get; private set; }

        /// <summary>
        /// Gets or sets the excluded publisher codes.
        /// </summary>
        /// <value>
        /// The excluded publisher codes.
        /// </value>
        public ICollection<string> ExcludedPublisherCodes { get; private set; }

        /// <summary>
        /// Gets or sets the publication contract.
        /// </summary>
        /// <value>
        /// The publication contract.
        /// </value>
        public ICollection<PublicationTitleContract> PublicationContract { get; private set; }

        /// <summary>
        /// Gets or sets the publication titles external codes.
        /// </summary>
        /// <value>
        /// The publication titles external codes.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public Dictionary<long, ICollection<string>> PublicationTitlesExternalCodes { get; private set; }

        /// <summary>
        /// Gets or sets the company metadata.
        /// </summary>
        /// <value>
        /// The company metadata.
        /// </value>
        public CompanyMetadata CompanyMetadata { get; set; }

        #endregion
    }
}
