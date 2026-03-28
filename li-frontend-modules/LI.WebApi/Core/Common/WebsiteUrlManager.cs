using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace LI.WebApi.Core.Common
{
    /// <summary>
    /// Website URL manager class
    /// </summary>
    public static class WebsiteUrlManager
    {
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
                var baseAddress = Configuration.AppSettingManager.WebsiteBaseAddress.Trim().TrimEnd(Convert.ToChar("/", CultureInfo.InvariantCulture)) + "/";
                if (baseAddress.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                {
                    baseAddress = Regex.Replace(baseAddress, "http://", "https://", RegexOptions.IgnoreCase, TimeSpan.FromSeconds(60));
                }
                return baseAddress;
            }
        }

        #endregion
    }
}