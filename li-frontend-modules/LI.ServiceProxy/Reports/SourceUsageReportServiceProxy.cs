using LI.Model.BusinessModel.Reports;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Source usage report service proxy.
    /// </summary>
    public class SourceUsageReportServiceProxy : ServiceProxyBase, ISourceUsageReportServiceProxy
    {
        #region Member variables

        /// <summary>
        /// The extended timeout
        /// </summary>
        private const double ExtendedTimeout = 120;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the source usage report service proxy class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public SourceUsageReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/SourceUsageReport/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>Returns the drill down data.</returns>
        public SourceUsageReportData GetChart(SourceUsageReportRequest sourceUsageReportRequest)
        {
            return MakeRequest<SourceUsageReportData, SourceUsageReportRequest>("GetChart", ServiceRequestType.Post, sourceUsageReportRequest, ExtendedTimeout);
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>Returns the drill down data.</returns>
        public SourceUsageReportData GetChartData(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest sourceUsageReportRequest)
        {
            return MakeRequest<SourceUsageReportData, Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>("GetChartData", ServiceRequestType.Post, sourceUsageReportRequest, ExtendedTimeout);
        }

        /// <summary>
        /// Gets the drilldown data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>Returns the drill down data.</returns>
        public SourceUsageReportData GetDrilldown(SourceUsageReportRequest sourceUsageReportRequest)
        {
            return MakeRequest<SourceUsageReportData, SourceUsageReportRequest>("GetDrilldown", ServiceRequestType.Post, sourceUsageReportRequest, ExtendedTimeout);
        }

        /// <summary>
        /// Gets the total usages per segment report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the usage segment data
        /// </returns>
        public ICollection<SegmentChartData> GetTotalUsagesPerSegmentReport(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request)
        {
            return MakeRequest<ICollection<SegmentChartData>, Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>("GetTotalUsagesPerSegmentReport", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Sends the source usage report.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        public void SendSourceUsageReport(SourceUsageReportRequest sourceUsageReportRequest)
        {
            MakeRequest<object, SourceUsageReportRequest>("SendSourceUsageReport", ServiceRequestType.Post, sourceUsageReportRequest, ExtendedTimeout);
        }

        /// <summary>
        /// Sends the chart data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        public void SendChartData(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest sourceUsageReportRequest)
        {
            MakeRequest<object, Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>("SendChartData", ServiceRequestType.Post, sourceUsageReportRequest, ExtendedTimeout);
        }

        /// <summary>
        /// Saves the export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns schedule id
        /// </returns>
        public long SaveExportSchedule(ReportExportScheduleData<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest> request)
        {
            return MakeRequest<long, ReportExportScheduleData<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest>>("SaveExportSchedule", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns export schedules details
        /// </returns>
        public ICollection<ReportExportScheduleData<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportResponse>> GetExportSchedules(int userId, string reportCode, string scheduledFor)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"reportCode", reportCode },
                {"scheduledFor", scheduledFor }
            };
            return GetRequest<ICollection<ReportExportScheduleData<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportResponse>>>("GetExportSchedules", queryParam);
        }

        #endregion
    }
}
