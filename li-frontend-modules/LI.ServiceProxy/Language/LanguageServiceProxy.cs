using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Language;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Language
{
    /// <summary>
    /// language service proxy 
    /// </summary>
    public class LanguageServiceProxy : ServiceProxyBase, ILanguageServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LanguageServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public LanguageServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/General/Language";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods
        /// <summary>
        /// Gets the languages.
        /// </summary>
        /// <returns>
        /// Return the Languages
        /// </returns>
        public ICollection<LanguageDetail> GetLanguages()
        {
            return GetRequest<ICollection<LanguageDetail>>("GetLanguages", null);
        }

        /// <summary>
        /// Gets the language list.
        /// </summary>
        /// <returns>
        /// Return the Language List
        /// </returns>
        public ICollection<LanguageDetail> GetLanguageList()
        {
            return GetRequest<ICollection<LanguageDetail>>("GetLanguageList", null);
        }

        /// <summary>
        /// Gets all languages.
        /// </summary>
        /// <returns>
        /// Returns the language list
        /// </returns>
        public ICollection<CompanyLanguageAccess> GetAllLanguages()
        {
            return GetRequest<ICollection<CompanyLanguageAccess>>("GetAllLanguages", null);
        }

        /// <summary>
        /// Gets the languages by company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return the Language List by company
        /// </returns>
        public ICollection<LanguageDetail> GetLanguagesByCompany(int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<LanguageDetail>>("GetLanguagesByCompany", queryParam);
        }

        #endregion

    }
}
