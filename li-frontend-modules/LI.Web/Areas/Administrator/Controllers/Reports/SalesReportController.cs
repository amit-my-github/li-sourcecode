using LI.Core.Common.Constants;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Sales report controller class
    /// </summary>
    /// <seealso cref="SalesReportController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.SalesAdministrator }, RestrictSalesAdmin = true)]
    public class SalesReportController : BaseController
    {

        /// <summary>
        /// Entry point for this controller.
        /// </summary>
        /// <returns>
        /// Returns view
        /// </returns>
        public ActionResult Index()
        {
            return View();
        }
    }
}