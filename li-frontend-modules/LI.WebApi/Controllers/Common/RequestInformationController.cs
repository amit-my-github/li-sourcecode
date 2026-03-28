using LI.Core.Common.Constants;
using LI.Core.Net;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Core.Extensions;
using LI.WebApi.Models;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;

namespace LI.WebApi.Controllers.Common
{
    /// <summary>
    /// Request information controller class
    /// </summary>
    /// <seealso cref="BaseApiController" />
    [ExcludeFromCodeCoverage]
    [RoutePrefix("RequestInformation")]
    public class RequestInformationController : BaseApiController
    {
        #region Actions

        /// <summary>
        /// Provides request information.
        /// </summary>
        /// <returns>Returns request information</returns>
        [Route("")]
        [ResponseType(typeof(RequestInformation))]
        public IHttpActionResult Get()
        {
            var owinContext = Request.GetOwinContext();
            var httpXForwardedFor = Request.GetServerVariable(ServerVariables.HttpXForwardedForServerVariable);
            var remoteAddress = Request.GetServerVariable(ServerVariables.RemoteAddressServerVariable);
            var userHostAddress = Request.GetUserHostAddress();
            var clientIpAddresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(httpXForwardedFor, remoteAddress), userHostAddress);
            var owinRemoteIpAddress = string.Empty;
            var owinIpAddresses = new List<string>();
            var owinHttpXForwardedFor = string.Empty;
            var owinRemoteAddress = string.Empty;
            var owinUserHostAddress = string.Empty;
            if (owinContext != null && owinContext.Request != null)
            {
                owinRemoteIpAddress = owinContext.Request.RemoteIpAddress;
                owinHttpXForwardedFor = owinContext.Request.GetServerVariable(ServerVariables.HttpXForwardedForServerVariable);
                owinRemoteAddress = owinContext.Request.GetServerVariable(ServerVariables.RemoteAddressServerVariable);
                owinUserHostAddress = owinContext.Request.GetUserHostAddress();
                owinIpAddresses.AddRange(IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(owinHttpXForwardedFor, owinRemoteAddress), owinUserHostAddress));
            }
            var information = new RequestInformation
            {
                IpAddress = string.Join(",", clientIpAddresses),
                HttpXForwardedFor = httpXForwardedFor,
                RemoteAddress = remoteAddress,
                UserHostAddress = userHostAddress,
                OwinRemoteIpAddress = owinRemoteIpAddress,
                OwinHttpXForwardedFor = owinHttpXForwardedFor,
                OwinRemoteAddress = owinRemoteAddress,
                OwinUserHostAddress = owinUserHostAddress,
                OwinIpAddress = string.Join(",", owinIpAddresses)
            };
            return Ok(information);
        }

        #endregion
    }
}
