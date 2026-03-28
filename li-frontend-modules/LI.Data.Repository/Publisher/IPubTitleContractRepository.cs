using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Publisher
{
    /// <summary>
    /// Interface for the publication title contract repository.
    /// </summary>
    public interface IPubTitleContractRepository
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
        /// Deletes the contract.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        void DeleteContractByAccessCode(int id, int companyId, int subSiteId);

        /// <summary>
        /// Deletes the contract by access code.
        /// </summary>
        /// <param name="ids">The ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        void DeleteContractByAccessCode(ICollection<int> ids, int companyId, int subSiteId);

        /// <summary>
        /// Deletes publication title contract.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        void DeleteContractByCompany(int id, int subSiteId);

        /// <summary>
        /// Gets the publication title contract by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns publication title contract details
        /// </returns>
        DataSet GetPublicationTitleContractByCompany(int id);

        /// <summary>
        /// Gets the publication title contract by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns collection
        /// </returns>
        ICollection<PubTitleContractDTO> GetPublicationTitleContractByCompany(int id, int subSiteId);

        /// <summary>
        /// Gets the publication title contract by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodeIds">The access code ids.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetPublicationTitleContractByCompany(int id, int subSiteId, ICollection<int> accessCodeIds);

        /// <summary>
        /// Gets the publication title contract detail.
        /// </summary>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>
        /// Returns publication title contract details
        /// </returns>
        DataSet GetPublicationTitleContractDetail(int publisherId);

        /// <summary>
        /// Deletes the publication title contracts.
        /// </summary>
        /// <param name="companyAccesses">The company accesses.</param>
        void DeletePublicationTitleContracts(ICollection<CompanyAccess> companyAccesses);

        /// <summary>
        /// Gets the publication contract by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns publication title contract details
        /// </returns>
        DataSet GetPublicationContractByCompany(int id, int subSiteId);

        /// <summary>
        /// Deletes the publication title contacts by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        void DeletePublicationTitleContactsByCompany(int id, int subSiteId);

        /// <summary>
        /// Saves the specified publication title contract.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="publicationTitleContract">The publication title contract.</param>
        void Save(int companyId, int subSiteId, ICollection<PubTitleContract> publicationTitleContract);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        #endregion
    }
}