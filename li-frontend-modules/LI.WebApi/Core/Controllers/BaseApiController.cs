using LI.WebApi.Core.Common;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Extensions;
using LI.WebApi.Core.Filters;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;

namespace LI.WebApi.Core.Controllers
{
    /// <summary>
    /// Base API controller class
    /// </summary>
    [RequireHttps]
    public class BaseApiController : ApiController
    {
        #region Properties

        /// <summary>
        /// Gets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        public string SubSiteCode
        {
            get { return GetSubSiteCode(); }
        }

        /// <summary>
        /// Gets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId
        {
            get { return GetUserId(); }
        }

        /// <summary>
        /// Gets the user roles.
        /// </summary>
        /// <value>
        /// The user roles.
        /// </value>
        public ICollection<string> UserRoles
        {
            get { return GetUserRoles(); }
        }

        /// <summary>
        /// Gets the culture code.
        /// </summary>
        /// <value>
        /// The culture code.
        /// </value>
        public string CultureCode
        {
            get { return GetCultureCode(); }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sub site code.
        /// </summary>
        /// <returns>
        /// Returns sub site code
        /// </returns>
        private string GetSubSiteCode()
        {
            var subSiteCode = Request.GetHeader(Headers.SubSiteCode);
            return SubSiteManager.GetSubSiteCode(subSiteCode);
        }

        /// <summary>
        /// Gets the user identifier.
        /// </summary>
        /// <returns>
        /// Returns user identifier
        /// </returns>
        private int GetUserId()
        {
            var principal = Request.GetRequestContext().Principal as ClaimsPrincipal;
            return principal.GetUserId();
        }

        /// <summary>
        /// Gets the user roles.
        /// </summary>
        /// <returns>
        /// Returns user roles
        /// </returns>
        private List<string> GetUserRoles()
        {
            var principal = Request.GetRequestContext().Principal as ClaimsPrincipal;
            return principal.GetRoles();
        }

        /// <summary>
        /// Gets the culture code.
        /// </summary>
        /// <returns>
        /// Returns culture code
        /// </returns>
        private string GetCultureCode()
        {
            var cultureCode = Request.GetHeader(Headers.Language);
            return CultureManager.GetCultureCode(cultureCode);
        }

        #endregion

    }
}