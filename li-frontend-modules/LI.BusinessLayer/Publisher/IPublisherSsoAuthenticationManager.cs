using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Interface for the publisher sso authentication manager.
    /// </summary>
    public interface IPublisherSsoAuthenticationManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Authenticates the specified authenticate publisher sso request.
        /// </summary>
        /// <param name="authenticatePublisherSsoRequest">The authenticate publisher sso request.</param>
        /// <returns>
        /// Returns Authenticate publisher sso response
        /// </returns>
        AuthenticatePublisherSsoResponse Authenticate(AuthenticatePublisherSsoRequest authenticatePublisherSsoRequest);

        /// <summary>
        /// Expires the publisher sso saml cache.
        /// </summary>
        void ExpirePublisherSsoSamlCache();

        #endregion
    }
}
