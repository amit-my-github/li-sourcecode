using LI.Core.Common.RegularExpressions;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;
using MaximumLengthValue = LI.Core.Database.Tables.AppUser;

namespace LI.Web.ViewModel
{

    /// <summary>
    /// User information view model class
    /// </summary>
    public class UserInformationViewModel : BaseViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        /// <value>
        /// The user id.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [MaximumLength(MaximumLengthValue.Email)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserInformationEmail))]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        [InputValidation]
        [MaximumLength(MaximumLengthValue.FullName)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [use alternative user identifier].
        /// </summary>
        /// <value>
        /// <c>true</c> if [use alternative user identifier]; otherwise, <c>false</c>.
        /// </value>
        public bool UseAlternativeUserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is create mode.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is create mode; otherwise, <c>false</c>.
        /// </value>
        public bool IsCreateMode { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        /// <value>
        /// The URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string Url { get; set; }

        #endregion
    }
}