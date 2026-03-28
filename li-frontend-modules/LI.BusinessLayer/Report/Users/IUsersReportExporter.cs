using LI.Model.BusinessModel.Reports.Users;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// Interface for the users report exporter.
    /// </summary>
    public interface IUsersReportExporter : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the export data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Byte[]
        /// </returns>
        byte[] GetExportData(UsersReportRequest request);

        /// <summary>
        /// Gets the user activity metrics.
        /// </summary>
        /// <returns>
        /// Returns user activity metrics
        /// </returns>
        byte[] GetUserActivityMetrics();

        #endregion
    }
}