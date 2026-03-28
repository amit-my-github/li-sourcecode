namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company setting site configuration data class
    /// </summary>

    public class CompanySettingSiteConfiguration
    {

        /// <summary>
        /// Gets or sets the themecolor.
        /// </summary>
        /// <value>
        /// The themecolor.
        /// </value>
        public string ThemeColor { get; set; }

        /// <summary>
        /// Gets or sets the subsite identifier.
        /// </summary>
        /// <value>
        /// The subsite identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the subsitename.
        /// </summary>
        /// <value>
        /// The subsitename.
        /// </value>
        public string SubSiteName { get; set; }

        /// <summary>
        /// Gets or sets the color of the secondary theme.
        /// </summary>
        /// <value>
        /// The color of the secondary theme.
        /// </value>
        public string SecondaryThemeColor { get; set; }

        /// <summary>
        /// Gets or sets the fore color of the secondary theme.
        /// </summary>
        /// <value>
        /// The fore color of the secondary theme.
        /// </value>
        public string SecondaryThemeForeColor { get; set; }

        /// <summary>
        /// Gets or sets the logo.
        /// </summary>
        /// <value>
        /// The logo.
        /// </value>
        public Logo Logo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is logo exists.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is logo exists; otherwise, <c>false</c>.
        /// </value>
        public bool IsLogoExists { get; set; }

    }
}
