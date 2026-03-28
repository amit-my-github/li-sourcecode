namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company subsite access class.
    /// </summary>
    public class CompanySubSiteAccess
    {
        /// <summary>
        /// Gets or sets the color of the theme.
        /// </summary>
        /// <value>
        /// The color of the theme.
        /// </value>
        public string ThemeColor { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the name of the sub site.
        /// </summary>
        /// <value>
        /// The name of the sub site.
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
        /// Gets or sets the logo image.
        /// </summary>
        /// <value>
        /// The logo image.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays")]
        public byte[] LogoImage { get; set; }

        /// <summary>
        /// Gets or sets the type of the logo image content.
        /// </summary>
        /// <value>
        /// The type of the logo image content.
        /// </value>
        public string LogoImageContentType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is logo exists.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is logo exists; otherwise, <c>false</c>.
        /// </value>
        public bool IsLogoExists { get; set; }

    }
}
