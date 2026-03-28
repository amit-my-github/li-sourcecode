using System.Collections.Generic;

namespace LI.Model.BusinessModel.Source
{
    /// <summary>
    /// Exclude public source access request class.
    /// </summary>
    public class ExcludePublicSourceAccessRequest
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the publication title ids.
        /// </summary>
        /// <value>
        /// The publication title ids.
        /// </value>
        public ICollection<int> PublicationTitleIds { get; set; }
    }
}
