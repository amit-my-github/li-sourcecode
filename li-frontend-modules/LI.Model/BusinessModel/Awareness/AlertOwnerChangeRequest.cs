namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Alert owner request class
    /// </summary>
    public class AlertOwnerChangeRequest
    {
        /// <summary>
        /// Gets or sets the OldOwnerId.
        /// </summary>
        /// <value>
        /// The OldOwnerId identifier.
        /// </value>
        public int OldOwnerId { get; set; }

        /// <summary>
        /// Gets or sets the newOwnerId.
        /// </summary>
        /// <value>
        /// The newOwnerId identifier.
        /// </value>
        public int NewOwnerId { get; set; }

        /// <summary>
        /// Gets or sets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        public int AlertId { get; set; }

    }
}
