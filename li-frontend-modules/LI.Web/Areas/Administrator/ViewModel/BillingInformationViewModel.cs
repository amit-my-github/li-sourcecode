using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Billing information view model class.
    /// </summary>
    public class BillingInformationViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the address.
        /// </summary>
        /// <value>
        /// The address.
        /// </value>        
        [InputValidation]
        [MaximumLength(Company.InvoiceAddress)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.BillingAddress))]
        public string Address { get; set; }

        /// <summary>
        /// Gets or sets the postcode.
        /// </summary>
        /// <value>
        /// The postcode.
        /// </value>
        [InputValidation]
        [MaximumLength(Company.InvoicePostcode)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Postcode))]
        public string Postcode { get; set; }

        /// <summary>
        /// Gets or sets the city.
        /// </summary>
        /// <value>
        /// The city.
        /// </value>
        [InputValidation]
        [MaximumLength(Company.InvoiceCity)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.City))]
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        [InputValidation]
        [MaximumLength(Company.InvoiceEmailAddress)]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.EmailAddress))]
        public string EmailAddress { get; set; }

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