using LI.Data.Entity;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report.Search
{
    /// <summary>
    /// Interface of Excel generator.
    /// </summary>
    public interface IExcelGenerator : IBusinessBase
    {
        /// <summary>
        /// Exports the specified application usage report request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The exportreport data.</param>
        /// <param name="searchType">The search type.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] Export(SearchReportRequest request, ExportReport exportReportData, ICollection<SearchType> searchType);

        /// <summary>
        /// Exports the frequent searches.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] ExportFrequentSearches(SearchReportRequest request, ExportReport exportReportData);

        /// <summary>
        /// Exports the search performance.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] ExportSearchPerformance(SearchReportRequest request, ExportReport exportReportData);

        /// <summary>
        /// Exports the total searches per segment.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="exportReportData">The export report data.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] ExportTotalSearchesPerSegment(SearchReportRequest request, ExportReport exportReportData);
    }
}
