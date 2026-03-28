using LI.Model.BusinessModel.Reports.Users;
using System.Data;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// Interface for the users report excel generator.
    /// </summary>
    public interface IUsersReportExcelGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// The export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] Export(UsersReportRequest request, UsersReportResponse exportReportData);

        /// <summary>
        /// Exports the user activity metrics.
        /// </summary>
        /// <param name="userActivityMetricsSummary">The user activity metrics summary.</param>
        /// <param name="userActivityMetricsDetails">The user activity metrics details.</param>
        /// <returns>
        /// Returns the user activity metrics
        /// </returns>
        byte[] ExportUserActivityMetrics(DataSet userActivityMetricsSummary, DataSet userActivityMetricsDetails);

        #endregion
    }
}
