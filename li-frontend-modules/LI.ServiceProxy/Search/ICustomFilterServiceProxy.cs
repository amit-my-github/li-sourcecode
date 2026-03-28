using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Interface for the custom filter service proxy.
    /// </summary>
    public interface ICustomFilterServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Deletes the custom filter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string DeleteCustomFilter(DeleteCustomFilterRequest requestData);

        /// <summary>
        /// Gets the custom filter preview.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return custom filter preview model
        /// </returns>
        CustomFilterPreviewResponse GetCustomFilterPreview(CustomFilterPreviewRequest requestData);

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
        CustomFilterDetailResponse GetCustomFilter(int customFilterId, int companyId, int userId, int logOnUsedId);

        /// <summary>
        /// Saves the custom filter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns operation status
        /// </returns>
        string SaveCustomFilter(CustomFilterRequest requestData);

        /// <summary>
        /// Updates the custom filter profile data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns></returns>
        string UpdateCustomFilterProfileData(CustomFilterRequest requestData);

        /// <summary>
        /// Gets the custom filter list.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of customfilter
        /// </returns>
        Dictionary<int, string> GetCustomFilterList(int userId);

        /// <summary>
        /// Gets the shared custom filter details.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Shared custom filter response
        /// </returns>
        SharedCustomFilterResponse GetSharedCustomFilterDetails(int profileId, int companyId, int userId);

        /// <summary>
        /// Saves the shared custom filter request.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SaveSharedCustomFilterRequest(SharedCustomFilterRequest requestData);

        /// <summary>
        /// Gets the custom filter existing group.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of custom filter group
        /// </returns>
        List<CustomFilterGroupResponse> GetCustomFilterExistingGroup(int companyId);

        /// <summary>
        /// Gets the custom filter profile data.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Custom filter profile
        /// </returns>
        CustomFilterProfile GetCustomFilterProfileData(int customFilterId, int userId);

        /// <summary>
        /// Gets the owner information.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns owner information
        /// </returns>
        CustomFilterChangeOwnerResponse GetOwnerInformation(CustomFilterOwnerRequest request);

        /// <summary>
        /// Change owner.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string ChangeOwner(CustomFilterChangeOwnerRequest request);

        /// <summary>
        /// Gets the custom filter query fields.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns list of custom filter query fields
        /// </returns>
        ICollection<string> GetCustomFilterQueryFields(GetCustomFilterFieldsRequest request);

        /// <summary>
        /// Gets the custom filter sharing information.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns sharing information
        /// </returns>
        SharingInformation GetSharingInformation(int customFilterId, int userId);


        /// <summary>
        /// Gets the custom filter option.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return customFilter option response
        /// </returns>
        CustomFilterOptionResponse GetCustomFilterOption(CustomFilterOptionRequest request);

        /// <summary>
        /// Gets the custom filters.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns custom filter list.
        /// </returns>
        AwarenessListResponse GetCustomFilters(AwarenessListRequest requestData);

        /// <summary>
        /// Gets the custom filter navigation filters.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns custom filter navigation filters
        /// </returns>
        ICollection<CustomFilterSearchNavigation> GetCustomFilterNavigationFilters(int companyId, int userId);

        #endregion
    }
}