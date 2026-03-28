using LI.BusinessLayer.Document.Data;

namespace LI.BusinessLayer.Highlighting.Data
{
    /// <summary>
    /// Document highlight response class
    /// </summary>
    public class DocumentHighlightResponse
    {
        #region Propeties

        /// <summary>
        /// Gets or sets the response.
        /// </summary>
        /// <value>
        /// The response.
        /// </value>
        public DocumentContentResponse Response { get; set; }

        /// <summary>
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DocumentUrl { get; set; }

        #endregion
    }
}
