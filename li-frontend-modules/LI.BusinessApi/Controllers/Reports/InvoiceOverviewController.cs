using LI.BusinessApi.Common;
using LI.BusinessApi.Infrastructure;
using LI.BusinessLayer;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Extensions;
using LI.BusinessLayer.Ioc;
using StructureMap;
using System.Web.Http;

namespace LI.BusinessApi.Controllers.Reports
{
    /// <summary>
    /// Invoice overview controller class
    /// </summary>
    public class InvoiceOverviewController : BaseApiController
    {
        #region Methods

        /// <summary>
        /// Gets the invoices.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult GetInvoices(int startOffset)
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var invoiceDetail = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IInvoiceReportProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = invoiceDetail.GetReport(startOffset);
                return Ok(response);
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        /// <summary>
        /// Exports the specified report request.
        /// </summary>
        /// <returns>
        /// Returns HTTP action result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "System.Web.Http.ApiController.BadRequest(System.String)")]
        [HttpGet]
        public IHttpActionResult Export()
        {
            if (!string.IsNullOrWhiteSpace(SubSiteCode))
            {
                var invoiceProvider = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IInvoiceReportProvider>().SetParameter(new BusinessParameter {UiCultureCode = UiCultureCode});
                var response = invoiceProvider.Export();
                return response != null ? (IHttpActionResult)Ok(response) : NotFound();
            }
            return BadRequest(CustomResponseMessage.NullSiteCode);
        }

        #endregion
    }
}