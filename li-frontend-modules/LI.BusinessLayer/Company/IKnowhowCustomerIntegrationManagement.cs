using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the knowhow customer integration management.
    /// </summary>
    public interface IKnowhowCustomerIntegrationManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the knowhow customer integration list.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of knowhow customer integration details
        /// </returns>
        ICollection<KnowhowCustomerIntegrationData> GetDataByCompanyId(int companyId);

        /// <summary>
        /// Saves the knowhow customer integration.
        /// </summary>
        /// <param name="knowhowCustomerIntegrationData">The knowhow customer integration data.</param>
        /// <param name="knowhowCustomerId">The knowhow customer identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string Save(ICollection<KnowhowCustomerIntegrationData> knowhowCustomerIntegrationData, int knowhowCustomerId);

        /// <summary>
        /// Gets the deactivated knowhow customers.
        /// </summary>
        /// <returns>
        /// Returns Deactivated knowhow customers response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        DeactivatedKnowhowCustomersResponse GetDeactivatedKnowhowCustomers();

        #endregion
    }
}