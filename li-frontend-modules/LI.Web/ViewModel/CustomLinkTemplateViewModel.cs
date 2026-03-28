using LI.Core.Common.RegularExpressions;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Add custom link view model class
    /// </summary>
    public class CustomLinkTemplateViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int? HomepageTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the feed URL.
        /// </summary>
        /// <value>
        /// The feed URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        [Mandatory]
        [RegularExpression(UrlRegex.Url, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.CustomLinkUrlInvalidMessage))]
        [MaximumLength(500)]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = "AddCustomLinkUrlLabel")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [Mandatory]
        [MaximumLength(100)]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = "Name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        #endregion
    }
}