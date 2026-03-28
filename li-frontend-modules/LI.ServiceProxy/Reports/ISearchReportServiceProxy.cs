using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using System.Collections.Generic;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface for the search report service proxy.
    /// </summary>
    public interface ISearchReportServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the total searches report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        SearchReportData GetTotalSearchesReport(SearchReportRequest request);

        /// <summary>
        /// Gets the total searches per segment report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the search segment data
        /// </returns>
        ICollection<SegmentChartData> GetTotalSearchesPerSegmentReport(SearchReportRequest request);
        
        /// <summary>
        /// Gets the frequent searches report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        SearchReportData GetFrequentSearchesReport(SearchReportRequest request);

        /// <summary>
        /// Gets the search performance report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the search report data</returns>
        SearchReportData GetSearchPerformanceReport(SearchReportRequest request);

        /// <summary>
        /// Sends the search report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendSearchReport(SearchReportRequest request);

        /// <summary>
        /// Saves the export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns schedule id
        /// </returns>
        long SaveExportSchedule(ReportExportScheduleData<SearchReportRequest> request);

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns export schedule data
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<ReportExportScheduleData<SearchReportResponse>> GetExportSchedules(int userId, string reportCode, string scheduledFor);

        #endregion
    }
}
