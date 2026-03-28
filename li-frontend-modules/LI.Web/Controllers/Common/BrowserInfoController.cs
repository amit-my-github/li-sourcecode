using LI.Core.Common.Constants;
using LI.Core.Net;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.User;
using LI.Web.Core.General;
using LI.Web.ViewModel;
using StructureMap;
using System.Web.Mvc;

namespace LI.Web.Controllers.Common
{
    /// <summary>
    /// Browser information controller class
    /// </summary>
    [AllowAnonymous]
    public class BrowserInfoController : Controller
    {
        #region Member variables

        /// <summary>
        /// The authentication service
        /// </summary>
        private IAuthenticationServiceProxy _authenticationService;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the authentication service.
        /// </summary>
        /// <value>
        /// The authentication service.
        /// </value>
        public IAuthenticationServiceProxy AuthenticationService
        {
            get { return _authenticationService ?? (_authenticationService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteManager.GetSubSiteCode()).GetInstance<IAuthenticationServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter {UiCultureCode = CultureManager.GetCurrentUiCultureCode()})); }
            set { _authenticationService = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Default Action for Browser information controller
        /// </summary>
        /// <returns>Returns blank view</returns>
        public ActionResult Index()
        {
            var ipV4Addresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(Request.ServerVariables[ServerVariables.HttpXForwardedForServerVariable], Request.ServerVariables[ServerVariables.RemoteAddressServerVariable]), HttpContext.Request.UserHostAddress);
            var ssoAuthenticationResponse = AuthenticationService.SsoAuthenticationByIpAddresses(ipV4Addresses);
            var browserInfoViewModel = new BrowserInformationViewModel
            {
                BrowserName = BrowserManager.BrowserName,
                MajorVersion = BrowserManager.MajorVersion,
                Version = BrowserManager.Version,
                UserAgent = BrowserManager.UserAgent,
                IpAddresses = ipV4Addresses != null && ipV4Addresses.Count > 0 ? string.Join(", ", ipV4Addresses) : "-",
                RemoteAddress = !string.IsNullOrWhiteSpace(Request.ServerVariables[ServerVariables.RemoteAddressServerVariable]) ? Request.ServerVariables[ServerVariables.RemoteAddressServerVariable] : "-",
                HttpXForwardedForServerVariable = !string.IsNullOrWhiteSpace(Request.ServerVariables[ServerVariables.HttpXForwardedForServerVariable]) ? Request.ServerVariables[ServerVariables.HttpXForwardedForServerVariable] : "-",
                IsSsoEnabled = ssoAuthenticationResponse != null && ssoAuthenticationResponse.IsStartSso
            };
            return View(browserInfoViewModel);
        }
         
        #endregion
    }
}