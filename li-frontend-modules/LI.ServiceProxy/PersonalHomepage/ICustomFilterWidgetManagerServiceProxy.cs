using LI.Model.BusinessModel.PersonalHomepage;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Interface for the custom filter widget manager service proxy.
    /// </summary>
    public interface ICustomFilterWidgetManagerServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the add to homepage custom filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return add custom filter to homepage response. 
        /// </returns>
        AddCustomFilterToHomepageResponse GetAddToHomepageCustomFilters(int userId, int companyId);

        /// <summary>
        /// Adds the custom filter on homepage.
        /// </summary>
        /// <param name="addCustomFilterOnHomepageRequest">The add custom filter on homepage request.</param>
        /// <returns>
        ///Returns status of operation.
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
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns the action status.</returns>
        string ChangePinnedCustomFilterStatusOfPersonalHomepage(PinnedUnpinnedAwarenessFromHomepageRequest requestData);

        /// <summary>
        /// Determines whether is added custome filter on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>return response of is added custom filter on homepage</returns>
        AddCustomFilterOnHomepageResponse CheckCustomFiltersAddOnHomepage(AddCustomFilterOnHomepageRequest requestData);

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
        /// <returns>Returns status for removing the custom filter.</returns>
        string RemoveCustomFilterFromHomepage(RemoveCustomFilterFromHomepageRequest removeCustomFilterFromHomepageRequest);

        #endregion
    }
}
