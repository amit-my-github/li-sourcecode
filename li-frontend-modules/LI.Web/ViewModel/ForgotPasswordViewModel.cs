using LI.Core.Common.RegularExpressions;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Forgot Password View Model Class
    /// </summary>
    public class ForgotPasswordViewModel : BaseViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        [Mandatory]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [MaximumLength(250)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.ForgotPasswordEmailAddress))]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the captcha.
        /// </summary>
        /// <value>
        /// The captcha.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Captcha")]
        public CaptchaViewModel Captcha { get; set; }

        /// <summary>
        /// Is View home Buttion View On Home Page
        /// </summary>
        public bool IsViewHomeButton { get; set; }

        /// <summary>
        /// Gets or Sets the ActionMessageViewModel
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        #endregion
    }
}