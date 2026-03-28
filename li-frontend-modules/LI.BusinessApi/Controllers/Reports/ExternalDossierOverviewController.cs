using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using LI.Model.BusinessModel.Reports.Dossier;
using StructureMap;
using System.Globalization;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// Dossier overview controller class
    /// </summary>
    public class ExternalDossierOverviewController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the external dossiers.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult GetExternalDossiers(ExternalDossierReportRequest reportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (reportRequest != null)
                {
                    var dossierLayer = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IExternalDossierReportProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = dossierLayer.GetExternalDossiers(reportRequest);
                    return response != null ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(reportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult Export(ExternalDossierReportRequest reportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (reportRequest != null)
                {
                    var dossierReportProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IExternalDossierReportProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = dossierReportProvider.Export(reportRequest);
                    return response != null && response.Length > 0 ? (IHttpActionResult)Ok(response) : NotFound();
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(reportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Updates the approval status.
        /// </summary>
        /// <param name="reportRequest">The report request.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpPost]
        public IHttpActionResult UpdateApprovalStatus(ExternalDossierReportRequest reportRequest)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                if (reportRequest != null)
                {
                    var dossierReportProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IExternalDossierReportProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                    var response = dossierReportProvider.UpdateApprovalStatus(reportRequest);
                    return Ok(response);
                }
                return BadRequest(string.Format(CultureInfo.InvariantCulture, CustomResponseMessage.ParameterValueCannotBeNull, nameof(reportRequest)));
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}