using LI.Core.Document;
using LI.Model.BusinessModel.User;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// Automatic login token service proxy class
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="IAutoLoginTokenServiceProxy" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    public class AutoLoginTokenServiceProxy : ServiceProxyBase, IAutoLoginTokenServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoLoginTokenServiceProxy"/> class.
        /// </summary>
        public AutoLoginTokenServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/User/AutoLoginToken";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the specified user identifier is authorized.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return status
        /// </returns>
        public string IsAuthorized(int userId)
        {
            return MakeRequest<string, int>("IsAuthorized", ServiceRequestType.Post, userId);
        }

        /// <summary>
        /// Verifies the specified user identifier for auto login and update first log on.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return auto login response.
        /// </returns>
        public AutoLogOnResponse VerifyAndUpdateFirstLogOn(int userId)
        {
            return MakeRequest<AutoLogOnResponse, int>("VerifyAndUpdateFirstLogOn", ServiceRequestType.Post, userId);
        }

        /// <summary>
        /// Generates the token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Automatic login token response
        /// </returns>
        public AutoLoginTokenResponse GenerateToken(AutoLoginTokenRequest request)
        {
            return MakeRequest<AutoLoginTokenResponse, AutoLoginTokenRequest>("GenerateToken", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
