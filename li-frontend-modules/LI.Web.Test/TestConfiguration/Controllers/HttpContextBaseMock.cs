using System;
using System.Collections.Specialized;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Rhino.Mocks;

namespace LI.Web.Test.TestConfiguration.Controllers
{
    /// <summary>
    /// HTTP context base mock class
    /// </summary>
    public static class HttpContextBaseMock
    {
        #region Member variables

        /// <summary>
        /// The default application path
        /// </summary>
        private const string DefaultApplicationPath = "/";

        /// <summary>
        /// The default request URL
        /// </summary>
        private const string DefaultRequestUrl = "https://localhost/LIWeb";

        /// <summary>
        /// The default user host address
        /// </summary>
        private const string DefaultUserHostAddress = "10.0.2.33";

        #endregion

        #region Properties

        /// <summary>
        /// Gets the mock HTTP context base.
        /// </summary>
        /// <value>
        /// The mock HTTP context base.
        /// </value>
        public static HttpContextBase Default
        {
            get { return GetHttpContextBase(null, null, null); }
        }

        /// <summary>
        /// Gets the default server variables.
        /// </summary>
        /// <value>
        /// The default server variables.
        /// </value>
        public static NameValueCollection DefaultServerVariables
        {
            get
            {
                return new NameValueCollection
                    {
                        { "REMOTE_ADDR", DefaultUserHostAddress}
                    };
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the HTTP contex base.
        /// </summary>
        /// <param name="requestUrl">The request URL.</param>
        /// <returns>
        /// Returns HTTP context base
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public static HttpContextBase GetHttpContextBase(string requestUrl)
        {
            return GetHttpContextBase(null, requestUrl, null, null, null, new NameValueCollection()); 
        }
        
        /// <summary>
        /// Gets the HTTP contex base.
        /// </summary>
        /// <param name="serverVariables">The server variables.</param>
        /// <param name="queryStrings">The query strings.</param>
        /// <param name="userHostAddress">The user host address.</param>
        /// <returns>
        /// Returns HTTP context base
        /// </returns>
        public static HttpContextBase GetHttpContextBase(NameValueCollection serverVariables, NameValueCollection queryStrings, string userHostAddress)
        {
            return GetHttpContextBase(null, null, serverVariables, queryStrings, userHostAddress, new NameValueCollection());
        }

        /// <summary>
        /// Gets the HTTP contex base.
        /// </summary>
        /// <param name="applicationPath">The application path.</param>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="serverVariables">The server variables.</param>
        /// <param name="queryStrings">The query strings.</param>
        /// <param name="userHostAddress">The user host address.</param>
        /// <param name="headers">The headers.</param>
        /// <returns>
        /// Returns HTTP context base
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "1#")]
        public static HttpContextBase GetHttpContextBase(string applicationPath, string requestUrl, NameValueCollection serverVariables, NameValueCollection queryStrings, string userHostAddress, NameValueCollection headers)
        {
            var request = GetHttpRequestBase(applicationPath, requestUrl, serverVariables, queryStrings, userHostAddress, headers);
            var response = GetHttpResponseBase();

            var context = MockRepository.GenerateStub<HttpContextBase>();
            context.Stub(x => x.Request).Return(request);
            context.Stub(x => x.Response).Return(response);
            context.Stub(x => x.Session).Return(MockRepository.GenerateStub<HttpSessionStateBase>());
            context.ApplicationInstance = MockRepository.GenerateStub<HttpApplication>();
            return context;
        }

