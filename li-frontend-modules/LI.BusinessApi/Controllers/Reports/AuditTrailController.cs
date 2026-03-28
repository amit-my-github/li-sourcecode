using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.BusinessLayer.Report.AuditTrail;
using LI.Model.BusinessModel.Reports.AuditTrail;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// Audit trail controller class
    /// </summary>
    public class AuditTrailController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the report.
        /// </summary>
        /// <param name="auditTrailRequest">The audit trail request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetReport(AuditTrailRequest auditTrailRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (auditTrailRequest != null)
                {
                    var auditTrail = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IReportProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = auditTrail.GetReport(auditTrailRequest);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(auditTrailRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Exports the specified audit trail request.
        /// </summary>
        /// <param name="auditTrailRequest">The audit trail request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Export(AuditTrailRequest auditTrailRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (auditTrailRequest != null)
                {
                    var reportProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IExporter>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = reportProvider.Export(auditTrailRequest);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(auditTrailRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetChartData([FromBody]int companyId)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (companyId > 0)
                {
                    var reportProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IReportProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = reportProvider.GetChartData(companyId);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueMustBeGreaterThanZero, nameof(companyId)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}
