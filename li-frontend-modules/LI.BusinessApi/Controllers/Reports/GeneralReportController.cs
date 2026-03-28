using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Report.General;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// General report controller.
    /// </summary>
    public class GeneralReportController : BaseApiController
    {
        /// <summary>
        /// Get chart data.
        /// </summary>
        /// <param name="generalReportRequest">The general report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetChartData(Model.BusinessModel.Reports.GeneralReport.GeneralReportRequest generalReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (generalReportRequest != null)
                {
                    var generalReportChartProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IGeneralReportChartProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = generalReportChartProvider.GetChartData(generalReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(generalReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the company details for general report.
        /// </summary>
        /// <param name="generalReportRequest">The general report request.</param>
        /// <returns>
        /// Returns company details for general report
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetCompanyDetailsForGeneralReport(Model.BusinessModel.Reports.GeneralReport.GeneralReportRequest generalReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (generalReportRequest != null)
                {
                    var generalReportChartProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IGeneralReportChartProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = generalReportChartProvider.GetCompanyDetailsForGeneralReport(generalReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(generalReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the net promoter score chart data.
        /// </summary>
        /// <param name="generalReportRequest">The general report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetNetPromoterScoreChartData(Model.BusinessModel.Reports.GeneralReport.GeneralReportRequest generalReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (generalReportRequest != null)
                {
                    var generalReportChartProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IGeneralReportChartProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = generalReportChartProvider.GetNetPromoterScoreChartData(generalReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(generalReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the unique user visits chart data.
        /// </summary>
        /// <param name="generalReportRequest">The general report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetUniqueUserVisitsChartData(Model.BusinessModel.Reports.GeneralReport.GeneralReportRequest generalReportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (generalReportRequest != null)
                {
                    var generalReportChartProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IGeneralReportChartProvider>().SetParameter(new BusinessParameter { UiCultureCode = UiCultureCode });
                    var response = generalReportChartProvider.GetUniqueUserVisitsChartData(generalReportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(generalReportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

    }
}