        /// <summary>
        /// Gets the HTTP request base.
        /// </summary>
        /// <param name="applicationPath">The application path.</param>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="serverVariables">The server variables.</param>
        /// <param name="queryStrings">The query strings.</param>
        /// <param name="userHostAddress">The user host address.</param>
        /// <param name="headers">The headers.</param>
        /// <returns>
        /// Returns HTTP request base
        /// </returns>
        private static HttpRequestBase GetHttpRequestBase(string applicationPath, string requestUrl, NameValueCollection serverVariables, NameValueCollection queryStrings, string userHostAddress, NameValueCollection headers)
        {
            var request = MockRepository.GenerateStub<HttpRequestBase>();
            request.Stub(x => x.ApplicationPath).Return(string.IsNullOrWhiteSpace(applicationPath) ? DefaultApplicationPath : applicationPath);
            request.Stub(x => x.Url).Return(new Uri(string.IsNullOrWhiteSpace(requestUrl) ? DefaultRequestUrl : requestUrl, UriKind.Absolute));
            if (queryStrings != null)
            {
                request.Stub(x => x.QueryString).Return(queryStrings);
            }
            request.Stub(x => x.ServerVariables).Return(serverVariables ?? DefaultServerVariables);
            request.Stub(x => x.UserHostAddress).Return(string.IsNullOrWhiteSpace(userHostAddress) ? DefaultUserHostAddress : userHostAddress);
            request.Stub(x => x.Headers).Return(headers);
            return request;
        }

        /// <summary>
        /// Gets the HTTP response base.
        /// </summary>
        /// <returns>
        /// Returns HTTP response base
        /// </returns>
        private static HttpResponseBase GetHttpResponseBase()
        {
            var response = MockRepository.GenerateStub<HttpResponseBase>();
            response.Stub(x => x.ApplyAppPathModifier(Arg<string>.Is.Anything)).Return(null).WhenCalled(x => x.ReturnValue = x.Arguments[0]);
            response.Stub(x => x.Cache).Return(MockRepository.GenerateStub<HttpCachePolicyBase>()).IgnoreArguments();
            response.Stub(x => x.Headers).Return(new NameValueCollection());
            return response;
        }

        /// <summary>
        /// Initializes the controller.
        /// </summary>
        /// <typeparam name="T">The controller type.</typeparam>
        /// <param name="controller">The controller.</param>
        public static void InitializeController<T>(T controller)
        {
            InitializeController(controller, null, null, null, new NameValueCollection());
        }

        /// <summary>
        /// Initializes the controller.
        /// </summary>
        /// <typeparam name="T">The controller type.</typeparam>
        /// <param name="controller">The controller.</param>
        /// <param name="serverVariables">The server variables.</param>
        /// <param name="queryStrings">The query strings.</param>
        /// <param name="userHostAddress">The user host address.</param>
        /// <param name="headers">The headers.</param>
        public static void InitializeController<T>(T controller, NameValueCollection serverVariables, NameValueCollection queryStrings, string userHostAddress, NameValueCollection headers)
        {
            InitializeController(controller, null, null, serverVariables, queryStrings, userHostAddress, headers);
        }

        /// <summary>
        /// Initializes the controller.
        /// </summary>
        /// <typeparam name="T">The controller type.</typeparam>
        /// <param name="controller">The controller.</param>
        /// <param name="applicationPath">The application path.</param>
        /// <param name="requestUrl">The request URL.</param>
        /// <param name="serverVariables">The server variables.</param>
        /// <param name="queryStrings">The query strings.</param>
        /// <param name="userHostAddress">The user host address.</param>
        /// <param name="headers">The headers.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "2#")]
        public static void InitializeController<T>(T controller, string applicationPath, string requestUrl, NameValueCollection serverVariables, NameValueCollection queryStrings, string userHostAddress, NameValueCollection headers)
        {
            if (!(controller is Controller cont)) return;
            var mockHttpContextBase = GetHttpContextBase(applicationPath, requestUrl, serverVariables, queryStrings, userHostAddress, headers);
            cont.ControllerContext = new ControllerContext(mockHttpContextBase, new RouteData(), cont);
            cont.Url = new UrlHelper(new RequestContext(mockHttpContextBase, new RouteData()), GetRouteCollection());
        }

        /// <summary>
        /// Gets the route collection.
        /// </summary>
        /// <returns></returns>
        private static RouteCollection GetRouteCollection()
        {
            RouteTable.Routes.Clear();
            RouteTable.Routes.MapRoute(
                    "Default", 
                    "{controller}/{action}/{id}",
                    new { controller = "Home", action = "Index", id = string.Empty }
                );
            return RouteTable.Routes;
        }

        #endregion
    }
}
