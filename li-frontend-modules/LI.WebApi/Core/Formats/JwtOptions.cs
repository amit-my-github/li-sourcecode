using Microsoft.Owin.Security.Jwt;
using System;

namespace LI.WebApi.Core.Formats
{
    /// <summary>
    /// JWT options class
    /// </summary>
    public class JwtOptions : JwtBearerAuthenticationOptions
    {
        /// <summary>
        /// The issuer
        /// </summary>
        public const string Issuer = "LOCAL_AUTHORITY";

        /// <summary>
        /// The audience
        /// </summary>
        public const string Audience = "all";

        /// <summary>
        /// The base64 encryption key
        /// </summary>
        public const string Base64EncryptionKey = "a3JIRUgkNTNVUnNud0BsbWE4ZDRQJDhsTXFl";

        /// <summary>
        /// Initializes a new instance of the <see cref="JwtOptions"/> class.
        /// </summary>
        public JwtOptions()
        {
            var key = Convert.FromBase64String(Base64EncryptionKey);
            AllowedAudiences = new[] { Audience };
            IssuerSecurityKeyProviders = new[] { new SymmetricKeyIssuerSecurityKeyProvider(Issuer, key) };
        }
    }
}