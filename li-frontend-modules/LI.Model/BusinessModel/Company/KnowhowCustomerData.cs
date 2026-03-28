namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Knowhow customer data class
    /// </summary>
    public class KnowhowCustomerData
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the contact person.
        /// </summary>
        /// <value>
        /// The name of the contact person.
        /// </value>
        public string ContactPersonName { get; set; }

        /// <summary>
        /// Gets or sets the contact person email.
        /// </summary>
        /// <value>
        /// The contact person email.
        /// </value>
        public string ContactPersonEmail { get; set; }

        /// <summary>
        /// Gets or sets the contact person telephone.
        /// </summary>
        /// <value>
        /// The contact person telephone.
        /// </value>
        public string ContactPersonTelephone { get; set; }

        /// <summary>
        /// Gets or sets the name of the technical person.
        /// </summary>
        /// <value>
        /// The name of the technical person.
        /// </value>
        public string TechnicalPersonName { get; set; }

        /// <summary>
        /// Gets or sets the technical person email.
        /// </summary>
        /// <value>
        /// The technical person email.
        /// </value>
        public string TechnicalPersonEmail { get; set; }

        /// <summary>
        /// Gets or sets the technical person telephone.
        /// </summary>
        /// <value>
        /// The technical person telephone.
        /// </value>
        public string TechnicalPersonTelephone { get; set; }

        /// <summary>
        /// Gets or sets the synchronize program download path.
        /// </summary>
        /// <value>
        /// The synchronize program download path.
        /// </value>
        public string SyncProgramDownloadPath { get; set; }
        
        /// <summary>
        /// Gets or sets the is new knowhow customer.
        /// </summary>
        /// <value>
        /// True if new knowhow customer otherwise false.
        /// </value>
        public bool IsNewKnowhowCustomer { get; set; }

    }
}