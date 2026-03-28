using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Report.ApplicationUsage;
using LI.Model.BusinessModel.Reports;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// Application usage report controller class.
    /// </summary>
    public class ApplicationUsageReportController : BaseApiController
    {
        /// <summary>
        /// Get chart data.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetChart(ApplicationUsageReportRequest applicationUsageReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (applicationUsageReportRequest != null)
                {
                    var applicationUsageReportDataManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IApplicationUsageReportChartProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = applicationUsageReportDataManagement.GetChart(applicationUsageReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(applicationUsageReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Get drill down data.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetDrilldown(ApplicationUsageReportRequest applicationUsageReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (applicationUsageReportRequest != null)
                {
                    var applicationUsageReportDataManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IApplicationUsageReportChartProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = applicationUsageReportDataManagement.GetDrilldown(applicationUsageReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(applicationUsageReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sends the application usage report.
        /// </summary>
        /// <param name="applicationUsageReportRequest">The application usage report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SendApplicationUsageReport(ApplicationUsageReportRequest applicationUsageReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (applicationUsageReportRequest != null)
                {
                    var applicationUsageReportExport = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IApplicationUsageReportExport>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    applicationUsageReportExport.SendApplicationUsageReport(applicationUsageReportRequest);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(applicationUsageReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

    }
}
