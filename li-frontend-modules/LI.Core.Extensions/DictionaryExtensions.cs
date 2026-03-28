using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Core.Extensions
{
    /// <summary>
    /// Dictionary extensions class
    /// </summary>
    public static class DictionaryExtensions
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified key exist or not.
        /// </summary>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="key">The key.</param>
        /// <returns><c>true</c> if specified key exist; otherwise, <c>false</c>.</returns>
        public static bool ContainsKeyWithoutCase<TValue>(this IDictionary<string, TValue> value, string key)
        {
            if (value != null && value.Count > 0 && key != null)
            {
                return value.Any(x => string.Equals(x.Key, key, StringComparison.OrdinalIgnoreCase));
            }
            return false;
        }

        /// <summary>
        /// Determines whether the specified value has item.
        /// </summary>
        /// <typeparam name="TKey">The type of the key.</typeparam>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <returns><c>true</c> if the specified value has item; otherwise, <c>false</c>.</returns>
        public static bool HasItem<TKey, TValue>(this Dictionary<TKey, TValue> value)
        {
            return value != null && value.Count > 0;
        }

        /// <summary>
        /// Adds the range.
        /// </summary>
        /// <typeparam name="TKey">The type of the key.</typeparam>
        /// <typeparam name="TValue">The type of the value.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="fromValues">From values.</param>
        public static void AddRange<TKey, TValue>(this IDictionary<TKey, TValue> value, IDictionary<TKey, TValue> fromValues)
        {
            if (value == null || fromValues == null || fromValues.Count <= 0) return;
            foreach (var item in fromValues)
            {
                value.Add(item.Key, item.Value);
            }
        }

        #endregion
    }
}
