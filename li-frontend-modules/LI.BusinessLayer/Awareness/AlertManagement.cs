using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.PersonalHomepage;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Dossier;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// AlertManagement class.
    /// </summary>
    public class AlertManagement : BusinessBase, IAlertManagement
    {
        #region Member variables

        /// <summary>
        /// The alert authorization 
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The remove alert unit of work
        /// </summary>
        private readonly IRemoveAlertUnitOfWork _removeAlertUnitOfWork;

        /// <summary>
        /// The alert notification sender
        /// </summary>
        private readonly IAlertNotificationSender _alertNotificationSender;

        /// <summary>
        /// The awareness widget manager
        /// </summary>
        private readonly IAwarenessWidgetManager _awarenessWidgetManager;

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The shared alert repository
        /// </summary>
        private readonly ISharedAlertRepository _sharedAlertRepository;

        /// <summary>
        /// The dossier logger
        /// </summary>
        private readonly IDossierLogger _dossierLogger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="removeAlertUnitOfWork">The remove alert unit of work.</param>
        /// <param name="alertNotificationSender">The alert notification sender.</param>
        /// <param name="awarenessWidgetManager">The awareness widget manager.</param>
        /// <param name="sharedAlertRepository">The shared alert repository.</param>
        /// <param name="dossierLogger">The dossier logger.</param>
        public AlertManagement(string subSiteCode, IAlertRepository alertRepository, IAlertAuthorization alertAuthorization, IRemoveAlertUnitOfWork removeAlertUnitOfWork, IAlertNotificationSender alertNotificationSender, IAwarenessWidgetManager awarenessWidgetManager, ISharedAlertRepository sharedAlertRepository, IDossierLogger dossierLogger)
        {
            _alertRepository = alertRepository;
            _alertAuthorization = alertAuthorization;
            _removeAlertUnitOfWork = removeAlertUnitOfWork;
            _alertNotificationSender = alertNotificationSender;
            _awarenessWidgetManager = awarenessWidgetManager;
            _sharedAlertRepository = sharedAlertRepository;
            _dossierLogger = dossierLogger;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _alertAuthorization.SubSiteCode = subSiteCode;
            _alertNotificationSender.SubSiteCode = subSiteCode;
            _awarenessWidgetManager.SubSiteCode = subSiteCode;
            _dossierLogger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _alertAuthorization.UiCultureCode = uiCultureCode;
            _alertNotificationSender.UiCultureCode = uiCultureCode;
            _awarenessWidgetManager.UiCultureCode = uiCultureCode;
            _dossierLogger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Deletes the alerts.
        /// </summary>
        /// <param name="deleteAlertRequest">The delete alert request.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string DeleteAlerts(DeleteAlertRequest deleteAlertRequest)
        {
            if (deleteAlertRequest == null)
            {
                return ResponseStatus.NotFound;
            }
            if (!_alertAuthorization.AuthorizeAlertAccess(deleteAlertRequest.UserId, deleteAlertRequest.AlertIds, AlertAuthorizationMode.Access))
            {
                return ResponseStatus.NoAccess;
            }
            var alertRemarks = _alertRepository.GetAlertsInformation(deleteAlertRequest.AlertIds, deleteAlertRequest.UserId);
            if (alertRemarks.HasData())
            {
                foreach (DataRow row in alertRemarks.Tables[0].Rows)
                {
                    if (row["IsSharedUser"] != DBNull.Value && Convert.ToBoolean(row.Field<int>("IsSharedUser")))
                    {
                        _removeAlertUnitOfWork.RemoveAlertAccess(row.Field<int>("ID"), deleteAlertRequest.UserId);
                    }
                    else
                    {
                        var alertId = row.Field<int>("ID");
                        var dossierHeaderAlertMappings = _removeAlertUnitOfWork.DeleteAlert(alertId);
                        if (dossierHeaderAlertMappings.Count > 0)
                        {
                            foreach (var mapping in dossierHeaderAlertMappings)
                            {
                                _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = mapping.DossierID, DossierHeaderId = mapping.DossierHeaderID, AlertId = alertId, UserId = deleteAlertRequest.UserId, Reason = DossierHeaderAlertMappingReason.AlertDeleted });
                            }
                        }
                        if (deleteAlertRequest.IsSendNotificationEmailToSharedUsers)
                        {
                            _alertNotificationSender.MailToSharedUsers(row.Field<int>("ID"));
                        }
                    }
                }
                return ResponseStatus.Success;
            }
            return ResponseStatus.NotFound;
        }

        /// <summary>
        /// Gets the subscription for alert.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// It returns the response status of subscription alert.
        /// </returns>
        public string GetSubscriptionForAlert(AlertEmailSubscriptionRequest requestData)
        {
            if (requestData != null)
            {
                if (!_alertAuthorization.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access))
                {
                    return ResponseStatus.NoAccess;
                }
                var alertData = _alertRepository.GetAlert(requestData.AlertId);
                var subscriptionResponseStatus = requestData.IsSubscribe.HasValue && requestData.IsSubscribe.Value ? ResponseStatus.ConfirmSubscription : UnsubscribeAlertSubscription(requestData, alertData);
                return alertData != null ? subscriptionResponseStatus : ResponseStatus.Invalid;
            }
            return ResponseStatus.NotFound;
        }

        /// <summary>
        /// Unsubscribes the alert subscription.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="alertData">The alert data.</param>
        /// <returns>It returns the unsubscribe response status.</returns>
        private string UnsubscribeAlertSubscription(AlertEmailSubscriptionRequest requestData, AlertDTO alertData)
        {
            if (alertData != null)
            {
                var isSubscribedForEmail = _sharedAlertRepository.GetSubscribedSharedAlert(requestData.AlertId, requestData.UserId);
                if (alertData.UserID != requestData.UserId)
                {
                    return !isSubscribedForEmail ? ResponseStatus.AlreadyUnsubscribed : ResponseStatus.ConfirmUnsubscribe;
                }
                var isUnsubscribedAlready = (alertData.Type.HasValue && alertData.Type.Value != SharingTypes.Private && alertData.NoAlertToOwner.HasValue && alertData.NoAlertToOwner.Value) || (alertData.Type.HasValue && alertData.Type == SharingTypes.Private && alertData.SendAlertEmail);
                if (alertData.Type.HasValue && alertData.Type == SharingTypes.Private)
                {
                    return alertData.NoAlertToOwner.HasValue && alertData.NoAlertToOwner.Value ? ResponseStatus.AlreadyUnsubscribed : ResponseStatus.ConfirmUnsubscribe;
                }
                return isUnsubscribedAlready ? ResponseStatus.AlreadyUnsubscribed : ResponseStatus.ConfirmUnsubscribe;
            }
            return ResponseStatus.NotFound;
        }

        /// <summary>
        /// Alerts the email subscription.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>It returns valid response status of alert.</returns>
        public string AlertEmailSubscription(AlertEmailSubscriptionRequest requestData)
        {
            if (requestData != null)
            {
                if (!_alertAuthorization.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access))
                {
                    return ResponseStatus.NoAccess;
                }
                var alertData = _alertRepository.GetAlert(requestData.AlertId);
                if (alertData != null)
                {
                    if (alertData.UserID == requestData.UserId)
                    {
                        bool isPrivateType = alertData.Type != null && alertData.Type.Value == SharingTypes.Private;
                        _alertRepository.UpdateNoAlertToOwner(requestData.AlertId, requestData.UserId, isPrivateType);
                    }
                    else
                    {
                        _alertRepository.UpdateIsSubscribedForEmailForSharedUser(requestData.AlertId, requestData.UserId, requestData.IsSubscribe != null && requestData.IsSubscribe.Value);
                    }
                    _awarenessWidgetManager.AddUnpinnedAwarenessOnHomepage(requestData.UserId, requestData.AlertId, AwarenessFixFilterType.Alert);
                    return ResponseStatus.Success;
                }
                return ResponseStatus.Invalid;
            }
            return ResponseStatus.Invalid;
        }

        #endregion
    }
}
