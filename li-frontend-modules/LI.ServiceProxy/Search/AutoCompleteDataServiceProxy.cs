using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Auto complete data  service proxy class
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    public class AutoCompleteDataServiceProxy : ServiceProxyBase, IAutoCompleteDataServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteDataServiceProxy" /> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public AutoCompleteDataServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Search/AutoCompleteData/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <returns>
        /// Returns law areas
        /// </returns>
        public ICollection<string> GetLawAreas()
        {
            return GetRequest<ICollection<string>>("GetLawAreas", null);
        }

        /// <summary>
        /// Gets the autocomplete authors.
        /// </summary>
        /// <param name="searchAuthor">The search author.</param>
        /// <returns>
        /// Returns the autocomplete authors.
        /// </returns>
        public ICollection<string> GetAuthors(string searchAuthor)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"searchAuthor", searchAuthor}
            };
            return GetRequest<ICollection<string>>("GetAuthors", queryParam);
        }

        /// <summary>
        /// Gets the laws.
        /// </summary>
        /// <param name="searchAuthor">The search author.</param>
        /// <returns>Return law suggestions</returns>
        public ICollection<string> GetLaws(string searchAuthor)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"searchText", searchAuthor}
            };
            return GetRequest<ICollection<string>>("GetLaws", queryParam);
        }

        /// <summary>
        /// Gets the document types.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns document type list
        /// </returns>
        public ICollection<string> GetDocumentTypes(int companyId, string query)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"query", query}
                };
            return GetRequest<ICollection<string>>("GetDocumentTypes", queryParam);
        }

        /// <summary>
        /// Gets the document subtypes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns document subtype list
        /// </returns>
        public ICollection<string> GetDocumentSubtypes(int companyId, string query)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"query", query}
                };
            return GetRequest<ICollection<string>>("GetDocumentSubtypes", queryParam);
        }

        #endregion
    }
}