namespace LI.Model.BusinessModel.Search.SourceSearch
{
    /// <summary>
    /// Source URL request class
    /// </summary>
    public class SourceUrlRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the display code.
        /// </summary>
        /// <value>
        /// The display code.
        /// </value>
        public string DisplayCode { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public string SourceId { get; set; }

        /// <summary>
        /// Gets or sets the title identifier.
        /// </summary>
        /// <value>
        /// The title identifier.
        /// </value>
        public int? TitleId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the is open from homepage.
        /// </summary>
        /// <value>
        /// The is open from homepage.
        /// </value>
        public bool? IsOpenFromHomepage { get; set; }
        
        /// <summary>
        /// Gets or sets the without fallback.
        /// </summary>
        /// <value>
        /// The without fallback.
        /// </value>
        public bool WithoutFallback { get; set; }

        /// <summary>
        /// Gets or sets the is browse mode.
        /// </summary>
        /// <value>
        /// The is browse mode.
        /// </value>
        public bool? IsBrowseMode { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the page number.
        /// </summary>
        /// <value>
        /// The page number.
        /// </value>
        public int PageNumber { get; set; }

        /// <summary>
        /// Gets or sets the annotation identifier.
        /// </summary>
        /// <value>
        /// The annotation identifier.
        /// </value>
        public string AnnotationId { get; set; }

        #endregion
    }
}