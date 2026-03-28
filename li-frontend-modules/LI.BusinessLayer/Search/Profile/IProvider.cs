using LI.Model.BusinessModel.SearchV2.Profile;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Profile
{
    /// <summary>
    /// Interface for the profile provider.
    /// </summary>
    public interface IProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the profile data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Profile data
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
