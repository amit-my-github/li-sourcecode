using LI.Core.Common.RegularExpressions;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Change Password View Model Class
    /// </summary>
    public class ChangePasswordViewModel
    {
        #region Properties


        /// <summary>
        /// Gets or sets the new password.
        /// </summary>
        /// <value>
        /// The new password.
        /// </value>
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.NewPassword))]
        [StringLength(50, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = "PasswordMinLength", MinimumLength = 8)]
        [RegularExpression(PasswordRegex.Password, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.PasswordValidationMessage))]
        [InputValidation]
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
        [InputValidation]
        public string ConfirmPassword { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is team condition.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is team condition; otherwise, <c>false</c>.
        /// </value>
        public bool IsTermConditionCheckBoxVisible { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is term and condition accepted.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is term and condition accepted; otherwise, <c>false</c>.
        /// </value>
        public bool IsTermAndConditionAccepted { get; set; }
        

        #endregion
    }
}