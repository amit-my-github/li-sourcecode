using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the customer ip provider.
    /// </summary>
    public interface ICompanyIpProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the customer ips.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns customer ips
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Ips")]
        ICollection<CompanyIp> GetCompanyIps(int companyId);
    }
}
