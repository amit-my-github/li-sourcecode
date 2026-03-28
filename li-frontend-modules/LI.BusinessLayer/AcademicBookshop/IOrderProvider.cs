using LI.Model.BusinessModel.AcademicBookshop;
using LI.Model.BusinessModel.Reports.AcademicBookshop;

namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for Order provider class
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IOrderProvider : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Validates the order confirmation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Return status of order confirmation request</returns>
        string ValidateOrderConfirmation(OrderConfirmationRequest request);

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="bookshopReportRequest">The bookshop report request.</param>
        /// <returns>
        /// Returns shop transaction report data
        /// </returns>
        BookshopReportData GetBookshopTransactionReportData(BookshopTransactionReportRequest bookshopReportRequest);

        #endregion
    }
}