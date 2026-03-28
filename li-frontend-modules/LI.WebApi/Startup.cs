using LI.WebApi.Core.Common;
using LI.WebApi.Core.Configuration;
using LI.WebApi.Core.ExceptionHandling;
using LI.WebApi.Core.Formats;
using LI.WebApi.Core.Mapping;
using LI.WebApi.Core.Providers;
using LI.WebApi.Core.Throttle;
using Microsoft.Owin;
using Microsoft.Owin.Security.OAuth;
using Newtonsoft.Json;
using Owin;
using System;
using System.Web.Http;
using System.Web.Http.Cors;
using System.Web.Http.ExceptionHandling;
using WebApiThrottle;

namespace LI.WebApi
{
    /// <summary>
    /// Startup class
    /// </summary>
    public class Startup
    {
        #region Properties

        /// <summary>
        /// The configuration
        /// </summary>
        public static HttpConfiguration Config { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Configurations the specified application.
        /// </summary>
        /// <param name="app">The application.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        public void Configuration(IAppBuilder app)
        {
            app.Use<UnhandledExceptionMiddleware>(); //Must be first
            Config = new HttpConfiguration();
            ApplySettings();
            SwaggerConfig.Register(Config);
            Config.EnableCors(new EnableCorsAttribute("*", "*", "GET, PUT, POST, DELETE, OPTIONS"));
            WebApiConfig.Register(Config);
            ConfigureOAuth(app);
            app.Use((context, next) =>
            {
                context.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                context.Response.Headers["Expires"] = "0";
                return next.Invoke();
            });
            app.UseCors(Microsoft.Owin.Cors.CorsOptions.AllowAll);
            app.UseWebApi(Config);
        }

        /// <summary>
        /// Configures the OAuth.
        /// </summary>
        /// <param name="app">The application.</param>
        private static void ConfigureOAuth(IAppBuilder app)
        {
            var oAuthServerOptions = new OAuthAuthorizationServerOptions
            {
                AllowInsecureHttp = AppSettingManager.OAuthAllowInsecureHttp,
                TokenEndpointPath = new PathString("/token"),
                AccessTokenExpireTimeSpan = TimeSpan.FromMinutes(WebApiConfiguration.OAuthAccessTokenExpireTimeSpan),
                Provider = new ClientCredentialsAuthorizationServerProvider()
            };
            oAuthServerOptions.AccessTokenFormat = new JwtAccessTokenFormat(oAuthServerOptions);

            //Token Generation
            app.UseOAuthAuthorizationServer(oAuthServerOptions);
            //Jwt Authentication
            app.UseJwtBearerAuthentication(new JwtOptions());
        }

        /// <summary>
        /// Applies the settings.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static void ApplySettings()
        {
            //IoC
            ServiceProxy.Ioc.ContainerBootstrapper.BootstrapStructureMap();
            Core.Ioc.ContainerBootstrapper.BootstrapStructureMap();
            Resources.Ioc.ContainerBootstrapper.Initialize();

            //Exception handling
            Config.Services.Replace(typeof(IExceptionHandler), new ApplicationExceptionHandler());
            Config.Services.Add(typeof(IExceptionLogger), new ApplicationExceptionLogger());

            Config.IncludeErrorDetailPolicy = IncludeErrorDetailPolicy.LocalOnly;

            //Performance improvement by reducing serialized JSON Size
            Config.Formatters.JsonFormatter.SerializerSettings.Formatting = Formatting.None;
            Config.Formatters.JsonFormatter.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;

            //Throttling middleware with policy loaded from web.config - https://github.com/stefanprodan/WebApiThrottle
            Config.MessageHandlers.Add(new ThrottlingHandler(
                policy: ThrottlePolicy.FromStore(new PolicyConfigurationProvider()),
                policyRepository: new PolicyMemoryCacheRepository(),
                repository: new MemoryCacheRepository(),
                logger: new Core.Logging.RequestThrottleLogger(),
                ipAddressParser: new CustomIpAddressParser()));

            //AutoMapper configuration.
            AutoMapperConfiguration.Configure();

            //Load AppSetting keys
            AppSettingManager.Reload();

            //Web API service configuration
            ServiceProxy.ServiceProxySettings.SetSettings(AppSettingManager.ServiceBaseAddress, WebApiConfiguration.ServiceTimeout);

            log4net.GlobalContext.Properties["Application"] = "API";
        }

        #endregion
    }
}