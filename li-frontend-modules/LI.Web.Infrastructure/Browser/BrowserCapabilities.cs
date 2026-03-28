using System;
using System.Web;
using System.Web.Configuration;

namespace LI.Web.Infrastructure.Browser
{
    /// <summary>
    /// Browser capabilities class
    /// </summary>
    public class BrowserCapabilities : IBrowserCapabilities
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
            get 
            {
                if (HttpContext.Current != null)
                {
                    return HttpContext.Current.Request.UserAgent;
                }
                return string.Empty;
            }
        }

        /// <summary>
        /// Gets the name of the browser.
        /// </summary>
        /// <value>
        /// The name of the browser.
        /// </value>
        public string BrowserName
        {
            get
            {
                var browser = GetBrowser();
                var browserName = GetBrowserName(browser);
                return browserName;
            }
        }

        /// <summary>
        /// Gets the type of the browser.
        /// </summary>
        /// <value>
        /// The type of the browser.
        /// </value>
        public string BrowserType
        {
            get
            {
                var browser = GetBrowser();
                return browser != null ? browser.Type : string.Empty;
            }
        }

        /// <summary>
        /// Gets the version.
        /// </summary>
        /// <value>
        /// The version.
        /// </value>
        public string Version
        {
            get
            {
                var browser = GetBrowser();
                return browser != null ? browser.Version : string.Empty;
            }
        }

        /// <summary>
        /// Gets the major version.
        /// </summary>
        /// <value>
        /// The major version.
        /// </value>
        public int MajorVersion
        {
            get
            {
                var browser = GetBrowser();
                return browser != null ? browser.MajorVersion : 0;
            }
        }

        /// <summary>
        /// Gets the minor version.
        /// </summary>
        /// <value>
        /// The minor version.
        /// </value>
        public double MinorVersion
        {
            get
            {
                var browser = GetBrowser();
                return browser != null ? browser.MinorVersion : 0;
            }
        }

        /// <summary>
        /// Gets the platform.
        /// </summary>
        /// <value>
        /// The platform.
        /// </value>
        public string Platform
        {
            get
            {
                var browser = GetBrowser();
                return browser != null ? browser.Platform : string.Empty;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is cookie supported.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is cookie supported; otherwise, <c>false</c>.
        /// </value>
        public bool IsCookieSupported
        {
            get
            {
                var browser = GetBrowser();
                return browser != null && browser.Cookies;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is mobile device.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is mobile device; otherwise, <c>false</c>.
        /// </value>
        public bool IsMobileDevice
        {
            get
            {
                var browser = GetBrowser();
                return browser != null && browser.IsMobileDevice;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the browser.
        /// </summary>
        /// <returns>
        /// Returns HTTP browser capabilities
        /// </returns>
        private static HttpBrowserCapabilities GetBrowser()
        {
            if (HttpContext.Current != null && HttpContext.Current.Request.Browser != null)
            {
                return HttpContext.Current.Request.Browser;
            }
            return null;
        }

        /// <summary>
        /// Gets the name of the browser.
        /// </summary>
        /// <param name="browser">The browser.</param>
        /// <returns>Returns the browser name.</returns>
        private string GetBrowserName(HttpCapabilitiesBase browser)
        {
            var userAgent = UserAgent;
            var browserName = browser != null ? browser.Browser : string.Empty;
            if (!string.IsNullOrWhiteSpace(userAgent) && (userAgent.IndexOf(BrowserCodes.MicrosoftEdge, StringComparison.OrdinalIgnoreCase) > -1 || userAgent.IndexOf(BrowserCodes.MicrosoftEdgeOld, StringComparison.OrdinalIgnoreCase) > -1))
            {
                browserName = BrowserNames.MicrosoftEdge;
            }
            else if (!string.IsNullOrWhiteSpace(userAgent) && userAgent.IndexOf(BrowserCodes.Opera, StringComparison.OrdinalIgnoreCase) > -1)
            {
                browserName = BrowserNames.Opera;
            }
            else if (string.Equals(browserName, BrowserCodes.InternetExplorer, StringComparison.OrdinalIgnoreCase))
            {
                browserName = BrowserNames.Ie;
            }
            return browserName;
        }

        #endregion
    }
}
