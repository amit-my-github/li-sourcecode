using LI.BusinessLayer.Messaging.EventHandlers;
using LI.BusinessLayer.Messaging.Models;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.Report;
using LI.Logging.Log4NetLogger;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using static System.FormattableString;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Scheduled report sender class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IScheduledReportSender" />
    public class ScheduledReportSender : BusinessBase, IScheduledReportSender
    {
        #region Member variables

        /// <summary>
        /// The export report event handler
        /// </summary>
        private readonly IEventHandler _exportReportEventHandler;

        /// <summary>
        /// The scheduled report repository
        /// </summary>
        private readonly IScheduledReportRepository _scheduledReportRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ScheduledReportSender" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="exportReportEventHandler">The export report event handler.</param>
        /// <param name="scheduledReportRepository">The scheduled report repository.</param>
        public ScheduledReportSender(string subSiteCode, IEventHandler exportReportEventHandler, IScheduledReportRepository scheduledReportRepository)
        {
            _exportReportEventHandler = exportReportEventHandler;
            _scheduledReportRepository = scheduledReportRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _exportReportEventHandler.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _exportReportEventHandler.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Sends the scheduled reports.
        /// </summary>
        /// <param name="scheduleType">Type of the schedule.</param>
        /// <param name="triggerDate">The trigger date.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public string SendScheduledReports(string scheduleType, string triggerDate)
        {
            if (!string.IsNullOrWhiteSpace(triggerDate) && !IsValidTriggerDate(triggerDate))
            {
                return ResponseStatus.InvalidDate;
            }
            var isFailure = false;
            scheduleType = string.Equals(scheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase) ? scheduleType : ReportScheduleType.Weekly;
            var scheduleExecutionTriggerDate = !string.IsNullOrWhiteSpace(triggerDate) ? DateTime.ParseExact(triggerDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture) : DateTime.Today;
            SetStartDateEndDate(scheduleExecutionTriggerDate, scheduleType, out DateTime startDate, out DateTime endDate);
            var reportExportSchedules = _scheduledReportRepository.GetReportExportSchedules(scheduleType, endDate, !string.IsNullOrWhiteSpace(triggerDate));
            if (reportExportSchedules.HasItem())
            {
                foreach (var reportExportSchedule in reportExportSchedules)
                {
                    try
                    {
                        var exportReportRequest = new ExportReportRequest
                        {
                            ReportCode = reportExportSchedule.ReportCode.Split('/')[0],
                            Message = reportExportSchedule.Criteria,
                            IsScheduledReportRequest = true,
                            StartDate = startDate,
                            EndDate = endDate,
                            ScheduleType = scheduleType,
                            ScheduleName = reportExportSchedule.Name
                        };
                        exportReportRequest.Email.AddRange(SetEmails(reportExportSchedule.Email));
                        _exportReportEventHandler.Handle(exportReportRequest);
                        _scheduledReportRepository.UpdateLastExecutedOn(reportExportSchedule.Id, endDate);
                        ApplicationLogManager.Logger.Info(Invariant($"Report has been sent successfully. [ScheduleName] {reportExportSchedule.Name} [ReportName] {reportExportSchedule.ReportCode} [UserId] {reportExportSchedule.UserId} [ScheduleType] {scheduleType} [ReportPeriod] from {startDate} to {endDate}"));
                    }
                    catch (Exception ex)
                    {
                        isFailure = true;
                        ApplicationLogManager.Logger.Error(Invariant($"Exception occurred while sending a report [ScheduleName] {reportExportSchedule.Name} [ReportName] {reportExportSchedule.ReportCode} [UserId] {reportExportSchedule.UserId} [ScheduleType] {scheduleType} [ReportPeriod] from {startDate} to {endDate} [ERROR] {ex.Message} [StackTrace] {ex.StackTrace}"));
                    }
                }
            }
            else
            {
                ApplicationLogManager.Logger.Info("No report schedules found for export.");
            }
            return !isFailure ? ResponseStatus.Success : ResponseStatus.Failure;
        }

        /// <summary>
        /// Sets the start date end date.
        /// </summary>
        /// <param name="triggerDate">The trigger date.</param>
        /// <param name="scheduleType">Type of the schedule.</param>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        private static void SetStartDateEndDate(DateTime triggerDate, string scheduleType, out DateTime startDate, out DateTime endDate)
        {
            if (string.Equals(scheduleType, ReportScheduleType.Monthly, StringComparison.OrdinalIgnoreCase))
            {
                var currentMonthStartDate = new DateTime(triggerDate.Year, triggerDate.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
                startDate = currentMonthStartDate.AddMonths(-1);
                endDate = currentMonthStartDate.AddSeconds(-1);
            }
            else
            {
                var currentWeekStartDate = triggerDate.AddDays(-(triggerDate.DayOfWeek - DayOfWeek.Monday));
                startDate = currentWeekStartDate.AddDays(-7);
                endDate = currentWeekStartDate.AddSeconds(-1);
            }
        }

        /// <summary>
        /// Determines whether the specified trigger date is valid.
        /// </summary>
        /// <param name="triggerDate">The trigger date.</param>
        /// <returns>
        /// Returns true if the specified trigger date is valid; otherwise, false.
        /// </returns>
        private static bool IsValidTriggerDate(string triggerDate)
        {
            return DateTime.TryParseExact(triggerDate, DateFormat.InputDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
        }

        /// <summary>
        /// Sets the emails.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns emails
        /// </returns>
        private static ICollection<string> SetEmails(string email)
        {
            return !string.IsNullOrWhiteSpace(email) ? email.Split(";".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList() : new List<string>();
        }

        #endregion
    }
}
