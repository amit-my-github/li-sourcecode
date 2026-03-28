using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.SourceUsage;
using LI.Model.BusinessModel.Reports;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// Source usage report controller.
    /// </summary>
    public class SourceUsageReportController : BaseApiController
    {
        /// <summary>
        /// Get chart data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetChart(SourceUsageReportRequest sourceUsageReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (sourceUsageReportRequest != null)
                {
                    var sourceUsageReportDataManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceUsageReportChartProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = sourceUsageReportDataManagement.GetChart(sourceUsageReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(sourceUsageReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Get chart data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetChartData(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest sourceUsageReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (sourceUsageReportRequest != null)
                {
                    var sourceUsageReportDataManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceUsageReportChartProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = sourceUsageReportDataManagement.GetChartData(sourceUsageReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(sourceUsageReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Get drill down data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetDrilldown(SourceUsageReportRequest sourceUsageReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (sourceUsageReportRequest != null)
                {
                    var sourceUsageReportDataManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceUsageReportChartProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = sourceUsageReportDataManagement.GetDrilldown(sourceUsageReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(sourceUsageReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the total usages per segment report.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns> Returns HTTP action result </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetTotalUsagesPerSegmentReport(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest sourceUsageReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (sourceUsageReportRequest != null)
                {
                    var sourceUsageReportChartProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceUsageReportChartProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = sourceUsageReportChartProvider.GetTotalUsagesPerSegmentReport(sourceUsageReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(sourceUsageReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sends the source usage report.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns> Returns HTTP action result </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SendSourceUsageReport(SourceUsageReportRequest sourceUsageReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (sourceUsageReportRequest != null)
                {
                    var sourceUsageReportExport = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceUsageReportExport>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    sourceUsageReportExport.SendSourceUsageReport(sourceUsageReportRequest);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(sourceUsageReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sends the chart data.
        /// </summary>
        /// <param name="sourceUsageReportRequest">The source usage report request.</param>
        /// <returns> Returns HTTP action result </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SendChartData(Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest sourceUsageReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (sourceUsageReportRequest != null)
                {
                    var sourceUsageReportSender = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceUsageReportSender>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    sourceUsageReportSender.SendChartData(sourceUsageReportRequest);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(sourceUsageReportRequest)));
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
        public IHttpActionResult SaveExportSchedule(ReportExportScheduleData<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportRequest> request)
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
                    var response = reportExportScheduleManager.GetExportSchedules<Model.BusinessModel.Reports.SourceUsage.SourceUsageReportResponse>(userId, reportCode, scheduledFor);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
    }
}
