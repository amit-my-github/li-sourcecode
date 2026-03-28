using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Suggestion service proxy class
    /// </summary>
    public class RecentlyOpenedDocumentsProviderServiceProxy : ServiceProxyBase, IRecentlyOpenedDocumentsProviderServiceProxy
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="RecentlyOpenedDocumentsProviderServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public RecentlyOpenedDocumentsProviderServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepage/RecentlyOpenedDocumentsProvider/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the recently opened documents.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns recently opened documents 
        /// </returns>
        public HomepageRecentlyOpenedDocumentsResponse GetRecentlyOpenedDocuments(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                };
            return GetRequest<HomepageRecentlyOpenedDocumentsResponse>("GetRecentlyOpenedDocuments", queryParam);
        }

        #endregion
    }
}