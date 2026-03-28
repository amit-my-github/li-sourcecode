using LI.Model.BusinessModel.Reports.AcademicBookshop;

namespace LI.BusinessLayer.Report.AcademicBookshop
{
    /// <summary>
    /// Bookshop report sender interface.
    /// </summary>
    public interface IBookshopReportSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the chart data.
        /// </summary>
        /// <param name="bookshopTransactionReportRequest">The bookshop transaction report request.</param>
        void SendChartData(BookshopTransactionReportRequest bookshopTransactionReportRequest);

        /// <summary>
        /// Sends the specified bookshop report request.
        /// </summary>
        /// <param name="bookshopReportRequest">The bookshop report request.</param>
        void Send(BookshopReportRequest bookshopReportRequest);

        /// <summary>
        /// Sends the bookshop report data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        void SendBookshopReportData(BookshopReportDataRequest bookshopReportDataRequest);

        /// <summary>
        /// Sends the shop purchase report.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        void SendShopPurchaseReport(BookshopReportDataRequest bookshopReportDataRequest);

        /// <summary>
        /// Sends the shop earning report.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        void SendShopEarningReport(BookshopReportDataRequest bookshopReportDataRequest);

        /// <summary>
        /// Sends the teacher questionnaire report data.
        /// </summary>
        /// <param name="bookshopTeacherQuestionnaireReportRequest">The bookshop teacher questionnaire report request.</param>
        void SendTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest bookshopTeacherQuestionnaireReportRequest);

        /// <summary>
        /// Sends the teacher questionnaire report.
        /// </summary>
        /// <param name="bookshopReportRequest">The bookshop report request.</param>
        void SendTeacherQuestionnaireReport(BookshopReportRequest bookshopReportRequest);

        #endregion
    }
}
