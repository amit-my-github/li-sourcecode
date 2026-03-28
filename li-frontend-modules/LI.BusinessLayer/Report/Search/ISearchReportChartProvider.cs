using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.Search
{
    /// <summary>
    /// Interface for the search report chart provider.
    /// </summary>
    public interface ISearchReportChartProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        SearchReportData GetChartData(SearchReportRequest request);

        /// <summary>
        /// Gets the total searches per segment chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the search segment data
        /// </returns>
        ICollection<SegmentChartData> GetTotalSearchesPerSegmentChartData(SearchReportRequest request);

        /// <summary>
        /// Gets the frequent searches.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        SearchReportData GetFrequentSearches(SearchReportRequest request);

        /// <summary>
        /// Gets the search performance report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the search report data</returns>
        SearchReportData GetSearchPerformanceReport(SearchReportRequest request);

        #endregion
    }
}