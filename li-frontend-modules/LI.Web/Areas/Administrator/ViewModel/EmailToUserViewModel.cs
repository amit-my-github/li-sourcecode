using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using LI.Web.ViewModel;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Email to user view model class
    /// </summary>
    public class EmailToUserViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailToUserViewModel"/> class.
        /// </summary>
        public EmailToUserViewModel()
        {
            SelectedUserGroups = new List<string>();
            UserGroups = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        [Mandatory]
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the selected user groups.
        /// </summary>
        /// <value>
        /// The selected user groups.
        /// </value>
        [Mandatory]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Users))]
        public ICollection<string> SelectedUserGroups { get; private set; }

        /// <summary>
        /// Gets or sets the email subject.
        /// </summary>
        /// <value>
        /// The email subject.
        /// </value>
        [Mandatory]
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserEmailSubject))]
        public string EmailSubject { get; set; }

        /// <summary>
        /// Gets or sets the content of the editor.
        /// </summary>
        /// <value>
        /// The content of the editor.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserEmailText))]
        [AllowHtml]
        public string EditorContent { get; set; }

        /// <summary>
        /// Gets the user groups.
        /// </summary>
        /// <value>
        /// The user groups.
        /// </value>
        public ICollection<SelectListItem> UserGroups { get; private set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        #endregion

    }
}