using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.ProductOverview;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Product overview report service proxy.
    /// </summary>
    public class ProductOverviewReportServiceProxy : ServiceProxyBase, IProductOverviewReportServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ProductOverviewReportServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public ProductOverviewReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/ProductOverviewReport/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the product overview details.
        /// </summary>
        /// <param name="productOverviewReportRequest">The product overview report request.</param>
        /// <returns>
        /// Return product details
        /// </returns>
        public ProductOverviewReportResponse GetProductOverviewDetails(ProductOverviewReportRequest productOverviewReportRequest)
        {
            return MakeRequest<ProductOverviewReportResponse, ProductOverviewReportRequest>("GetProductOverviewDetails", ServiceRequestType.Post, productOverviewReportRequest);
        }

        /// <summary>
        /// Exports the specified product overview report request.
        /// </summary>
        /// <param name="productOverviewReportRequest">The product overview report request.</param>
        public void Export(ProductOverviewReportRequest productOverviewReportRequest)
        {
            MakeRequest<object, ProductOverviewReportRequest>("Export", ServiceRequestType.Post, productOverviewReportRequest);
        }

        /// <summary>
        /// Exports the source access right change report.
        /// </summary>
        /// <param name="sourceAccessRightsChangeReportRequest">The source access rights change report request.</param>
        public void ExportSourceAccessRightChangeReport(SourceAccessRightsChangeReportRequest sourceAccessRightsChangeReportRequest)
        {
            MakeRequest<object, SourceAccessRightsChangeReportRequest>("ExportSourceAccessRightChangeReport", ServiceRequestType.Post, sourceAccessRightsChangeReportRequest);
        }

        /// <summary>
        /// Saves the export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns schedule id
        /// </returns>
        public long SaveExportSchedule(ReportExportScheduleData<ProductOverviewReportRequest> request)
        {
            return MakeRequest<long, ReportExportScheduleData<ProductOverviewReportRequest>>("SaveExportSchedule", ServiceRequestType.Post, request);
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
        public ICollection<ReportExportScheduleData<ProductOverviewReportData>> GetExportSchedules(int userId, string reportCode, string scheduledFor)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"reportCode", reportCode },
                {"scheduledFor", scheduledFor }
            };
            return GetRequest<ICollection<ReportExportScheduleData<ProductOverviewReportData>>>("GetExportSchedules", queryParam);
        }

        #endregion
    }
}
