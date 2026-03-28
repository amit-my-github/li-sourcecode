using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using System.Collections.Generic;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Academic bookshop report service proxy interface.
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface IBookshopReportServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="bookshopReportRequest">The bookshop report request.</param>
        /// <returns>
        /// Returns shop transaction report data.
        /// </returns>
        BookshopReportData GetReportData(BookshopTransactionReportRequest bookshopReportRequest);

        /// <summary>
        /// Gets the shop purchases chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns shop purchase chart data.
        /// </returns>
        BookshopReportResponse GetShopPurchasesChart(BookshopReportDataRequest request);

        /// <summary>
        /// Gets the shop earning chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns shop earning report data
        /// </returns>
        BookshopReportResponse GetShopEarningChart(BookshopReportDataRequest request);

        /// <summary>
        /// Sends the chart data.
        /// </summary>
        /// <param name="bookshopTransactionReportRequest">The bookshop transaction report request.</param>
        void SendChartData(BookshopTransactionReportRequest bookshopTransactionReportRequest);

        /// <summary>
        /// Sends the bookshop report data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        void SendBookshopReportData(BookshopReportDataRequest bookshopReportDataRequest);

        /// <summary>
        /// Sends the shop earning report data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        void SendShopEarnings(BookshopReportDataRequest bookshopReportDataRequest);

        /// <summary>
        /// Gets the teacher questionnaire report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns teacher questionnaire report data.
        /// </returns>
        BookshopQuestionnaireReportData GetTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest request);

        /// <summary>
        /// Sends the teacher questionnaire report data.
        /// </summary>
        /// <param name="request">The request.</param>
        void SendTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest request);

        /// <summary>
        /// Saves the transaction report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns schedule id
        /// </returns>
        long SaveTransactionReportExportSchedule(ReportExportScheduleData<BookshopTransactionReportRequest> request);

        /// <summary>
        /// Gets the shop transaction report export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns shop transaction report export schedules details
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<ReportExportScheduleData<BookshopTransactionReportResponse>> GetShopTransactionReportExportSchedules(int userId, string reportCode, string scheduledFor);

        /// <summary>
        /// Saves the export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns schedule id
        /// </returns>
        long SaveExportSchedule(ReportExportScheduleData<BookshopReportDataRequest> request);

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns export schedules details
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<ReportExportScheduleData<BookshopReportScheduleResponse>> GetExportSchedules(int userId, string reportCode, string scheduledFor);

        /// <summary>
        /// Saves the teacher questionnaire report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Int64
        /// </returns>
        long SaveBookTeacherQuestionnaireReportExportSchedule(ReportExportScheduleData<BookshopTeacherQuestionnaireReportRequest> request);
        /// <summary>
        /// Gets the shop teacher questionnaire report export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns i collection
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        ICollection<ReportExportScheduleData<BookshopTeacherQuestionnaireReportResponse>> GetTeacherQuestionnaireReportExportSchedules(int userId, string reportCode, string scheduledFor);
        #endregion
    }
}
