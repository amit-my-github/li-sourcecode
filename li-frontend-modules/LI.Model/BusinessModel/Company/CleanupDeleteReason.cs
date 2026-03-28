using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Company cleanup message details class
    /// </summary>
    public class CleanupDeleteReason
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CleanupDeleteReason"/> class.
        /// </summary>
        public CleanupDeleteReason()
        {
            DeletedUsers = new List<CleanupDetails>();
        }

        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the user deleated reason.
        /// </summary>
        /// <value>
        /// The type of the deleted reason.
        /// </value>
        public string DeletedReason { get; set; }

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the error.
        /// </summary>
        /// <value>
        /// The error.
        /// </value>
        public string Error { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the deleted users.
        /// </summary>
        /// <value>
        /// The deleted users.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<CleanupDetails> DeletedUsers { get; set; }
    }
}
