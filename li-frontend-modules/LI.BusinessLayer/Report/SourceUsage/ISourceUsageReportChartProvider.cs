using LI.Model.BusinessModel.Reports;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Source usage report chart provider interface.
    /// </summary>
    public interface ISourceUsageReportChartProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>Returns the chart data.</returns>
        SourceUsageReportData GetChart(SourceUsageReportRequest sourceUsageReportRequest);

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source usage report data
        /// </returns>
        SourceUsageReportData GetChartData(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request);

        /// <summary>
        /// Gets the drilldown data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>
        /// Returns the drill down data.
        /// </returns>
        SourceUsageReportData GetDrilldown(SourceUsageReportRequest sourceUsageReportRequest);

        /// <summary>
        /// Gets the total usages per segment report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the usages segment data
        /// </returns>
        ICollection<SegmentChartData> GetTotalUsagesPerSegmentReport(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request);
    }
}
