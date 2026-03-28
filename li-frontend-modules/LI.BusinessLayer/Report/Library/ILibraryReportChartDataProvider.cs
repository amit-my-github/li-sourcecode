using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.Library
{
    /// <summary>
    /// Interface for the library report chart data provider.
    /// </summary>
    public interface ILibraryReportChartDataProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Library report data
        /// </returns>
        LibraryReportData GetChartData(Model.BusinessModel.Reports.Library.LibraryReportRequest request);

        /// <summary>
        /// Gets the shop purchases chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns Library report data</returns>
        LibraryReportData GetShopPurchasesChartData(Model.BusinessModel.Reports.Library.LibraryReportRequest request);

        #endregion
    }
}
