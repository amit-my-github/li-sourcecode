namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Knowhow customer integration data class
    /// </summary>
    public class KnowhowCustomerIntegrationData
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the knowhow customer identifier.
        /// </summary>
        /// <value>
        /// The knowhow customer identifier.
        /// </value>
        public int KnowhowCustomerId { get; set; }

        /// <summary>
        /// Gets or sets the knowhow library system identifier.
        /// </summary>
        /// <value>
        /// The knowhow library system identifier.
        /// </value>
        public int KnowhowLibrarySystemId { get; set; }

        /// <summary>
        /// Gets or sets the name of the library system.
        /// </summary>
        /// <value>
        /// The name of the library system.
        /// </value>
        public string LibrarySystemName { get; set; }

        /// <summary>
        /// Gets or sets the name of the account.
        /// </summary>
        /// <value>
        /// The name of the account.
        /// </value>
        public string AccountName { get; set; }

        /// <summary>
        /// Gets or sets the account password.
        /// </summary>
        /// <value>
        /// The account password.
        /// </value>
        public string AccountPassword { get; set; }

        /// <summary>
        /// Gets or sets the remote path.
        /// </summary>
        /// <value>
        /// The remote path.
        /// </value>
        public string RemotePath { get; set; }

        /// <summary>
        /// Gets or sets the customer base URL.
        /// </summary>
        /// <value>
        /// The customer base URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string CustomerBaseUrl { get; set; }

        /// <summary>
        /// Gets or sets the priority.
        /// </summary>
        /// <value>
        /// The priority.
        /// </value>
        public short Priority { get; set; }

        /// <summary>
        /// Gets or sets the threshold.
        /// </summary>
        /// <value>
        /// The threshold.
        /// </value>
        public int? Threshold { get; set; }

        /// <summary>
        /// Gets or sets the access code.
        /// </summary>
        /// <value>
        /// The access code.
        /// </value>
        public string AccessCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is active.
        /// </summary>
        /// <value>
        /// set true if active; otherwise false.
        /// </value>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the operation.
        /// </summary>
        /// <value>
        /// The operation.
        /// </value>
        public string Operation { get; set; }
               
    }
}