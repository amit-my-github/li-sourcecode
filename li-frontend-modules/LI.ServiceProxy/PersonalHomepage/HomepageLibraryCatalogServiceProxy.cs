using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Homepage library catalog service proxy class
    /// </summary>
    public class HomepageLibraryCatalogServiceProxy : ServiceProxyBase, IHomepageLibraryCatalogServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageSourceServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public HomepageLibraryCatalogServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepage/HomepageLibraryCatalog/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Checks the catalog added on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Add catalog on homepage response
        /// </returns>
        public AddCatalogOnHomepageResponse CheckCatalogAddOnHomepage(HomepageCatalogRequest requestData)
        {
            return MakeRequest<AddCatalogOnHomepageResponse, HomepageCatalogRequest>("CheckCatalogAddOnHomepage", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Saves the catalog on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string SaveCatalogOnHomepage(HomepageCatalogRequest requestData)
        {
            return MakeRequest<string, HomepageCatalogRequest>("SaveCatalogOnHomepage", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the catalogs for homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns collection of catalogs.
        /// </returns>
        public ICollection<HomepageCatalogResponse> GetCatalogsForHomepage(HomepageCatalogRequest request)
        {
            return MakeRequest<ICollection<HomepageCatalogResponse>, HomepageCatalogRequest>("GetCatalogsForHomepage", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Changes the pinned catalog status of personal homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns the status of the catalog.
        /// </returns>
        public string ChangePinnedCatalogStatusOfPersonalHomepage(PinnedUnpinnedCatalogFromHomepageRequest requestData)
        {
            return MakeRequest<string, PinnedUnpinnedCatalogFromHomepageRequest>("ChangePinnedCatalogStatusOfPersonalHomepage", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Removes the selected catalog from homepage.
        /// </summary>
        /// <param name="removeCatalogFromHomepageRequest">The remove catalog from homepage request.</param>
        /// <returns>
        /// Returns the status.
        /// </returns>
        public string RemoveSelectedCatalogFromHomepage(RemoveCatalogFromHomepageRequest removeCatalogFromHomepageRequest)
        {
            return MakeRequest<string, RemoveCatalogFromHomepageRequest>("RemoveSelectedCatalogFromHomepage", ServiceRequestType.Post, removeCatalogFromHomepageRequest);
        }

        #endregion
    }
}
