namespace LI.Model.BusinessModel.Company
{  
    /// <summary>
     ///Company cleanup  class
     /// </summary>
    public class CleanupDetails
    {

        /// <summary>
        /// Gets or sets the userId.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the user email.
        /// </summary>
        /// <value>
        /// The type of the email.
        /// </value>
        public string UserEmail { get; set; }

        /// <summary>
        /// Gets or sets the companyId.
        /// </summary>
        /// <value>
        /// The type of the company id.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the company name.
        /// </summary>
        /// <value>
        /// The type of the name.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the deleted type.
        /// </summary>
        /// <value>
        /// The type of the delete.
        /// </value>
        public string DeletedType { get; set; }

        /// <summary>
        /// Gets or sets the deleted reason.
        /// </summary>
        /// <value>
        /// The deleted reason.
        /// </value>
        public string DeletedReason { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the error.
        /// </summary>
        /// <value>
        /// The error.
        /// </value>
        public string Error { get; set; }
    }
}
