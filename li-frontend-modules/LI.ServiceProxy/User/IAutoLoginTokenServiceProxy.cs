using LI.Core.Document;
using LI.Model.BusinessModel.User;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// Interface for the automatic login token service proxy.
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    public interface IAutoLoginTokenServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified user identifier is authorized.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return status</returns>
        string IsAuthorized(int userId);

        /// <summary>
        /// Verifies the specified user identifier for auto login and update first log on.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return auto login response.</returns>
        AutoLogOnResponse VerifyAndUpdateFirstLogOn(int userId);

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