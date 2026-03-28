using LI.Logging.Log4NetLogger;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using System;
using System.Globalization;
using System.Text;
using System.Web.Mvc;
using static System.FormattableString;

namespace LI.Web.Core.Attributes
{

    /// <summary>
    /// Academic Bookshop Authorization Attribute
    /// </summary>
    /// <seealso cref="AuthorizeAttribute" />
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class AcademicBookshopAuthorizationAttribute : AuthorizeAttribute
    {
        #region Methods

        /// <summary>
        /// Called when a process requests authorization.
        /// </summary>
        /// <param name="filterContext">The filter context, which encapsulates information for using <see cref="T:System.Web.Mvc.AuthorizeAttribute" />.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null) throw new ArgumentNullException(nameof(filterContext));
            if (!SessionManager.UserId.HasValue) return;
            if (CommonFunction.IsUniversityUser() || CommonFunction.IsAlumniCompanyUser()) return;
            var message = new StringBuilder("[UserId]: " + SessionManager.UserId + " forcefully logout. Unauthorized access detected.");
            message.Append(Invariant($"[Request URL]: {filterContext.HttpContext.Request.Url}"));
            ApplicationLogManager.Logger.Warn(message.ToString());
            var redirectUrl = string.Format(CultureInfo.InvariantCulture, "~/{0}?{1}=F", "usermenu/logoff", GeneralQueryStringKey.HomeLogOff);
            var isAjaxCall = string.Equals("XMLHttpRequest", filterContext.HttpContext.Request.Headers["x-requested-with"], StringComparison.OrdinalIgnoreCase);
            if (isAjaxCall)
            {
                var location = redirectUrl.Replace("~/", WebsiteUrlManager.WebsiteBaseAddress);
                filterContext.HttpContext.Response.Headers["Location"] = location;
                filterContext.Result = new HttpStatusCodeResult((int)System.Net.HttpStatusCode.Unauthorized);
                return;
            }
            filterContext.Result = new RedirectResult(redirectUrl);
        }
        
        #endregion
    }
}