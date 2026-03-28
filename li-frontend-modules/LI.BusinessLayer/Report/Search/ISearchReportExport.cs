using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;

namespace LI.BusinessLayer.Report.Search
{
    /// <summary>
    /// Interface for the search report export
    /// </summary>
    public interface ISearchReportExport : IBusinessBase
    {
        /// <summary>
        /// Gets the chart data to export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// List of data for export
        /// </returns>
        ExportReport GetChartDataToExport(SearchReportRequest request);

        /// <summary>
        /// Gets the frequent searches to export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// List of data for export
        /// </returns>
        ExportReport GetFrequentSearchesToExport(SearchReportRequest request);

        /// <summary>
        /// Gets the total searches per segment chart data to export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// List of data for export
        /// </returns>
        ExportReport GetTotalSearchesPerSegmentChartDataToExport(SearchReportRequest request);

        /// <summary>
        /// Gets the search performance report to export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// List of data for export
        /// </returns>
        ExportReport GetSearchPerformanceReportToExport(SearchReportRequest request);

    }
}
