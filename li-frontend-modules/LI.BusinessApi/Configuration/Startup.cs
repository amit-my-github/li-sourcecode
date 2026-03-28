using LI.BusinessApi.Filters;
using LI.BusinessApi.Infrastructure;
using Newtonsoft.Json;
using Owin;
using System.Web.Http;
using System.Web.Http.ExceptionHandling;

namespace LI.BusinessApi.Configuration
{
    /// <summary>
    /// Startup class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1053:StaticHolderTypesShouldNotHaveConstructors")]
    public class Startup
    {
        #region Methods

        /// <summary>
        /// Configurations the specified application builder.
        /// </summary>
        /// <param name="appBuilder">The application builder.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        public void Configuration(IAppBuilder appBuilder)
        {
            //Configure Web API config for Self-Host
            var config = new HttpConfiguration();
            RouteMapping(config);
            ApplySettings(config);
            AddFilters(config);
            appBuilder.UseWebApi(config);
        }

        /// <summary>
        /// Routes the mapping.
        /// </summary>
        /// <param name="config">The configuration.</param>
        private static void RouteMapping(HttpConfiguration config)
        {
            // ReSharper disable RedundantArgumentName

            config.Routes.MapHttpRoute(
                name: "ContentApi",
                routeTemplate: "api/Content/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );

            config.Routes.MapHttpRoute(
                name: "GeneralApi",
                routeTemplate: "api/General/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "UserApi",
                routeTemplate: "api/User/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "CompanyApi",
                routeTemplate: "api/Company/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "LoggingApi",
                routeTemplate: "api/Logging/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "AlertApi",
                routeTemplate: "api/Awareness/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "SearchApi",
                routeTemplate: "api/Search/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "DossierApi",
                routeTemplate: "api/Dossier/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "PersonalHomepageApi",
                routeTemplate: "api/PersonalHomepage/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "HealthApiCustom",
                routeTemplate: "api/Health/GetStatus",
                defaults: new {controller = "Status", action = "GetStatus"}
            );
            config.Routes.MapHttpRoute(
                name: "HealthApi",
                routeTemplate: "api/Health/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "PersonalHomepageTemplateApi",
                routeTemplate: "api/PersonalHomepageTemplate/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "ApplicationSettingApi",
                routeTemplate: "api/Settings/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "SubSiteApi",
                routeTemplate: "api/SubSite/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "EmailApi",
                routeTemplate: "api/Mail/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "PublisherSsoApi",
                routeTemplate: "api/Publisher/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "ReportsApi",
                routeTemplate: "api/Reports/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "DocumentApi",
                routeTemplate: "api/Document/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );

            config.Routes.MapHttpRoute(
                name: "SourceApi",
                routeTemplate: "api/Source/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "AccessRightsApi",
                routeTemplate: "api/AccessRights/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "FeaturesFlagSettingApi",
                routeTemplate: "api/Settings/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "DigibiebApi",
                routeTemplate: "api/Digibieb/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );
            config.Routes.MapHttpRoute(
                name: "NpsApi",
                routeTemplate: "api/Nps/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );

            config.Routes.MapHttpRoute(
                name: "HelpCenterApi",
                routeTemplate: "api/HelpCenter/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );

            config.Routes.MapHttpRoute(
                name: "LibraryApi",
                routeTemplate: "api/Library/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );

            config.Routes.MapHttpRoute(
                name: "LanguageApi",
                routeTemplate: "api/Language/{controller}/{action}/{id}",
                defaults: new {id = RouteParameter.Optional}
            );

            config.Routes.MapHttpRoute(
                name: "AcademicBookshopApi",
                routeTemplate: "api/AcademicBookshop/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            config.Routes.MapHttpRoute(
                name: "MessagingApi",
                routeTemplate: "api/Messaging/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            config.Routes.MapHttpRoute(
                name: "LawConversionApi",
                routeTemplate: "api/Settings/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
            // ReSharper restore RedundantArgumentName
        }

        /// <summary>
        /// Applies the settings.
        /// </summary>
        /// <param name="config">The configuration.</param>
        private static void ApplySettings(HttpConfiguration config)
        {
            //There can be multiple exception loggers. (By default, no exception loggers are registered.)
            config.Services.Add(typeof(IExceptionLogger), new ExceptionHandling.CustomExceptionLogger());

            //Performance improvement by reducing serialized JSON Size
            config.Formatters.JsonFormatter.SerializerSettings.Formatting = Formatting.None;
            config.Formatters.JsonFormatter.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
            //config.Formatters.JsonFormatter.SerializerSettings.DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate;

            config.IncludeErrorDetailPolicy = IncludeErrorDetailPolicy.Always;

            config.Formatters.Add(new BrowserJsonFormatter());
        }

        /// <summary>
        /// Adds the filters.
        /// </summary>
        /// <param name="config">The configuration.</param>
        private static void AddFilters(HttpConfiguration config)
        {
            config.Filters.Add(new IdentityBasicAuthenticationAttribute());
        }

        #endregion
    }
}
