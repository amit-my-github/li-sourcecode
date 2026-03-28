using LI.Model.BusinessModel.Reports;

namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// Users activity metrics report request class
    /// </summary>
    public class UserActivityReportRequest : IScheduleCriteriaData
    {

        #region Properties

        /// <summary>
        /// Gets or sets the report requested by.
        /// </summary>
        /// <value>
        /// The report requested by.
        /// </value>
        public int ReportRequestedBy { get; set; }

        #endregion
    }
}