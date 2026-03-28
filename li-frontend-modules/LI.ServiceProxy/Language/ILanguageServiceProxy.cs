using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Language;
using System.Collections.Generic;

namespace LI.ServiceProxy.Language
{
    /// <summary>
    ///  Language service proxy
    /// </summary>
    public interface ILanguageServiceProxy : IServiceProxyBase
    {
        #region Properties

        /// <summary>
        /// Gets the language.
        /// </summary>
        /// <returns>
        /// Return the Language List
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<LanguageDetail> GetLanguages();

        /// <summary>
        /// Gets the language list.
        /// </summary>
        /// <returns>
        /// Return the Language List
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
        /// <returns>Return the Language List by company</returns>
        ICollection<LanguageDetail> GetLanguagesByCompany(int companyId);

        #endregion
    }
}
