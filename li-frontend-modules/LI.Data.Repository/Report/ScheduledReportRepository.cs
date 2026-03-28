using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Report
{
    /// <summary>
    /// Scheduled report repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="IScheduledReportRepository" />
    public class ScheduledReportRepository : RepositoryBase, IScheduledReportRepository
    {
        #region Methods

        /// <summary>
        /// Saves the report export schedule.
        /// </summary>
        /// <param name="reportExportSchedule">The report export schedule.</param>
        public long SaveExportSchedule(ReportExportSchedule reportExportSchedule)
        {
            long scheduleId = 0;
            if (reportExportSchedule != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.ReportExportSchedules.Add(reportExportSchedule);
                    ctx.SaveChanges();
                    scheduleId = reportExportSchedule.Id;
                }
            }
            return scheduleId;
        }

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns export schedule data
        /// </returns>
        public ICollection<ReportExportScheduleDto> GetExportSchedules(int userId, string reportCode, string scheduledFor)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ReportExportSchedules.Where(x => x.UserId == userId && !x.MarkDeleted && x.ReportCode == reportCode && x.ScheduledFor == scheduledFor).OrderByDescending(x => x.DateAdded).Select(x => new ReportExportScheduleDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    ReportCode = x.ReportCode,
                    Criteria = x.Criteria,
                    ScheduleType = x.ScheduleType,
                    LastExecutedOn = x.LastExecutedOn,
                    DateAdded = x.DateAdded,
                    IsActive = x.IsActive,
                    MarkDeleted = x.MarkDeleted
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the report export schedules.
        /// </summary>
        /// <param name="scheduleType">Type of the schedule.</param>
        /// <param name="reportEndPeriod">The report end period.</param>
        /// <param name="isTriggerDateApplied">if set to true, then trigger date is applied.</param>
        /// <returns>
        /// Returns report export schedules
        /// </returns>
        public ICollection<ReportExportScheduleDto> GetReportExportSchedules(string scheduleType, DateTime reportEndPeriod, bool isTriggerDateApplied)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var query = ctx.ReportExportSchedules.Where(x => x.ScheduleType == scheduleType && !x.MarkDeleted && x.IsActive);
                if (!isTriggerDateApplied)
                {
                    query = query.Where(x => x.LastExecutedOn.Equals(null) || x.LastExecutedOn <= reportEndPeriod);
                }
                return query.OrderBy(x => x.DateAdded).Select(item => new ReportExportScheduleDto
                {
                    Id = item.Id,
                    UserId = item.UserId,
                    ReportCode = item.ReportCode,
                    Email = item.Email,
                    Criteria = item.Criteria,
                    ScheduleType = item.ScheduleType,
                    LastExecutedOn = item.LastExecutedOn,
                    Name = item.Name,
                    DateAdded = item.DateAdded
                }).ToList();
            }
        }

        /// <summary>
        /// Gets the report schedule details by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Report export schedule dto
        /// </returns>
        public ReportExportScheduleDto GetReportScheduleDetailsById(long id, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ReportExportSchedules.Where(x => x.Id == id && x.UserId == userId).Select(x => new ReportExportScheduleDto
                {
                    Email = x.Email,
                    Name = x.Name,
                    Id = x.Id,
                    IsActive = x.IsActive,
                    ScheduleType = x.ScheduleType
                }).FirstOrDefault();
            }
        }

        /// <summary>
        /// Updates the report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        public void UpdateReportExportSchedule(ReportExportSchedule request)
        {
            if (request != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var scheduledReportItem = ctx.ReportExportSchedules.FirstOrDefault(x => x.Id == request.Id && x.UserId == request.UserId && x.ScheduledFor == request.ScheduledFor);
                    if (scheduledReportItem != null)
                    {
                        scheduledReportItem.Name = request.Name;
                        scheduledReportItem.Email = request.Email;
                        scheduledReportItem.ScheduleType = request.ScheduleType;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the report export schedule.
        /// </summary>
        /// <param name="scheduleId">The schedule identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        public void DeleteReportExportSchedule(long scheduleId, int userId, string scheduledFor)
        {
            if (scheduleId > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var scheduledData = ctx.ReportExportSchedules.FirstOrDefault(x => x.Id == scheduleId && x.UserId == userId && x.ScheduledFor == scheduledFor);
                    if (scheduledData != null)
                    {
                        scheduledData.MarkDeleted = true;
                        scheduledData.DeletedOn = DateTime.Now;
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Changes the status.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="status">if set to true, then schedule is active.</param>
        /// <param name="userId">The user identifier.</param>
        public void ChangeStatus(long id, bool status, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var scheduledData = ctx.ReportExportSchedules.FirstOrDefault(x => x.Id == id && x.UserId == userId);
                if (scheduledData != null)
                {
                    scheduledData.IsActive = status;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Updates the last executed on.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="reportEndPeriod">The report end period.</param>
        public void UpdateLastExecutedOn(long id, DateTime reportEndPeriod)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var reportExportSchedule = ctx.ReportExportSchedules.FirstOrDefault(x => x.Id == id && !x.MarkDeleted);
                if (reportExportSchedule != null && (reportExportSchedule.LastExecutedOn == null || reportEndPeriod >= reportExportSchedule.LastExecutedOn))
                {
                    reportExportSchedule.LastExecutedOn = DateTime.Now;
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Determines whether schedule is active or not.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True, if is active schedule; otherwise, False.
        /// </returns>
        public bool IsActiveSchedule(long id, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.ReportExportSchedules.Where(x => x.Id == id && x.UserId == userId).Select(x => x.IsActive).FirstOrDefault();
            }
        }

        #endregion
    }
}