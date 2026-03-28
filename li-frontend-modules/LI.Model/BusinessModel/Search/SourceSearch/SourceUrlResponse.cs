namespace LI.Model.BusinessModel.Search.SourceSearch
{
    /// <summary>
    /// Source URL response class
    /// </summary>
    public class SourceUrlResponse
    {
        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow search; otherwise, <c>false</c>.
        /// </value>
        public bool AllowSearch { get; set; }

        /// <summary>
        /// Gets or sets the display code.
        /// </summary>
        /// <value>
        /// The display code.
        /// </value>
        public string DisplayCode { get; set; }
    }
}
