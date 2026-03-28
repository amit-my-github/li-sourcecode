using LI.Core.Common.Constants.Messaging.Communication;
using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Messaging.Communication
{
    /// <summary>
    /// Notification repository class
    /// </summary>
    /// <seealso cref="RepositoryBase" />
    /// <seealso cref="INotificationRepository" />
    public class NotificationRepository : RepositoryBase, INotificationRepository
    {
        #region Methods

        /// <summary>
        /// Adds the specified notifications.
        /// </summary>
        /// <param name="notifications">The notifications.</param>
        public void Add(ICollection<Notification> notifications)
        {
            if (notifications != null && notifications.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.Notifications.AsNoTracking();
                    ctx.Notifications.AddRange(notifications);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the notifications by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns notifications
        /// </returns>
        public ICollection<Notification> GetNotificationsByUser(int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.Notifications.Where(x => x.UserId == userId && !x.IsNotified).ToList();
            }
        }

        /// <summary>
        /// Marks as notified.
        /// </summary>
        /// <param name="ids">The ids.</param>
        public void MarkAsNotified(ICollection<long> ids)
        {
            if (ids != null && ids.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var notifications = ctx.Notifications.Where(x => ids.Contains(x.Id) && !x.IsNotified).ToList();
                    if (notifications.Count > 0)
                    {
                        foreach (var notification in notifications)
                        {
                            notification.IsNotified = true;
                        }
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyIds(ICollection<int> companyIds)
        {
            if (companyIds != null && companyIds.Count > 0)
            {
                const string sqlQuery = "DELETE FROM Notification WHERE UserId IN (select UserID from AppUser where CompID IN ({0}))";
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var param = db.AddParameters("c", companyIds);
                    db.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
                }
            }
        }

        /// <summary>
        /// Deletes the by user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserIds(ICollection<int> userIds)
        {
            if (userIds != null && userIds.Count > 0)
            {
                const string sqlQuery = "DELETE FROM Notification WHERE UserId IN ({0})";
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var param = db.AddParameters("c", userIds);
                    db.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
                }
            }
        }

        /// <summary>
        /// Deletes the old notifications.
        /// </summary>
        public void DeleteOldNotifications()
        {
            var deleteNotifications = new List<Notification>();
            var cleanupTimestampForNews = DateTime.Now.AddHours(-24);
            var cleanupTimestampForCitationDossier = DateTime.Now.AddDays(-30);
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var newsNotifications = ctx.Notifications.Where(x => x.NotificationType == NotificationType.News && x.DateAdded < cleanupTimestampForNews).ToList();
                if (newsNotifications.Count > 0)
                {
                    deleteNotifications.AddRange(newsNotifications);
                }
                var citationDossierNotifications = ctx.Notifications.Where(x => x.NotificationType == NotificationType.CitationDossier && x.DateAdded < cleanupTimestampForCitationDossier).ToList();
                if (citationDossierNotifications.Count > 0)
                {
                    deleteNotifications.AddRange(citationDossierNotifications);
                }
                ctx.Notifications.RemoveRange(deleteNotifications);
                ctx.SaveChanges();
            }
        }

        #endregion
    }
}
