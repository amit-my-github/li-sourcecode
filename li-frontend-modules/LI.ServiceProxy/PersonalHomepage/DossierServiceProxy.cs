using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Dossier service proxy class
    /// </summary>
    public class DossierServiceProxy : ServiceProxyBase, IDossierServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DossierServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepage/Dossier/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the add to home page dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns homepage dossier response for lightbox
        /// </returns>
        public AddDossierToHomepageResponse GetAddToHomepageDossiers(int userId, int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<AddDossierToHomepageResponse>("GetAddToHomepageDossiers", queryParam);
        }

        /// <summary>
        /// Adds the dossier on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        public string AddDossierOnHomepage(AddDossierOnHomepageRequest requestData)
        {
            return MakeRequest<string, AddDossierOnHomepageRequest>("AddDossierOnHomepage", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Pinneds unpinned dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return the status of action.
        /// </returns>
        public string ChangePinnedDossierStatusOfPersonalHomepage(PinnedUnpinnedDossierFromHomepageRequest requestData)
        {
            return MakeRequest<string, PinnedUnpinnedDossierFromHomepageRequest>("ChangePinnedDossierStatusOfPersonalHomepage", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the new homepage dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns homepage pinned and unpinned dossier list.
        /// </returns>
        public HomepageDossierResponse GetHomepageDossiers(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<HomepageDossierResponse>("GetHomepageDossiers", queryParam);
        }

        #endregion
    }
}
