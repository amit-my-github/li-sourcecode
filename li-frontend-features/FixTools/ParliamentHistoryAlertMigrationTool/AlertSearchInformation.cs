namespace ParliamentHistoryAlertMigrationTool
{
    /// <summary>
    /// Alert search information class
    /// </summary>
    public class AlertSearchInformation
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the document link type identifier.
        /// </summary>
        /// <value>
        /// The document link type identifier.
        /// </value>
        public string DocumentLinkTypeId { get; set; }

        /// <summary>
        /// Gets or sets the bread crumb.
        /// </summary>
        /// <value>
        /// The bread crumb.
        /// </value>
        public string Breadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the parliament history text.
        /// </summary>
        /// <value>
        /// The parliament history text.
        /// </value>
        public string ParliamentHistoryText { get; set; } 

        #endregion
    }
}
