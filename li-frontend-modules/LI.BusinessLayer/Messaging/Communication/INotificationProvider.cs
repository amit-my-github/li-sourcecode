using LI.Model.BusinessModel.Messaging.Communication;
using System.Collections.Generic;

namespace LI.BusinessLayer.Messaging.Communication
{
    /// <summary>
    /// Interface for the notification provider.
    /// </summary>
    public interface INotificationProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the notifications by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="markNotified">if set to <c>true</c> mark notified.</param>
        /// <returns>
        /// Returns notifications
        /// </returns>
        ICollection<NotificationDetail> GetNotificationsByUser(int userId, bool markNotified);

        #endregion
    }
}
