using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the customer sso setup repository.
    /// </summary>
    public interface ICustomerSsoSetupRepository
    {
        #region Methods

        /// <summary>
        /// Gets the customer sso setups.
        /// </summary>
        /// <returns>
        /// Returns key value pair of id and customer sso setup name
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        IDictionary<long, string> GetCustomerSsoSetups();

        #endregion
    }
}