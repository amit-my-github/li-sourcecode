using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Report.UserVisit;
using LI.Model.BusinessModel.Reports;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// User visit report controller
    /// </summary>
    /// <seealso cref="ApiController" />
    public class UserVisitReportController : BaseApiController
    {
        /// <summary>
        /// Get chart data.
        /// </summary>
        /// <param name="userVisitUsageReportRequest">The user visit usage report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetChart(UserVisitReportRequest userVisitUsageReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userVisitUsageReportRequest != null)
                {
                    var userVisitReportDataManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserVisitReportChartProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = userVisitReportDataManagement.GetChart(userVisitUsageReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userVisitUsageReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Get drill down data.
        /// </summary>
        /// <param name="userVisitUsageReportRequest">The application user visit report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetDrilldown(UserVisitReportRequest userVisitUsageReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userVisitUsageReportRequest != null)
                {
                    var userVisitReportDataManagement = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserVisitReportChartProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = userVisitReportDataManagement.GetDrilldown(userVisitUsageReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userVisitUsageReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Exports the specified user visit usage report request.
        /// </summary>
        /// <param name="userVisitUsageReportRequest">The user visit usage report request.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Export(UserVisitReportRequest userVisitUsageReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (userVisitUsageReportRequest != null)
                {
                    var userVisitReportExport = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IUserVisitReportExport>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = userVisitReportExport.Export(userVisitUsageReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(userVisitUsageReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
    }
}
