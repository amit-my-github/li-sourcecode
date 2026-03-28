using LI.Model.BusinessModel.Reports.Library;
using System.Data;
using LibraryReportData = LI.Model.BusinessModel.Reports.LibraryReportData;

namespace LI.BusinessLayer.Report.Library
{
	/// <summary>
	/// Library report excel generator
	/// </summary>
	public interface ILibraryReportExcelGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="libraryBookSalesStatistics">The library book sales statistics.</param>
        /// <returns>
        /// Returns byte array of library book sales statistics.
        /// </returns>
        byte[] GetReportData(DataSet libraryBookSalesStatistics);

		/// <summary>
		/// Exports the total usage.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <param name="libraryReportData">The library report data.</param>
		/// <returns>
		/// Returns byte array of library book total usage.
		/// </returns>
		byte[] ExportTotalUsage(LibraryReportRequest request, LibraryReportData libraryReportData);

		/// <summary>
		/// Exports the shop purchases.
		/// </summary>
		/// <param name="shopPurchases">The shop purchases.</param>
		/// <returns>
		/// Returns byte array of shop purchases.
		/// </returns>
		byte[] ExportShopPurchases(DataSet shopPurchases);

        #endregion
    }
}
