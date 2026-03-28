using LI.Core.Common.RegularExpressions;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Feedback view model class
    /// </summary>
    public class FeedbackViewModel : BaseViewModel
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
        [MaximumLength(500)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        [Mandatory]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [MaximumLength(500)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.EmailAddress))]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the type of the feedback.
        /// </summary>
        /// <value>
        /// The type of the feedback.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Type))]
        public string FeedbackType { get; set; }

        /// <summary>
        /// Gets or sets the topic.
        /// </summary>
        /// <value>
        /// The topic.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(500)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Subject))]
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the text.
        /// </summary>
        /// <value>
        /// The text.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(2000)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.ContactText))]
        public string Message { get; set; }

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