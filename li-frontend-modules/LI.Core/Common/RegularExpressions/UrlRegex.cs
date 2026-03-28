namespace LI.Core.Common.RegularExpressions
{
    /// <summary>
    /// Url regex class 
    /// </summary>
    public static class UrlRegex
    {
        #region Member variables

        /// <summary>
        /// The URL regex
        /// </summary>
        public const string Url = @"(http|https):\/\/[\w\-_]+(\.[\w\-_]+)+([\w\-\.,@?!^=%&amp;:/~\+#]*[\w\-\@?!^=%&amp;/~\+#])?";

        /// <summary>
        /// The RSS
        /// </summary>
        public const string Rss = @"(http|https|feed):\/\/[\w\-_]+(\.[\w\-_]+)+([\w\-\.,@?^=()\*%&amp;:/~\+#]*[\w\-\@?^=()\*%&amp;/~\+#])?";

        #endregion
    }
}
