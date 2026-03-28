using System;
using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the API user authentication.
    /// </summary>
    public interface IApiUserAuthentication : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified client is valid.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="now">The current date.</param>
        /// <returns>
        /// Returns true if valid; otherwise false.
        /// </returns>
        bool IsValid(ApiUserAuthenticationRequest request, DateTime now);

        /// <summary>
        /// Gets the API user detail.
        /// </summary>
        /// <param name="clientId">The client identifier.</param>
        /// <returns>
        /// Returns API user
        /// </returns>
        ApiUser GetApiUserDetail(string clientId);

        #endregion
    }
}
