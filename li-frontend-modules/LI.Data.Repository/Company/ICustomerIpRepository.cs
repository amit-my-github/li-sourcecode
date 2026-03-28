using System.Collections.Generic;
using LI.Data.Entity;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for customer IP repository class.
    /// </summary>
    public interface ICustomerIpRepository
    {
        #region Methods

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void DeleteByCompanyId(int companyId);

        /// <summary>
        /// Gets the customer ip.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Customer ip
        /// </returns>
        ICollection<CustomerIP> GetCustomerIp(int companyId);

        /// <summary>
        /// Adds the specified customer ips.
        /// </summary>
        /// <param name="customerIps">The customer ips.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ips")]
        void Add(ICollection<CustomerIP> customerIps);
        
        /// <summary>
        /// Customers the ip count.
        /// </summary>
        /// <param name="ipAddress">The ip address.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns count of existing ip address
        /// </returns>
        int CustomerIpCount(string ipAddress, int companyId);

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <returns>
        /// Returns maximum ipaddress Id 
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        int? GetMaximumId();

        #endregion
    }
}
