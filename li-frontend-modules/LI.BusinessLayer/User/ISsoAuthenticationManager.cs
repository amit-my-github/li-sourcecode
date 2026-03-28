using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the sso authentication manager.
    /// </summary>
    public interface ISsoAuthenticationManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Authenticates the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns authentication response</returns>
        SsoAuthenticationResponse Authenticate(SsoAuthenticationRequest request);

        #endregion
    }
}
