using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.ApplicationUsage
{
    /// <summary>
    /// Interface for application usage report export.
    /// </summary>
    public interface IApplicationUsageReportExport : IBusinessBase
    {
        /// <summary>
        /// Sends the application usage report.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        void SendApplicationUsageReport(ApplicationUsageReportRequest applicationUsageReportRequest);

        /// <summary>
        /// Sends the application usage report export.
        /// </summary>
        /// <param name="request">The request.</param>
        void Send(ApplicationUsageReportRequest request);
    }
}
