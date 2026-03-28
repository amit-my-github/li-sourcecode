using System.Collections.Generic;
using System.Web.Http.Controllers;
using System.Web.Http.Routing;

namespace LI.WebApi.Core.Providers
{
    /// <summary>
    /// Custom direct route provider class
    /// </summary>
    public class CustomDirectRouteProvider : DefaultDirectRouteProvider
    {
        /// <summary>
        /// Gets a set of route factories for the given action descriptor.
        /// </summary>
        /// <param name="actionDescriptor">The action descriptor.</param>
        /// <returns>
        /// A set of route factories.
        /// </returns>
        protected override IReadOnlyList<IDirectRouteFactory> GetActionRouteFactories(HttpActionDescriptor actionDescriptor)
        {
            //Add support for inheritance of Route attributes
            return actionDescriptor.GetCustomAttributes<IDirectRouteFactory>(true);
        }
    }
}