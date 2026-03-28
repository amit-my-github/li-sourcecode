namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert preview request class
    /// </summary>
    public class AlertPreviewRequest
    {
        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is report preview.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is report preview; otherwise, <c>false</c>.
        /// </value>
        public bool IsReportPreview { get; set; }

        /// <summary>
        /// Gets or sets the preview requested by.
        /// </summary>
        /// <value>
        /// The preview requested by.
        /// </value>
        public int? PreviewRequestedBy { get; set; }

        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        /// <value>
        /// The size of the page.
        /// </value>
        public int PageSize { get; set; }

        /// <summary>
        /// Gets or sets the index of the page.
        /// </summary>
        /// <value>
        /// The index of the page.
        /// </value>
        public int PageIndex { get; set; }
    }
}
