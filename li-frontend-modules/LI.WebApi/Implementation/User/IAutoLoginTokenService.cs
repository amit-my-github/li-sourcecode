using LI.WebApi.Models.Version2.User;

namespace LI.WebApi.Implementation.User
{
    /// <summary>
    /// Interface for the automatic login token service.
    /// </summary>
    /// <seealso cref="IImplementationBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    public interface IAutoLoginTokenService : IImplementationBase
    {

        #region Methods

        /// <summary>
        /// Determines whether this instance is authorized.
        /// </summary>
        /// <returns>Return status of authorization</returns>
        string IsAuthorized();

        /// <summary>
        /// Generates the token.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <returns>
        /// Returns Automatic login token response
        /// </returns>
        AutoLoginTokenResponse GenerateToken(string emailAddress);

        #endregion

    }
}
