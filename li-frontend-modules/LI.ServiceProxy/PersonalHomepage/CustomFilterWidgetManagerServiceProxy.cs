using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Custom filter widget manager service proxy class
    /// </summary>
    public class CustomFilterWidgetManagerServiceProxy : ServiceProxyBase, ICustomFilterWidgetManagerServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterWidgetManagerServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public CustomFilterWidgetManagerServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepage/CustomFilterWidgetManager/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the add to homepage custom filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return add custom filter to homepage response class
        /// </returns>
        public AddCustomFilterToHomepageResponse GetAddToHomepageCustomFilters(int userId, int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<AddCustomFilterToHomepageResponse>("GetAddToHomepageCustomFilters", queryParam);
        }

        /// <summary>
        /// Adds the custom filter on homepage.
        /// </summary>
        /// <param name="addCustomFilterOnHomepageRequest">The add custom filter on homepage request.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        public string AddCustomFilterOnHomepage(AddCustomFilterOnHomepageRequest addCustomFilterOnHomepageRequest)
        {
            return MakeRequest<string, AddCustomFilterOnHomepageRequest>("AddCustomFilterOnHomepage", ServiceRequestType.Post, addCustomFilterOnHomepageRequest);
        }

        /// <summary>
        /// Gets the custom filters for homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Homepage custom filter response
        /// </returns>
        public HomepageCustomFilterResponse GetCustomFiltersForHomepage(int userId, int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<HomepageCustomFilterResponse>("GetCustomFiltersForHomepage", queryParam);
        }

        /// <summary>
        /// Changes the pinned custom filter status of personal homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns the action status.
        /// </returns>
        public string ChangePinnedCustomFilterStatusOfPersonalHomepage(PinnedUnpinnedAwarenessFromHomepageRequest requestData)
        {
            return MakeRequest<string, PinnedUnpinnedAwarenessFromHomepageRequest>("ChangePinnedCustomFilterStatusOfPersonalHomepage", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Determines whether is added source on homepage the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>return response of is added custom filter on homepage</returns>
        public AddCustomFilterOnHomepageResponse CheckCustomFiltersAddOnHomepage(AddCustomFilterOnHomepageRequest requestData)
        {
            return MakeRequest<AddCustomFilterOnHomepageResponse, AddCustomFilterOnHomepageRequest>("CheckCustomFiltersAddOnHomepage", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Adds the unpinned custom filter on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        public void AddUnpinnedCustomFilterOnHomepage(int userId, int customFilterId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"customFilterId", customFilterId.ToString(CultureInfo.InvariantCulture)}
            };
            GetRequest<object>("AddUnpinnedCustomFilterOnHomepage", queryParam);
        }

        /// <summary>
        /// Removes the custom filter from homepage.
        /// </summary>
        /// <param name="removeCustomFilterFromHomepageRequest">The remove custom filter from homepage request.</param>
        /// <returns>Returns status for removing the custom filter.</returns>
        public string RemoveCustomFilterFromHomepage(RemoveCustomFilterFromHomepageRequest removeCustomFilterFromHomepageRequest)
        {
            return MakeRequest<string, RemoveCustomFilterFromHomepageRequest>("RemoveCustomFilterFromHomepage", ServiceRequestType.Post, removeCustomFilterFromHomepageRequest);
        }

        #endregion
    }
}
