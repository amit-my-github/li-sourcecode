namespace LI.Core.Common.Constants.Search
{
    /// <summary>
    /// Ranking class
    /// </summary>
    public static class Ranking
    {
        #region Member variables

        /// <summary>
        /// The text query weight function
        /// </summary>
        public const string TextQueryWeightFunction = "textQueryWeightFunction";

        /// <summary>
        /// The date boost function
        /// </summary>
        public const string DateBoostFunction = "dateBoostFunction";

        /// <summary>
        /// The bibliometric boost function
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibliometric")]
        public const string BibliometricBoostFunction = "bibliometricBoostFunction";
       
        #endregion
    }
}
