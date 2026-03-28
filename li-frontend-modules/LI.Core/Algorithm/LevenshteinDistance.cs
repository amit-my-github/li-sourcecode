using System;

namespace LI.Core.Algorithm
{
    /// <summary>
    /// Levenshtein distance class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Levenshtein")]
    public static class LevenshteinDistance
    {
        #region Methods
        
        /// <summary>
        /// Compute the distance between two strings.
        /// </summary>
        /// <param name="text1">The text1.</param>
        /// <param name="text2">The text2.</param>
        /// <returns>Returns distance</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "1", Justification = "text2 doesn't null if text1 is null.")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1814:PreferJaggedArraysOverMultidimensional", MessageId = "Body")]
        public static int Compute(string text1, string text2)
        {
            if (string.IsNullOrEmpty(text1) && string.IsNullOrEmpty(text2))
            {
                return 0;
            }
            if (string.IsNullOrEmpty(text1))
            {
                return text2.Length;
            }
            if (string.IsNullOrEmpty(text2))
            {
                return text1.Length;
            }
            var length1 = text1.Length;
            var length2 = text2.Length;
            var distances = new int[length1 + 1, length2 + 1];


            for (var i = 0; i <= length1; distances[i, 0] = i++) { }
            for (var j = 0; j <= length2; distances[0, j] = j++) { }
            
            for (var i = 1; i <= length1; i++)
            {
                for (var j = 1; j <= length2; j++)
                {
                    var cost = (text2[j - 1] == text1[i - 1]) ? 0 : 1;

                    distances[i, j] = Math.Min(Math.Min(distances[i - 1, j] + 1, distances[i, j - 1] + 1), distances[i - 1, j - 1] + cost);
                }
            }
            return distances[length1, length2];
        }

        #endregion
    }
}
