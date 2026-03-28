using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Messaging.Communication;
using LI.Data.Repository.Messaging.Communication;
using LI.Model.BusinessModel.Messaging.Communication;
using LI.Resources.Localization;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Messaging.Communication
{
	/// <summary>
	/// Notification provider class
	/// </summary>
	/// <seealso cref="BusinessBase" />
	/// <seealso cref="INotificationProvider" />
	public class NotificationProvider : BusinessBase, INotificationProvider
	{
		#region Member variables

		/// <summary>
		/// The notification repository
		/// </summary>
		private readonly INotificationRepository _notificationRepository;

		/// <summary>
		/// The dossier permalink
		/// </summary>
		private readonly IDossierPermalink _dossierPermalink;

		#endregion

		#region Constructors & Finalizers

		/// <summary>
		/// Initializes a new instance of the <see cref="NotificationProvider" /> class.
		/// </summary>
		/// <param name="subSiteCode">The sub site code.</param>
		/// <param name="notificationRepository">The notification repository.</param>
		/// <param name="dossierPermalink">The dossier permalink.</param>
		public NotificationProvider(string subSiteCode, INotificationRepository notificationRepository, IDossierPermalink dossierPermalink)
		{
			_notificationRepository = notificationRepository;
			_dossierPermalink = dossierPermalink;
			SubSiteCode = subSiteCode;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Gets the notifications by user.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="markNotified">if set to <c>true</c> mark notified.</param>
		/// <returns>
		/// Returns notifications
		/// </returns>
		public ICollection<NotificationDetail> GetNotificationsByUser(int userId, bool markNotified)
		{
			var messages = new List<NotificationDetail>();
			var notifications = _notificationRepository.GetNotificationsByUser(userId);
			if (notifications != null && notifications.Count > 0)
			{
				var finalNotifications = FilterNotifications(notifications);
				foreach (var notification in finalNotifications)
				{
					var message = ProcessNotification(notification);
					if (message != null)
					{
						messages.Add(message);
					}
				}
				if (markNotified)
				{
					var ids = notifications.Select(x => x.Id).ToList();
					_notificationRepository.MarkAsNotified(ids);
				}
			}
			return messages;
		}

		/// <summary>
		/// Filters the notifications.
		/// </summary>
		/// <param name="notifications">The notifications.</param>
		/// <returns>
		/// Returns notifications
		/// </returns>
		private static ICollection<Data.Entity.Notification> FilterNotifications(ICollection<Data.Entity.Notification> notifications)
		{
			var thresholdDate = DateTime.Now.AddHours(-12);
			var finalNotifications = new List<Data.Entity.Notification>();
			var excludes = new List<string> { NotificationType.News };
			var newsNotifications = notifications.Where(x => string.Equals(x.NotificationType, NotificationType.News, StringComparison.OrdinalIgnoreCase) && x.DateAdded >= thresholdDate).ToList();
			var otherNotifications = notifications.Where(x => !excludes.Contains(x.NotificationType, StringComparer.OrdinalIgnoreCase)).ToList();
			if (newsNotifications.Count > 0)
			{
				finalNotifications.Add(newsNotifications[0]);
			}
			if (otherNotifications.Count > 0)
			{
				finalNotifications.AddRange(otherNotifications);
			}
			return finalNotifications;
		}

		/// <summary>
		/// Processes the notification.
		/// </summary>
		/// <param name="notification">The notification.</param>
		/// <returns>
		/// Returns Notification detail
		/// </returns>
		private NotificationDetail ProcessNotification(Data.Entity.Notification notification)
		{
			NotificationDetail message = null;
			if (notification != null)
			{
				switch (notification.NotificationType)
				{
					case NotificationType.News:
						message = ProcessNewsNotification();
						break;
					case NotificationType.CitationDossier:
						message = ProcessCitationDossierNotification(notification);
						break;
				}
			}
			return message;
		}

		/// <summary>
		/// Processes the news notification.
		/// </summary>
		/// <returns>
		/// Returns Notification detail
		/// </returns>
		private NotificationDetail ProcessNewsNotification()
		{
			return new NotificationDetail
			{
				MessageType = MessageType.Redirect,
				MessageText = TextResourceManager.GetResource(TextResourceKeys.NotificationNewsMessageText, UiCultureCode),
				RedirectUrl = string.Format(CultureInfo.InvariantCulture, "{0}/personalhome", ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).TrimEnd('/'))
			};
		}

		/// <summary>
		/// Processes the citation dossier notification.
		/// </summary>
		/// <param name="notification">The notification.</param>
		/// <returns>
		/// Returns Notification detail
		/// </returns>
		private NotificationDetail ProcessCitationDossierNotification(Data.Entity.Notification notification)
		{
			var notificationData = JsonConvert.DeserializeObject<NotificationData>(notification.Data);
			return new NotificationDetail
			{
				MessageType = MessageType.Redirect,
				MessageText = string.Format(CultureInfo.InvariantCulture, TextResourceManager.GetResource(TextResourceKeys.NotificationCitationDossierMessageText, UiCultureCode), notificationData.DossierName),
				RedirectUrl = _dossierPermalink.GetDossierPermalink(notificationData.DossierId)
			};
		}

		#endregion
	}
}
