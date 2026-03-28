using LI.Model.BusinessModel.Awareness;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for custom filter notification sender.
    /// </summary>
    public interface ICustomFilterNotificationSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Mails to shared users.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="sharedUserEmails">The shared user emails.</param>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MailTo")]
        void MailToSharedUsers(int customFilterId, ICollection<string> sharedUserEmails);

        /// <summary>
        /// Sends the sharing removed notification mail.
        /// </summary>
        /// <param name="sharedUserEmail">The shared user email.</param>
        /// <param name="owner">The owner.</param>
        /// <param name="profileName">Name of the profile.</param>
        /// <param name="email">The email.</param>
        /// <param name="placeholders">The placeholders.</param>
        void SendSharingRemovedNotificationMail(ICollection<CustomFilterEmailDetail> sharedUserEmail, string owner, string profileName, string email, Dictionary<string, string> placeholders);

        /// <summary>
        /// Sends the email notification.
        /// </summary>
        /// <param name="owner">The owner.</param>
        /// <param name="profileName">Name of the profile.</param>
        /// <param name="email">The email.</param>
        /// <param name="toEmail">To email.</param>
        /// <param name="placeholders">The placeholders.</param>
        void SendEmailNotification(string owner, string profileName, string email, string toEmail, Dictionary<string, string> placeholders);

        /// <summary>
        /// Sends the sharing assigned notification mail.
        /// </summary>
        /// <param name="sharedUserEmail">The shared user email.</param>
        /// <param name="owner">The owner.</param>
        /// <param name="profileName">Name of the profile.</param>
        /// <param name="email">The email.</param>
        /// <param name="placeholders">The placeholders.</param>
        void SendSharingAssignedNotificationMail(ICollection<CustomFilterEmailDetail> sharedUserEmail, string owner, string profileName, string email, Dictionary<string, string> placeholders);

        #endregion
    }
}
