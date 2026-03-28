using LI.Model.BusinessModel.Reports.AcademicBookshop;

namespace LI.BusinessLayer.Report.AcademicBookshop
{
    /// <summary>
    /// Bookshop chart data provider interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IBookshopChartDataProvider : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Gets the shop purchase report data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <returns>
        /// Returns shop purchase report data
        /// </returns>
        BookshopReportResponse GetShopPurchaseReportData(BookshopReportDataRequest bookshopReportDataRequest);

        /// <summary>
        /// Gets the shop earning report data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <returns>
        /// Returns shop earning report data
        /// </returns>
        BookshopReportResponse GetShopEarningReportData(BookshopReportDataRequest bookshopReportDataRequest);

        #endregion

    }
}
