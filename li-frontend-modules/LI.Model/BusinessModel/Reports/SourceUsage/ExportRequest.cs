namespace LI.Model.BusinessModel.Reports.SourceUsage
{
    /// <summary>
    /// Export request class
    /// </summary>
    public class ExportRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is publication title available.
        /// </summary>
        /// <value>
        /// True if this instance is publication title available otherwise false.
        /// </value>
        public bool IsPublicationTitleAvailable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is company selected.
        /// </summary>
        /// <value>
        /// True if this instance is company selected otherwise false.
        /// </value>
        public bool IsCompanySelected { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is apply unique user.
        /// </summary>
        /// <value>
        /// True if this instance is apply unique user otherwise, false.
        /// </value>
        public bool IsApplyUniqueUser { get; set; }

        /// <summary>
        /// Gets or sets the source usage report export data.
        /// </summary>
        /// <value>
        /// The source usage report export data.
        /// </value>
        public SourceUsageReportExportData SourceUsageReportExportData { get; set; }

        /// <summary>
        /// Gets or sets the source usage report request.
        /// </summary>
        /// <value>
        /// The source usage report request.
        /// </value>
        public SourceUsageReportRequest SourceUsageReportRequest { get; set; }

        #endregion
    }
}
