using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Core.Extensions
{
    /// <summary>
    /// Extension methods for all kind of Collections implementing the ICollection&lt;T&gt; interface
    /// </summary>
    public static class CollectionExtensions
    {
        /// <summary>
        /// To the separated string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>
        /// Returns separated string
        /// </returns>
        public static string ToSeparateString(this ICollection<string> value, string separator)
        {
            return value != null && value.Count > 0 ? value.Where(x => !string.IsNullOrWhiteSpace(x)).ToList().ToSeparateStringInternal(separator) : string.Empty;
        }

        /// <summary>
        /// To the separated string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>
        /// Returns separated string
        /// </returns>
        public static string ToSeparateString(this ICollection<int> value, string separator)
        {
            return value.ToSeparateStringInternal(separator);
        }

        /// <summary>
        /// To the separated string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>
        /// Returns separated string
        /// </returns>
        public static string ToSeparateString(this ICollection<long> value, string separator)
        {
            return value.ToSeparateStringInternal(separator);
        }

        /// <summary>
        /// Determines whether the specified value has item.
        /// </summary>
        /// <typeparam name="T">The type of value.</typeparam>
        /// <param name="value">The value.</param>
        /// <returns><c>true</c> if the specified list has item; otherwise, <c>false</c>.</returns>
        public static bool HasItem<T>(this ICollection<T> value)
        {
            return value != null && value.Count > 0;
        }

        /// <summary>
        /// Adds the range.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="fromValues">From values.</param>
        public static void AddRange<T>(this ICollection<T> value, ICollection<T> fromValues)
        {
            if (value == null || fromValues == null || fromValues.Count <= 0) return;
            foreach (var item in fromValues)
            {
                value.Add(item);
            }
        }

        /// <summary>
        /// Determines whether the specified value exist in collection.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="checkValue">The check value.</param>
        /// <returns><c>true</c> if specified value exist in collection; otherwise, <c>false</c></returns>
        public static bool ContainsWithoutCase(this ICollection<string> value, string checkValue)
        {
            return value != null && value.Count > 0 && value.Any(x => string.Equals(x, checkValue, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Inserts at specified index.
        /// </summary>
        /// <typeparam name="T">The type of value</typeparam>
        /// <param name="collection">The collection.</param>
        /// <param name="index">The index.</param>
        /// <param name="value">The value.</param>
        public static void Insert<T>(this ICollection<T> collection, int index, T value)
        {
            if (collection == null || value == null || index < 0) return;
            ((List<T>)collection).Insert(index, value);
        }
    }
}
