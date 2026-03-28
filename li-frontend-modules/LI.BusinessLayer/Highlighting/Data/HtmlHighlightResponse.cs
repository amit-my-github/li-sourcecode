namespace LI.BusinessLayer.Highlighting.Data
{
    /// <summary>
    /// HTML highlight response class
    /// </summary>
    public class HtmlHighlightResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the highlighted text.
        /// </summary>
        /// <value>
        /// The highlighted text.
        /// </value>
        public string HighlightedText { get; set; }

        /// <summary>
        /// Gets or sets the custom exception.
        /// </summary>
        /// <value>
        /// The custom exception.
        /// </value>
        public string CustomException { get; set; }

        #endregion
    }
}
