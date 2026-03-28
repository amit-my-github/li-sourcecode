using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Model.BusinessModel.AccessRights;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Web.Mvc;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Access right view model class
    /// </summary>
    public class AccessRightViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessRightViewModel"/> class.
        /// </summary>
        public AccessRightViewModel()
        {
            ImportOptions = new List<SelectListItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<AccessRightPublisher> Publishers { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is user mode.
        /// </summary>
        /// <value>
        /// true when access page open in user mode otherwise it's false.
        /// </value>
        public bool IsUserMode { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        [InputValidation]
        [ExcludeFromCodeCoverage]
        [MaximumLength(AccessRightsDetails.Remarks)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Comments))]
        public string Remark { get; set; }

        /// <summary>
        /// Gets or sets the search.
        /// </summary>
        /// <value>
        /// The search.
        /// </value>
        [ExcludeFromCodeCoverage]
        public string Search { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is valid company.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is valid company; otherwise, <c>false</c>.
        /// </value>
        public bool IsValidCompany { get; set; }

        /// <summary>
        /// Gets or sets the import options.
        /// </summary>
        /// <value>
        /// The import options.
        /// </value>
        public ICollection<SelectListItem> ImportOptions { get; }

        /// <summary>
        /// Gets or sets the import option.
        /// </summary>
        /// <value>
        /// The import option.
        /// </value>
        [ExcludeFromCodeCoverage]
        public string ImportOption { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        [InputValidation]
        [ExcludeFromCodeCoverage]
        [MaximumLength(AccessRightsDetails.ContactEmailAddress)]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]   
        public string ContactEmailAddress { get; set; }

        #endregion
    }
}