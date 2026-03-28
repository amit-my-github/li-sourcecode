using LI.Model.BusinessModel.Company;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;
using System.Web;
using MaximumLengthValue = LI.Core.Database.Tables.Company;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Company setting view model class
    /// </summary>
    public class CompanySettingSiteConfigurationViewModel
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
        /// Gets or sets the color.
        /// </summary>
        /// <value>
        /// The color.
        /// </value>
        [MaximumLength(MaximumLengthValue.ThemeColor)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyPrimaryThemeColor))]
        [RegularExpression(LI.Core.Common.RegularExpressions.ColorCodeRegex.ColorCode, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.AdminCompanyPrimaryThemeColor))]
        public string ThemeColor { get; set; }
        
        /// <summary>
        /// Gets or sets the color of the secondary theme.
        /// </summary>
        /// <value>
        /// The color of the secondary theme.
        /// </value>
        [MaximumLength(MaximumLengthValue.ThemeColor)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanySecondaryThemeColor))]
        [RegularExpression(LI.Core.Common.RegularExpressions.ColorCodeRegex.ColorCode, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.AdminCompanySecondaryThemeColor))]
        public string SecondaryThemeColor { get; set; }
        
        /// <summary>
        /// Gets or sets the fore color of the secondary theme.
        /// </summary>
        /// <value>
        /// The fore color of the secondary theme.
        /// </value>
        [MaximumLength(MaximumLengthValue.ThemeColor)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanySecondaryThemeForeColor))]
        [RegularExpression(LI.Core.Common.RegularExpressions.ColorCodeRegex.ColorCode, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.AdminCompanySecondaryThemeForeColor))]
        public string SecondaryThemeForeColor { get; set; }

        /// <summary>
        /// Gets or sets the logo.
        /// </summary>
        /// <value>
        /// The logo.
        /// </value>
        public Logo Logo { get; set; }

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