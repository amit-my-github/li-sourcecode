using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Core.Algorithm
{
    /// <summary>
    /// Jaccard index class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jaccard")]
    public static class JaccardIndex
    {
        #region Methods

        /// <summary>
        /// Computes the Jaccard index. Ref: https://en.wikipedia.org/wiki/Jaccard_index
        /// </summary>
        /// <param name="text1">The text1.</param>
        /// <param name="text2">The text2.</param>
        /// <returns>Returns index</returns>
        public static double Compute(string text1, string text2)
        {
            if (string.IsNullOrWhiteSpace(text1) && string.IsNullOrWhiteSpace(text2))
            {
                return 1;
            }
            var source = text1 ?? string.Empty;
            var target = text2 ?? string.Empty;
            var intersect = Convert.ToDouble(source.Intersect(target).Count());
            var union = Convert.ToDouble(source.Union(target).Count());
            return Math.Round(intersect / union, 2);
        }

        /// <summary>
        /// Jaccard Distances the specified text.
        /// </summary>
        /// <param name="text1">The text1.</param>
        /// <param name="text2">The text2.</param>
        /// <returns>Returns Distance</returns>
        public static double Distance(IEnumerable<string> text1, IEnumerable<string> text2)
        {
            var source = new HashSet<string>(text1);
            var target = new HashSet<string>(text2);
            var intersect = Convert.ToDouble(source.Intersect(target).Count());
            var union = Convert.ToDouble(source.Union(target).Count());
            return Math.Round(intersect / union, 2);
        }

        #endregion
    }
}
