namespace LI.Model.BusinessModel.Reports.ProductOverview
{
    /// <summary>
    /// Source access rights change report request class
    /// </summary>
    public class SourceAccessRightsChangeReportRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the run identifier.
        /// </summary>
        /// <value>
        /// The run identifier.
        /// </value>
        public long RunId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the exported by.
        /// </summary>
        /// <value>
        /// The exported by.
        /// </value>
        public int ExportedBy { get; set; }

        #endregion
    }
}
