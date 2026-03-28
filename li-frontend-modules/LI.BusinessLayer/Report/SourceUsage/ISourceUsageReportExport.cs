using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Source usage report export class.
    /// </summary>
    public interface ISourceUsageReportExport : IBusinessBase
    {
        /// <summary>
        /// Sends the source usage report.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        void SendSourceUsageReport(SourceUsageReportRequest sourceUsageReportRequest);

        /// <summary>
        /// Sends the specified source usage report.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        void Send(SourceUsageReportRequest sourceUsageReportRequest);
    }
}
