using LI.Model.BusinessModel.SearchV2.Profile;
using System.Collections.Generic;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Search profile service proxy class
    /// </summary>
    public class ProfileServiceProxy : ServiceProxyBase, IProfileServiceProxy
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the SearchProfileServiceProxy class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public ProfileServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Search/SearchProfile/";
            SubSiteCode = siteCode;
        }

        #endregion

        /// <summary>
        /// Gets the profile data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns profile response
        /// </returns>
        public ProfileData GetProfileData(ProfileRequest request)
        {
            return MakeRequest<ProfileData, ProfileRequest>("Execute", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the auto filters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns auto filters
        /// </returns>
        public ICollection<string> GetAutoFilters(ProfileRequest request)
        {
            return MakeRequest<ICollection<string>, ProfileRequest>("GetAutoFilters", ServiceRequestType.Post, request);
        }
    }
}
