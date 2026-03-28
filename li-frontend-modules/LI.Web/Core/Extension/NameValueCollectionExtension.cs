using LI.Core.Extensions;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;

namespace LI.Web.Core.Extension
{
    /// <summary>
    /// Extension class for NameValueCollection
    /// </summary>
    public static class NameValueCollectionExtension
    {
        /// <summary>
        /// To the dictionary.
        /// </summary>
        /// <param name="collection">The collection.</param>
        /// <param name="includeKey">The include key.</param>
        /// <param name="ignoreCase">if set to <c>true</c> [ignore case].</param>
        /// <returns>
        /// Dictionary of string
        /// </returns>
        public static Dictionary<string, string> ToDictionary(this NameValueCollection collection, List<string> includeKey, bool ignoreCase)
        {
#pragma warning disable S3358 // Ternary operators should not be nested
            Dictionary<string, string> nameValue = includeKey != null && includeKey.Count > 0
                ? ignoreCase ? collection.AllKeys.Where(includeKey.ContainsWithoutCase).ToDictionary(key => key, key => collection[key]) : includeKey.Where(key => collection.AllKeys.Contains(key)).ToDictionary(key => key, key => collection[key])
                : collection.AllKeys.ToDictionary(key => key, key => collection[key]);
#pragma warning restore S3358 // Ternary operators should not be nested
            return nameValue;
        }

    }
}