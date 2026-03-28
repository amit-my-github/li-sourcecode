using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Awareness.SourceSearch;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Awareness
{
    /// <summary>
    /// Alert service proxy class
    /// </summary>
    public class AlertServiceProxy : ServiceProxyBase, IAlertServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public AlertServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Awareness/Alert/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Deletes the alert.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string DeleteAlert(DeleteAlertRequest requestData)
        {
            return MakeRequest<string, DeleteAlertRequest>("DeleteAlert", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the alert tag details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Alert tag response
        /// </returns>
        public AlertTagResponse GetAlertTagDetails(int alertId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"alertId", alertId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<AlertTagResponse>("GetAlertTagDetails", queryParam);
        }

        /// <summary>
        /// Saves the alert tag request.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public string SaveAlertTagRequest(AlertTagRequest requestData)
        {
            return MakeRequest<string, AlertTagRequest>("SaveAlertTagRequest", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the alert preview.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return alert preview response model
        /// </returns>
        public AlertPreviewResponse GetAlertPreview(AlertPreviewRequest requestData)
        {
            return MakeRequest<AlertPreviewResponse, AlertPreviewRequest>("GetAlertPreview", ServiceRequestType.Post, requestData);
        }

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
        public AwarenessSentResponse GetAlertsSentDetails(int alertId, int userId, int startRow, int pageSize)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"awarenessId", alertId.ToString(CultureInfo.InvariantCulture)},
                    {"startRow", startRow.ToString(CultureInfo.InvariantCulture)},
                    {"pageSize", pageSize.ToString(CultureInfo.InvariantCulture)},
                    {"siteCode", SubSiteCode.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<AwarenessSentResponse>("GetAlertsSentDetails", queryParam);
        }

        /// <summary>
        /// Saves the shared alert request.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public string SaveSharedAlertRequest(SharedAlertRequest requestData)
        {
            return MakeRequest<string, SharedAlertRequest>("SaveSharedAlertRequest", ServiceRequestType.Post, requestData);
        }


        /// <summary>
        /// Gets the shared alert details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Shared alert response
        /// </returns>
        public SharedAlertResponse GetSharedAlertDetails(int alertId, int companyId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"alertId", alertId.ToString(CultureInfo.InvariantCulture)},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                };
            return GetRequest<SharedAlertResponse>("GetSharedAlertDetails", queryParam);
        }

        /// <summary>
        /// Gets the alert owner information.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns list of alert owner
        /// </returns>
        public AlertOwnerListResponse GetAlertOwnerInformation(AlertOwnerRequest requestData)
        {
            return MakeRequest<AlertOwnerListResponse, AlertOwnerRequest>("GetAlertOwnerInformation", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Changes the alert owner.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public ChangeAlertOwnerResponse ChangeAlertOwner(ChangeAlertOwnerRequest requestData)
        {
            return MakeRequest<ChangeAlertOwnerResponse, ChangeAlertOwnerRequest>("ChangeAlertOwner", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the dossier alert mapping.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Get dossier alert mapping response
        /// </returns>
        public DossierAlertMappingInformationResponse GetDossierAlertMapping(DossierAlertMappingInformationRequest requestData)
        {
            return MakeRequest<DossierAlertMappingInformationResponse, DossierAlertMappingInformationRequest>("GetDossierAlertMapping", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Saves the dossier alert mapping.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns dossier alert mapping response
        /// </returns>
        public DossierAlertMappingResponse SaveDossierAlertMapping(DossierAlertMappingRequest requestData)
        {
            return MakeRequest<DossierAlertMappingResponse, DossierAlertMappingRequest>("SaveDossierAlertMapping", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Alerts the email subscription.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public string AlertEmailSubscription(AlertEmailSubscriptionRequest requestData)
        {
            return MakeRequest<string, AlertEmailSubscriptionRequest>("AlertEmailSubscription", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the alert email subscription.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns message for email subscription
        /// </returns>
        public string GetAlertEmailSubscription(AlertEmailSubscriptionRequest requestData)
        {
            return MakeRequest<string, AlertEmailSubscriptionRequest>("GetAlertEmailSubscription", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the alert details for document open.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns Document open alert information response
        /// </returns>
        public DocumentOpenAlertInformationResponse GetAlertDetailsForDocumentOpen(int alertId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"alertId", alertId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<DocumentOpenAlertInformationResponse>("GetAlertDetailsForDocumentOpen", queryParam);
        }

        /// <summary>
        /// Gets the awareness list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns awareness list response
        /// </returns>
        public AwarenessListResponse GetAwarenessList(AwarenessListRequest requestData)
        {
            return MakeRequest<AwarenessListResponse, AwarenessListRequest>("GetAwarenessList", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the name of the alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Return alert name
        /// </returns>
        public string GetAlertName(int alertId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"alertId", alertId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<string>("GetAlertName", queryParam);
        }

        /// <summary>
        /// Saves the alert.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns save alert status
        /// </returns>
        public string SaveAlert(SaveAlertRequest requestData)
        {
            return MakeRequest<string, SaveAlertRequest>("SaveAlert", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="isEdit">if set to <c>true</c> [is edit].</param>
        /// <returns>
        /// Returns Alert information response
        /// </returns>
        public AlertInformationResponse GetAlertInformation(int userId, int alertId, bool isEdit)
        {
            var queryParam = new Dictionary<string, string>
                {
                     {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"alertId", alertId.ToString(CultureInfo.InvariantCulture)},
                    {"isEdit", isEdit.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<AlertInformationResponse>("GetAlertInformation", queryParam);
        }

        /// <summary>
        /// Authenticates the alert replay.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Authenticate alert replay response
        /// </returns>
        public AuthenticateAlertReplayResponse AuthenticateAlertReplay(AuthenticateAlertReplayRequest requestData)
        {
            return MakeRequest<AuthenticateAlertReplayResponse, AuthenticateAlertReplayRequest>("AuthenticateAlertReplay", ServiceRequestType.Post, requestData);
        }

        
        /// <summary>
        /// Gets the sources by alert.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Sources by alert
        /// </returns>
        public SourcesByAlertResponse GetSourcesByAlert(SourcesByAlertRequest requestData)
        {
            return MakeRequest<SourcesByAlertResponse, SourcesByAlertRequest>("GetSourcesByAlert", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the latest view identifier for alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns last view id response
        /// </returns>
        public LastViewIdResponse GetLastViewId(int alertId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"alertId", alertId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<LastViewIdResponse>("GetLastViewId", queryParam);
        }

        /// <summary>
        /// Checks for alert whether its owner or sharie.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns sharing information
        /// </returns>
        public SharingInformation GetSharingInformation(int alertId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"alertId", alertId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<SharingInformation>("GetSharingInformation", queryParam);
        }

        /// <summary>
        /// Gets the details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alert details
        /// </returns>
        public AlertDetails GetDetails(int alertId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"alertId", alertId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<AlertDetails>("GetDetails", queryParam);
        }

        /// <summary>
        /// Gets the date.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns list of awareness last send date.
        /// </returns>
        public ICollection<AwarenessLastSendDate> GetDates(AwarenessLastSendDateRequest request)
        {
            return MakeRequest<ICollection<AwarenessLastSendDate>, AwarenessLastSendDateRequest>("GetDates", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the alert details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Alert details
        /// </returns>
        public AlertDetails GetAlertDetails(int alertId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"alertId", alertId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<AlertDetails>("GetAlertDetails", queryParam);
        }

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Alert response
        /// </returns>
        public AlertResponse GetAlerts(AlertRequest requestData)
        {
            return MakeRequest<AlertResponse, AlertRequest>("GetAlerts", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Authorizes the alert access.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if alert authorize.
        /// </returns>
        public bool AuthorizeAlertAccess(int alertId, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"alertId", alertId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<bool>("AuthorizeAlertAccess", queryParam);
        }

        /// <summary>
        /// Gets the alert option.
        /// </summary>
        /// <param name="alertOptionRequest">The alert document option request.</param>
        /// <returns> 
        /// Return alert option response 
        /// </returns>
        public AlertOptionResponse GetAlertOption(AlertOptionRequest alertOptionRequest)
        {
            return MakeRequest<AlertOptionResponse, AlertOptionRequest>("GetAlertOption", ServiceRequestType.Post, alertOptionRequest);
        }

        /// <summary>
        /// Homepages the maximum limit reached.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if alert reached on maximum limit.
        /// </returns>
        public bool HomepageMaxLimitReached(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<bool>("HomepageMaxLimitReached", queryParam);
        }

        /// <summary>
        /// Check alert name exist in system.
        /// </summary>
        /// <param name="alertName">Name of the alert.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if alert name exist.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0")]
        public bool IsAlertExist(string alertName, int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"alertName", alertName.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<bool>("IsAlertExist", queryParam);
        }

        /// <summary>
        /// Determines whether is dossier collection type.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// True, if is dossier collection type; otherwise, false.
        /// </returns>
        public bool IsDossierCollectionType(int alertId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"alertId", alertId.ToString(CultureInfo.InvariantCulture)},
                };
            return GetRequest<bool>("IsDossierCollectionType", queryParam);
        }

        /// <summary>
        /// Gets the alert search profile details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// returns alert search profile details
        /// </returns>
        public SearchProfileDetail GetAlertSearchProfileDetails(int alertId, int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"alertId", alertId.ToString(CultureInfo.InvariantCulture)},
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<SearchProfileDetail>("GetAlertSearchProfileDetails", queryParam);
        }

        /// <summary>
        /// Gets the alert names.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns alert name list</returns>
        public ICollection<string> GetAlertNames(string searchText, int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"searchText", searchText},
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
            };
            return GetRequest<ICollection<string>>("GetAlertNames", queryParam);
        }

        #endregion
    }
}
