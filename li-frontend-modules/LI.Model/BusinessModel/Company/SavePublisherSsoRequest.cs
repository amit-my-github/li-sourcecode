using System.Collections.Generic;

namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// Save publisher sso request class
    /// </summary>
    public class SavePublisherSsoRequest
    {
        /// <summary>
        /// Gets or sets the disabled sso ids.
        /// </summary>
        /// <value>
        /// The disabled sso ids.
        /// </value>
        public ICollection<long> SsoIdsToDelete { get; set; }

        /// <summary>
        /// Gets or sets the publisher sso details.
        /// </summary>
        /// <value>
        /// The publisher sso details.
        /// </value>
        public ICollection<PublisherSso> PublisherSsoDetails { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

    }
}
