using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Save publisher sso request view model class
    /// </summary>
    public class SavePublisherSsoRequestViewModel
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
        public ICollection<CompanyPublisherSsoViewModel> PublisherSsoDetails { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }
    }
}