using LI.Model.BusinessModel.SearchV2.Profile;
using System.Collections.Generic;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Search profile service proxy class.
    /// </summary>
    public interface IProfileServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the profile data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns profile response
        /// </returns>
        ProfileData GetProfileData(ProfileRequest request);

        /// <summary>
        /// Gets the auto filters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns auto filters</returns>
        ICollection<string> GetAutoFilters(ProfileRequest request);

        #endregion
    }
}
