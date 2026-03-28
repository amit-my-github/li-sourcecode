namespace LI.Web.Infrastructure.Browser
{
    /// <summary>
    /// Interface for the browser capabilities.
    /// </summary>
    public interface IBrowserCapabilities
    {
        #region Properties

        /// <summary>
        /// Gets the user agent.
        /// </summary>
        /// <value>
        /// The user agent.
        /// </value>
        string UserAgent { get; }

        /// <summary>
        /// Gets the name of the browser.
        /// </summary>
        /// <value>
        /// The name of the browser.
        /// </value>
        string BrowserName { get; }

        /// <summary>
        /// Gets the type of the browser.
        /// </summary>
        /// <value>
        /// The type of the browser.
        /// </value>
        string BrowserType { get; }

        /// <summary>
        /// Gets the version.
        /// </summary>
        /// <value>
        /// The version.
        /// </value>
        string Version { get; }

        /// <summary>
        /// Gets the major version.
        /// </summary>
        /// <value>
        /// The major version.
        /// </value>
        int MajorVersion { get; }

        /// <summary>
        /// Gets the minor version.
        /// </summary>
        /// <value>
        /// The minor version.
        /// </value>
        double MinorVersion { get; }

        /// <summary>
        /// Gets the platform.
        /// </summary>
        /// <value>
        /// The platform.
        /// </value>
        string Platform { get; }

        /// <summary>
        /// Gets a value indicating whether this instance is cookie supported.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is cookie supported; otherwise, <c>false</c>.
        /// </value>
        bool IsCookieSupported { get; }

        /// <summary>
        /// Gets a value indicating whether this instance is mobile device.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is mobile device; otherwise, <c>false</c>.
        /// </value>
        bool IsMobileDevice { get; }

        #endregion
    }
}
