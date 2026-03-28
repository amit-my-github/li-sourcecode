using LI.Core.Common.RegularExpressions;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;
using MaximumLengthValue = LI.Core.Database.Tables.AppUser;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Registration view model class
    /// </summary>
    public class RegistrationViewModel : BaseViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(MaximumLengthValue.FullName)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        [Mandatory]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [MaximumLength(MaximumLengthValue.Email)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.EmailAddress))]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the captcha.
        /// </summary>
        /// <value>
        /// The captcha.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
        public CaptchaViewModel Captcha { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is registration processed.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is registration processed; otherwise, <c>false</c>.
        /// </value>
        public bool IsRegistrationProcessed { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [ignore automatic sso].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [ignore automatic sso]; otherwise, <c>false</c>.
        /// </value>
        public string IgnoreAutoSso { get; set; }

        #endregion
    }
}