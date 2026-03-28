namespace LI.Model.BusinessModel.AccessRights
{
    /// <summary>
    /// Interface for the sub site access.
    /// </summary>
    public class SubSiteAccess
    {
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
        /// true instance indicate that whether subsite has access or not.
        /// </value>
        public bool HasAccess { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is exclude.
        /// </summary>
        /// <value>
        /// true instance indicate that whether access code is exclude for a particular that subsite or not.
        /// </value>
        public bool IsExclude { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is default.
        /// </summary>
        /// <value>
        /// true instance indicate that mapping exist otherwise false.
        /// </value>
        public bool IsDefault { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }
    }
}