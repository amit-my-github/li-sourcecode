namespace LI.BusinessLayer.User.Data
{
    /// <summary>
    /// Sub site selection result class
    /// </summary>
    public class SubSiteSelectionResult
    {
        #region Properties

        /// <summary>
        /// Gets or sets the site code.
        /// </summary>
        /// <value>
        /// The site code.
        /// </value>
        public string SiteCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show site selection option.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show site selection option; otherwise, <c>false</c>.
        /// </value>
        public bool ShowSiteSelectionOption { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has access.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has access; otherwise, <c>false</c>.
        /// </value>
        public bool HasAccess { get; set; }

        #endregion
    }
}
