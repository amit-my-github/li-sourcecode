namespace LI.Model.BusinessModel.Content
{
    /// <summary>
    /// Content request class.
    /// </summary>
    public class ContentRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the document URL.
        /// </summary>
        /// <value>
        /// The document URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string DocumentUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is fragment.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is fragment; otherwise, <c>false</c>.
        /// </value>
        public bool IsFragment { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether parallel precedent highlighting.
        /// </summary>
        /// <value>
        ///   <c>true</c> if parallel precedent highlighting; otherwise, <c>false</c>.
        /// </value>
        public bool ParallelPrecedentHighlighting { get; set; }

        #endregion
    }
}