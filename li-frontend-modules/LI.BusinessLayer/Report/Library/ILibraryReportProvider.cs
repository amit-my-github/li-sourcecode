using LI.Model.BusinessModel.Reports.Library;
using LibraryReportData = LI.Model.BusinessModel.Reports.LibraryReportData;

namespace LI.BusinessLayer.Report.Library
{
    /// <summary>
    /// Library report provider interface.
    /// </summary>
    public interface ILibraryReportProvider : IBusinessBase
    {
        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Library report data
        /// </returns>
        LibraryReportData GetChart(LibraryReportRequest request);

        /// <summary>
        /// Gets the shop purchases chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Library report data
        /// </returns>
        LibraryReportData GetShopPurchasesChart(LibraryReportRequest request);

        /// <summary>
        /// Gets the library book sales statistics.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library book sales statistics
        /// </returns>
        LibraryBookSalesStatisticsData GetLibraryBookSalesStatistics(LibraryBookSalesStatisticsReportRequest request);
    }
}
