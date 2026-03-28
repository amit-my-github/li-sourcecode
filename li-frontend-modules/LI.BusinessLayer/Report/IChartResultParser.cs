using LI.Model.BusinessModel.Reports;
using LI.SolrClient.Results;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Interface for the chart result parser.
    /// </summary>
    public interface IChartResultParser : IBusinessBase
    {
        /// <summary>
        /// Parses the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// List of data for chart
        /// </returns>
        ApplicationUsageReportData Parse(SolrResult result, UsageReportRequest requestData);

        /// <summary>
        /// Parses the user visit.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns></returns>
        VisitUsageReportData ParseUserVisit(SolrResult result, UsageReportRequest requestData);

        /// <summary>
        /// Parses the user visit.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        VisitUsageReportData ParseUserVisit(SolrResult result, Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest request);

        /// <summary>
        /// Parses the source usage.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="isPublisher">The isPublisher bit.</param>
        /// <returns>
        /// List of data for chart
        /// </returns>
        SourceUsageReportData ParseSourceUsage(SolrResult result, UsageReportRequest requestData, bool isPublisher);

        /// <summary>
        /// Parses the source usage.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source usage report data
        /// </returns>
        SourceUsageReportData ParseSourceUsage(SolrResult result, Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest request);

        /// <summary>
        /// Parses drill down the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// List of data for chart
        /// </returns>
        ApplicationUsageReportData ParseDrilldown(SolrResult result, string reportPeriod);

        /// <summary>
        /// Parses source usage drill down the specified result.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="isPublisher">If Publisher then return true otherwise false</param>
        /// <returns>
        /// List of data for chart
        /// </returns>
        SourceUsageReportData ParseSourceUsageDrilldown(SolrResult result, string reportPeriod, bool isPublisher);

        /// <summary>
        /// Parses the user visit drilldown.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns></returns>
        VisitUsageReportData ParseUserVisitDrilldown(SolrResult result, string reportPeriod);

        /// <summary>
        /// Parses the segment report.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <returns>
        /// Returns the segment data
        /// </returns>
        ICollection<SegmentChartData> ParseSegmentReport(SolrResult result);

    }
}