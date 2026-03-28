using LI.Model.BusinessModel.User;

namespace LI.ServiceProxy.User
{
    /// <summary>
    /// Interface for the api secret key registration handler service proxy.
    /// </summary>
    public interface IApiSecretKeyRegistrationHandlerServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Generates the API key.
        /// </summary>
        /// <param name="apiKeyRequest">The API key request.</param>
        /// <returns>Generate api secret key and return api key response.</returns>
        ApiKeyResponse GenerateApiKey(ApiKeyRequest apiKeyRequest);

        #endregion
    }
}
