using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using System;
using System.IdentityModel.Tokens.Jwt;
using SigningCredentials = Microsoft.IdentityModel.Tokens.SigningCredentials;

namespace LI.WebApi.Core.Formats
{
    /// <summary>
    /// JWT access token format class
    /// </summary>
    public class JwtAccessTokenFormat : ISecureDataFormat<AuthenticationTicket>
    {
        private readonly OAuthAuthorizationServerOptions _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="JwtAccessTokenFormat"/> class.
        /// </summary>
        /// <param name="options">The options.</param>
        public JwtAccessTokenFormat(OAuthAuthorizationServerOptions options)
        {
            _options = options;
        }

        /// <summary>
        /// Gets the signature algorithm.
        /// </summary>
        /// <value>
        /// The signature algorithm.
        /// </value>
        public static string SignatureAlgorithm
        {
            get { return "http://www.w3.org/2001/04/xmldsig-more#hmac-sha256"; }
        }

        /// <summary>
        /// Gets the digest algorithm.
        /// </summary>
        /// <value>
        /// The digest algorithm.
        /// </value>
        public static string DigestAlgorithm
        {
            get { return "http://www.w3.org/2001/04/xmlenc#sha256"; }
        }

        /// <summary>
        /// Protects the specified data.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <returns>Returns JSON Web Token</returns>
        /// <exception cref="ArgumentNullException">data</exception>
        public string Protect(AuthenticationTicket data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));

            var key = Convert.FromBase64String(JwtOptions.Base64EncryptionKey);
            var now = DateTime.UtcNow;
            var expires = now.AddMinutes(_options.AccessTokenExpireTimeSpan.TotalMinutes);
            var signingCredentials = new SigningCredentials(new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key), SignatureAlgorithm, DigestAlgorithm);
            var token = new JwtSecurityToken(JwtOptions.Issuer, JwtOptions.Audience, data.Identity.Claims, now, expires, signingCredentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>
        /// Unprotects the specified protected text.
        /// </summary>
        /// <param name="protectedText">The protected text.</param>
        /// <returns>Returns plain data</returns>
        /// <exception cref="NotImplementedException"></exception>
        public AuthenticationTicket Unprotect(string protectedText)
        {
            throw new NotImplementedException();
        }
    }
}