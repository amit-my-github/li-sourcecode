namespace LI.Core.Common.Constants.Document
{
    /// <summary>
    /// Document open configuration class
    /// </summary>
    public static class DocumentOpenConfiguration
    {
        #region Member variables

        /// <summary>
        /// The HTTP request user agent
        /// </summary>
        public const string HttpRequestUserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:100.0) Gecko/20100101 Firefox/100.0";

        /// <summary>
        /// The maximum download document size
        /// </summary>
        public const int MaxDownloadDocumentSize = 1024000;

        /// <summary>
        /// The wolters kluwer highlight first parameter
        /// </summary>
        public const string WoltersKluwerHighlightFirstParameter = "h1";

        /// <summary>
        /// The rechtspraak highlight parameter
        /// </summary>
        public const string RechtspraakHighlightParameter = "keyword";

        /// <summary>
        /// The document URL highlighting parameter maximum length
        /// </summary>
        public const int DocumentUrlHighlightingParameterMaxLength = 1000;

        /// <summary>
        /// The cancel highlighting maximum terms
        /// </summary>
        public const int CancelHighlightingMaxTerms = 50;

        /// <summary>
        /// The cancel highlighting maximum document size
        /// </summary>
        public const int CancelHighlightingMaxDocumentSize = 200000;

        /// <summary>
        /// The maximum characters in document
        /// </summary>
        public const int MaxCharactersInDocument = 500000;

        /// <summary>
        /// The maximum terms to be highlighted
        /// </summary>
        public const int MaxTermsToBeHighlighted = 4;

        /// <summary>
        /// The maximum regex hits
        /// </summary>
        public const int MaxRegexHits = 200;

        /// <summary>
        /// The library book page query string
        /// </summary>
        public const string LibraryBookPageQueryString = "Page";

        #endregion
    }
}
