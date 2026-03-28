using LI.Resources.Localization;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Core.Security;
using LI.WebApi.Implementation.Content;
using StructureMap;
using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace LI.WebApi.Core.Attributes
{
    /// <summary>
    /// Content API authorization attribute class
    /// </summary>
    /// <seealso cref="AuthorizeAttribute" />
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class ContentApiAuthorizationAttribute : AuthorizeAttribute
    {
        #region Member variables

        /// <summary>
        /// The content service
        /// </summary>
        private static IContentService _contentService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the content service.
        /// </summary>
        /// <value>
        /// The content service.
        /// </value>
        public static IContentService ContentService
        {
            get => _contentService ?? ObjectFactory.Container.GetInstance<IContentService>();
            set => _contentService = value;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Calls when an action is being authorized.
        /// </summary>
        /// <param name="actionContext">The context.</param>
        /// <exception cref="ArgumentNullException">actionContext</exception>
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            if (actionContext == null) throw new ArgumentNullException(nameof(actionContext));
            var contentService = ContentService;
            contentService.Controller = actionContext.ControllerContext.Controller as BaseApiController;
            if (contentService.IsAllowToUseContentApi())
            {
                return;
            }
            actionContext.Response = actionContext.Request.CreateResponse(HttpStatusCode.Unauthorized, new AuthorizationError {Message = TextResourceManager.GetResource(TextResourceKeys.NoAccess, contentService.Controller?.CultureCode) });
        }

        #endregion
    }
}