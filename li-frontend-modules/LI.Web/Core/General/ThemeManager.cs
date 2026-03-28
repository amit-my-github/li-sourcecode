using LI.Core.Common.Constants;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Theme manager class
    /// </summary>
    public static class ThemeManager
    {
        #region Properties

        /// <summary>
        /// Gets the default theme.
        /// </summary>
        /// <value>
        /// The default theme.
        /// </value>
        public static string DefaultTheme
        {
            get
            {
                return SubSiteManager.DefaultSubSite.DefaultTheme;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the current theme.
        /// </summary>
        /// <returns>
        /// Returns theme name
        /// </returns>
        public static string GetCurrentTheme()
        {
            return GetTheme(null);
        }

        /// <summary>
        /// Gets the current theme.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns theme name
        /// </returns>
        public static string GetCurrentTheme(string subSiteCode)
        {
            return GetTheme(subSiteCode);
        }

        /// <summary>
        /// Gets the theme based image URL.
        /// </summary>
        /// <param name="imageName">Name of the image.</param>
        /// <returns>
        /// Returns theme based image URL
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string GetThemeBasedImageUrl(string imageName)
        {
            var currentTheme = GetCurrentTheme();
            var imageUrl = "~/" + WebsiteUrlManager.GetThemeImage(currentTheme, imageName);
            return imageUrl;
        }

        /// <summary>
        /// Gets the color of the primary theme.
        /// </summary>
        /// <param name="primaryThemeColor">Color of the primary theme.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Color of the primary theme
        /// </returns>
        public static string GetPrimaryThemeColor(string primaryThemeColor, string subSiteCode)
        {
            switch (subSiteCode)
            {
                case SubSiteCode.PublicIntelligence:
                    primaryThemeColor = !string.IsNullOrWhiteSpace(primaryThemeColor) ? primaryThemeColor : ThemeColor.PublicIntelligencePrimary;
                    break;
                case SubSiteCode.TaxIntelligence:
                    primaryThemeColor = !string.IsNullOrWhiteSpace(primaryThemeColor) ? primaryThemeColor : ThemeColor.TaxIntelligencePrimary;
                    break;
                default:
                    primaryThemeColor = !string.IsNullOrWhiteSpace(primaryThemeColor) ? primaryThemeColor : ThemeColor.LegalIntelligencePrimary;
                    break;
            }
            return primaryThemeColor;
        }

        /// <summary>
        /// Gets the color of the secondary theme.
        /// </summary>
        /// <param name="secondaryThemeColor">Color of the secondary theme.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Color of the secondary theme
        /// </returns>
        public static string GetSecondaryThemeColor(string secondaryThemeColor, string subSiteCode)
        {
            switch (subSiteCode)
            {
                case SubSiteCode.PublicIntelligence:
                    secondaryThemeColor = !string.IsNullOrWhiteSpace(secondaryThemeColor) ? secondaryThemeColor : ThemeColor.PublicIntelligenceSecondary;
                    break;
                case SubSiteCode.TaxIntelligence:
                    secondaryThemeColor = !string.IsNullOrWhiteSpace(secondaryThemeColor) ? secondaryThemeColor : ThemeColor.TaxIntelligenceSecondary;
                    break;
                default:
                    secondaryThemeColor = !string.IsNullOrWhiteSpace(secondaryThemeColor) ? secondaryThemeColor : ThemeColor.LegalIntelligenceSecondary;
                    break;
            }
            return secondaryThemeColor;
        }


        /// <summary>
        /// Gets the fore color of the secondary theme.
        /// </summary>
        /// <param name="secondaryThemeForeColor">Fore color of the secondary theme.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Fore color of the secondary theme
        /// </returns>
        public static string GetSecondaryThemeForeColor(string secondaryThemeForeColor, string subSiteCode)
        {

            switch (subSiteCode)
            {
                case SubSiteCode.PublicIntelligence:
                    secondaryThemeForeColor = !string.IsNullOrWhiteSpace(secondaryThemeForeColor) ? secondaryThemeForeColor : ThemeColor.PublicIntelligenceSecondaryForeColor;
                    break;
                case SubSiteCode.TaxIntelligence:
                    secondaryThemeForeColor = !string.IsNullOrWhiteSpace(secondaryThemeForeColor) ? secondaryThemeForeColor : ThemeColor.TaxIntelligenceSecondaryForeColor;
                    break;
                default:
                    secondaryThemeForeColor = !string.IsNullOrWhiteSpace(secondaryThemeForeColor) ? secondaryThemeForeColor : ThemeColor.LegalIntelligenceSecondaryForeColor;
                    break;
            }
            return secondaryThemeForeColor;
        }

        /// <summary>
        /// Gets the theme.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns theme name
        /// </returns>
        private static string GetTheme(string subSiteCode)
        {
            var siteInfo = !string.IsNullOrWhiteSpace(subSiteCode) ? SubSiteManager.GetSubSiteInformation(subSiteCode) : SubSiteManager.GetSubSiteInformation();
            return siteInfo.DefaultTheme;
        }
        
        #endregion
    }
}