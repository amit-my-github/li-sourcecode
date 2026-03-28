using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the knowhow customer integration repository.
    /// </summary>
    public interface IKnowhowCustomerIntegrationRepository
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
        /// Gets the data by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of knowhow customer integration 
        /// </returns>
        List<KnowhowCustomerIntegrationDTO> GetDataByCompanyId(int companyId);

        /// <summary>
        /// Saves the knowhow customer integration.
        /// </summary>
        /// <param name="knowhowCustomerIntegrationList">The knowhow customer integration list.</param>
        void Save(List<KnowhowCustomerIntegration> knowhowCustomerIntegrationList);

        /// <summary>
        /// Updates the knowhow customer integration.
        /// </summary>
        /// <param name="knowhowCustomerIntegrationList">The knowhow customer integration list.</param>
        void Update(List<KnowhowCustomerIntegration> knowhowCustomerIntegrationList);

        /// <summary>
        /// Deletes the knowhow customer integration.
        /// </summary>
        /// <param name="knowhowCustomerIntegrationIds">The knowhow customer integration ids.</param>
        void Delete(List<int> knowhowCustomerIntegrationIds);

        /// <summary>
        /// Update knowhow status.
        /// </summary>
        /// <param name="companyId">The knowhow companyId.</param>
        void DeactivateKnowhowStatus(int companyId);

        /// <summary>
        /// Update deactive company content.
        /// </summary>
        ICollection<CompanyDTO> DeactivateKnowhow();

        /// <summary>
        /// Gets the publisher email.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns publisher email
        /// </returns>
        DataSet GetPublisherInfo(string publisher);

        /// <summary>
        /// Gets the library knowhow detail.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="knowhowLiLibrarySystemName">Name of the knowhow li library system.</param>
        /// <returns>
        /// Returns Knowhow customer integration dto
        /// </returns>
        KnowhowCustomerIntegrationDTO GetLibraryKnowhowDetail(int companyId, string knowhowLiLibrarySystemName);

        #endregion
    }
}