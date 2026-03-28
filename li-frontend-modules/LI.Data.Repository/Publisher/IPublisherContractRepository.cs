using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Publisher
{

    /// <summary>
    /// Interface for the  publisher contract repository.
    /// </summary>
    public interface IPublisherContractRepository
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
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Gets the contract by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns publishers contract 
        /// </returns>
        ICollection<int> GetContractByCompany(int id);

        /// <summary>
        /// Deletes the contract by publisher.
        /// </summary>
        /// <param name="ids">The ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        void DeleteContractByPublisher(ICollection<int> ids, int companyId, int subSiteId);

        /// <summary>
        /// Gets the publication contract by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="publisherIds">The ids.</param>
        /// <returns>
        /// Returns Publisher contract details
        /// </returns>
        DataSet GetPublisherContract(int companyId, int subSiteId, ICollection<int> publisherIds);

        /// <summary>
        /// Gets the publisher contract.
        /// </summary>
        /// <param name="publisherIds">The publisher ids.</param>
        /// <returns>Return publishers contract</returns>
        DataSet GetPublisherContract(ICollection<int> publisherIds);

        /// <summary>
        /// Deletes the contract by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        void DeleteContractByCompany( int id, int subSiteId);

        /// <summary>
        /// Saves the specified publisher contract.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="publisherContract">The publisher contract.</param>
        void Save(int companyId, int subSiteId, ICollection<PublisherContract> publisherContract);

        /// <summary>
        /// Gets the publisher contract by company.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns  collection
        /// </returns>
        ICollection<PublisherContractDTO> GetPublisherContractByCompany(int id, int subSiteId);

        /// <summary>
        /// Gets the publisher contract details.
        /// </summary>
        /// <returns>
        /// Returns Publisher contract details
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DataSet GetPublisherContractDetail();

        #endregion
    }
}