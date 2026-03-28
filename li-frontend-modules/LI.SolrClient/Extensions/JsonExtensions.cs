using Newtonsoft.Json.Linq;

namespace LI.SolrClient.Extensions
{
    /// <summary>
    /// Json extensions class
    /// </summary>
    public static class JsonExtensions
    {
        /// <summary>
        /// Determines whether token is null or empty.
        /// </summary>
        /// <param name="token">The token.</param>
        /// <returns>
        ///   <c>true</c> if the specified token is null or empty; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsNullOrEmpty(this JToken token)
        {
            return (token == null) ||
                   (token.Type == JTokenType.Array && !token.HasValues) ||
                   (token.Type == JTokenType.Object && !token.HasValues) ||
                   (token.Type == JTokenType.Null);
        }
    }
}
