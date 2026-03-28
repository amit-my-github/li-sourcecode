using LI.Resources.Localization;
using LI.WebApi.Core.Common;
using LI.WebApi.Core.Configuration;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Extensions;
using System;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace LI.WebApi.Core.Filters
{
    /// <summary>
    /// Require HTTPS attribute class
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class RequireHttpsAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// Occurs before the action method is invoked.
        /// </summary>
        /// <param name="actionContext">The action context.</param>
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            if (actionContext != null && !AppSettingManager.EndPointAllowInsecureHttp && actionContext.Request.RequestUri.Scheme != Uri.UriSchemeHttps)
            {
                var cultureCode = CultureManager.GetCultureCode(actionContext.Request.GetHeader(Headers.Language));
                actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Forbidden, new SchemeError { Message = TextResourceManager.GetResource(TextResourceKeys.EndPointHttpsRequired, cultureCode) });
            }
        }
    }

    /// <summary>
    /// Scheme error class
    /// </summary>
    [DataContract(Name = "Error", Namespace = ApiNamespace.ModelPrefix + "Filters")]
    public class SchemeError
    {
        #region Properties

        /// <summary>
        /// Gets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        [DataMember(Name = "Message")]
        public string Message { get; set; }
        
        #endregion
    }
}