using LI.Core.Common.RegularExpressions;
using LI.Model.BusinessModel.Company;
using LI.Web.Core.Annotations;
using LI.Web.Core.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    ///Company sso detail view model class
    /// </summary>
    public class CompanySsoConfigurationViewModel
    {

        /// <summary>
        /// Gets or sets the customer's functional contact person name.
        /// </summary>
        /// <value>
        /// The customer's functional contact person name.
        /// </value>
        [InputValidation]
        [MaximumLength(LI.Core.Database.Tables.CustomerSsoConfiguration.FunctionalPersonName)]
        public string FunctionalPersonName { get; set; }

        /// <summary>
        /// Gets or sets the customer's functional contact person email address.
        /// </summary>
        /// <value>
        /// The customer's functional contact person email address.
        /// </value>
        [InputValidation]
        [MaximumLength(LI.Core.Database.Tables.CustomerSsoConfiguration.FunctionalPersonEmail)]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        public string FunctionalPersonEmail { get; set; }

        /// <summary>
        /// Gets or sets the customer's functional contact person phone no.
        /// </summary>
        /// <value>
        /// The customer's functional contact person phone no.
        /// </value>
        [InputValidation]
        [MaximumLength(LI.Core.Database.Tables.CustomerSsoConfiguration.FunctionalPersonTelephone)]
        public string FunctionalPersonTelephone { get; set; }

        /// <summary>
        /// Gets or sets the customer's Technical contact person name.
        /// </summary>
        /// <value>
        /// The customer's Technical contact person name.
        /// </value>
        [InputValidation]
        [MaximumLength(LI.Core.Database.Tables.CustomerSsoConfiguration.TechnicalPersonName)]
        public string TechnicalPersonName { get; set; }

        /// <summary>
        /// Gets or sets the customer's Technical contact person email address.
        /// </summary>
        /// <value>
        /// The customer's Technical contact person email address.
        /// </value>
        [InputValidation]
        [MaximumLength(LI.Core.Database.Tables.CustomerSsoConfiguration.TechnicalPersonEmail)]
        [RegularExpression(EmailAddressRegex.Email, ErrorMessageResourceType = typeof(TextResources), ErrorMessageResourceName = nameof(TextResources.InvalidEmail))]
        public string TechnicalPersonEmail { get; set; }

        /// <summary>
        /// Gets or sets the customer's Technical contact person phone no.
        /// </summary>
        /// <value>
        /// The customer's Technical contact person phone no.
        /// </value>
        [InputValidation]
        [MaximumLength(LI.Core.Database.Tables.CustomerSsoConfiguration.TechnicalPersonTelephone)]
        public string TechnicalPersonTelephone { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        [InputValidation]
        [MaximumLength(LI.Core.Database.Tables.CustomerSsoConfiguration.Remarks)]
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the setup Identifier.
        /// </summary>
        /// <value>
        /// The setup Identifier.
        /// </value>
        public long SetupId { get; set; }

        /// <summary>
        /// Gets or sets the customer sso Setups.
        /// </summary>
        /// <value>
        /// The customer sso Setups.
        /// </value>
        public ICollection<CustomerSsoSetup> CustomerSsoSetups { get; set; }
    }
}
