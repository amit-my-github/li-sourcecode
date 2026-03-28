using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for self service email suffix repository.
    /// </summary>
    public interface ISelfServiceEmailSuffixRepository
    {
        #region Methods

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Gets the email suffixes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns self service emails suffix data.</returns>
        List<string> GetEmailSuffixes(int companyId);

        /// <summary>
        /// Gets the email suffixes detail.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns email suffixes detail.</returns>
        List<SelfServiceEmailSuffixDTO> GetEmailSuffixesDetail(int companyId);

        /// <summary>
        /// Adds the email suffix.
        /// </summary>
        /// <param name="selfServiceEmailSuffixes">The self service email suffixes.</param>
        void AddEmailSuffix(List<Entity.SelfServiceEmailSuffix> selfServiceEmailSuffixes);

        /// <summary>
        /// Deletes the email suffix by identifier.
        /// </summary>
        /// <param name="ids">The ids.</param>
        void DeleteEmailSuffixById(List<int> ids);

        /// <summary>
        /// Determines whether is exist email suffix exist the specified self service email suffixes.
        /// </summary>
        /// <param name="selfServiceEmailSuffixes">The self service email suffixes.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns true if email suffix exist else return false.</returns>
        bool IsExistEmailSuffixExist(List<string> selfServiceEmailSuffixes, int companyId);

        /// <summary>
        /// Domains the name exist.
        /// </summary>
        /// <param name="emailSuffix">The email suffix.</param>
        /// <returns>
        /// Returns Company DTO
        /// </returns>
        CompanyDTO DomainNameExist(string emailSuffix);

        #endregion
    }
}
