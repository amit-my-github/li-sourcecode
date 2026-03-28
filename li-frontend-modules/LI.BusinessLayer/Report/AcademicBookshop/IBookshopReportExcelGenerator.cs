using LI.Model.BusinessModel.Reports.AcademicBookshop;

namespace LI.BusinessLayer.Report.AcademicBookshop
{
    /// <summary>
    /// Bookshop report excel generator
    /// </summary>
    public interface IBookshopReportExcelGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="bookshopReportData">The bookshop report data.</param>
        /// <returns>
        /// Byte array of shop transaction report.
        /// </returns>
        byte[] GetReportData(BookshopReportData bookshopReportData);

        /// <summary>
        /// Gets the shop purchase report data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <param name="bookshopReportResponse">The bookshop report response.</param>
        /// <returns>
        /// Byte array of shop purchase report.
        /// </returns>
        byte[] GetShopPurchaseReportData(BookshopReportDataRequest bookshopReportDataRequest, BookshopReportResponse bookshopReportResponse);

        /// <summary>
        /// Gets the shop earning report data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <param name="bookshopReportResponse">The bookshop report response.</param>
        /// <returns>
        /// Byte array of shop earning report.
        /// </returns>
        byte[] GetShopEarningReportData(BookshopReportDataRequest bookshopReportDataRequest, BookshopReportResponse bookshopReportResponse);

        /// <summary>
        /// Gets the teacher questionnaire report data.
        /// </summary>
        /// <param name="bookshopReportData">The bookshop report data.</param>
        /// <returns>
        /// Byte array of teacher questionnaire report.
        /// </returns>
        byte[] GetTeacherQuestionnaireReportData(BookshopQuestionnaireReportData bookshopReportData);

        #endregion
    }
}
