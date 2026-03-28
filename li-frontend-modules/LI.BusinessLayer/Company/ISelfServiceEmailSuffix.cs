using System.Collections.Generic;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for self service suffix.
    /// </summary>
    public interface ISelfServiceEmailSuffix : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the self service email suffix.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="emailSuffix">The email suffix.</param>
        /// <param name="isNewCompany">if set to <c>true</c> is new company.</param>
        void SaveSelfServiceEmailSuffix(int companyId, List<string> emailSuffix, bool isNewCompany);

        /// <summary>
        /// Deletes the self service email suffix.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void DeleteSelfServiceEmailSuffix(ICollection<int> companyId);

        /// <summary>
        /// Gets the email suffixes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns email suffixes</returns>
        List<string> GetEmailSuffixes(int companyId);

        /// <summary>
        /// Determines whether is exist email suffix exist the specified self service email suffixes.
        /// </summary>
        /// <param name="selfServiceEmailSuffixes">The self service email suffixes.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns true if emial suffix exist else return false.</returns>
        bool IsExistEmailSuffixExist(List<string> selfServiceEmailSuffixes, int companyId);

        #endregion
    }
}
