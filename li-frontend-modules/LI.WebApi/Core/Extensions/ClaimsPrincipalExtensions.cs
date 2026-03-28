using LI.Core.Security.Cryptography;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Security;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;

namespace LI.WebApi.Core.Extensions
{
    /// <summary>
    /// Claims principal extensions class
    /// </summary>
    public static class ClaimsPrincipalExtensions
    {
        #region Methods

        /// <summary>
        /// Gets the client identifier.
        /// </summary>
        /// <param name="principal">The principal.</param>
        /// <returns>
        /// Returns client identifier
        /// </returns>
        public static string GetClientId(this ClaimsPrincipal principal)
        {
            if (principal == null) return null;
            var claim = principal.Claims.FirstOrDefault(c => c.Type == IdentityKeys.ClientId);
            var encryptionVersionClaim = principal.Claims.FirstOrDefault(c => c.Type == IdentityKeys.EncryptionVersion);
            return GetDecryptedValue(claim, encryptionVersionClaim);
        }

        /// <summary>
        /// Gets the user identifier.
        /// </summary>
        /// <param name="principal">The principal.</param>
        /// <returns>
        /// Returns user identifier
        /// </returns>
        public static int GetUserId(this ClaimsPrincipal principal)
        {
            if (principal == null) return 0;
            var claim = principal.Claims.FirstOrDefault(c => c.Type == IdentityKeys.UserId);
            var encryptionVersionClaim = principal.Claims.FirstOrDefault(c => c.Type == IdentityKeys.EncryptionVersion);
            var value = GetDecryptedValue(claim, encryptionVersionClaim);
            return Convert.ToInt32(value, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Gets the roles.
        /// </summary>
        /// <param name="principal">The principal.</param>
        /// <returns>
        /// Returns roles
        /// </returns>
        public static List<string> GetRoles(this ClaimsPrincipal principal)
        {
            if (principal == null) return new List<string>();
            var claim = principal.Claims.FirstOrDefault(c => c.Type == IdentityKeys.Roles);
            var encryptionVersionClaim = principal.Claims.FirstOrDefault(c => c.Type == IdentityKeys.EncryptionVersion);
            var value = GetDecryptedValue(claim, encryptionVersionClaim);
            return value?.Split(new[] { ClientAuthentication.ValueSeparator}, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        /// <summary>
        /// Gets the accessible sub sites.
        /// </summary>
        /// <param name="principal">The principal.</param>
        /// <returns>
        /// Returns accessible sub sites
        /// </returns>
        public static List<string> GetAccessibleSubSites(this ClaimsPrincipal principal)
        {
            if (principal == null) return new List<string>();
            var claim = principal.Claims.FirstOrDefault(c => c.Type == IdentityKeys.AccessibleSubSites);
            var encryptionVersionClaim = principal.Claims.FirstOrDefault(c => c.Type == IdentityKeys.EncryptionVersion);
            var value = GetDecryptedValue(claim, encryptionVersionClaim);
            return value?.Split(new[] { ClientAuthentication.ValueSeparator }, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        /// <summary>
        /// Gets the decrypted value.
        /// </summary>
        /// <param name="claim">The claim.</param>
        /// <param name="encryptionVersionClaim">The encryption version claim.</param>
        /// <returns>
        /// Returns decrypted value
        /// </returns>
        private static string GetDecryptedValue(Claim claim, Claim encryptionVersionClaim)
        {
            return claim != null ? (encryptionVersionClaim != null && string.Equals(encryptionVersionClaim.Value, ClientAuthentication.EncryptionVersion2, StringComparison.OrdinalIgnoreCase) ? CryptoServiceProvider.DecryptAES(claim.Value) : null) : null;
        }

        #endregion
    }
}