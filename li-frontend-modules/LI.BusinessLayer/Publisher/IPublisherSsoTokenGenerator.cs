namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Publisher SsoService Invoker interface
    /// </summary>
    public interface IPublisherSsoTokenGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generate the SOAP token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return the soap token</returns>
        string GenerateSoapToken(SoapRequest request);

        /// <summary>
        /// Generates the token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return the aes token</returns>
        string GenerateAesToken(AesRequest request);

        /// <summary>
        /// Generates the JWT bju token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return jwt bju token</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        string GenerateJwtBjuToken(JwtRequest request);

        /// <summary>
        /// Generates the HTTP token.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return http token</returns>
        string GenerateHttpToken(HttpTokenRequest request);

        /// <summary>
        /// Generate Oauth token
        /// </summary>
        /// <param name="request"></param>
        /// <returns>Return oauth token</returns>
        string GenerateOAuthToken(OAuthTokenRequest request);

        #endregion
    }
}