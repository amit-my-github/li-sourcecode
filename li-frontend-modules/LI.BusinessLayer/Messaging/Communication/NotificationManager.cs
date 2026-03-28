using LI.Core.Common.Constants.Messaging.Communication;
using LI.Data.Entity;
using LI.Data.Repository.Messaging.Communication;
using LI.Model.BusinessModel.Messaging.Communication;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Messaging.Communication
{
    /// <summary>
    /// Notification manager class
    /// </summary>
    public class NotificationManager : BusinessBase, INotificationManager
    {
        #region Member variables

        /// <summary>
        /// The notification repository
        /// </summary>
        private readonly INotificationRepository _notificationRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NotificationManager"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="notificationRepository">The notification repository.</param>
        public NotificationManager(string subSiteCode, INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the news notification.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void AddNewsNotification(ICollection<int> userIds)
        {
            if (userIds != null && userIds.Count > 0)
            {
                var notifications = userIds.Select(userId => new Notification { UserId = userId, NotificationType = NotificationType.News, IsNotified = false, DateAdded = DateTime.Now }).ToList();
                _notificationRepository.Add(notifications);
            }
        }

        /// <summary>
        /// Adds the citation dossier notification.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="requestData">The request data.</param>
        public void AddCitationDossierNotification(int userId, NotificationData requestData)
        {
            if (requestData != null && userId > 0)
            {
                var data = JsonConvert.SerializeObject(requestData);
                var notification = new Notification { UserId = userId, NotificationType = NotificationType.CitationDossier, Data = data, IsNotified = false, DateAdded = DateTime.Now };
                _notificationRepository.Add(new List<Notification> { notification });
            }
        }

        #endregion

    }
}
