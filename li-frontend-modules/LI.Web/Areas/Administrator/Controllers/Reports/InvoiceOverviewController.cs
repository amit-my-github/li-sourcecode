using LI.Core.Common.Constants;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Reports;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using StructureMap;
using System.Web.Mvc;
using System.Web.SessionState;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Invoice overview controller class
    /// </summary>
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class InvoiceOverviewController : BaseController
    {

        #region Member variables

        /// <summary>
        /// The invoice overview report proxy
        /// </summary>
        private IInvoiceOverviewServiceProxy _invoiceOverviewService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the invoice overview service.
        /// </summary>
        /// <value>
        /// The invoice overview service.
        /// </value>
        public IInvoiceOverviewServiceProxy InvoiceOverviewService
        {
            get
            {
                return _invoiceOverviewService ?? (_invoiceOverviewService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IInvoiceOverviewServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _invoiceOverviewService = value; }
        }

        #endregion

        #region Action

        /// <summary>
        /// Default action method for invoice report list page.
        /// </summary>
        /// <returns>invoice overview report list</returns>
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        ///  Action method for display invoice report list page.
        /// </summary>
        /// <returns>Returns invoice list view </returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetInvoices(int startOffset)
        {
            var response = startOffset < 0 ? (InvoiceOverviewService.GetInvoiceReport(0)) : InvoiceOverviewService.GetInvoiceReport(startOffset);
            return Json(response, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Exports the specified invoice report item.
        /// </summary>
        /// <returns>Returns report list in format of excel</returns>
        [HttpGet]
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public FileResult Export()
        {
            var response = InvoiceOverviewService.Export();
            return File(response, Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), TextResources.InvoicesExportFilePrefix + ".xlsx");
        }

        #endregion

    }
}