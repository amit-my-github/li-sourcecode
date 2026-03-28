using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the i publication title code repository.
    /// </summary>
    public interface IPublicationTitleCodeRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the publication title codes by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>Returns publication title codes</returns>
        DataSet GetPublicationTitleCodesByCompanyId(int companyId, int publisherId);

        /// <summary>
        /// Gets the publisher code mapping.
        /// </summary>
        /// <returns>
        /// Returns all publication title codes
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<Entity.DTO.PublicationTitleDTO> GetPublisherCodeMapping();

        /// <summary>
        /// Gets the publication title external codes.
        /// </summary>
        /// <param name="publicationTitleIds">The publication title ids.</param>
        /// <returns>Publication title external codes</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        Dictionary<long, ICollection<string>> GetPublicationTitleExternalCodes(ICollection<long> publicationTitleIds);

        #endregion
    }
}
