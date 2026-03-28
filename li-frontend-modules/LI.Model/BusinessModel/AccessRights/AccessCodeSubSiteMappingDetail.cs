using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Access code sub site mapping detail class
    /// </summary>
    public class AccessCodeSubSiteMappingDetail
    {
        /// <summary>
        /// Gets or sets the publisher identifier.
        /// </summary>
        /// <value>
        /// The publisher identifier.
        /// </value>
        public int? PublisherId { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

        /// <summary>
        /// Gets or sets the access code details.
        /// </summary>
        /// <value>
        /// The access code details.
        /// </value>
        public ICollection<AccessCodeDetail> AccessCodeDetails { get; set; }
    }
}
