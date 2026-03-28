using LI.Model.BusinessModel.Reports.Library;
using System.Data;

namespace LI.BusinessLayer.Report.Library
{
    /// <summary>
    /// Interface for the library report data provider.
    /// </summary>
    public interface ILibraryReportDataProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the shop purchases.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns data set of shop purchases
        /// </returns>
        DataSet GetShopPurchases(LibraryShopPurchaseReportRequest request);

        #endregion
    }
}
