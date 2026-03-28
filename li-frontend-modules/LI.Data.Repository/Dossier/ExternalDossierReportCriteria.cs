namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// External dossier report critearia class
    /// </summary>
    public class ExternalDossierReportCriteria
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the sort order.
        /// </summary>
        /// <value>
        /// The sort order.
        /// </value>
        public string SortOrder { get; set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        /// <value>
        /// The size of the page.
        /// </value>
        public int? PageSize { get; set; }

        /// <summary>
        /// Gets or sets the approval status.
        /// </summary>
        /// <value>
        /// The approval status.
        /// </value>
        public string ApprovalStatus { get; set; }

        /// <summary>
        /// Gets or sets the shared identifier.
        /// </summary>
        /// <value>
        /// The shared identifier.
        /// </value>
        public long SharedId { get; set; }

        /// <summary>
        /// Gets or sets the approval status changed by.
        /// </summary>
        /// <value>
        /// The approval status changed by.
        /// </value>
        public int ApprovalStatusChangedBy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is legal intelligence admin.
        /// </summary>
        /// <value>
        ///  If true this instance is company admin otherwise not .
        /// </value>
        public bool IsCompanyAdmin { get; set; }
    }
}