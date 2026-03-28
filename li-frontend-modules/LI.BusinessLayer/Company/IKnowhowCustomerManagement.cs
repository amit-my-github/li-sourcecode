using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the knowhow customer management.
    /// </summary>
    public interface IKnowhowCustomerManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Deletes the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void Delete(int companyId);

        /// <summary>
        /// Gets the knowhow customer by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Knowhow customer data
        /// </returns>
        KnowhowCustomerData GetKnowhowCustomerByCompanyId(int companyId);

        /// <summary>
        /// Saves the specified customer data.
        /// </summary>
        /// <param name="customerData">The customer data.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        int Save(KnowhowCustomerData customerData, int companyId);

        /// <summary>
        /// Check whether company exists or not.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if company exists otherwise false
        /// </returns>
        bool IsCompanyExist(int companyId);

        #endregion
    }
}