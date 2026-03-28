using LI.Model.BusinessModel.Reports.Library;
using LibraryReportData = LI.Model.BusinessModel.Reports.LibraryReportData;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface library report service proxy. 
    /// </summary>
    public interface ILibraryReportServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library report data
        /// </returns>
        LibraryReportData GetChart(LibraryReportRequest request);

        /// <summary>
        /// Gets the shop purchases chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns library report data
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

        /// <summary>
        /// Sends the report data.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendReportData(LibraryReportRequest request);

        /// <summary>
        /// Sends the library book sales statistics report data.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendLibraryBookSalesStatisticsReportData(LibraryBookSalesStatisticsReportRequest request);

        /// <summary>
        /// Sends the shop purchases.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendShopPurchases(LibraryShopPurchaseReportRequest request);

        #endregion
    }
}
