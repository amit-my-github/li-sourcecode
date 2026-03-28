using System;
using System.Collections.Generic;

namespace LI.Core.Extensions
{
    /// <summary>
    /// Enumerable extensions class
    /// </summary>
    public static class EnumerableExtensions
    {
        #region Methods 
        
        /// <summary>
        /// To the hash set.
        /// </summary>
        /// <typeparam name="T">Datatype of source</typeparam>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns Hash set 
        /// </returns>
        public static HashSet<T> ToHashSet<T>(this IEnumerable<T> source)
        {
            return new HashSet<T>(source);
        }

        /// <summary>
        /// Distincts the by.
        /// </summary>
        /// <typeparam name="TSource">The type of the source.</typeparam>
        /// <typeparam name="TKey">The type of the key.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="keySelector">The key selector.</param>
        /// <returns>
        /// Returns Ienumerable of distinct list as per key
        /// </returns>
        public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        {
            var keys = new HashSet<TKey>();
            foreach (var element in source)
            {
                if (!keys.Contains(keySelector(element)))
                {
                    keys.Add(keySelector(element));
                    yield return element;
                }
            }
        }

        #endregion
    }
}