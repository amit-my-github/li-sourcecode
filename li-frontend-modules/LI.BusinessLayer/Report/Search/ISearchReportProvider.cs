using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.Search
{
    /// <summary>
    /// Interface for the search report provider.
    /// </summary>
    public interface ISearchReportProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the total searches report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        SearchReportData GetTotalSearchesReport(SearchReportRequest request);

        /// <summary>
        /// Gets the total searches per segment report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the search segment data
        /// </returns>
        ICollection<SegmentChartData> GetTotalSearchesPerSegmentReport(SearchReportRequest request);

        /// <summary>
        /// Gets the frequent searches report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Search report data
        /// </returns>
        SearchReportData GetFrequentSearchesReport(SearchReportRequest request);

        /// <summary>
        /// Gets the search performance report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the search report data</returns>
        SearchReportData GetSearchPerformanceReport(SearchReportRequest request);

        #endregion
    }
}
