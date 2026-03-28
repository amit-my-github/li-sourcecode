using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Save publisher invoice request class
    /// </summary>
    public class SaveAccessRightsDetailRequest
    {
        /// <summary>
        /// Gets or sets the invoices.
        /// </summary>
        /// <value>
        /// The invoices.
        /// </value>
        public ICollection<AccessRightDetails> Invoices { get; set; }

        /// <summary>
        /// Gets or sets the publisher ids.
        /// </summary>
        /// <value>
        /// The publisher ids.
        /// </value>
        public ICollection<int> PublisherIds { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the company admin identifier.
        /// </summary>
        /// <value>
        /// The company admin identifier.
        /// </value>
        public int CompanyAdminId { get; set; }
    }
}
