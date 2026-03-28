using LI.Core.Common.RegularExpressions;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel.Document
{
    /// <summary>
    /// Book order view model class
    /// </summary>
    public class BookOrderViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the title.
        /// </summary>
        /// <value>
        /// The title.
        /// </value>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the bibis code.
        /// </summary>
        /// <value>
        /// The bibis code.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
        public string BibisCode { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(200)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the user email.
        /// </summary>
        /// <value>
        /// The user email.
        /// </value>
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.EmailAddress))]
        [MaximumLength(100)]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        public string UserEmail { get; set; }

        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        [InputValidation]
        [MaximumLength(200)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Department))]
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>
        /// The message.
        /// </value>
        [InputValidation]
        [MaximumLength(2000)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.BookOrderLabelMessage))]
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to show form.
        /// </summary>
        /// <value>
        /// True, if show form; otherwise, false.
        /// </value>
        public bool ShowForm { get; set; }

        #endregion
    }
}