using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the knowhow customer repository.
    /// </summary>
    public interface IKnowhowCustomerRepository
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
        /// Returns knowhow customer information
        /// </returns>
        KnowhowCustomerDTO GetDataByCompanyId(int companyId);

        /// <summary>
        /// Add the knowhow customer information.
        /// </summary>
        /// <param name="customerData">The customer data.</param>
        /// <returns>
        /// Returns the knowhow customer id of the saved data
        /// </returns>
        int Add(KnowhowCustomer customerData);

        /// <summary>
        /// Deletes the knowhow customer information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void DeleteByCompanyId(int companyId);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Gets the knowhow customer identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns knowhow customer id
        /// </returns>
        int GetIdByCompanyId(int companyId);

        /// <summary>
        /// Updates the knowhow customer information.
        /// </summary>
        /// <param name="customerData">The customer data.</param>
        /// <returns>
        /// Returns id of update record
        /// </returns>
        int Update(KnowhowCustomer customerData);

        /// <summary>
        /// Deletes the knowhow customer integration by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteKnowhowCustomerIntegrationByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteKnowhowCustomerIntegrationByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        #endregion
    }
}