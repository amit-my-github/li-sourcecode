using System.Collections.Generic;

namespace LI.SolrClient.Core
{
    /// <summary>
    /// Key value pair helper class
    /// </summary>
    public static class KeyValuePairHelper
    {
        /// <summary>
        /// Creates the specified key.
        /// </summary>
        /// <typeparam name="TK">Type of key</typeparam>
        /// <typeparam name="TV">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        /// <returns>Return KeyValuePair</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "K"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "V")]
        public static KeyValuePair<TK, TV> Create<TK, TV>(TK key, TV value)
        {
            return new KeyValuePair<TK, TV>(key, value);
        }
    }
}
