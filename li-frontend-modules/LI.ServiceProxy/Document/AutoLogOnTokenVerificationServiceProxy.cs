using LI.Core.Document;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Auto log on token verification service proxy.
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    public class AutoLogOnTokenVerificationServiceProxy : ServiceProxyBase, IAutoLogOnTokenVerificationServiceProxy
    {
        #region Constructors & Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="AutoLogOnTokenVerificationServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public AutoLogOnTokenVerificationServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/AutoLogOnTokenVerification/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Verifies the specified automatic log on token.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns auto log on token verification response.
        /// </returns>
        public AutoLogOnResponse Verify(int userId)
        {
            return MakeRequest<AutoLogOnResponse, int>("Verify", ServiceRequestType.Post, userId);
        } 
        
        #endregion
    }
}
