using LI.Model.BusinessModel.Reports;
using System.Collections.Generic;
using NewSourceUsageReportRequest = LI.Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Source usage report service proxy. 
    /// </summary>
    public interface ISourceUsageReportServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>Returns the drill down data.</returns>
        SourceUsageReportData GetChart(SourceUsageReportRequest sourceUsageReportRequest);

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>
        /// Returns Source usage report data
        /// </returns>
        SourceUsageReportData GetChartData(NewSourceUsageReportRequest sourceUsageReportRequest);

        /// <summary>
        /// Gets the drilldown data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns> Returns the drill down data.</returns>
        SourceUsageReportData GetDrilldown(SourceUsageReportRequest sourceUsageReportRequest);

        /// <summary>
        /// Gets the total usages per segment report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the usage segment data
        /// </returns>
        ICollection<SegmentChartData> GetTotalUsagesPerSegmentReport(NewSourceUsageReportRequest request);

        /// <summary>
        /// Sends the source usage report.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        void SendSourceUsageReport(SourceUsageReportRequest sourceUsageReportRequest);

        /// <summary>
        /// Sends the chart data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        void SendChartData(NewSourceUsageReportRequest sourceUsageReportRequest);

        /// <summary>
        /// Saves the export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns schedule id
        /// </returns>
        long SaveExportSchedule(ReportExportScheduleData<NewSourceUsageReportRequest> request);

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns export schedules details
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<ReportExportScheduleData<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportResponse>> GetExportSchedules(int userId, string reportCode, string scheduledFor);

        #endregion
    }
}   
