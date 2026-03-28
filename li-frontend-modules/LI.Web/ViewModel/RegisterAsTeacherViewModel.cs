using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Register as teacher view model class
    /// </summary>
    public class RegisterAsTeacherViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the fields.
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserField))]
        public ICollection<string> Fields { get; set; }

        /// <summary>
        /// Gets or sets the disciplines.
        /// </summary>
        /// <value>
        /// The disciplines.
        /// </value>
        public ICollection<SelectListItem> Disciplines { get; set; }

        /// <summary>
        /// Gets or sets the discipline.
        /// </summary>
        /// <value>
        /// The discipline.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserDiscipline))]
        public long? DisciplineId { get; set; }

        /// <summary>
        /// Gets or sets the roles.
        /// </summary>
        /// <value>
        /// The roles.
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.UserProfessionalRole))]
        public ICollection<string> ProfessionalRoles { get; set; }

        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(AppUser.FullName)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the phone no.
        /// </summary>
        /// <value>
        /// The phone no.
        /// </value>
        [InputValidation]
        [MaximumLength(AppUser.Telephone)]
        [RegularExpression(TelephoneRegex.Telephone, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidPhoneNo))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.TelephoneNumber))]
        public string PhoneNo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is agreed.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is agreed; otherwise, <c>false</c>.
        /// </value>
        public bool IsAgreed { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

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