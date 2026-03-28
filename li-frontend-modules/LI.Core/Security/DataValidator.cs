using LI.Core.Security.Cryptography;
using System;

namespace LI.Core.Security
{
    /// <summary>
    /// Data validator class
    /// </summary>
    public static class DataValidator
    {
        #region Methods

        /// <summary>
        /// Gets the hash.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns hash
        /// </returns>
        public static string GetHash(string value)
        {
            return CryptoServiceProvider.GetSaltedSHA512Hash(value);
        }

        /// <summary>
        /// Determines whether the specified value is valid.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="hash">The hash.</param>
        /// <returns>
        /// Returns True if valid; otherwise false
        /// </returns>
        public static bool IsValid(string value, string hash)
        {
            if (!string.IsNullOrWhiteSpace(value) && !string.IsNullOrWhiteSpace(hash))
            {
                return string.Equals(GetHash(value), hash, StringComparison.Ordinal);
            }
            return false;
        }

        #endregion
    }
}
