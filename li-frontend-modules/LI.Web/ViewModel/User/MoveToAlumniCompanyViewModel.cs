using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.ViewModel.User
{
    /// <summary>
    /// Move to alumni company view model class
    /// </summary>
    public class MoveToAlumniCompanyViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether hide form.
        /// </summary>
        /// <value>
        ///   <c>true</c> if hide form; otherwise, <c>false</c>.
        /// </value>
        public bool HideForm { get; set; }

        /// <summary>
        /// Gets or sets the content text.
        /// </summary>
        /// <value>
        /// The content text.
        /// </value>
        public string ContentText { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        [Mandatory]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [MaximumLength(AppUser.Email)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.EmailAddress))]
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the when to move.
        /// </summary>
        /// <value>
        /// The when to move.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.WhenToMoveAccount))]
        public string WhenToMove { get; set; }

        /// <summary>
        /// Gets or sets the scheduled on.
        /// </summary>
        /// <value>
        /// The scheduled on.
        /// </value>
        [MaximumLength(10)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.ScheduleDate))]
        public string ScheduledOn { get; set; }

        /// <summary>
        /// Gets or sets the field1.
        /// </summary>
        /// <value>
        /// The field1.
        /// </value>
        [MaximumLength(UserField.Field)]
        [InputValidation]
        public string Field1 { get; set; }

        /// <summary>
        /// Gets or sets the field2.
        /// </summary>
        /// <value>
        /// The field2.
        /// </value>
        [MaximumLength(UserField.Field)]
        [InputValidation]
        public string Field2 { get; set; }

        /// <summary>
        /// Gets or sets the field3.
        /// </summary>
        /// <value>
        /// The field3.
        /// </value>
        [MaximumLength(UserField.Field)]
        [InputValidation]
        public string Field3 { get; set; }

        /// <summary>
        /// Gets or sets the level1.
        /// </summary>
        /// <value>
        /// The level1.
        /// </value>
        [MaximumLength(UserField.Level)]
        [InputValidation]
        public string Level1 { get; set; }

        /// <summary>
        /// Gets or sets the level2.
        /// </summary>
        /// <value>
        /// The level2.
        /// </value>
        [MaximumLength(UserField.Level)]
        [InputValidation]
        public string Level2 { get; set; }

        /// <summary>
        /// Gets or sets the level3.
        /// </summary>
        /// <value>
        /// The level3.
        /// </value>
        [MaximumLength(UserField.Level)]
        [InputValidation]
        public string Level3 { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is cancel request.
        /// </summary>
        /// <value>
        /// True if this instance is a cancel request; otherwise, false
        /// </value>
        public bool IsCancelRequest { get; set; }

        #endregion
    }
}