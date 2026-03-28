using LI.Core.Common.RegularExpressions;
using LI.Core.Database.Tables;
using LI.Model.BusinessModel.Company;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using LI.Web.ViewModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Knowhow view model class
    /// </summary>
    public class KnowhowViewModel
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(KnowhowCustomer.ContactPersonName)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(KnowhowCustomer.ContactPersonEmail)]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.EmailAddress))]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the telephone.
        /// </summary>
        /// <value>
        /// The telephone.
        /// </value>
        [Mandatory]
        [InputValidation]
        [MaximumLength(KnowhowCustomer.ContactPersonTelephone)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.TelephoneNumber))]
        [RegularExpression(TelephoneRegex.Telephone, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidPhoneNo))]
        public string Telephone { get; set; }

        /// <summary>
        /// Gets or sets the name of the technical person.
        /// </summary>
        /// <value>
        /// The name of the technical person.
        /// </value>
        [InputValidation]
        [MaximumLength(KnowhowCustomer.TechnicalPersonName)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Name))]
        public string TechnicalPersonName { get; set; }

        /// <summary>
        /// Gets or sets the technical person telephone.
        /// </summary>
        /// <value>
        /// The technical person telephone.
        /// </value>
        [InputValidation]
        [MaximumLength(KnowhowCustomer.TechnicalPersonTelephone)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.TelephoneNumber))]
        [RegularExpression(TelephoneRegex.Telephone, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidPhoneNo))]
        public string TechnicalPersonTelephone { get; set; }

        /// <summary>
        /// Gets or sets the technical person email.
        /// </summary>
        /// <value>
        /// The technical person email.
        /// </value>
        [InputValidation]
        [MaximumLength(KnowhowCustomer.TechnicalPersonEmail)]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.EmailAddress))]
        public string TechnicalPersonEmail { get; set; }

        /// <summary>
        /// Gets or sets the knowhow library system identifier.
        /// </summary>
        /// <value>
        /// The knowhow library system identifier.
        /// </value>
        public int KnowhowLibrarySystemId { get; set; }

        /// <summary>
        /// Gets or sets the registration code.
        /// </summary>
        /// <value>
        /// The registration code.
        /// </value>
        public int? RegistrationCodeId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [send mail].
        /// </summary>
        /// <value>
        ///  indicate whether send mail after save   
        /// </value>
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.KnowhowSendMail))]
        public bool SendMail { get; set; }

        /// <summary>
        /// Gets or sets the synchronize program download path.
        /// </summary>
        /// <value>
        /// The synchronize program download path.
        /// </value>
        [InputValidation]
        [MaximumLength(KnowhowCustomer.SyncProgramDownloadPath)]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Download))]
        public string SyncProgramDownloadPath { get; set; }

        /// <summary>
        /// Gets or sets the library items.
        /// </summary>
        /// <value>
        /// The library items.
        /// </value>
        public List<KnowhowLibrarySystem> LibraryItems { get; set; }

        /// <summary>
        /// Gets or sets the registration codes.
        /// </summary>
        /// <value>
        /// The registration codes.
        /// </value>
        public ICollection<SyncProgramRegistrationData> RegistrationCodes { get; set; }

        /// <summary>
        /// Gets or sets the integration items.
        /// </summary>
        /// <value>
        /// The integration items.
        /// </value>
        public ICollection<KnowhowCustomerIntegrationDataViewModel> IntegrationItems { get; set; }

        /// <summary>
        /// Gets or sets the integration data.
        /// </summary>
        /// <value>
        /// The integration data.
        /// </value>
        public KnowhowCustomerIntegrationDataViewModel IntegrationData { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the note.
        /// </summary>
        /// <value>
        /// The note.
        /// </value>
        [InputValidation]
        [Display(ResourceType = typeof(TextResources), Name = nameof(TextResources.Note))]
        public string Note { get; set; }

        /// <summary>
        /// Gets or sets the customer identifier.
        /// </summary>
        /// <value>
        /// The customer identifier.
        /// </value>
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the is new knowhow customer.
        /// </summary>
        /// <value>
        /// The is new knowhow customer.
        /// </value>
        public bool IsNewKnowhowCustomer { get; set; }

        /// <summary>
        /// Gets or sets the company name.
        /// </summary>
        /// <value>
        /// The company name.
        /// </value>
        public string CompanyName { get; set; }

    }

}