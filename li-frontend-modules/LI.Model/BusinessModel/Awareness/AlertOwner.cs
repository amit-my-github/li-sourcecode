namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Change alert owner class
    /// </summary>
    public class AlertOwner
    {
        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the new owner identifier.
        /// </summary>
        /// <value>
        /// The new owner identifier.
        /// </value>
        public int NewOwnerId { get; set; }
    }
}