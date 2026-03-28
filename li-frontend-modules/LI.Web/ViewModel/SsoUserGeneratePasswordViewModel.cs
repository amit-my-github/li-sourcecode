using LI.Core.Common.RegularExpressions;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Sso user generate password view model class
    /// </summary>
    public class SsoUserGeneratePasswordViewModel
    {
        /// <summary>
        /// Gets or sets the new password.
        /// </summary>
        /// <value>
        /// The new password.
        /// </value>
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.NewPassword))]
        [StringLength(50, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.PasswordMinLength), MinimumLength = 8)]
        [RegularExpression(PasswordRegex.Password, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.PasswordValidationMessage))]
        public string NewPassword { get; set; }

        /// <summary>
        /// Gets or sets the Confirm Password.
        /// </summary>
        /// <value>
        /// The Confirm Password.
        /// </value>
        [Mandatory]
        [Compare("NewPassword")]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.ConfirmPassword))]
        public string ConfirmPassword { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.EmailAddress))]
        public string Email { get; set; }
    }
}