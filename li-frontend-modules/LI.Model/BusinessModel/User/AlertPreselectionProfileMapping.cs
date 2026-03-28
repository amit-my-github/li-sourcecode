namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Alert preselection profile mapping class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Preselection")]
    public class AlertPreselectionProfileMapping
    {
        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the alert owner identifier.
        /// </summary>
        /// <value>
        /// The alert owner identifier.
        /// </value>
        public int AlertOwnerId { get; set; }

        /// <summary>
        /// Gets or sets the pre selection profile identifier.
        /// </summary>
        /// <value>
        /// The pre selection profile identifier.
        /// </value>
        public int PreSelectionProfileId { get; set; }

        /// <summary>
        /// Gets or sets the profile owner identifier.
        /// </summary>
        /// <value>
        /// The profile owner identifier.
        /// </value>
        public int ProfileOwnerId { get; set; }

        /// <summary>
        /// Gets or sets the type of the sharing.
        /// </summary>
        /// <value>
        /// The type of the sharing.
        /// </value>
        public int SharingType { get; set; }
    }
}
