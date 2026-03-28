using LI.Core.Common.Constants;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Reports
{
    /// <summary>
    /// LI admin report controller class
    /// </summary>
    /// <seealso cref="LIAdminReportController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LegalIntelligenceAdministrator })]
    public class LIAdminReportController : BaseController
    {
        #region Action

        /// <summary>
        /// Entry point for this controller.
        /// </summary>
        /// <returns>Returns view</returns>
        public ActionResult Index()
        {
            return View();
        }

        #endregion

    }
}