using System.Globalization;

namespace LI.Web.Infrastructure.Browser
{
    /// <summary>
    /// Fake browser capabilities class
    /// </summary>
    public class FakeBrowserCapabilities : IBrowserCapabilities
    {
        #region Properties

        /// <summary>
        /// Gets the user agent.
        /// </summary>
        /// <value>
        /// The user agent.
        /// </value>
        public string UserAgent
        {
            get { return "Mozilla/5.0 (Windows NT 6.3; WOW64; rv:35.0) Gecko/20100101 Firefox/35.0 "; }
        }

        /// <summary>
        /// Gets the name of the browser.
        /// </summary>
        /// <value>
        /// The name of the browser.
        /// </value>
        public string BrowserName
        {
            get { return BrowserNames.Firefox; }
        }

        /// <summary>
        /// Gets the type of the browser.
        /// </summary>
        /// <value>
        /// The type of the browser.
        /// </value>
        public string BrowserType
        {
            get { return BrowserName + MajorVersion.ToString(CultureInfo.InvariantCulture); }
        }

        /// <summary>
        /// Gets the version.
        /// </summary>
        /// <value>
        /// The version.
        /// </value>
        public string Version
        {
            get { return "35.0"; }
        }

        /// <summary>
        /// Gets the major version.
        /// </summary>
        /// <value>
        /// The major version.
        /// </value>
        public int MajorVersion
        {
            get { return 35; }
        }

        /// <summary>
        /// Gets the minor version.
        /// </summary>
        /// <value>
        /// The minor version.
        /// </value>
        public double MinorVersion
        {
            get { return 0; }
        }

        /// <summary>
        /// Gets the platform.
        /// </summary>
        /// <value>
        /// The platform.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1302:DoNotHardcodeLocaleSpecificStrings", MessageId = "WinNT")]
        public string Platform
        {
            get { return "WinNT"; }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is cookie supported.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is cookie supported; otherwise, <c>false</c>.
        /// </value>
        public bool IsCookieSupported
        {
            get { return true; }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is mobile device.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is mobile device; otherwise, <c>false</c>.
        /// </value>
        public bool IsMobileDevice
        {
            get { return false; }
        }

        #endregion
        
    }
}
