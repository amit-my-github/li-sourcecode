using System;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace LI.WebApi.Core.Attributes
{
    /// <summary>
    /// Override default authorization attribute class
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class OverrideDefaultAuthorizationAttribute : AuthorizeAttribute
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets a value indicating whether allow anonymous.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow anonymous; otherwise, <c>false</c>.
        /// </value>
        public bool AllowAnonymous { get; set; }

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
            var isAuthorized = base.IsAuthorized(actionContext);
            if (!isAuthorized && AllowAnonymous && !DefaultAuthorizationAttribute.IsAuthorizationHeaderExist(actionContext.Request))
            {
                return true;
            }
            if (isAuthorized)
            {
                isAuthorized = DefaultAuthorizationAttribute.IsValidUser(actionContext);
            }
            return isAuthorized;
        }

        #endregion
    }
}