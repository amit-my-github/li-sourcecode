using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Search report service proxy class
    /// </summary>
    public class SearchReportServiceProxy : ServiceProxyBase, ISearchReportServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchReportServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public SearchReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/SearchReport/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the total searches report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        public SearchReportData GetTotalSearchesReport(SearchReportRequest request)
        {
            return MakeRequest<SearchReportData, SearchReportRequest>("GetTotalSearchesReport", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the total searches per segment report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the search segment data
        /// </returns>
        public ICollection<SegmentChartData> GetTotalSearchesPerSegmentReport(SearchReportRequest request)
        {
            return MakeRequest<ICollection<SegmentChartData>, SearchReportRequest>("GetTotalSearchesPerSegmentReport", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the frequent searches report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        public SearchReportData GetFrequentSearchesReport(SearchReportRequest request)
        {
            return MakeRequest<SearchReportData, SearchReportRequest>("GetFrequentSearchesReport", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the search performance report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the search report data</returns>
        public SearchReportData GetSearchPerformanceReport(SearchReportRequest request)
        {
            return MakeRequest<SearchReportData, SearchReportRequest>("GetSearchPerformanceReport", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Sends the search report.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendSearchReport(SearchReportRequest request)
        {
            MakeRequest<object, SearchReportRequest>("SendSearchReport", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Saves the export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns schedule id
        /// </returns>
        public long SaveExportSchedule(ReportExportScheduleData<SearchReportRequest> request)
        {
            return MakeRequest<long, ReportExportScheduleData<SearchReportRequest>>("SaveExportSchedule", ServiceRequestType.Post, request);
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
        public ICollection<ReportExportScheduleData<SearchReportResponse>> GetExportSchedules(int userId, string reportCode, string scheduledFor)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"reportCode", reportCode },
                {"scheduledFor", scheduledFor}
            };
            return GetRequest<ICollection<ReportExportScheduleData<SearchReportResponse>>>("GetExportSchedules", queryParam);
        }

        #endregion
    }
}
