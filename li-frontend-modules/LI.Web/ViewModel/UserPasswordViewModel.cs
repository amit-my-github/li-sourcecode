using LI.Core.Common.RegularExpressions;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// User Password View Model Class
    /// </summary>
    public class UserPasswordViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or Sets the Old Password
        /// </summary>
        /// <value>
        /// The Old Password
        /// </value>
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name =  nameof(TextResources.UserPasswordOldPassword))]
        [InputValidation]
        public string OldPassword { get; set; }

        /// <summary>
        /// Gets or sets the Change Password.
        /// </summary>
        /// <value>
        /// The Change Password.
        /// </value>
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.NewPassword))]
        [StringLength(50, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.PasswordMinLength), MinimumLength = 8)]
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
        [Compare("NewPassword", ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.UserPasswordNewPasswordConfirmPasswordNotMatch))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.ConfirmPassword))]
        [InputValidation]
        public string ConfirmPassword { get; set; }

        /// <summary>
        /// Gets or Sets the ActionMessageViewModel
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

    #endregion
    }
}