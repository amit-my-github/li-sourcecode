using LI.Model.BusinessModel.Messaging.Communication;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Messaging
{
    /// <summary>
    /// Notification service proxy class
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="INotificationServiceProxy" />
    public class NotificationServiceProxy : ServiceProxyBase, INotificationServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public NotificationServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Messaging/Notification/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the notifications by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns notifications
        /// </returns>
        public ICollection<NotificationDetail> GetNotificationsByUser(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId",userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<NotificationDetail>>("GetNotificationsByUser", queryParam);
        }

        #endregion
    }
}
