using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.UserVisit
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
        /// Gets or sets the user visit report request.
        /// </summary>
        /// <value>
        /// The user visit report request.
        /// </value>
        public UserVisitReportRequest UserVisitReportRequest { get; set; }

        /// <summary>
        /// Gets or sets the user visit report export data.
        /// </summary>
        /// <value>
        /// The user visit report export data.
        /// </value>
        public UserVisitReportExportData UserVisitReportExportData { get; set; }
    }
}
