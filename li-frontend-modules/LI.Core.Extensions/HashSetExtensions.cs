using System.Collections.Generic;

namespace LI.Core.Extensions
{
    /// <summary>
    /// Hash set extensions class
    /// </summary>
    public static class HashSetExtensions
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified value has item.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="value">The value.</param>
        /// <returns></returns>
        public static bool HasItem<T>(this HashSet<T> value)
        {
            return (value != null) && value.Count > 0;
        }

        #endregion
    }
}