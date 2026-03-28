using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// User level access code class
    /// </summary>
    public class UserLevelAccessCode
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserLevelAccessCode"/> class.
        /// </summary>
        public UserLevelAccessCode()
        {
            SubSites = new List<UserLevelSubSiteAccess>();
        }

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        /// <value>
        /// The code.
        /// </value>
        public string AccessCode { get; set; }

        /// <summary>
        /// Gets or sets the publisher.
        /// </summary>
        /// <value>
        /// The publisher.
        /// </value>
        public string Publisher { get; set; }

        /// <summary>
        /// Gets or sets the publication title.
        /// </summary>
        /// <value>
        /// The publication title.
        /// </value>
        public string PublicationTitle { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has access.
        /// </summary>
        /// <value>
        /// true instance indicate that whether access code is assign to company/user level or not.  
        /// </value>
        public bool HasAccess { get; set; }
        
        /// <summary>
        /// Gets or sets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public ICollection<UserLevelSubSiteAccess> SubSites { get; private set; }
    }
}
