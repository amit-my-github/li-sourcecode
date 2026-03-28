using LI.Model.BusinessModel.Messaging.Communication;
using System.Collections.Generic;

namespace LI.BusinessLayer.Messaging.Communication
{
    /// <summary>
    /// Interface for the i notification manager.
    /// </summary>
    public interface INotificationManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Adds the news notification.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void AddNewsNotification(ICollection<int> userIds);

        /// <summary>
        /// Adds the citation dossier notification.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="requestData">The request data.</param>
        void AddCitationDossierNotification(int userId, NotificationData requestData);

        #endregion

    }
}
