using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Custom filter service proxy class
    /// </summary>
    public class CustomFilterServiceProxy : ServiceProxyBase, ICustomFilterServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ResultServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public CustomFilterServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Search/CustomFilter/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Deletes the custom filter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string DeleteCustomFilter(DeleteCustomFilterRequest requestData)
        {
            return MakeRequest<string, DeleteCustomFilterRequest>("DeleteCustomFilter", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the custom filter preview.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return custom filter preview model
        /// </returns>
        public CustomFilterPreviewResponse GetCustomFilterPreview(CustomFilterPreviewRequest requestData)
        {
            return MakeRequest<CustomFilterPreviewResponse, CustomFilterPreviewRequest>("GetCustomFilterPreview", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the custom filter.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="logOnUsedId">The log on used identifier.</param>
        /// <returns>
        /// Returns custom filter response
        /// </returns>
        public CustomFilterDetailResponse GetCustomFilter(int customFilterId, int companyId, int userId, int logOnUsedId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"customFilterId", customFilterId.ToString(CultureInfo.InvariantCulture)},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"logOnUsedId", logOnUsedId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<CustomFilterDetailResponse>("GetCustomFilter", queryParam);
        }

        /// <summary>
        /// Saves the custom filter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns operation status
        /// </returns>
        public string SaveCustomFilter(CustomFilterRequest requestData)
        {
            return MakeRequest<string, CustomFilterRequest>("SaveCustomFilter", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Updates the custom filter profile data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns></returns>
        public string UpdateCustomFilterProfileData(CustomFilterRequest requestData)
        {
            return MakeRequest<string, CustomFilterRequest>("UpdateCustomFilterProfileData", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the custom filter list.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of customfilter
        /// </returns>
        public Dictionary<int, string> GetCustomFilterList(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<Dictionary<int, string>>("GetCustomFilterList", queryParam);
        }

        /// <summary>
        /// Gets the shared custom filter details.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Shared custom filter response
        /// </returns>
        public SharedCustomFilterResponse GetSharedCustomFilterDetails(int profileId, int companyId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"profileId", profileId.ToString(CultureInfo.InvariantCulture)},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<SharedCustomFilterResponse>("GetSharedCustomFilterDetails", queryParam);
        }

        /// <summary>
        /// Saves the shared custom filter request.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string SaveSharedCustomFilterRequest(SharedCustomFilterRequest requestData)
        {
            return MakeRequest<string, SharedCustomFilterRequest>("SaveSharedCustomFilterRequest", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the custom filter existing group.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of custom filter group
        /// </returns>
        public List<CustomFilterGroupResponse> GetCustomFilterExistingGroup(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<List<CustomFilterGroupResponse>>("GetCustomFilterExistingGroup", queryParam);
        }

        /// <summary>
        /// Gets the custom filter profile data.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Custom filter profile
        /// </returns>
        public CustomFilterProfile GetCustomFilterProfileData(int customFilterId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"customFilterId", customFilterId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<CustomFilterProfile>("GetCustomFilterProfileData", queryParam);
        }

        /// <summary>
        /// Gets the owner information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns owner information
        /// </returns>
        public CustomFilterChangeOwnerResponse GetOwnerInformation(CustomFilterOwnerRequest request)
        {
            return MakeRequest<CustomFilterChangeOwnerResponse, CustomFilterOwnerRequest>("GetOwnerInformation", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Change owner.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string ChangeOwner(CustomFilterChangeOwnerRequest request)
        {
            return MakeRequest<string, CustomFilterChangeOwnerRequest>("ChangeOwner", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the custom filter query fields.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns list of custom filter query fields
        /// </returns>
        public ICollection<string> GetCustomFilterQueryFields(GetCustomFilterFieldsRequest request)
        {
            return MakeRequest<ICollection<string>, GetCustomFilterFieldsRequest>("GetCustomFilterQueryFields", ServiceRequestType.Post, request);
        }
        /// <summary>
        /// Gets the customer filter sharing information.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns sharing information
        /// </returns>
        public SharingInformation GetSharingInformation(int customFilterId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"customFilterId", customFilterId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<SharingInformation>("GetSharingInformation", queryParam);
        }
        
        /// <summary>
        /// Gets the custom filter option.
        /// </summary>
        /// <param name="request">The custom filter option request.</param>
        /// <returns>
        /// Returns custom filter option response 
        /// </returns>
        public CustomFilterOptionResponse GetCustomFilterOption(CustomFilterOptionRequest request)
        {
            return MakeRequest<CustomFilterOptionResponse, CustomFilterOptionRequest>("GetCustomFilterOption", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the custom filters.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns custom filter list.
        /// </returns>
        public AwarenessListResponse GetCustomFilters(AwarenessListRequest requestData)
        {
            return MakeRequest<AwarenessListResponse, AwarenessListRequest>("GetCustomFilters", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the custom filter navigation filters.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns custom filter navigation filters
        /// </returns>
        public ICollection<CustomFilterSearchNavigation> GetCustomFilterNavigationFilters(int companyId, int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<CustomFilterSearchNavigation>>("GetCustomFilterNavigationFilters", queryParam);
        }

        #endregion
    }
}