using LI.Model.BusinessModel.Reports;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Interface for the report export schedule manager.
    /// </summary>
    public interface IReportExportScheduleManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns export schedule data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter")]
        ICollection<ReportExportScheduleData<IScheduleCriteriaData>> GetExportSchedules<T>(int userId, string reportCode, string scheduledFor) where T : IScheduleCriteriaData;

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

        /// <summary>
        /// Saves the export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns schedule id
        /// </returns>
        long SaveExportSchedule<T>(ReportExportScheduleData<T> request) where T : IScheduleCriteriaData;

        #endregion
    }
}
