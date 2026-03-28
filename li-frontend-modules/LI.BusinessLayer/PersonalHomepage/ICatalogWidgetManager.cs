using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Interface for the catalog widget manager.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ICatalogWidgetManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        ///  Checks the catalog added on homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Add catalog on homepage response
        /// </returns>
        AddCatalogOnHomepageResponse CheckCatalogAddOnHomepage(HomepageCatalogRequest request);

        /// <summary>
        /// Saves the catalog on homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the status.
        /// </returns>
        string SaveCatalogOnHomepage(HomepageCatalogRequest request);

        /// <summary>
        /// Gets the homepage catalogs.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns collection of catalogs.
        /// </returns>
        ICollection<HomepageCatalogResponse> GetHomepageCatalogs(HomepageCatalogRequest request);

        /// <summary>
        /// Changes the pinned catalog status of personal homepage.
        /// </summary>
        /// <param name="homepageRequest">The homepage request.</param>
        /// <returns>
        /// Returns the status of catalog.
        /// </returns>
        string ChangePinnedCatalogStatusOfPersonalHomepage(PinnedUnpinnedCatalogFromHomepageRequest homepageRequest);

        /// <summary>
        /// Removes the selected catalog from homepage.
        /// </summary>
        /// <param name="removeCatalogFromHomepageRequest">The remove catalog from homepage request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string RemoveSelectedCatalogFromHomepage(RemoveCatalogFromHomepageRequest removeCatalogFromHomepageRequest);

        #endregion

    }
}
