using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Core.Extensions
{
    /// <summary>
    /// Extension methods for all kind of Lists implementing the IList&lt;T&gt; interface
    /// </summary>
    public static class ListExtensions
    {
        #region Methods

        /// <summary>
        /// Converts to separate quoted string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        public static string ToSingleQuotedSqlParameters(this ICollection<string> value)
        {
            return value != null && value.Count > 0 ?  string.Join(",",value.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => string.Concat("'", x.ToSafeSqlString(),"'"))) : string.Empty;
        }

        /// <summary>
        /// To the separated string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>
        /// Returns separated string
        /// </returns>
        public static string ToSeparateString(this IList<string> value, string separator)
        {
            return value != null && value.Count > 0 ? ToSeparateStringInternal(value.Where(x => !string.IsNullOrWhiteSpace(x)).ToList(), separator) : string.Empty;
        }

        /// <summary>
        /// To the separated string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>
        /// Returns separated string
        /// </returns>
        public static string ToSeparateString(this IList<int> value, string separator)
        {
            return ToSeparateStringInternal(value, separator);
        }

        /// <summary>
        /// To the separated string.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>
        /// Returns separated string
        /// </returns>
        public static string ToSeparateString(this IList<long> value, string separator)
        {
            return ToSeparateStringInternal(value, separator);
        }

        /// <summary>
        /// Determines whether the specified value exist in list.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="checkValue">The check value.</param>
        /// <returns><c>true</c> if specified value exist in list; otherwise, <c>false</c></returns>
        public static bool ContainsWithoutCase(this IList<string> value, string checkValue)
        {
            if (value != null && value.Count > 0)
            {
                return value.Any(x => string.Equals(x, checkValue, StringComparison.OrdinalIgnoreCase));
            }
            return false;
        }

        /// <summary>
        /// Determines whether the any specified value exist in list.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="checkValue">The check value.</param>
        /// <returns><c>true</c> if any specified value exist in list; otherwise, <c>false</c></returns>
        public static bool ContainsAnyWithoutCase(this IList<string> value, IList<string> checkValue)
        {
            if (value != null && value.Count > 0 && checkValue != null && checkValue.Count > 0)
            {
                return checkValue.Any(value.ContainsWithoutCase);
            }
            return false;
        }

        /// <summary>
        /// Determines whether the any specified value exist in list.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="checkValue">The check value.</param>
        /// <returns><c>true</c> if any specified value exist in list; otherwise, <c>false</c></returns>
        public static bool ContainsAny(this IList<string> value, IList<string> checkValue)
        {
            if (value != null && value.Count > 0 && checkValue != null && checkValue.Count > 0)
            {
                return checkValue.Any(value.Contains);
            }
            return false;
        }

        /// <summary>
        /// Determines whether the specified value has item.
        /// </summary>
        /// <typeparam name="T">The type of value.</typeparam>
        /// <param name="value">The value.</param>
        /// <returns><c>true</c> if the specified list has item; otherwise, <c>false</c>.</returns>
        public static bool HasItem<T>(this IList<T> value)
        {
            return value != null && value.Count > 0;
        }

        /// <summary>
        /// Merges list.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="items">The items.</param>
        /// <returns>
        /// Returns merged list
        /// </returns>
        public static IList<int> Merge(this IList<int> value, IList<int> items)
        {
            return MergeInternal(value, items);
        }

        /// <summary>
        /// Merges list.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="items">The items.</param>
        /// <returns>
        /// Returns merged list
        /// </returns>
        public static IList<long> Merge(this IList<long> value, IList<long> items)
        {
            return MergeInternal(value, items);
        }

        /// <summary>
        /// Merges list.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="items">The items.</param>
        /// <returns>
        /// Returns merged list
        /// </returns>
        public static IList<string> Merge(this IList<string> value, IList<string> items)
        {
            return MergeInternal(value, items);
        }

        /// <summary>
        /// To the separate string internal.
        /// </summary>
        /// <typeparam name="T">The type of value</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>
        /// Returns separated string
        /// </returns>
        internal static string ToSeparateStringInternal<T>(this ICollection<T> value, string separator)
        {
            if (value != null && value.Count > 0)
            {
                return string.Join(separator, value.ToArray());
            }
            return string.Empty;
        }

        /// <summary>
        /// Merges list.
        /// </summary>
        /// <typeparam name="T">The type of list item</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="items">The items.</param>
        /// <returns>
        /// Returns merged list
        /// </returns>
        private static IList<T> MergeInternal<T>(this IList<T> value, ICollection<T> items)
        {
            var all = new List<T>();
            if (value != null && value.Count > 0)
            {
                all.AddRange(value);
            }
            if (items != null && items.Count > 0)
            {
                var newItems = items.Where(item => !all.Contains(item)).Select(item => item).ToList();
                if (newItems.Count > 0)
                {
                    all.AddRange(newItems);
                }
            }
            return all;
        }

        #endregion
    }
}
