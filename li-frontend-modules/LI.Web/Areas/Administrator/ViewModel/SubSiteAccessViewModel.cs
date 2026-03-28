using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Sub site access view model class.
    /// </summary>
    public class SubSiteAccessViewModel
    {
        /// <summary>
        /// Gets or sets the site name.
        /// </summary>
        /// <value>
        /// The site name.
        /// </value>
        public string SubSiteName { get; set; }

        /// <summary>
        /// Gets or sets the site id.
        /// </summary>
        /// <value>
        /// The site id.
        /// </value>
        public int SubSiteId { get; set; }
      
        /// <summary>
        /// Gets or sets the color of the theme.
        /// </summary>
        /// <value>
        /// The color of the theme.
        /// </value>
        [MaximumLength(Company.ThemeColor)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyPrimaryThemeColor))]
        [RegularExpression(LI.Core.Common.RegularExpressions.ColorCodeRegex.ColorCode, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = "AdminCompanyInvalidPrimaryThemeColorCodeMessage")]
        public string ThemeColor { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is access.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is access; otherwise, <c>false</c>.
        /// </value>
        public bool IsAccess { get; set; }

        /// <summary>
        /// Gets or sets the color of the secondary theme.
        /// </summary>
        /// <value>
        /// The color of the secondary theme.
        /// </value>
        [MaximumLength(Company.ThemeColor)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanySecondaryThemeColor))]
        [RegularExpression(LI.Core.Common.RegularExpressions.ColorCodeRegex.ColorCode, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = "AdminCompanyInvalidSecondaryThemeColorCodeMessage")]
        public string SecondaryThemeColor { get; set; }

        /// <summary>
        /// Gets or sets the fore color of the secondary theme.
        /// </summary>
        /// <value>
        /// The fore color of the secondary theme.
        /// </value>
        [MaximumLength(Company.ThemeColor)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanySecondaryThemeForeColor))]
        [RegularExpression(LI.Core.Common.RegularExpressions.ColorCodeRegex.ColorCode, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = "AdminCompanyInvalidSecondaryThemeForeColorCodeMessage")]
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
        /// Gets or sets the upload file.
        /// </summary>
        /// <value>
        /// The upload file.
        /// </value>
        public HttpPostedFileBase File { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is logo exists.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is logo exists; otherwise, <c>false</c>.
        /// </value>
        public bool IsLogoExists { get; set; }

    }
}