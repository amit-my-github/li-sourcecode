namespace LI.WebApi.Models
{
    /// <summary>
    /// Request information class
    /// </summary>
    public class RequestInformation
    {
        #region Properties

        /// <summary>
        /// Gets or sets the ip address.
        /// </summary>
        /// <value>
        /// The ip address.
        /// </value>
        public string IpAddress { get; set; }

        /// <summary>
        /// Gets or sets the HTTP x forwarded for.
        /// </summary>
        /// <value>
        /// The HTTP x forwarded for.
        /// </value>
        public string HttpXForwardedFor { get; set; }

        /// <summary>
        /// Gets or sets the remote address.
        /// </summary>
        /// <value>
        /// The remote address.
        /// </value>
        public string RemoteAddress { get; set; }

        /// <summary>
        /// Gets or sets the user host address.
        /// </summary>
        /// <value>
        /// The user host address.
        /// </value>
        public string UserHostAddress { get; set; }

        /// <summary>
        /// Gets or sets the owin remote ip address.
        /// </summary>
        /// <value>
        /// The owin remote ip address.
        /// </value>
        public string OwinRemoteIpAddress { get; set; }

        /// <summary>
        /// Gets or sets the owin ip address.
        /// </summary>
        /// <value>
        /// The owin ip address.
        /// </value>
        public string OwinIpAddress { get; set; }

        /// <summary>
        /// Gets or sets the HTTP x forwarded for.
        /// </summary>
        /// <value>
        /// The HTTP x forwarded for.
        /// </value>
        public string OwinHttpXForwardedFor { get; set; }

        /// <summary>
        /// Gets or sets the remote address.
        /// </summary>
        /// <value>
        /// The remote address.
        /// </value>
        public string OwinRemoteAddress { get; set; }

        /// <summary>
        /// Gets or sets the user host address.
        /// </summary>
        /// <value>
        /// The user host address.
        /// </value>
        public string OwinUserHostAddress { get; set; }

        #endregion
    }
}