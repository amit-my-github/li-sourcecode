using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface of company language access repository class.
    /// </summary>
    public interface ICompanyLanguageAccessRepository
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
        /// Adds the specified company language accesses.
        /// </summary>
        /// <param name="companyLanguageAccesses">The company language accesses.</param>
        void Add(ICollection<CompanyLanguageAccess> companyLanguageAccesses);

        /// <summary>
        /// Gets the company language accesses.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns> Returns company language accesses</returns>
        ICollection<CompanyLanguageAccessDTO> GetCompanyLanguageAccesses(int companyId);

        /// <summary>
        /// Updates the specified company language accesses.
        /// </summary>
        /// <param name="companyLanguageAccesses">The company language accesses.</param>
        void Update(ICollection<CompanyLanguageAccess> companyLanguageAccesses);

        /// <summary>
        /// Deletes the specified company language accesses.
        /// </summary>
        /// <param name="companyLanguageAccesses">The company language accesses.</param>
        /// <param name="companyId">The company identifier.</param>
        void Delete(ICollection<CompanyLanguageAccess> companyLanguageAccesses, int companyId);

        /// <summary>
        /// Deletes the by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyIds(ICollection<int> companyIds);

        /// <summary>
        /// Gets the company default language.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company default language
        /// </returns>
        string GetCompanyDefaultLanguage(int companyId);

        #endregion
    }
}