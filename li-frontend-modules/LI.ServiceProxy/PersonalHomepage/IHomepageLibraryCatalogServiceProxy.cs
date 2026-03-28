using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Interface for the homepage library catalog service proxy.
    /// </summary>
    public interface IHomepageLibraryCatalogServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Checks the catalog add on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Add catalog on homepage response
        /// </returns>
        AddCatalogOnHomepageResponse CheckCatalogAddOnHomepage(HomepageCatalogRequest requestData);

        /// <summary>
        /// Saves the catalog on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns the status
        /// </returns>
        string SaveCatalogOnHomepage(HomepageCatalogRequest requestData);

        /// <summary>
        /// Gets the catalogs for homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns collection of catalogs.
        /// </returns>
        ICollection<HomepageCatalogResponse> GetCatalogsForHomepage(HomepageCatalogRequest request);

        /// <summary>
        /// Changes the pinned catalog status of personal homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns the status of the catalog.
        /// </returns>
        string ChangePinnedCatalogStatusOfPersonalHomepage(PinnedUnpinnedCatalogFromHomepageRequest requestData);

        /// <summary>
        /// Removes the selected catalog from homepage.
        /// </summary>
        /// <param name="removeCatalogFromHomepageRequest">The remove catalog from homepage request.</param>
        /// <returns>
        /// Returns the status.
        /// </returns>
        string RemoveSelectedCatalogFromHomepage(RemoveCatalogFromHomepageRequest removeCatalogFromHomepageRequest);

        #endregion
    }
}
