using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.ProductOverview;
using System.Collections.Generic;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Product overview report service proxy interface.
    /// </summary>
    public interface IProductOverviewReportServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the product overview details.
        /// </summary>
        /// <param name="productOverviewReportRequest">The product overview report request.</param>
        /// <returns>
        /// Return product details
        /// </returns>
        ProductOverviewReportResponse GetProductOverviewDetails(ProductOverviewReportRequest productOverviewReportRequest);

        /// <summary>
        /// Exports the specified product overview report request.
        /// </summary>
        /// <param name="productOverviewReportRequest">The product overview report request.</param>
        void Export(ProductOverviewReportRequest productOverviewReportRequest);

        /// <summary>
        /// Exports the source access right change report.
        /// </summary>
        /// <param name="sourceAccessRightsChangeReportRequest">The source access rights change report request.</param>
        void ExportSourceAccessRightChangeReport(SourceAccessRightsChangeReportRequest sourceAccessRightsChangeReportRequest);

        /// <summary>
        /// Saves the export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns schedule id
        /// </returns>
        long SaveExportSchedule(ReportExportScheduleData<ProductOverviewReportRequest> request);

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
        ICollection<ReportExportScheduleData<ProductOverviewReportData>> GetExportSchedules(int userId, string reportCode, string scheduledFor);

        #endregion
    }
}
