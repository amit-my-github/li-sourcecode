using LI.Model.BusinessModel.Reports.Users;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// Interface for the users report chart.
    /// </summary>
    public interface IUsersReportChart : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Users report response
        /// </returns>
        UsersReportResponse GetChartData(UsersReportRequest request);

        #endregion
    }
}
