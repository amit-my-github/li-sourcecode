using LI.Core.Security.Cryptography;
using Newtonsoft.Json;

namespace LI.Core.Document
{
    /// <summary>
    /// Auto log on token generator.
    /// </summary>
    public static class AutoLogOnTokenGenerator
    {
        /// <summary>
        /// Gets the token.
        /// </summary>
        /// <param name="token">The token.</param>
        /// <returns>
        /// Returns encrypted token string
        /// </returns>
        public static string GetToken(AutoLogOnToken token)
        {
            if (token != null)
            {
                var data = JsonConvert.SerializeObject(token);
                return CryptoServiceProvider.EncryptAES(data);
            }
            return string.Empty;
        }

        /// <summary>
        /// Gets the token.
        /// </summary>
        /// <param name="token">The token.</param>
        /// <returns>Returns auto log on token</returns>
        public static AutoLogOnToken GetToken(string token)
        {
            return string.IsNullOrWhiteSpace(token) ? null : JsonConvert.DeserializeObject<AutoLogOnToken>(CryptoServiceProvider.DecryptAES(token));
        }
    }
}