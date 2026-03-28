using LI.Model.BusinessModel.Reports.Library;

namespace LI.BusinessLayer.Report.Library
{
    /// <summary>
    /// Interface for the library report sender.
    /// </summary>
    public interface ILibraryReportSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the library book sales statistics.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendLibraryBookSalesStatistics(LibraryBookSalesStatisticsReportRequest request);

        /// <summary>
        /// Sends the report data.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendReportData(LibraryReportRequest request);

        /// <summary>
        /// Sends the total usage of library books report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendTotalUsageOfLibraryBooksReport(LibraryReportRequest request);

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

        /// <summary>
        /// Sends the shop purchase report.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendShopPurchaseReport(LibraryShopPurchaseReportRequest request);

        #endregion
    }
}
