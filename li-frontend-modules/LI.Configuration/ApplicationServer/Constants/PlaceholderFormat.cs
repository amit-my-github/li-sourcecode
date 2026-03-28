namespace LI.Configuration.ApplicationServer.Constants
{
    /// <summary>
    /// Placeholder format class
    /// </summary>
    public static class PlaceholderFormat
    {
        #region Member variables

        /// <summary>
        /// Regex for place holder match
        /// </summary>
        internal const string PlaceholderRegex = "{([^{}]+)}";

        /// <summary>
        /// Place holder start bracket
        /// </summary>
        internal const string PlaceholderStartBracket = "{";

        /// <summary>
        /// Place holder end bracket
        /// </summary>
        internal const string PlaceholderEndBracket = "}";

        /// <summary>
        /// Regex for place holder start bracket escape match
        /// </summary>
        internal const string PlaceholderStartBracketEscapeRegex = @"\\{";

        /// <summary>
        /// Regex for place holder end bracket escape match
        /// </summary>
        internal const string PlaceholderEndBracketEscapeRegex = @"\\}";

        /// <summary>
        /// Place holder start bracket replace string
        /// </summary>
        internal const string PlaceholderStartBracketReplaceString = "ñ±Ñ";

        /// <summary>
        /// Place holder end bracket replace string
        /// </summary>
        internal const string PlaceholderEndBracketReplaceString = "ñ÷Ñ";

        #endregion
    }
}
