using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// LogOn view model
    /// </summary>
    public class LogOnViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [MaximumLength(AppUser.Email)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.EmailAddress))]
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        /// <value>
        /// The password.
        /// </value>
        [DataType(DataType.Password)]
        [MaximumLength(50)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Password))]
        [InputValidation]
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [remember me].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [remember me]; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.LogMeAutomatically))]
        public bool RememberMe { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use alternative user identifier].
        /// </summary>
        /// <value>
        /// <c>true</c> if [use alternative user identifier]; otherwise, <c>false</c>.
        /// </value>
        public bool UseAlternativeUserId { get; set; }

        /// <summary>
        /// Gets or sets the alternative user identifier.
        /// </summary>
        /// <value>
        /// The alternative user identifier.
        /// </value>
        public string AlternativeUserId { get; set; }

        /// <summary>
        /// Gets or sets the sso email.
        /// </summary>
        /// <value>
        /// The sso email.
        /// </value>
        public string SsoEmail { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [remember my email].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [remember my email]; otherwise, <c>false</c>.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.RememberEmailAddress))]
        public bool RememberMyEmail { get; set; }

        #endregion	
    }
}