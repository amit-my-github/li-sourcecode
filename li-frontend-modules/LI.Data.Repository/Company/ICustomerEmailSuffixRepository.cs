using System.Collections.Generic;
using LI.Data.Entity;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for customer email suffix repository class.
    /// </summary>
    public interface ICustomerEmailSuffixRepository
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
        /// Gets the customer email.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns customer emailids 
        /// </returns>
        ICollection<CustomerEmailSuffix> GetCustomerEmailSuffixes(int companyId);

        /// <summary>
        /// Adds the specified customer email suffixes.
        /// </summary>
        /// <param name="customerEmailSuffixes">The customer email suffixes.</param>
        void Add(ICollection<CustomerEmailSuffix> customerEmailSuffixes);
 
        /// <summary>
        /// Emails the suffix count.
        /// </summary>
        /// <param name="emailSuffix">The email suffix.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns count of email suffix
        /// </returns>
        int EmailSuffixCount(string emailSuffix, int companyId);

        /// <summary>
        /// Gets the identifier.
        /// </summary>
        /// <returns>
        /// Returns maximum email suffix Id
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        int? GetMaximumId();

        #endregion
    }
}
