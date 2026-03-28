using LI.Resources.Localization;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Extensions;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace LI.WebApi.Core.Filters
{
    /// <summary>
    /// Validate model attribute class
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class ValidateModelAttribute : ActionFilterAttribute
    {
        #region Methods

        /// <summary>
        /// Occurs before the action method is invoked.
        /// </summary>
        /// <param name="actionContext">The action context.</param>
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            if (actionContext == null || actionContext.ModelState.IsValid) return;
            var cultureCode = CultureManager.GetCultureCode(actionContext.Request.GetHeader(Headers.Language));
            actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.BadRequest, ValidationErrorWrapper.SerializeModelState(TextResourceManager.GetResource(TextResourceKeys.ValidationFailMessage, cultureCode), actionContext.ModelState));
        }

        #endregion
    }
}