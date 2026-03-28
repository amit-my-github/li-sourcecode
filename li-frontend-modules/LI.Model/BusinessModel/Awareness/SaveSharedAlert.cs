namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Save shared alert class
    /// </summary>
    public class SaveSharedAlert
    {
        /// <summary>
        /// Gets or sets the send sharing assigned notification email.
        /// </summary>
        /// <value>
        /// The send sharing assigned notification email.
        /// </value>
        public SendSharingAssignedNotificationEmail SendSharingAssignedNotificationEmail { get; set; }

        /// <summary>
        /// Gets or sets the send sharing removed notification email.
        /// </summary>
        /// <value>
        /// The send sharing removed notification email.
        /// </value>
        public SendSharingRemovedNotificationEmail SendSharingRemovedNotificationEmail { get; set; }

    }
}
