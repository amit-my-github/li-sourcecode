using System.Web.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LI.Web.Infrastructure.Extensions
{
    /// <summary>
    /// Json net result parser class
    /// </summary>
    public static class JsonNetResultParser
    {
        #region Methods

        /// <summary>
        /// Parses the specified json result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>Returns Newtonsoft.Json.Linq.JToken object</returns>
        public static JToken Parse(this JsonResult result)
        {
            if (result == null) return null;
            var jsonString = JsonConvert.SerializeObject(result.Data, Formatting.None, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
            return JObject.Parse(jsonString);
        }

        /// <summary>
        /// Selects a Newtonsoft.Json.Linq.JToken using a JPath expression and creates the specified .NET type from the Newtonsoft.Json.Linq.JToken
        /// </summary>
        /// <typeparam name="T">Object type</typeparam>
        /// <param name="token">The token.</param>
        /// <param name="path">The expression path.</param>
        /// <returns>
        /// Returns the new object created from the JSON value.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0")]
        public static T GetObject<T>(this JToken token, string path)
        {
            return token.SelectToken(path).ToObject<T>();
        }

        /// <summary>
        /// Parses the specified json result and creates the specified .NET type from the Newtonsoft.Json.Linq.JToken using specified JPath expression.
        /// </summary>
        /// <typeparam name="T">Object type</typeparam>
        /// <param name="result">The result.</param>
        /// <param name="path">The expression path.</param>
        /// <returns>
        /// Returns the new object created from the JSON value.
        /// </returns>
        public static T GetObject<T>(this JsonResult result, string path)
        {
            var token = Parse(result);
            return GetObject<T>(token, path);
        }

        #endregion
    }
}
