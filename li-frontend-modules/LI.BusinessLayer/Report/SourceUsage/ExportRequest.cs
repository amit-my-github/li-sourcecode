using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Export request class
    /// </summary>
    public class ExportRequest
    {
        /// <summary>
        /// Gets or sets a value indicating whether this instance is weekly export.
        /// </summary>
        /// <value>
        /// True if this instance is weekly export otherwise false.
        /// </value>
        public bool IsWeeklyExport { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is publication title available.
        /// </summary>
        /// <value>
        /// True if this instance is publication title available otherwise false.
        /// </value>
        public bool IsPublicationTitleAvailable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is single company selected.
        /// </summary>
        /// <value>
        /// True if this instance is single company selected otherwise false.
        /// </value>
        public bool IsSingleCompanySelected { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is single company selected with multiple department.
        /// </summary>
        /// <value>
        /// True if this instance is multiple department selected with single company otherwise false.
        /// </value>
        public bool IsSingleCompanySelectedWithMultipleDepartment { get; set; }

        /// <summary>
        /// Gets or sets the source usage report request.
        /// </summary>
        /// <value>
        /// The source usage report request.
        /// </value>
        public SourceUsageReportRequest SourceUsageReportRequest { get; set; }

        /// <summary>
        /// Gets or sets the source usage report export data.
        /// </summary>
        /// <value>
        /// The source usage report export data.
        /// </value>
        public SourceUsageReportExportData SourceUsageReportExportData { get; set; }
    }
}
