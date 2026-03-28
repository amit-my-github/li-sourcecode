using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.ProductOverview;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.ProductOverview;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// Product overview report controller.
    /// </summary>
    public class ProductOverviewReportController : BaseApiController
    {
        /// <summary>
        /// Gets the product overview details.
        /// </summary>
        /// <param name="productOverviewReportRequest">The product overview report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetProductOverviewDetails(ProductOverviewReportRequest productOverviewReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (productOverviewReportRequest != null)
                {
                    var productOverviewDataProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IProductOverviewDataProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = productOverviewDataProvider.GetProductOverviewDetails(productOverviewReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(productOverviewReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Exports the specified product overview report request.
        /// </summary>
        /// <param name="productOverviewReportRequest">The product overview report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Export(ProductOverviewReportRequest productOverviewReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (productOverviewReportRequest != null)
                {
                    var productOverviewReportSender = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IProductOverviewReportSender>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    productOverviewReportSender.Export(productOverviewReportRequest);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(productOverviewReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Exports the source access right change report.
        /// </summary>
        /// <param name="sourceAccessRightsChangeReportRequest">The source access rights change report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult ExportSourceAccessRightChangeReport(SourceAccessRightsChangeReportRequest sourceAccessRightsChangeReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (sourceAccessRightsChangeReportRequest != null)
                {
                    var productOverviewReportSender = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IProductOverviewReportSender>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    productOverviewReportSender.ExportSourceAccessRightChangeReport(sourceAccessRightsChangeReportRequest);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(sourceAccessRightsChangeReportRequest)));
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
        public IHttpActionResult SaveExportSchedule(ReportExportScheduleData<ProductOverviewReportRequest> request)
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
                    var response = reportExportScheduleManager.GetExportSchedules<ProductOverviewReportData>(userId, reportCode, scheduledFor);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(userId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
    }
}
