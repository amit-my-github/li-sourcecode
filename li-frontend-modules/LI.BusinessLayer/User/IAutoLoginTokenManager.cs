using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the automatic login token manager.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    public interface IAutoLoginTokenManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic login token response
        /// </returns>
        AutoLoginTokenResponse GenerateToken(AutoLoginTokenRequest request);

        #endregion
    }
}