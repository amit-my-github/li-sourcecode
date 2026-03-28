using LI.Data.Repository.Messaging.Communication;
using LI.Logging.Log4NetLogger;
using System;
using System.Globalization;

namespace LI.BusinessLayer.Messaging.Communication
{
    /// <summary>
    /// Cleanup notifications class
    /// </summary>
    public class CleanupNotifications : BusinessBase, ICleanupNotifications
    {
        #region Member variables

        /// <summary>
        /// The notification repository
        /// </summary>
        private readonly INotificationRepository _notificationRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CleanupNotifications"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="notificationRepository">The notification repository.</param>
        public CleanupNotifications(string subSiteCode, INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Cleanups the notification.
        /// </summary>
        public void Cleanup()
        {
            var cleanupTimestampForNews = DateTime.Now.AddHours(-24);
            var cleanupTimestampForCitationDossier = DateTime.Now.AddDays(-30);
            _notificationRepository.DeleteOldNotifications();
            ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "News notifications prior than {0} has been cleaned up.", cleanupTimestampForNews));
            ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "Citation dossier notifications prior than {0} has been cleaned up.", cleanupTimestampForCitationDossier));
        }

        #endregion
    }
}
