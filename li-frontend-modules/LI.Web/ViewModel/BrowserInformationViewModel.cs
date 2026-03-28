namespace LI.Web.ViewModel
{
    /// <summary>
    /// Browser information view model class
    /// </summary>
    public class BrowserInformationViewModel
    {

        #region Properties

        /// <summary>
        /// Gets or sets the name of the browser.
        /// </summary>
        /// <value>
        /// The name of the browser.
        /// </value>
        public string BrowserName { get; set; }

        /// <summary>
        /// Gets or sets the version.
        /// </summary>
        /// <value>
        /// The version.
        /// </value>
        public string Version { get; set; }

        /// <summary>
        /// Gets or sets the major version.
        /// </summary>
        /// <value>
        /// The major version.
        /// </value>
        public int MajorVersion { get; set; }

        /// <summary>
        /// Gets or sets the user agent.
        /// </summary>
        /// <value>
        /// The user agent.
        /// </value>
        public string UserAgent { get; set; }

        /// <summary>
        /// Gets or sets the ip addresses.
        /// </summary>
        /// <value>
        /// The ip addresses.
        /// </value>
        public string IpAddresses { get; set; }

        /// <summary>
        /// Gets or sets the remote address.
        /// </summary>
        /// <value>
        /// The remote address.
        /// </value>
        public string RemoteAddress { get; set; }

        /// <summary>
        /// Gets or sets the HTTP x forwarded for server variable.
        /// </summary>
        /// <value>
        /// The HTTP x forwarded for server variable.
        /// </value>
        public string HttpXForwardedForServerVariable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is sso enabled.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is sso enabled; otherwise, <c>false</c>.
        /// </value>
        public bool IsSsoEnabled { get; set; }

        /// <summary>
        /// Gets or sets the is sso log on.
        /// </summary>
        /// <value>
        /// Checks whether the login is from sso.
        /// </value>
        public string IsSsoLogOn { get; set; }

        #endregion

    }
}