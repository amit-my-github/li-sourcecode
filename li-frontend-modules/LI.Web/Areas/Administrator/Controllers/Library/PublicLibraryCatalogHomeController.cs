using LI.Core.Common.Constants;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.Controllers.Library
{
    /// <summary>
    /// Public library catalog home controller class
    /// </summary>
    /// <seealso cref="PublicLibraryCatalogHomeController" />
    [RoleAuthorization(AllowedRoles = new[] { UserRole.LibraryCatalogPublicPageAdministrator })]
    public class PublicLibraryCatalogHomeController : BaseController
    {
        /// <summary>
        /// Entry point for this controller.
        /// </summary>
        /// <returns>
        /// Returns the View
        /// </returns>
        public ActionResult Index()
        {
            ViewBag.PublicLibraryCatalogAdmin = true;
            return View();
        }
    }
}