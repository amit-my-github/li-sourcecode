using LI.Model.BusinessModel.Reports;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface for the report export schedule service proxy.
    /// </summary>
    public interface IReportExportScheduleServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the report schedule details by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Report export schedule data
        /// </returns>
        ReportExportScheduleDetails GetReportScheduleDetailsById(long id, int userId);

        /// <summary>
        /// Updates the report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        void UpdateReportExportSchedule(ReportExportScheduleDetails request);

        /// <summary>
        /// Deletes the report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        void DeleteReportExportSchedule(ReportExportScheduleDetails request);

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="request">The request.</param>
        void ChangeStatus(ReportExportScheduleDetails request);

        #endregion
    }
}
