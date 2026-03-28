using LI.Resources.Localization;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Extensions;
using LI.WebApi.Core.Security;
using StructureMap;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace LI.WebApi.Core.Attributes
{
    /// <summary>
    /// Default authorization attribute class
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class DefaultAuthorizationAttribute : AuthorizeAttribute
    {
        #region Member variables

        /// <summary>
        /// The client authentication
        /// </summary>
        private static IClientAuthentication _clientAuthentication;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether allow anonymous.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow anonymous; otherwise, <c>false</c>.
        /// </value>
        public bool AllowAnonymous { get; set; }

        /// <summary>
        /// Gets the client authentication service.
        /// </summary>
        /// <value>
        /// The client authentication service.
        /// </value>
        public static IClientAuthentication ClientAuthenticationService
        {
            get { return _clientAuthentication ?? ObjectFactory.Container.GetInstance<IClientAuthentication>(); }
            set { _clientAuthentication = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Indicates whether the specified control is authorized.
        /// </summary>
        /// <param name="actionContext">The context.</param>
        /// <returns>
        /// Returns true if the control is authorized; otherwise, false.
        /// </returns>
        /// <exception cref="ArgumentNullException">actionContext</exception>
        protected override bool IsAuthorized(HttpActionContext actionContext)
        {
            if (actionContext == null) throw new ArgumentNullException(nameof(actionContext));
            if (actionContext.ActionDescriptor.GetCustomAttributes<OverrideDefaultAuthorizationAttribute>().Any()) return true;
            var isAuthorized = base.IsAuthorized(actionContext);
            if (!isAuthorized && AllowAnonymous && !IsAuthorizationHeaderExist(actionContext.Request))
            {
                return true;
            }
            if (isAuthorized)
            {
                isAuthorized = IsValidUser(actionContext);
            }
            return isAuthorized;
        }

        /// <summary>
        /// Processes requests that fail authorization.
        /// </summary>
        /// <param name="actionContext">The context.</param>
        protected override void HandleUnauthorizedRequest(HttpActionContext actionContext)
        {
            if (actionContext == null) throw new ArgumentNullException(nameof(actionContext));
            var uiCultureCode = GetCultureCode(actionContext.Request);
            actionContext.Response = actionContext.ControllerContext.Request.CreateErrorResponse(HttpStatusCode.Unauthorized, TextResourceManager.GetResource(TextResourceKeys.WebApiUnauthorizedRequestMessage, uiCultureCode));
        }

        /// <summary>
        /// Determines whether the specified action context has valid user.
        /// </summary>
        /// <param name="actionContext">The action context.</param>
        /// <returns>Returns true if the control is authorized; otherwise, false</returns>
        public static bool IsValidUser(HttpActionContext actionContext)
        {
            if (actionContext != null)
            {
                var principal = actionContext.ControllerContext.RequestContext.Principal as ClaimsPrincipal;
                var userId = principal?.GetUserId() ?? 0;
                var email = principal.GetClientId();
                if (userId > 0 && ClientAuthenticationService.ValidateUserEmail(userId, email))
                {
                    var subSiteCode = GetSubSiteCode(actionContext.Request);
                    var accessibleSubSites = principal.GetAccessibleSubSites();
                    return accessibleSubSites != null && accessibleSubSites.Contains(subSiteCode);
                }
            }
            return false;
        }

        /// <summary>
        /// Determines whether authorization header exist in the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns true if authorization header exist; otherwise false.</returns>
        public static bool IsAuthorizationHeaderExist(HttpRequestMessage request)
        {
            return !string.IsNullOrWhiteSpace(request.GetHeader(Headers.Authorization));
        }

        /// <summary>
        /// Gets the sub site code.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns sub site code
        /// </returns>
        private static string GetSubSiteCode(HttpRequestMessage request)
        {
            var subSiteCode = request.GetHeader(Headers.SubSiteCode);
            return SubSiteManager.GetSubSiteCode(subSiteCode);
        }

        /// <summary>
        /// Gets the culture code.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private static string GetCultureCode(HttpRequestMessage request)
        {
            var cultureCode = request.GetHeader(Headers.Language);
            return CultureManager.GetCultureCode(cultureCode);
        }

        #endregion
    }
}