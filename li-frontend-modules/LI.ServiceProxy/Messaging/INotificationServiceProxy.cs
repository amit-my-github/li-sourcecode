using LI.Model.BusinessModel.Messaging.Communication;
using System.Collections.Generic;

namespace LI.ServiceProxy.Messaging
{
    /// <summary>
    /// Interface for the notification service proxy.
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface INotificationServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the notifications by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns notifications
        /// </returns>
        ICollection<NotificationDetail> GetNotificationsByUser(int userId);

        #endregion
    }
}
