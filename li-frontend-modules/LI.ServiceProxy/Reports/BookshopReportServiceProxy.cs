using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Academic bookshop report service proxy.
    /// </summary>
    public class BookshopReportServiceProxy : ServiceProxyBase, IBookshopReportServiceProxy
    {
        #region Member variables

        /// <summary>
        /// The extended timeout
        /// </summary>
        private const double ExtendedTimeout = 120;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the general report service proxy class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public BookshopReportServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/BookshopReport/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="bookshopReportRequest">The bookshop report request.</param>
        /// <returns>
        /// Returns shop transaction report data.
        /// </returns>
        public BookshopReportData GetReportData(BookshopTransactionReportRequest bookshopReportRequest)
        {
            return MakeRequest<BookshopReportData, BookshopTransactionReportRequest>("GetReportData", ServiceRequestType.Post, bookshopReportRequest);
        }

        /// <summary>
        /// Gets the shop purchases chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns shop purchases report data
        /// </returns>
        public BookshopReportResponse GetShopPurchasesChart(BookshopReportDataRequest request)
        {
            return MakeRequest<BookshopReportResponse, BookshopReportDataRequest>("GetShopPurchaseReportData", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the shop earning chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns shop earning report data
        /// </returns>
        public BookshopReportResponse GetShopEarningChart(BookshopReportDataRequest request)
        {
            return MakeRequest<BookshopReportResponse, BookshopReportDataRequest>("GetShopEarningReportData", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Sends the chart data.
        /// </summary>
        /// <param name="bookshopTransactionReportRequest">The bookshop transaction report request.</param>
        public void SendChartData(BookshopTransactionReportRequest bookshopTransactionReportRequest)
        {
            MakeRequest<object, BookshopTransactionReportRequest>("SendChartData", ServiceRequestType.Post, bookshopTransactionReportRequest, ExtendedTimeout);
        }

        /// <summary>
        /// Sends the shop purchase report data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        public void SendBookshopReportData(BookshopReportDataRequest bookshopReportDataRequest)
        {
            MakeRequest<object, BookshopReportDataRequest>("SendBookshopReportData", ServiceRequestType.Post, bookshopReportDataRequest, ExtendedTimeout);
        }

        /// <summary>
        /// Sends the shop earnings.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        public void SendShopEarnings(BookshopReportDataRequest bookshopReportDataRequest)
        {
            MakeRequest<object, BookshopReportDataRequest>("SendShopEarnings", ServiceRequestType.Post, bookshopReportDataRequest, ExtendedTimeout);
        }

        /// <summary>
        /// Gets the teacher questionnaire report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns teacher questionnaire report data.
        /// </returns>
        public BookshopQuestionnaireReportData GetTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest request)
        {
            return MakeRequest<BookshopQuestionnaireReportData, BookshopTeacherQuestionnaireReportRequest>("GetTeacherQuestionnaireReportData", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Sends the teacher questionnaire report data.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SendTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest request)
        {
            MakeRequest<object, BookshopTeacherQuestionnaireReportRequest>("SendTeacherQuestionnaireReportData", ServiceRequestType.Post, request, ExtendedTimeout);
        }

        /// <summary>
        /// Saves the transaction report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns schedule id
        /// </returns>
        public long SaveTransactionReportExportSchedule(ReportExportScheduleData<BookshopTransactionReportRequest> request)
        {
            return MakeRequest<long, ReportExportScheduleData<BookshopTransactionReportRequest>>("SaveTransactionReportExportSchedule", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns export schedules details
        /// </returns>
        public ICollection<ReportExportScheduleData<BookshopTransactionReportResponse>> GetShopTransactionReportExportSchedules(int userId, string reportCode, string scheduledFor)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"reportCode", reportCode },
                {"scheduledFor", scheduledFor }
            };
            return GetRequest<ICollection<ReportExportScheduleData<BookshopTransactionReportResponse>>>("GetShopTransactionReportExportSchedules", queryParam);
        }

        /// <summary>
        /// Saves the export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns schedule id
        /// </returns>
        public long SaveExportSchedule(ReportExportScheduleData<BookshopReportDataRequest> request)
        {
            return MakeRequest<long, ReportExportScheduleData<BookshopReportDataRequest>>("SaveExportSchedule", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns export schedules details
        /// </returns>
        public ICollection<ReportExportScheduleData<BookshopReportScheduleResponse>> GetExportSchedules(int userId, string reportCode, string scheduledFor)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"reportCode", reportCode },
                {"scheduledFor", scheduledFor }
            };
            return GetRequest<ICollection<ReportExportScheduleData<BookshopReportScheduleResponse>>>("GetExportSchedules", queryParam);
        }

        /// <summary>
        /// Saves the teacher questionnaire report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Int64
        /// </returns>
        public long SaveBookTeacherQuestionnaireReportExportSchedule(ReportExportScheduleData<BookshopTeacherQuestionnaireReportRequest> request)
        {
            return MakeRequest<long, ReportExportScheduleData<BookshopTeacherQuestionnaireReportRequest>>("SaveTeacherQuestionnaireReportExportSchedule", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the teacher questionnaire report export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns i collection
        /// </returns>
        public ICollection<ReportExportScheduleData<BookshopTeacherQuestionnaireReportResponse>> GetTeacherQuestionnaireReportExportSchedules(int userId, string reportCode, string scheduledFor)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"reportCode", reportCode },
                {"scheduledFor", scheduledFor }
            };
            return GetRequest<ICollection<ReportExportScheduleData<BookshopTeacherQuestionnaireReportResponse>>>("GetTeacherQuestionnaireReportExportSchedules", queryParam);
        }

        #endregion
    }
}
