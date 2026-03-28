using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Report.CatalogUsage;
using LI.Model.BusinessModel.Reports.CatalogUsage;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// Catalog usage report controller class
    /// </summary>
    public class CatalogUsageReportController : BaseApiController
    {
        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetChart(CatalogUsageReportRequest request)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (request != null)
                {
                    var catalogUsageReportChartProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICatalogUsageReportChartProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = catalogUsageReportChartProvider.GetChart(request);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(request)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Sends the catalog usage report data.
        /// </summary>
        /// <param name="catalogUsageReportRequest">The catalog usage report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult SendCatalogUsageReportData(CatalogUsageReportRequest catalogUsageReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (catalogUsageReportRequest != null)
                {
                    var catalogUsageReportSender = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICatalogUsageReportSender>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    catalogUsageReportSender.SendCatalogUsageReportData(catalogUsageReportRequest);
                    return Ok();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(catalogUsageReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }
    }
}
