using LI.Core.Document;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Auto log on token verification service proxy interface
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface IAutoLogOnTokenVerificationServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Verifies the specified automatic log on token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns auto log on token verification response.</returns>
        AutoLogOnResponse Verify(int userId); 

        #endregion
    }
}
