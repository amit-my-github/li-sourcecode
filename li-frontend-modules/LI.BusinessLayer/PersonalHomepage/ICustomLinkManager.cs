using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Interface for custom link manager
    /// </summary>
    public interface ICustomLinkManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the custom link detail.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customLinkId">The custom link identifier.</param>
        /// <returns>Returns custom link detail with respect to given user identifier and custom link identifier</returns>
        CustomLinkResponse GetCustomLinkDetail(int userId, long customLinkId);

        /// <summary>
        /// Gets the custom links by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns all custom links saved by user with user identifier</returns>
        ICollection<CustomLinkResponse> GetCustomLinksByUserId(int userId);

        /// <summary>
        /// Deletes the specified custom link request.
        /// </summary>
        /// <param name="customLinkRequest">The custom link request.</param>
        /// <returns>Returns response after deleting the custom link</returns>
        string Delete(CustomLinkRequest customLinkRequest);

        /// <summary>
        /// Saves the specified custom link request.
        /// </summary>
        /// <param name="customLinkRequest">The custom link request.</param>
        /// <returns>Returns response after saving/update the custom link</returns>
        string Save(CustomLinkRequest customLinkRequest);

        #endregion
    }
}