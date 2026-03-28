using LI.Core.Common.Constants;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// Company admin report controller class
    /// </summary>
    /// <seealso cref="BaseController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.CompanyAdministrator })]
    public class CompanyAdminReportController : BaseController
    {
        /// <summary>
        /// Entry point for this controller.
        /// </summary>
        /// <returns>Returns view</returns>
        public ActionResult Index()
        {
            return View();
        }
    }
}
