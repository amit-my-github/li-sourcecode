namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Custom filter option response metadata class
    /// </summary>
    public class CustomFilterOptionResponseMetadata
    {
        #region Properties    
               
        /// <summary>
        /// Gets or sets the preview identifier.
        /// </summary>
        /// <value>
        /// The preview identifier.
        /// </value>
        public int PreviewId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether /show sharing link.
        /// </summary>
        /// <value>
        /// True if show sharing link; otherwise false.
        /// </value>
        public bool ShowSharingLink { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show edit profile.
        /// </summary>
        /// <value>
        /// True if show edit profile; otherwise false.
        /// </value>
        public bool ShowEditProfile { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show edit profile name.
        /// </summary>
        /// <value>
        /// True if show edit profile name; otherwise false.
        /// </value>
        public bool ShowEditProfileName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show change owner link.
        /// </summary>
        /// <value>
        /// True if show change owner link; otherwise false.
        /// </value>
        public bool ShowChangeOwnerLink { get; set; }

        /// <summary>
        /// Gets or sets a value whether custom filter is on homepage.
        /// </summary>
        /// <value>
        /// True, if custom filter is on homepage; otherwise, false.
        /// </value>
        public bool IsCustomFilterOnHomepage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether custom filter shared.
        /// </summary>
        /// <value>
        /// True, if custom filter shared; otherwise, false.
        /// </value>
        public bool IsCustomFilterShared { get; set; }

        #endregion
    }
}
