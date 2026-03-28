using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Wolters kluwer collections report service proxy class
    /// </summary>
    public class WoltersKluwerCollectionsReportServiceProxy : ServiceProxyBase, IWoltersKluwerCollectionsReportsServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductOverviewReportServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public WoltersKluwerCollectionsReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/WoltersKluwerCollectionsReport/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the wolters kluwer collections details.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportRequest">The wolters kluwer collections report request.</param>
        /// <returns>
        /// Returns Wolters kluwer collections report response
        /// </returns>
        public WoltersKluwerCollectionsReportResponse GetWoltersKluwerCollectionsDetails(WoltersKluwerCollectionsReportRequest woltersKluwerCollectionsReportRequest)
        {
            return MakeRequest<WoltersKluwerCollectionsReportResponse, WoltersKluwerCollectionsReportRequest>("GetWoltersKluwerCollectionsDetails", ServiceRequestType.Post, woltersKluwerCollectionsReportRequest);
        }

        /// <summary>
        /// Exports the specified wolters kluwer collections report request.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportRequest">The wolters kluwer collections report request.</param>
        public void Export(WoltersKluwerCollectionsReportRequest woltersKluwerCollectionsReportRequest)
        {
            MakeRequest<object, WoltersKluwerCollectionsReportRequest>("Export", ServiceRequestType.Post, woltersKluwerCollectionsReportRequest);
        }

        /// <summary>
        /// Saves the export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns schedule id
        /// </returns>
        public long SaveExportSchedule(ReportExportScheduleData<WoltersKluwerCollectionsReportRequest> request)
        {
            return MakeRequest<long, ReportExportScheduleData<WoltersKluwerCollectionsReportRequest>>("SaveExportSchedule", ServiceRequestType.Post, request);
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
        public ICollection<ReportExportScheduleData<WoltersKluwerCollectionsReportData>> GetExportSchedules(int userId, string reportCode, string scheduledFor)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"reportCode", reportCode },
                {"scheduledFor", scheduledFor }
            };
            return GetRequest<ICollection<ReportExportScheduleData<WoltersKluwerCollectionsReportData>>>("GetExportSchedules", queryParam);
        }

        #endregion
    }
}
