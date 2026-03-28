using LI.Core.Common.Constants;
using LI.Core.Extensions;
using System.Collections.Generic;
using System.Linq;

namespace LI.Web.Core.General
{
    /// <summary>
    /// User role management class
    /// </summary>
    public static class UserRoleManagement
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified allowed roles is accessible.
        /// </summary>
        /// <param name="allowedRoles">The allowed roles.</param>
        /// <returns>Returns true if valid role; otherwise false.</returns>
        public static bool IsAccessible(ICollection<string> allowedRoles)
        {
            if (allowedRoles.HasItem())
            {
                var userRoles = SessionManager.UserRoles;
                return userRoles != null && allowedRoles != null && allowedRoles.Any(x => userRoles.IndexOf(x) > -1);
            }
            return false;
        }

        /// <summary>
        /// Determines whether is accessible to specific user.
        /// </summary>
        /// <param name="restrictPublisherAdmin">if set to <c>true</c> to restrict publisher admin.</param>
        /// <param name="restrictNpsAdmin">if set to <c>true</c> to restrict NPS admin.</param>
        /// <param name="restrictCompanyAdmin">if set to <c>true</c> to restrict company admin.</param>
        /// <param name="restrictSalesAdmin">if set to <c>true</c> restrict sales admin.</param>
        /// <returns>
        ///   <c>true</c> if is accessible to specific user; otherwise, <c>false</c>.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        public static bool IsAccessibleToSpecificUser(bool restrictPublisherAdmin, bool restrictNpsAdmin, bool restrictCompanyAdmin, bool restrictSalesAdmin)
        {
            var allowPublisherAdmin = restrictPublisherAdmin && SessionManager.IsPublisherLogOn.HasValue && SessionManager.IsPublisherLogOn.Value && SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator);
            var allowNpsAdmin = restrictNpsAdmin && SessionManager.UserRoles != null && !SessionManager.IsAllowNpsDashboardToCompanyAdmin && SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator);
            var isCompanyAdminOnly = restrictCompanyAdmin && SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator) && (SessionManager.IsPublisherLogOn == null || !SessionManager.IsPublisherLogOn.Value);
            var allowSalesAdmin = restrictSalesAdmin && SessionManager.UserRoles != null && SessionManager.UserRoles.Contains(UserRole.SalesAdministrator) && AllowAdminToAccessSalesRole();
            return !allowPublisherAdmin && !allowNpsAdmin && !isCompanyAdminOnly && !allowSalesAdmin;
        }

        /// <summary>
        /// Determines whether the specified role is accessible only one role.
        /// </summary>
        /// <param name="role">The role.</param>
        /// <param name="includePublisherLogOnWithRole">if set to <c>true</c> include publisher log on with role.</param>
        /// <returns>
        ///   <c>true</c> if the specified role is accessible only one role; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsAccessibleOnlyOneRole(string role, bool includePublisherLogOnWithRole)
        {
            var isRoleExist = false;
            if (!string.IsNullOrWhiteSpace(role) && SessionManager.UserRoles != null && SessionManager.UserRoles.Count == 2)
            {
                isRoleExist = SessionManager.UserRoles.Contains(role) && (includePublisherLogOnWithRole ? SessionManager.IsPublisherLogOn.HasValue && SessionManager.IsPublisherLogOn.Value : !(SessionManager.IsPublisherLogOn.HasValue && SessionManager.IsPublisherLogOn.Value));
            }
            return isRoleExist;
        }

        /// <summary>
        /// Allows the admin to access sales reports.
        /// </summary>
        /// <returns>
        /// Returns Boolean
        /// </returns>
        private static bool AllowAdminToAccessSalesRole()
        {
            var allow = IsAccessible(new List<string>
            {
                UserRole.InternalContentAdministrator,UserRole.ExternalContentManager,
                UserRole.DigibiebShopAdministrator, UserRole.LibraryCatalogAdministrator, UserRole.PublisherShopAdministrator, UserRole.LibraryCatalogPublicPageAdministrator
            });
            if (SessionManager.UserRoles.Contains(UserRole.LegalIntelligenceAdministrator) || (SessionManager.UserRoles.Contains(UserRole.CompanyAdministrator) && (SessionManager.IsPublisherLogOn == null || !SessionManager.IsPublisherLogOn.Value)))
            {
                allow = false;
            }
            return allow;
        }

        #endregion
    }
}