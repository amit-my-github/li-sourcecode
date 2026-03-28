using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.User;
using LI.WebApi.Core.Security;
using Microsoft.Owin;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net.Http;
using System.Security.Claims;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Routing;

namespace LI.WebApi.Test.TestConfiguration.Controllers
{
    /// <summary>
    /// API controller mockup class
    /// </summary>
    public class ApiControllerMockup<T>
    {
        #region Member variables

        /// <summary>
        /// The controller
        /// </summary>
        private readonly T _controller;

        /// <summary>
        /// The HTTP method
        /// </summary>
        private HttpMethod _httpMethod;

        /// <summary>
        /// The request URI
        /// </summary>
        private readonly Uri _requestUri;

        /// <summary>
        /// The route template
        /// </summary>
        private string _routeTemplate;

        /// <summary>
        /// The HTTP route value dictionary
        /// </summary>
        private readonly HttpRouteValueDictionary _httpRouteValueDictionary;

        /// <summary>
        /// The headers
        /// </summary>
        private readonly Dictionary<string, string> _headers;

        /// <summary>
        /// The server variables
        /// </summary>
        private readonly NameValueCollection _serverVariables;

        /// <summary>
        /// The default user host address
        /// </summary>
        private const string DefaultUserHostAddress = "10.0.2.33";

        /// <summary>
        /// The user host address
        /// </summary>
        private string _userHostAddress = DefaultUserHostAddress;

        /// <summary>
        /// The user
        /// </summary>
        private ApiUser _user;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiControllerMockup{T}"/> class.
        /// </summary>
        /// <param name="controller">The controller.</param>
        /// <param name="controllerName">Name of the controller.</param>
        /// <param name="requestUri">The request URI.</param>
        /// <exception cref="ArgumentNullException">
        /// controller
        /// or
        /// controllerName
        /// or
        /// requestUri
        /// </exception>
        public ApiControllerMockup(T controller, string controllerName, Uri requestUri)
        {
            if (!(controller is ApiController))
            {
                throw new ArgumentNullException(nameof(controller));
            }
            if (string.IsNullOrWhiteSpace(controllerName))
            {
                throw new ArgumentNullException(nameof(controllerName));
            }
            if (requestUri == null)
            {
                throw new ArgumentNullException(nameof(requestUri));
            }
            _controller = controller;
            _requestUri = requestUri;
            _httpMethod = HttpMethod.Get;
            _httpRouteValueDictionary = new HttpRouteValueDictionary();
            _headers = new Dictionary<string, string>();
            _serverVariables = new NameValueCollection();
            _serverVariables.Set("REMOTE_ADDR", DefaultUserHostAddress);
            if (!string.IsNullOrWhiteSpace(controllerName))
            {
                SetRouteValue("controller", controllerName);
            }
        }

        #endregion
        
        #region Methods

        /// <summary>
        /// Sets this instance.
        /// </summary>
        public void Set()
        {
            Set(true, false);
        }

        /// <summary>
        /// Sets the specified add owin context.
        /// </summary>
        /// <param name="addOwinContext">if set to <c>true</c> [add owin context].</param>
        /// <param name="addHttpContext">if set to <c>true</c> [add HTTP context].</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        public void Set(bool addOwinContext, bool addHttpContext)
        {
            var config = new HttpConfiguration();
            var request = new HttpRequestMessage(_httpMethod, _requestUri);
            var route = config.Routes.MapHttpRoute("DefaultApi", string.IsNullOrWhiteSpace(_routeTemplate) ? "{controller}/{action}/{id}" : _routeTemplate);
            var routeData = new HttpRouteData(route, _httpRouteValueDictionary);
            foreach (var header in _headers)
            {
                request.Headers.Add(header.Key, header.Value);
            }
            var cont = _controller as ApiController;
            if (cont == null) return;

            var mockHttpContext = new Mock<HttpContextBase>();
            var mockHttpRequest = new Mock<HttpRequestBase>();
            mockHttpRequest.Setup(x => x.ServerVariables).Returns(_serverVariables);
            mockHttpRequest.Setup(x => x.UserHostAddress).Returns(_userHostAddress);
            mockHttpContext.Setup(x => x.Request).Returns(mockHttpRequest.Object);

            if (addOwinContext)
            {
                IDictionary<string, object> environment = new Dictionary<string, object>();
                IOwinContext owinContext = new OwinContext(environment);
                owinContext.Set("System.Web.HttpContextBase", mockHttpContext.Object);
                request.Properties.Add("MS_OwinContext", owinContext);
            }
            if (addHttpContext)
            {
                request.Properties.Add("MS_HttpContext", mockHttpContext.Object);
            }
            cont.ControllerContext = new HttpControllerContext(config, routeData, request);
            cont.Request = request;
            cont.Request.SetConfiguration(config);
            cont.Request.GetRequestContext().Principal = GetPrincipal(_user);
        }

        /// <summary>
        /// Sets the HTTP method.
        /// </summary>
        /// <param name="httpMethod">The HTTP method.</param>
        public void SetHttpMethod(HttpMethod httpMethod)
        {
            _httpMethod = httpMethod;
        }

        /// <summary>
        /// Sets the route template.
        /// </summary>
        /// <param name="routeTemplate">The route template.</param>
        public void SetRouteTemplate(string routeTemplate)
        {
            _routeTemplate = routeTemplate;
        }

        /// <summary>
        /// Sets the route value.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        public void SetRouteValue(string key, object value)
        {
            _httpRouteValueDictionary.Add(key, value);
        }

        /// <summary>
        /// Sets the request header.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <param name="value">The value.</param>
        public void SetRequestHeader(string key, string value)
        {
            _headers.Add(key, value);
        }

        /// <summary>
        /// Sets the server variable.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="value">The value.</param>
        public void SetServerVariable(string name, string value)
        {
            _serverVariables.Set(name, value);
        }

        /// <summary>
        /// Sets the user host address.
        /// </summary>
        /// <param name="value">The value.</param>
        public void SetUserHostAddress(string value)
        {
            _userHostAddress = value;
        }

        /// <summary>
        /// Sets the user.
        /// </summary>
        /// <param name="user">The user.</param>
        public void SetUser(ApiUser user)
        {
            _user = user;
        }

        /// <summary>
        /// Sets the principal.
        /// </summary>
        /// <param name="claimsPrincipal">The claims principal.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
        public void SetPrincipal(ClaimsPrincipal claimsPrincipal)
        {
            var cont = _controller as ApiController;
            if (cont == null) return;
            cont.Request.GetRequestContext().Principal = claimsPrincipal;
        }

        /// <summary>
        /// Gets the principal.
        /// </summary>
        /// <param name="user">The user.</param>
        /// <returns>
        /// Returns Claims principal
        /// </returns>
        private static ClaimsPrincipal GetPrincipal(ApiUser user)
        {
            if (user == null)
            {
                user = new ApiUser {EmailAddress = "test@li.com", UserId = 100};
                user.AccessibleSubSites.AddRange(new List<string> { SubSiteCode.LegalIntelligence });
            }
            IClientAuthentication clientAuthentication = new ClientAuthentication();
            var identity = clientAuthentication.GetIdentity(user, "Bearer");
            return new ClaimsPrincipal(identity);
        }

        #endregion

    }
}
