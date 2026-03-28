namespace LI.Core.Common.RegularExpressions
{
    /// <summary>
    /// HTML regex class
    /// </summary>
    public static class HtmlRegex
    {
        #region Member variables

        /// <summary>
        /// The HTML input
        /// </summary>
        public const string HtmlTag = @"\<[^>^\s]+";

        /// <summary>
        /// The restricted tag
        /// </summary>
        public const string RestrictedTag = @"<(a|script|iframe)[^<]*>";

        /// <summary>
        /// The image tag
        /// </summary>
        public const string ImageTag = @"<img[^>]+\>";

        /// <summary>
        /// The HTML block
        /// </summary>
        public const string HtmlBlock = "(<.*?>)(.*?)(?=<|$)";

        #endregion
    }
}
