using LI.Model.BusinessModel.Reports.ProductOverview;

namespace LI.BusinessLayer.Report.ProductOverview
{
    /// <summary>
    /// Product overview report excel generator interface.
    /// </summary>
    public interface IProductOverviewReportExcelGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the specified product overview report data.
        /// </summary>
        /// <param name="productOverviewReportResponse">The product overview report response.</param>
        /// <returns>
        /// Returns the byte array
        /// </returns>
        byte[] Generate(ProductOverviewReportResponse productOverviewReportResponse);

        #endregion
    }
}
