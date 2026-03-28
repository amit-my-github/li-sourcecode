using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the company setting list provider.
    /// </summary>
    public interface ICustomFilterProvider : IBusinessBase
    {
        #region Method
        
        /// <summary>
        /// Gets the custom filter sharing information.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return sharing information
        /// </returns>
        SharingInformation GetSharingInformation(int customFilterId, int userId);

        /// <summary>
        /// Gets the custom filter preview.
        /// </summary>
        /// <param name="customFilterRequest">The custom filter request.</param>
        /// <returns>
        /// Returns Custom filter preview response
        /// </returns>
        CustomFilterPreviewResponse GetCustomFilterPreview(CustomFilterPreviewRequest customFilterRequest);

        /// <summary>
        /// Gets the custom filters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return custom filter list.
        /// </returns>
        AwarenessListResponse GetCustomFilters(AwarenessListRequest request);

        /// <summary>
        /// Gets the custom filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return custom filters</returns>
        IDictionary<int, string> GetCustomFilters(int userId);

        /// <summary>
        /// Gets the custom filter existing group.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return Get custom filter existing group data </returns>
        ICollection<CustomFilterGroupResponse> GetCustomFilterExistingGroup(int companyId);

        /// <summary>
        /// Gets the custom filter for edit.
        /// </summary>
        /// <param name="request">The request identifier.</param>
        /// <returns>Return custom filter response</returns>
        CustomFilterDetailResponse GetCustomFilter(CustomFilterDetailRequest request);

        /// <summary>
        /// Gets the navigation filters.
        /// </summary>
        /// <param name="profileData">The profile data.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns navigation filters</returns>
        ICollection<string> GetNavigationFilters(string profileData, int userId);

        #endregion
    }
}
