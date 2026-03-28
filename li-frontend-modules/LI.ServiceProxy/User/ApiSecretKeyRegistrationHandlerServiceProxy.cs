using LI.Model.BusinessModel.User;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// Api secret key registration handler service proxy class
    /// </summary>
    public class ApiSecretKeyRegistrationHandlerServiceProxy : ServiceProxyBase, IApiSecretKeyRegistrationHandlerServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiSecretKeyRegistrationHandlerServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public ApiSecretKeyRegistrationHandlerServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/User/ApiSecretKeyRegistrationHandler/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generates the API key.
        /// </summary>
        /// <param name="apiKeyRequest">The API key request.</param>
        /// <returns>
        /// Generate api secret key and return api key response.
        /// </returns>
        public ApiKeyResponse GenerateApiKey(ApiKeyRequest apiKeyRequest)
        {
            return MakeRequest<ApiKeyResponse, ApiKeyRequest>("GenerateApiKey", ServiceRequestType.Post, apiKeyRequest);
        }

        #endregion
    }
}
