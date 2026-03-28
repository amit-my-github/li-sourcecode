using LI.Web.Core.Configuration;
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Website URL manager class
    /// </summary>
    public static class WebsiteUrlManager
    {
        #region Member variables

        /// <summary>
        /// The theme folder path
        /// </summary>
        private const string ThemeFolderPath = "Content/Themes/{0}/";

        #endregion

        #region Properties

        /// <summary>
        /// Gets the website base address.
        /// </summary>
        /// <value>
        /// The website base address.
        /// </value>
        public static string WebsiteBaseAddress
        {
            get
            {
                var baseAddress = AppSettingManager.WebsiteBaseAddress.Trim().TrimEnd(Convert.ToChar("/", CultureInfo.InvariantCulture)) + "/";
                if (baseAddress.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                {
                    baseAddress = Regex.Replace(baseAddress, "http://", "https://", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                }
                return baseAddress;
            }
        }

        /// <summary>
        /// Gets the session health check Url.
        /// </summary>
        /// <value>
        /// The session health check Url.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public static string SessionHealthCheckUrl
        {
            get
            {
                return AppSettingManager.SessionHealthCheckUrl.Trim().TrimEnd(Convert.ToChar("/", CultureInfo.InvariantCulture)) + "/";
            }
        }
       
        /// <summary>
        /// Gets the common image path.
        /// </summary>
        /// <value>
        /// The common image path.
        /// </value>
        public static string CommonImagePath
        {
            get
            {
                return WebsiteBaseAddress + "Content/Images/";
            }
        }

        /// <summary>
        /// Gets the common image relative path.
        /// </summary>
        /// <value>
        /// The common image relative path.
        /// </value>
        public static string CommonImageRelativePath
        {
            get
            {
                return "~/Content/Images/";
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the theme image path.
        /// </summary>
        /// <returns>
        /// Returns theme image path
        /// </returns>
        public static string GetThemeImagePath()
        {
            return WebsiteBaseAddress + string.Format(CultureInfo.InvariantCulture, ThemeFolderPath + "Images/", ThemeManager.GetCurrentTheme());
        }
        
        /// <summary>
        /// Gets the theme image path.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns theme image path
        /// </returns>
        public static string GetThemeImagePath(string subSiteCode)
        {
            return WebsiteBaseAddress + string.Format(CultureInfo.InvariantCulture, ThemeFolderPath + "Images/", ThemeManager.GetCurrentTheme(subSiteCode));
        }

        /// <summary>
        /// Gets the theme image.
        /// </summary>
        /// <param name="themeName">Name of the theme.</param>
        /// <param name="imageName">Name of the image.</param>
        /// <returns>
        /// Returns image url
        /// </returns>
        public static string GetThemeImage(string themeName, string imageName)
        {
            return string.Format(CultureInfo.InvariantCulture, ThemeFolderPath + "Images/{1}", themeName, imageName);
        }

        /// <summary>
        /// Gets the HTTPS URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>
        /// Returns HTTPS URL
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string GetHttpsUrl(string url)
        {
            if (AppSettingManager.ForceHttps && !string.IsNullOrWhiteSpace(url) && url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            {
                url = Regex.Replace(url, "http://", "https://", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
            }
            return url;
        }

        #endregion
    }
}