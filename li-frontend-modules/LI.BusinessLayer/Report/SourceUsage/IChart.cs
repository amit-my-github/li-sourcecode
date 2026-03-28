using LI.Model.BusinessModel.Reports;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.SourceUsage
{
    /// <summary>
    /// Interface for the chart.
    /// </summary>
    public interface IChart : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the old chart data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns data for generating chart
        /// </returns>
        SourceUsageReportData GetChartData(SourceUsageReportRequest requestData);

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source usage report data
        /// </returns>
        SourceUsageReportData GetChartData(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request);

        /// <summary>
        /// Gets the total usages per segment chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the usages segment data
        /// </returns>
        ICollection<SegmentChartData> GetTotalUsagesPerSegmentChartData(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request);

        #endregion
    }
}