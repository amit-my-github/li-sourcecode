using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Awareness.SourceSearch;
using System.Collections.Generic;

namespace LI.ServiceProxy.Awareness
{
    /// <summary>
    /// Interface for the alert service proxy.
    /// </summary>
    public interface IAlertServiceProxy : IServiceProxyBase
    {
        #region Methods
        
        /// <summary>
        /// Deletes the alert.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string DeleteAlert(DeleteAlertRequest requestData);

        /// <summary>
        /// Gets the alert tag details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Alert tag response
        /// </returns>
        AlertTagResponse GetAlertTagDetails(int alertId, int userId);

        /// <summary>
        /// Saves the alert tag request.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SaveAlertTagRequest(AlertTagRequest requestData);

        /// <summary>
        /// Gets the alert preview.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return alert preview response model
        /// </returns>
        AlertPreviewResponse GetAlertPreview(AlertPreviewRequest requestData);

        /// <summary>
        /// Saves the shared alert request.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string SaveSharedAlertRequest(SharedAlertRequest requestData);

        /// <summary>
        /// Gets the alerts sent details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="startRow">The start row.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns Awareness sent response
        /// </returns>
        AwarenessSentResponse GetAlertsSentDetails(int alertId, int userId, int startRow, int pageSize);

        /// <summary>
        /// Gets the shared alert details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Shared alert response
        /// </returns>
        SharedAlertResponse GetSharedAlertDetails(int alertId, int companyId, int userId);

        /// <summary>
        /// Gets the alert owner information.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns list of alert owner
        /// </returns>
        AlertOwnerListResponse GetAlertOwnerInformation(AlertOwnerRequest requestData);

        /// <summary>
        /// Changes the alert owner.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        ChangeAlertOwnerResponse ChangeAlertOwner(ChangeAlertOwnerRequest requestData);

        /// <summary>
        /// Gets the dossier alert mapping.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Get dossier alert mapping response
        /// </returns>
        DossierAlertMappingInformationResponse GetDossierAlertMapping(DossierAlertMappingInformationRequest requestData);

        /// <summary>
        /// Saves the dossier alert mapping.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns dossier alert mapping response
        /// </returns>
        DossierAlertMappingResponse SaveDossierAlertMapping(DossierAlertMappingRequest requestData);

        /// <summary>
        /// Alerts the email subscription.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Status
        /// </returns>
        string AlertEmailSubscription(AlertEmailSubscriptionRequest requestData);

        /// <summary>
        /// Gets the alert email subscription.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns message for alert subscription
        /// </returns>
        string GetAlertEmailSubscription(AlertEmailSubscriptionRequest requestData);

        /// <summary>
        /// Gets the alert details for document open.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns Document open alert information response
        /// </returns>
        DocumentOpenAlertInformationResponse GetAlertDetailsForDocumentOpen(int alertId);

        /// <summary>
        /// Gets the awareness list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns awareness list response
        /// </returns>
        AwarenessListResponse GetAwarenessList(AwarenessListRequest requestData);

        /// <summary>
        /// Gets the name of the alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Return alert name
        /// </returns>
        string GetAlertName(int alertId);

        /// <summary>
        /// Saves the alert.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns save alert status
        /// </returns>
        string SaveAlert(SaveAlertRequest requestData);

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="isEdit">if set to <c>true</c> [is edit].</param>
        /// <returns>
        /// Returns Alert information response
        /// </returns>
        AlertInformationResponse GetAlertInformation(int userId, int alertId, bool isEdit);

        /// <summary>
        /// Authenticates the alert replay.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Authenticate alert replay response
        /// </returns>
        AuthenticateAlertReplayResponse AuthenticateAlertReplay(AuthenticateAlertReplayRequest requestData);
        
        /// <summary>
        /// Gets the sources by alert.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Sources by alert
        /// </returns>
        SourcesByAlertResponse GetSourcesByAlert(SourcesByAlertRequest requestData);

        /// <summary>
        /// Gets the latest view identifier for alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns last view id response
        /// </returns>
        LastViewIdResponse GetLastViewId(int alertId, int userId);

        /// <summary>
        /// Gets the details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alert details
        /// </returns>
        AlertDetails GetDetails(int alertId, int userId);

        /// <summary>
        /// Gets sharing information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns sharing information
        /// </returns>
        SharingInformation GetSharingInformation(int alertId, int userId);

        /// <summary>
        /// Gets the date.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns list of awareness last send date.
        /// </returns>
        ICollection<AwarenessLastSendDate> GetDates(AwarenessLastSendDateRequest request);

        /// <summary>
        /// Gets the alert details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Alert details
        /// </returns>
        AlertDetails GetAlertDetails(int alertId, int userId);

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Alert response
        /// </returns>
        AlertResponse GetAlerts(AlertRequest requestData);

        /// <summary>
        /// Authorizes the alert access.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if alert authorize.
        /// </returns>
        bool AuthorizeAlertAccess(int alertId, int userId);

        /// <summary>
        /// Gets the alert option.
        /// </summary>
        /// <param name="alertOptionRequest">The alert document option request.</param>
        /// <returns>
        /// Return alert option response 
        /// </returns>
        AlertOptionResponse GetAlertOption(AlertOptionRequest alertOptionRequest);

        /// <summary>
        /// Homepages the maximum limit reached.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if alert reached on maximum limit.
        /// </returns>
        bool HomepageMaxLimitReached(int userId);

        /// <summary>
        /// Check alert name exist in system.
        /// </summary>
        /// <param name="alertName">Name of the alert.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if alert name exist.
        /// </returns>
        bool IsAlertExist(string alertName, int userId);

        /// <summary>
        /// Determines whether is dossier collection type.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// True, if is dossier collection type; otherwise, false.
        /// </returns>
        bool IsDossierCollectionType(int alertId);

        /// <summary>
        /// Gets the alert search profile details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// returns alert search profile details.
        /// </returns>
        SearchProfileDetail GetAlertSearchProfileDetails(int alertId, int userId);

        /// <summary>
        /// Gets the alert names.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns alert name list</returns>
        ICollection<string> GetAlertNames(string searchText, int userId);

        #endregion
    }
}
