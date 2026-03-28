using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Customer SSO configuration repository interface.
    /// </summary>
    public interface ICustomerSsoConfigurationRepository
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
        /// Gets the customer sso configuration data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return customer SSO configuration data.
        /// </returns>
        /// <value>
        /// The customer sso configuration data.
        /// </value>
        CustomerSSOConfigurationDTO GetCustomerSsoConfigurations(int companyId);

        /// <summary>
        /// Edits the specified customer sso configuration.
        /// </summary>
        /// <param name="customerSsoConfiguration">The customer sso configuration.</param>
        void Edit(CustomerSSOConfiguration customerSsoConfiguration);

        /// <summary>
        /// Adds the specified customer sso configuration.
        /// </summary>
        /// <param name="customerSsoConfiguration">The customer sso configuration.</param>
        void Add(CustomerSSOConfiguration customerSsoConfiguration);

        /// <summary>
        /// Deletes the sso setup.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteCustomerSsoSetupByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        #endregion

    }
}
