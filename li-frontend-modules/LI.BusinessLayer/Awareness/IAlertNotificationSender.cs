using LI.Model.BusinessModel.Awareness;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    ///  Interface for alert notification sender.
    /// </summary>
    public interface IAlertNotificationSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Mails to shared users.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MailTo")]
        void MailToSharedUsers(int alertId);

        /// <summary>
        /// Sends the sharing removed notification email.
        /// </summary>
        /// <param name="removedNotificationEmailInfo">The removed notification email information.</param>
        /// <param name="emailAddress">The email address.</param>
        void SendSharingRemovedNotificationEmail(SendSharingRemovedNotificationEmail removedNotificationEmailInfo, string emailAddress);

        /// <summary>
        /// Sends the sharing assigned notification email.
        /// </summary>
        /// <param name="assignedNotificationEmailInfo">The send sharing assigned notification email.</param>
        /// <param name="email">The email.</param>
        void SendSharingAssignedNotificationEmail(SendSharingAssignedNotificationEmail assignedNotificationEmailInfo, string email);

        #endregion
    }
}
