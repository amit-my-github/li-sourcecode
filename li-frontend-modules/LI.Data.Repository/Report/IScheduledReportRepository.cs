using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;

namespace LI.Data.Repository.Report
{
    /// <summary>
    /// Interface for the scheduled report repository.
    /// </summary>
    public interface IScheduledReportRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the report export schedule.
        /// </summary>
        /// <param name="reportExportSchedule">The report export schedule.</param>
        long SaveExportSchedule(ReportExportSchedule reportExportSchedule);

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns export schedule data
        /// </returns>
        ICollection<ReportExportScheduleDto> GetExportSchedules(int userId, string reportCode, string scheduledFor);

        /// <summary>
        /// Gets the report schedule details by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Report export schedule dto
        /// </returns>
        ReportExportScheduleDto GetReportScheduleDetailsById(long id, int userId);

        /// <summary>
        /// Updates the report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        void UpdateReportExportSchedule(ReportExportSchedule request);

        /// <summary>
        /// Deletes the report export schedule.
        /// </summary>
        /// <param name="scheduleId">The schedule identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        void DeleteReportExportSchedule(long scheduleId, int userId, string scheduledFor);

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name = "status" >if set to true, then schedule is active.</param>
        /// <param name="userId">The user identifier.</param>
        void ChangeStatus(long id, bool status, int userId);

        /// <summary>
        /// Gets the report export schedules.
        /// </summary>
        /// <param name="scheduleType">Type of the schedule.</param>
        /// <param name="reportEndPeriod">The report end period.</param>
        /// <param name="isTriggerDateApplied">if set to true, then trigger date is applied.</param>
        /// <returns>
        /// Returns report export schedules
        /// </returns>
        ICollection<ReportExportScheduleDto> GetReportExportSchedules(string scheduleType, DateTime reportEndPeriod, bool isTriggerDateApplied);

        /// <summary>
        /// Updates the last executed on.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="reportEndPeriod">The report end period.</param>
        void UpdateLastExecutedOn(long id, DateTime reportEndPeriod);

        /// <summary>
        /// Determines whether schedule is active or not.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True, if is active schedule; otherwise, False.
        /// </returns>
        bool IsActiveSchedule(long id, int userId);

        #endregion
    }
}