using LI.WebApi.Core.Providers;
using System.Web.Http;

// ReSharper disable CheckNamespace
namespace LI.WebApi
// ReSharper restore CheckNamespace
{
    /// <summary>
    /// Web API configuration class
    /// </summary>
    public static class WebApiConfig
    {
        /// <summary>
        /// Registers the configuration.
        /// </summary>
        /// <param name="config">The configuration.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0")]
        public static void Register(HttpConfiguration config)
        {
            // Web API routes
            config.MapHttpAttributeRoutes(new CustomDirectRouteProvider());

            // ReSharper disable RedundantArgumentName

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // ReSharper restore RedundantArgumentName
        }
    }
}
