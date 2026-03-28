using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Custom link service proxy class
    /// </summary>
    public class CustomLinkServiceProxy : ServiceProxyBase, ICustomLinkServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public CustomLinkServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepage/CustomLink/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the custom link detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customLinkId">The custom link identifier.</param>
        /// <returns>Returns the custom link detail with respect to given user id and custom link id</returns>
        public CustomLinkResponse GetCustomLinkDetail(int userId, long customLinkId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"customLinkId", customLinkId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<CustomLinkResponse>("GetCustomLinkDetail", queryParam);
        }

        /// <summary>
        /// Gets the custom links by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns all the custom links saved by user</returns>
        public ICollection<CustomLinkResponse> GetCustomLinksByUserId(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<CustomLinkResponse>>("GetCustomLinksByUserId", queryParam);
        }

        /// <summary>
        /// Deletes the specified custom link request.
        /// </summary>
        /// <param name="customLinkRequest">The custom link request.</param>
        /// <returns>Returns status after deleting the custom link</returns>
        public string Delete(CustomLinkRequest customLinkRequest)
        {
            return MakeRequest<string, CustomLinkRequest>("Delete", ServiceRequestType.Post, customLinkRequest);
        }

        /// <summary>
        /// Saves the specified custom link request.
        /// </summary>
        /// <param name="customLinkRequest">The custom link request.</param>
        /// <returns>Returns status after saving/updating the custom link</returns>
        public string Save(CustomLinkRequest customLinkRequest)
        {
            return MakeRequest<string, CustomLinkRequest>("Save", ServiceRequestType.Post, customLinkRequest);
        }

        #endregion
    }
}
