using LI.Model.BusinessModel.PersonalHomepage;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Interface for the custom filters widget manager.
    /// </summary>
    public interface ICustomFilterWidgetManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the custom filters to add on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns response of customfilters to add on homepage.
        /// </returns>
        AddCustomFilterToHomepageResponse GetCustomFiltersToAddOnHomepage(int userId, int companyId);

        /// <summary>
        /// Determines whether is added custom filter on homepage the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>returns response of Is added custom filters on home page response</returns>
        AddCustomFilterOnHomepageResponse CheckCustomFiltersAddOnHomepage(AddCustomFilterOnHomepageRequest request);

        /// <summary>
        /// Adds the custom filter on homepage.
        /// </summary>
        /// <param name="addCustomFilterOnHomepageRequest">The add custom filter on homepage request.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        string AddCustomFilterOnHomepage(AddCustomFilterOnHomepageRequest addCustomFilterOnHomepageRequest);

        /// <summary>
        /// Gets the custom filters for homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Homepage custom filter response
        /// </returns>
        HomepageCustomFilterResponse GetCustomFiltersForHomepage(int userId, int companyId);

        /// <summary>
        /// Changes the pinned custom filter status of personal homepage.
        /// </summary>
        /// <param name="pinnedUnpinnedAwarenessFromHomepageRequest">The pinned unpinned awareness from homepage request.</param>
        /// <returns>
        /// Return the status of action.
        /// </returns>
        string ChangePinnedCustomFilterStatusOfPersonalHomepage(PinnedUnpinnedAwarenessFromHomepageRequest pinnedUnpinnedAwarenessFromHomepageRequest);

        /// <summary>
        /// Adds the unpinned custom filter on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        void AddUnpinnedCustomFilterOnHomepage(int userId, int customFilterId);

        /// <summary>
        /// Removes the custom filter from homepage.
        /// </summary>
        /// <param name="removeCustomFilterFromHomepageRequest">The remove custom filter from homepage request.</param>
        /// <returns>Returns status for removing custom filter from homepage.</returns>
        string RemoveCustomFilterFromHomepage(RemoveCustomFilterFromHomepageRequest removeCustomFilterFromHomepageRequest);

        #endregion
    }
}