using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the customer email provider.
    /// </summary>
    public interface ICompanyEmailSuffixProvider : IBusinessBase
    {

        /// <summary>
        /// Gets the customer email suffixs.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns customer email suffixs.
        /// </returns>
        ICollection<CompanyEmailSuffix> GetCompanyEmailSuffixes(int companyId);

    }
}
