using LI.Logging.Log4NetLogger;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using static System.FormattableString;

namespace LI.Web.Core.Attributes
{
    /// <summary>
    /// Role authorization attribute class
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class RoleAuthorizationAttribute : AuthorizeAttribute
    {
        #region Properties

        /// <summary>
        /// Gets or sets the allowed roles.
        /// </summary>
        /// <value>
        /// The allowed roles.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public string[] AllowedRoles { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether restrict company admin.
        /// </summary>
        /// <value>
        ///   <c>true</c> if restrict company admin; otherwise, <c>false</c>.
        /// </value>
        public bool RestrictCompanyAdmin { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether restrict publisher admin.
        /// </summary>
        /// <value>
        /// true if publisher admin restrict otherwise false.
        /// </value>
        public bool RestrictPublisherAdmin { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether restrict nps admin.
        /// </summary>
        /// <value>
        /// true if Nps admin restrict otherwise false.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public bool RestrictNpsAdmin { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether restrict sales admin.
        /// </summary>
        /// <value>
        /// true if sales admin restrict otherwise false.
        /// </value>
        public bool RestrictSalesAdmin { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow all users access to library shop.
        /// </summary>
        /// <value>
        /// True if allow all users access to library shop otherwise false.
        /// </value>
        public bool AllowAllUsersAccessToLibraryShop { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Called when a process requests authorization.
        /// </summary>
        /// <param name="filterContext">The filter context, which encapsulates information for using <see cref="T:System.Web.Mvc.AuthorizeAttribute" />.</param>
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null) throw new ArgumentNullException(nameof(filterContext));
            if (!SessionManager.UserId.HasValue) return;
            var isAccessibleToRole = UserRoleManagement.IsAccessible(AllowedRoles.ToList());
            var isAccessibleToSpecificUser = UserRoleManagement.IsAccessibleToSpecificUser(RestrictPublisherAdmin, RestrictNpsAdmin, RestrictCompanyAdmin, RestrictSalesAdmin);
            if ((isAccessibleToRole && isAccessibleToSpecificUser)|| (AllowAllUsersAccessToLibraryShop && SessionManager.AllowAllUsersAccessToLibraryShop)) return;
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