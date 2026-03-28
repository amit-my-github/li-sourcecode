using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Interface for custom link service proxy
    /// </summary>
    public interface ICustomLinkServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the custom link detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customLinkId">The custom link identifier.</param>
        /// <returns>Returns the custom link detail with respect to given user id and custom link id</returns>
        CustomLinkResponse GetCustomLinkDetail(int userId, long customLinkId);

        /// <summary>
        /// Gets the custom links by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns all the custom links saved by user</returns>
        ICollection<CustomLinkResponse> GetCustomLinksByUserId(int userId);

        /// <summary>
        /// Deletes the specified custom link request.
        /// </summary>
        /// <param name="customLinkRequest">The custom link request.</param>
        /// <returns>Returns status after deleting the custom link</returns>
        string Delete(CustomLinkRequest customLinkRequest);

        /// <summary>
        /// Saves the specified custom link request.
        /// </summary>
        /// <param name="customLinkRequest">The custom link request.</param>
        /// <returns>Returns status after saving/updating the custom link</returns>
        string Save(CustomLinkRequest customLinkRequest);

        #endregion
    }
}
