using LI.Core.Common.Constants;
using LI.Core.Net;
using LI.WebApi.Core.Extensions;
using System.Linq;
using System.Net;
using System.Net.Http;
using WebApiThrottle.Net;

namespace LI.WebApi.Core.Throttle
{
    /// <summary>
    /// Custom ip address parser class
    /// </summary>
    /// <seealso cref="DefaultIpAddressParser" />
    public class CustomIpAddressParser : DefaultIpAddressParser
    {
        /// <summary>
        /// Gets the client ip.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Ip address
        /// </returns>
        public override IPAddress GetClientIp(HttpRequestMessage request)
        {
            var clientIpAddresses = IpAddressUtility.GetIpAddresses(IpAddressUtility.GetClientIpAddress(request.GetServerVariable(ServerVariables.HttpXForwardedForServerVariable), request.GetServerVariable(ServerVariables.RemoteAddressServerVariable)), request.GetUserHostAddress());
            return clientIpAddresses != null && clientIpAddresses.Count > 0 ? ParseIp(clientIpAddresses.First()) : base.GetClientIp(request);
        }
    }
}