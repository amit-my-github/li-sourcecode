using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company contact detail class.
    /// </summary>
    public class CustomerSsoConfiguration
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the customer's functional contact person name.
        /// </summary>
        /// <value>
        /// The customer's functional contact person name.
        /// </value>
        public string FunctionalPersonName { get; set; }

        /// <summary>
        /// Gets or sets the customer's functional contact person email address.
        /// </summary>
        /// <value>
        /// The customer's functional contact person email address.
        /// </value>
        public string FunctionalPersonEmail { get; set; }

        /// <summary>
        /// Gets or sets the customer's functional contact person phone no.
        /// </summary>
        /// <value>
        /// The customer's functional contact person phone no.
        /// </value>
        public string FunctionalPersonTelephone { get; set; }

        /// <summary>
        /// Gets or sets the customer's Technical contact person name.
        /// </summary>
        /// <value>
        /// The customer's Technical contact person name.
        /// </value>
        public string TechnicalPersonName { get; set; }

        /// <summary>
        /// Gets or sets the customer's Technical contact person email address.
        /// </summary>
        /// <value>
        /// The customer's Technical contact person email address.
        /// </value>
        public string TechnicalPersonEmail { get; set; }

        /// <summary>
        /// Gets or sets the customer's Technical contact person phone no.
        /// </summary>
        /// <value>
        /// The customer's Technical contact person phone no.
        /// </value>
        public string TechnicalPersonTelephone { get; set; }

        /// <summary>
        /// Gets or sets the remarks.
        /// </summary>
        /// <value>
        /// The remarks.
        /// </value>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the setup Identifier.
        /// </summary>
        /// <value>
        /// The setup Identifier.
        /// </value>
        public long SetupId { get; set; }

        /// <summary>
        /// Gets or sets the company Identifier.
        /// </summary>
        /// <value>
        /// The company Identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the customer sso Setups.
        /// </summary>
        /// <value>
        /// The customer sso Setups.
        /// </value>
        public IDictionary<long,string> CustomerSsoSetups { get; set; }
    }
}
