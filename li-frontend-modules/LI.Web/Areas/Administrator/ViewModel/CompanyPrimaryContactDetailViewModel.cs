using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Company primary contact detail view model class.
    /// </summary>
    public class CompanyPrimaryContactDetailViewModel
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(Company.ContactPersonName)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        [InputValidation]
        [MaximumLength(Company.FunctionArea)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Function))]
        public string FunctionArea { get; set; }

        /// <summary>
        /// Gets or sets the phone no.
        /// </summary>
        /// <value>
        /// The phone no.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(Company.PhoneNo)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.TelephoneNumber))]
        [RegularExpression(TelephoneRegex.Telephone, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidPhoneNo))]
        public string PhoneNo { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(Company.EmailAddress)]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.EmailAddress))]
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the address.
        /// </summary>
        /// <value>
        /// The address.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(Company.Address)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.AdminCompanyDetailPrimaryContactMailingAddress))]
        public string Address { get; set; }

        /// <summary>
        /// Gets or sets the postcode.
        /// </summary>
        /// <value>
        /// The postcode.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(Company.Postcode)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Postcode))]
        public string Postcode { get; set; }

        /// <summary>
        /// Gets or sets the city.
        /// </summary>
        /// <value>
        /// The city.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(Company.Place)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.City))]
        public string City { get; set; }
    }
}