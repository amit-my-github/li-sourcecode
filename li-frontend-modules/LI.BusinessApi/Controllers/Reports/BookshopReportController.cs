using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.AcademicBookshop;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.AcademicBookshop;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// Bookshop report controller.
    /// </summary>
    public class BookshopReportController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <param name="bookshopReportRequest">The bookshop report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetReportData(BookshopTransactionReportRequest bookshopReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (bookshopReportRequest != null)
                {
                    var orderProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IOrderProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = orderProvider.GetBookshopTransactionReportData(bookshopReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(bookshopReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the shop purchase report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetShopPurchaseReportData(BookshopReportDataRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var bookshopChartDataProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookshopChartDataProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = bookshopChartDataProvider.GetShopPurchaseReportData(request);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the shop earning report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetShopEarningReportData(BookshopReportDataRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var bookshopChartDataProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookshopChartDataProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = bookshopChartDataProvider.GetShopEarningReportData(request);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sends the chart data.
        /// </summary>
        /// <param name="bookshopTransactionReportRequest">The bookshop transaction report request.</param>
        /// <returns> Returns HTTP action result </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SendChartData(BookshopTransactionReportRequest bookshopTransactionReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (bookshopTransactionReportRequest != null)
                {
                    var bookshopReportSender = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookshopReportSender>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    bookshopReportSender.SendChartData(bookshopTransactionReportRequest);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(bookshopTransactionReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sends the bookshop report data.
        /// </summary>
        /// <param name="bookshopReportDataRequest">The bookshop report data request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SendBookshopReportData(BookshopReportDataRequest bookshopReportDataRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (bookshopReportDataRequest != null)
                {
                    var bookshopReportSender = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookshopReportSender>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    bookshopReportSender.SendBookshopReportData(bookshopReportDataRequest);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(bookshopReportDataRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the teacher questionnaire report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var bookshopReportDataProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookshopReportDataProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = bookshopReportDataProvider.GetTeacherQuestionnaireReportData(request);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sends the teacher questionnaire report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SendTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var bookshopReportSender = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IBookshopReportSender>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    bookshopReportSender.SendTeacherQuestionnaireReportData(request);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the transaction report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveTransactionReportExportSchedule(ReportExportScheduleData<BookshopTransactionReportRequest> request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var reportExportScheduleManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IReportExportScheduleManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = reportExportScheduleManager.SaveExportSchedule(request);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the shop transaction report export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetShopTransactionReportExportSchedules(int userId, string reportCode, string scheduledFor)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var reportExportScheduleManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IReportExportScheduleManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = reportExportScheduleManager.GetExportSchedules<BookshopTransactionReportResponse>(userId, reportCode, scheduledFor);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveExportSchedule(ReportExportScheduleData<BookshopReportDataRequest> request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var reportExportScheduleManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IReportExportScheduleManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = reportExportScheduleManager.SaveExportSchedule(request);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        public IHttpActionResult GetExportSchedules(int userId, string reportCode, string scheduledFor)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var reportExportScheduleManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IReportExportScheduleManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = reportExportScheduleManager.GetExportSchedules<BookshopReportScheduleResponse>(userId, reportCode, scheduledFor);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Saves the teacher questionnaire report export schedule.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns i HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SaveTeacherQuestionnaireReportExportSchedule(ReportExportScheduleData<BookshopTeacherQuestionnaireReportRequest> request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var reportExportScheduleManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IReportExportScheduleManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = reportExportScheduleManager.SaveExportSchedule(request);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the  teacher questionnaire report export schedules.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="reportCode">The report code.</param>
        /// <param name="scheduledFor">The scheduled for.</param>
        /// <returns>
        /// Returns i HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]

        public IHttpActionResult GetTeacherQuestionnaireReportExportSchedules(int userId, string reportCode, string scheduledFor)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userId > 0)
                {
                    var reportExportScheduleManager = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IReportExportScheduleManager>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = reportExportScheduleManager.GetExportSchedules<BookshopTeacherQuestionnaireReportResponse>(userId, reportCode, scheduledFor);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
