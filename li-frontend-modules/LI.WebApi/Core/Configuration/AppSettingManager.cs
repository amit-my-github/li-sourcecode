using LI.Configuration.Web;
using System;

namespace LI.WebApi.Core.Configuration
{
    /// <summary>
    /// Application setting manager class
    /// </summary>
    public static class AppSettingManager
    {
        #region Member variables

        private static IAppSettingManager _manager = new LI.Configuration.Web.AppSettingManager();

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes the <see cref="AppSettingManager"/> class.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline")]
        static AppSettingManager()
        {
            LI.Configuration.Web.AppSettingManager.LogFilePath = AppDomain.CurrentDomain.BaseDirectory + @"App_Data\Logs\ApplicationLog.txt";
            LI.Configuration.Web.AppSettingManager.AppSettingFilePath = AppDomain.CurrentDomain.BaseDirectory + @"Config\";
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the service base address.
        /// </summary>
        /// <value>
        /// The service base address.
        /// </value>
        public static string ServiceBaseAddress
        {
            get { return GetKey("ServiceBaseAddress", string.Empty, true); }
        }
       
        /// <summary>
        /// Gets the view log token.
        /// </summary>
        /// <value>
        /// The view log token.
        /// </value>
        public static string ViewLogToken
        {
            get { return GetKey("ViewLogToken", string.Empty); }
        }


        /// <summary>
        /// Gets a value indicating whether end point allow insecure HTTP.
        /// </summary>
        /// <value>
        /// <c>true</c> if end point allow insecure HTTP; otherwise, <c>false</c>.
        /// </value>
        public static bool EndPointAllowInsecureHttp
        {
            get { return GetKey("endpoint:AllowInsecureHttp", false, true); }
        }

        /// <summary>
        /// Gets the website base address.
        /// </summary>
        /// <value>
        /// The website base address.
        /// </value>
        public static string WebsiteBaseAddress
        {
            get { return GetKey("WebsiteBaseAddress", string.Empty); }
        }


        /// <summary>
        /// Gets a value indicating whether allow oAuth on insecure HTTP.
        /// </summary>
        /// <value>
        /// <c>true</c> if allow insecure HTTP; otherwise, <c>false</c>.
        /// </value>
        public static bool OAuthAllowInsecureHttp
        {
            get { return GetKey("oauth:AllowInsecureHttp", false, true); }
        }

        /// <summary>
        /// Gets the base URL of API.
        /// </summary>
        /// <value>
        /// The base URL of API.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string BaseUrlOfApi
        {
            get { return GetKey("BaseUrlOfApi", string.Empty, true).TrimEnd('/') + "/"; }
        }

        /// <summary>
        /// Gets the health check token.
        /// </summary>
        /// <value>
        /// The health check token.
        /// </value>
        public static string HealthCheckToken
        {
            get { return GetKey("HealthCheckToken", string.Empty); }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sets the application setting manager.
        /// </summary>
        /// <param name="appManager">The application manager.</param>
        public static void SetAppSettingManager(IAppSettingManager appManager)
        {
            _manager = appManager;
        }

        /// <summary>
        /// Reloads this instance.
        /// </summary>
        public static void Reload()
        {
            _manager.ReloadConfig();
        }

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="defaultValue">The default value.</param><returns>
        /// Returns T
        /// </returns>
        private static T GetKey<T>(string key, T defaultValue)
        {
            return _manager.GetKeyInternal(key, defaultValue);
        }

        /// <summary>
        /// Gets the key.
        /// </summary>
        /// <typeparam name="T">Type of value</typeparam>
        /// <param name="key">The key.</param>
        /// <param name="defaultValue">The default value.</param>
        /// <param name="useDefaultOnError">if set to <c>true</c> [use default on error].</param><returns>
        /// Returns T
        /// </returns>
        private static T GetKey<T>(string key, T defaultValue, bool useDefaultOnError)
        {
            return _manager.GetKeyInternal(key, defaultValue, useDefaultOnError);
        }

        #endregion
    }
}