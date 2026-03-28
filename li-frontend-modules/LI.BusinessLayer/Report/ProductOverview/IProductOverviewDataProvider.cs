using LI.Model.BusinessModel.Reports.ProductOverview;

namespace LI.BusinessLayer.Report.ProductOverview
{
    /// <summary>
    /// Product overview data provider interface class.
    /// </summary>
    public interface IProductOverviewDataProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the product overview details.
        /// </summary>
        /// <param name="productOverviewReportRequest">The product overview report request.</param>
        /// <returns>
        /// Returns product details.
        /// </returns>
        ProductOverviewReportResponse GetProductOverviewDetails(ProductOverviewReportRequest productOverviewReportRequest);

        #endregion
    }
}
