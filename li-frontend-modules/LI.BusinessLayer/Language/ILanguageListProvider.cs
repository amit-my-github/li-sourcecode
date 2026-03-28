using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Language;
using System.Collections.Generic;

namespace LI.BusinessLayer.Language
{
    /// <summary>
    /// Language List Provider Interface
    /// </summary>
    public interface ILanguageListProvider : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Gets the languages.
        /// </summary>
        /// <returns>
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<LanguageDetail> GetLanguages();

        /// <summary>
        /// Gets the language list.
        /// </summary>
        /// <returns>
        /// Returns language list.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<LanguageDetail> GetLanguageList();

        /// <summary>
        /// Gets all languages.
        /// </summary>
        /// <returns>Returns the language list</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CompanyLanguageAccess> GetAllLanguages();

        /// <summary>
        /// Gets the languages by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns the languages</returns>
        ICollection<LanguageDetail> GetLanguagesByCompany(int companyId);

        #endregion
    }
}
