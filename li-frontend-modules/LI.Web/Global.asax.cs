using LI.Logging.Log4NetLogger;
using LI.Web.Core.Configuration;
using LI.Web.Core.General;
using LI.Web.Core.Mapping;
using LI.Web.Infrastructure.Controllers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace LI.Web
{
    /// <summary>
    /// MVC application class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Mvc")]
    public class MvcApplication : HttpApplication
    {
        #region Member variables

        /// <summary>
        /// The log manager
        /// </summary>
        private ILoggingManager _logManager;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the log manager.
        /// </summary>
        /// <value>
        /// The log manager.
        /// </value>
        public ILoggingManager LogManager
        {
            get { return _logManager ?? (_logManager = new LoggingManager()); }
            set { _logManager = value; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Event, raised when the application starts up and application domain is created
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        protected void Application_Start()
        {
            ViewEngines.Engines.Clear();
            ViewEngines.Engines.Add(new RazorViewEngine());
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            ControllerBuilder.Current.SetControllerFactory(typeof(CustomControllerFactory));

            MvcHandler.DisableMvcResponseHeader = true;
            AntiForgeryConfig.SuppressXFrameOptionsHeader = true;

            //IoC
            ServiceProxy.Ioc.ContainerBootstrapper.BootstrapStructureMap();
            Core.Ioc.ContainerBootstrapper.BootstrapStructureMap();
            Resources.Ioc.ContainerBootstrapper.Initialize();

            log4net.GlobalContext.Properties["ApplicationLogPath"] = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\Logs";
            log4net.GlobalContext.Properties["Application"] = "Web";

            //Load AppSetting keys
            AppSettingManager.Reload();

            //Web API service configuration
            ServiceProxy.ServiceProxySettings.SetSettings(AppSettingManager.ServiceBaseAddress, AppSettingManager.ServiceTimeout);

            // Automapper configuration.
            AutoMapperConfiguration.Configure();
        }

        /// <summary>
        /// Event, raised when an unhandled exception occurs in the application
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Handle exception to continue execution.")]
        protected void Application_Error(object sender, EventArgs e)
        {
            var ex = Server.GetLastError();
            if (ex == null) return;
            if (ex.GetType() == typeof(HttpException))
            {
                var httpError = ex as HttpException;
                if (null != httpError && (httpError.GetHttpCode() == (int)System.Net.HttpStatusCode.NotFound || httpError.GetHttpCode() == (int)System.Net.HttpStatusCode.Forbidden))
                {
                    //Let custom error feature handle this
                    return;
                }
            }
            var errorId = LoggingManager.AddErrorId(ex);
            var httpContext = ((MvcApplication)sender).Context;
            var httpContextBase = new HttpContextWrapper(httpContext);

            LogManager.LogException(ex, httpContextBase);

            Server.ClearError();
            var isAjaxCall = string.Equals("XMLHttpRequest", Context.Request.Headers["x-requested-with"], StringComparison.OrdinalIgnoreCase);
            if (!isAjaxCall)
            {
                Response.Redirect("~/AppError?errorId=" + errorId);
            }
            else
            {
                if (Response.StatusCode == (int)System.Net.HttpStatusCode.ProxyAuthenticationRequired)
                {
                    return;
                }
                var datetime = CultureManager.GetLongDateTime(DateTime.Now);
                Response.Headers.Add(LoggingManager.ErrorId, errorId);
                Response.Headers.Add("DateTime", datetime);
                Response.StatusCode = (int)System.Net.HttpStatusCode.InternalServerError;
            }
        }

        /// <summary>
        /// Event, raised at the start of every request for the web application
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            var requestUrl = Request.Url.AbsoluteUri;

            //Indicates that the response is cached at the server and at the client but nowhere else. Proxy servers are not allowed to cache the response.
            Response.Cache.SetCacheability(HttpCacheability.ServerAndPrivate);  // HTTP 1.1.
            Response.Cache.AppendCacheExtension("must-revalidate");

            //Prevent Clickjacking attack
            if (!string.IsNullOrWhiteSpace(requestUrl) && requestUrl.IndexOf("/documents?", StringComparison.OrdinalIgnoreCase) > -1)
            {
                Response.AddHeader("X-Frame-Options", "SAMEORIGIN");
            }
            else
            {
                Response.AddHeader("X-Frame-Options", "DENY");
            }
            Response.AddHeader("X-Content-Type-Options", "nosniff");
        }

        /// <summary>
        /// Handles the EndRequest event of the Application control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Application_EndRequest(object sender, EventArgs e)
        {
            //Exclude image request: Image is not displayed when "background" css calls dynamic URL which return image MIME type.
            var excludedContentTypes = new List<string> { "image/png", "image/gif", "image/jpeg", "image/bmp" };

            //Incude below content types to discard the cacheing
            var includeContentTypes = new List<string> { "text/plain", "application/json", "text/html" };

            if (!string.IsNullOrWhiteSpace(Response.ContentType) && (excludedContentTypes.Contains(Response.ContentType) || includeContentTypes.Contains(Response.ContentType)) && !Response.HeadersWritten && Response.Headers.HasKeys())
            {
                if (excludedContentTypes.Contains(Response.ContentType) && Response.Headers.AllKeys.Contains("X-Content-Type-Options"))
                {
                    Response.Headers.Remove("X-Content-Type-Options");
                }
                else if (includeContentTypes.Contains(Response.ContentType))
                {
                    Response.Cache.AppendCacheExtension("no-cache, no-store");
                    Response.AppendHeader("Pragma", "no-cache"); // HTTP 1.0.
                    Response.AppendHeader("Expires", "0"); // Proxies.    
                }
            }
        }

        /// <summary>
        /// The event, raised when Asp.Net application is about to end (domain unloaded)
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Handle exception to continue execution.")]
        protected void Application_End()
        {
            //Logging ASP.NET Application Shutdown Events
            try
            {
                var runtime = (HttpRuntime)typeof(HttpRuntime).InvokeMember("_theRuntime", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.GetField, null, null, null, CultureInfo.InvariantCulture);
                if (runtime == null) return;
                var shutDownMessage = (string)runtime.GetType().InvokeMember("_shutDownMessage", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.GetField, null, runtime, null, CultureInfo.InvariantCulture);
                var shutDownStack = (string)runtime.GetType().InvokeMember("_shutDownStack", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.GetField, null, runtime, null, CultureInfo.InvariantCulture);

                var message = "[Application End] - [ShutDownMessage]: " + shutDownMessage + " [ShutDownStack]: " + shutDownStack;

                ApplicationLogManager.Logger.Warn(message);
            }
            catch (Exception ex)
            {
                LoggingManager.LogException(ex);
            }
        }

        #endregion

    }
}
