using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Access right profile request class.
    /// </summary>
    public class AccessRightProfileRequest
    {
        /// <summary>
        /// Gets or sets the profile id.
        /// </summary>
        /// <value>
        /// The profile id.
        /// </value>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the profile.
        /// </summary>
        /// <value>
        /// The name of the profile.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the publisher identifier.
        /// </summary>
        /// <value>
        /// The publisher identifier.
        /// </value>
        public int PublisherId { get; set; }
        
        /// <summary>
        /// Gets or sets the access right profile detail.
        /// </summary>
        /// <value>
        /// The access right profile detail.
        /// </value>
        public ICollection<AccessRightProfileDetail> AccessRightProfileDetail { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int? SubSiteId { get; set; }

    }
}
