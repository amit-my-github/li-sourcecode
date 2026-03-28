using LI.Model.BusinessModel.User;
using System.Security.Claims;
using System.Threading.Tasks;

namespace LI.WebApi.Core.Security
{
    /// <summary>
    /// Interface for the client authentication.
    /// </summary>
    public interface IClientAuthentication
    {
        #region Methods

        /// <summary>
        /// Authenticates the specified client identifier.
        /// </summary>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="clientSecret">The client secret.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Return true if valid client; otherwise false
        /// </returns>
        Task<bool> Authenticate(string clientId, string clientSecret, string subSiteCode, string uiCultureCode);

        /// <summary>
        /// Gets the API user detail.
        /// </summary>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns API user
        /// </returns>
        Task<ApiUser> GetApiUserDetail(string clientId, string subSiteCode, string uiCultureCode);

        /// <summary>
        /// Gets the identity.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <param name="authenticationType">Type of the authentication.</param>
        /// <returns>
        /// Returns Claims identity
        /// </returns>
        ClaimsIdentity GetIdentity(ApiUser user, string authenticationType);

        /// <summary>
        /// Logs the specified event identifier.
        /// </summary>
        /// <param name="eventId">The event identifier.</param>
        /// <param name="clientId">The client identifier.</param>
        /// <param name="message">The message.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        void Log(int eventId, string clientId, string message, string uiCultureCode);

        /// <summary>
        /// Validate the user email verification while access web api token
        /// </summary>
        /// <param name="emailAddress">The email addresss.</param>
        /// <param name="userId">The userid.</param>
        /// <returns>
        /// Returns true if email is valid otherwise false
        /// </returns>
        bool ValidateUserEmail(int userId, string emailAddress);

        #endregion
    }
}
