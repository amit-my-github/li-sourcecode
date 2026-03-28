using LI.Web.Infrastructure.Browser;
using StructureMap;
using System;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Browser manager class
    /// </summary>
    public static class BrowserManager
    {
        #region Member variables

        /// <summary>
        /// The browser data
        /// </summary>
        private static IBrowserCapabilities _browserData;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes the <see cref="BrowserManager"/> class.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline")]
#pragma warning disable S3963 // "static" fields should be initialized inline
        static BrowserManager()
#pragma warning restore S3963 // "static" fields should be initialized inline
        {
            _browserData = ObjectFactory.Container.GetInstance<IBrowserCapabilities>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the user agent.
        /// </summary>
        /// <value>
        /// The user agent.
        /// </value>
        public static string UserAgent
        {
            get { return _browserData.UserAgent; }
        }

        /// <summary>
        /// Gets the name of the browser.
        /// </summary>
        /// <value>
        /// The name of the browser.
        /// </value>
        public static string BrowserName
        {
            get { return _browserData.BrowserName; }
        }

        /// <summary>
        /// Gets the type of the browser.
        /// </summary>
        /// <value>
        /// The type of the browser.
        /// </value>
        public static string BrowserType
        {
            get { return _browserData.BrowserType; }
        }

        /// <summary>
        /// Gets the version.
        /// </summary>
        /// <value>
        /// The version.
        /// </value>
        public static string Version
        {
            get { return _browserData.Version; }
        }

        /// <summary>
        /// Gets the major version.
        /// </summary>
        /// <value>
        /// The major version.
        /// </value>
        public static int MajorVersion
        {
            get { return _browserData.MajorVersion; }
        }

        /// <summary>
        /// Gets the minor version.
        /// </summary>
        /// <value>
        /// The minor version.
        /// </value>
        public static double MinorVersion
        {
            get { return _browserData.MinorVersion; }
        }

        /// <summary>
        /// Gets the platform.
        /// </summary>
        /// <value>
        /// The platform.
        /// </value>
        public static string Platform
        {
            get { return _browserData.Platform; }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is cookie supported.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is cookie supported; otherwise, <c>false</c>.
        /// </value>
        public static bool IsCookieSupported
        {
            get { return _browserData.IsCookieSupported; }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is mobile device.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is mobile device; otherwise, <c>false</c>.
        /// </value>
        public static bool IsMobileDevice
        {
            get { return _browserData.IsMobileDevice; }
        }
        
        /// <summary>
        /// Gets a value indicating whether this instance is internet explorer.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is internet explorer; otherwise, <c>false</c>.
        /// </value>
        public static bool IsInternetExplorer
        {
            get { return string.Equals(BrowserName, BrowserNames.Ie, StringComparison.OrdinalIgnoreCase); }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is firefox.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is firefox; otherwise, <c>false</c>.
        /// </value>
        public static bool IsFirefox
        {
            get { return string.Equals(BrowserName, BrowserNames.Firefox, StringComparison.OrdinalIgnoreCase); }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is safari.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is safari; otherwise, <c>false</c>.
        /// </value>
        public static bool IsSafari
        {
            get { return string.Equals(BrowserName, BrowserNames.Safari, StringComparison.OrdinalIgnoreCase); }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is chrome.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is chrome; otherwise, <c>false</c>.
        /// </value>
        public static bool IsChrome
        {
            get { return string.Equals(BrowserName, BrowserNames.Chrome, StringComparison.OrdinalIgnoreCase); }
        }

        #endregion
        
        #region Methods

        /// <summary>
        /// Sets the factory.
        /// </summary>
        /// <param name="factory">The factory.</param>
        public static void SetFactory(IBrowserCapabilities factory)
        {
            _browserData = factory;
        }

        #endregion

    }
}