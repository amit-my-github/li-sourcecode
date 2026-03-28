using LI.Model.BusinessModel.Reports.Users;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// Interface for the users report chart provider.
    /// </summary>
    public interface IUsersReportChartProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Users report response
        /// </returns>
        UsersReportResponse GetChart(UsersReportRequest request);

        #endregion
    }
}
