using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Messaging.Communication
{
    /// <summary>
    /// Interface for the notification repository.
    /// </summary>
    public interface INotificationRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the specified notifications.
        /// </summary>
        /// <param name="notifications">The notifications.</param>
        void Add(ICollection<Notification> notifications);

        /// <summary>
        /// Gets the notifications by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns notifications
        /// </returns>
        ICollection<Notification> GetNotificationsByUser(int userId);

        /// <summary>
        /// Marks as notified.
        /// </summary>
        /// <param name="ids">The ids.</param>
        void MarkAsNotified(ICollection<long> ids);

        /// <summary>
        /// Deletes the by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyIds(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserIds(ICollection<int> userIds);

        /// <summary>
        /// Deletes the old notifications.
        /// </summary>
        void DeleteOldNotifications();

        #endregion
    }
}
