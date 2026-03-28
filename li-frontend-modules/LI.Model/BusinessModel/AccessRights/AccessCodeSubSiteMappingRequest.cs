using System.Collections.Generic;

namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Access code sub site mapping request class
    /// </summary>
    public class AccessCodeSubSiteMappingRequest
    {
        /// <summary>
        /// Gets or sets the logged in user identifier.
        /// </summary>
        /// <value>
        /// The logged in user identifier.
        /// </value>
        public int LoggedInUserId { get; set; }

        /// <summary>
        /// Gets or sets the access code sub site mapping request details.
        /// </summary>
        /// <value>
        /// The access code sub site mapping request details.
        /// </value>
        public ICollection<AccessCodeSubSiteMappingRequestDetail> AccessCodeSubSiteMappingRequestDetails { get; set; }

        /// <summary>
        /// Gets or sets the filter option.
        /// </summary>
        /// <value>
        /// The filter option.
        /// </value>
        public string FilterOption { get; set; }

        /// <summary>
        /// Gets or sets the filter text.
        /// </summary>
        /// <value>
        /// The filter text.
        /// </value>
        public string FilterText { get; set; }
    }
}
