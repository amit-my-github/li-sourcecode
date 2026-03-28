namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Interface for the user level sub site access.
    /// </summary>
    public class UserLevelSubSiteAccess
    {
        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the sub site code.
        /// </summary>
        /// <value>
        /// The sub site code.
        /// </value>
        public string SubSiteCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has access.
        /// </summary>
        /// <value>
        /// true instance indicate that whether sub site has access or not.
        /// </value>
        public bool HasAccess { get; set; }
    }
}
