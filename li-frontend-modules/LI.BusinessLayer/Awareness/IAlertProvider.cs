using LI.Model.BusinessModel.Awareness;
using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert sharing type .
    /// </summary>
    public interface IAlertProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the alert sharing information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// return sharing information
        /// </returns>
        SharingInformation GetSharingInformation(int alertId, int userId);

        /// <summary>
        /// Gets the details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alerts information
        /// </returns>
        AlertDetails GetDetails(int alertId, int userId);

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
        /// Gets the alerts.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns the alerts.
        /// </returns>
        DataSet GetAlerts(ICollection<int> alertIds);

        /// <summary>
        /// Authorizes the alert access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns true if alert authorize.
        /// </returns>
        bool AuthorizeAlertAccess(int userId, int alertId);

        /// <summary>
        /// Homepages the maximum limit reached.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns> 
        /// Returns true if alert reached on maximum limit.
        /// </returns>
        bool HomepageMaxLimitReached(int userId);

        /// <summary>
        /// Determines whether is alert exist the specified alert name.
        /// </summary>
        /// <param name="alertName">Name of the alert.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if is alert exist the specified alert name otherwise, false.
        /// </returns>
        bool IsAlertExist(string alertName, int userId);

        /// <summary>
        /// Gets the name of the alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns></returns>
        string GetAlertName(int alertId);

        /// <summary>
        /// Determines whether dossier collection type.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// True, if dossier collection type; otherwise, false.
        /// </returns>
        bool IsDossierCollectionType(int alertId);

        /// <summary>
        /// Gets all alerts.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="userIds">The user ids.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="isIntradayRun">if set to <c>true</c> is intraday run.</param>
        /// <returns>
        /// Returns all alerts.
        /// </returns>
        DataSet GetAllAlerts(ICollection<int> alertIds, ICollection<int> userIds, int siteId, bool isIntradayRun);

        /// <summary>
        /// Gets the alerts data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <param name="orderBy">The order by.</param>
        /// <returns>
        /// Returns the alerts.
        /// </returns>
        AlertResponse GetLibraryAlert(int userId, string searchText, int startRow, int endRow, string orderBy);

        /// <summary>
        /// Gets the shared alert details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Shared alert response
        /// </returns>
        SharedAlertResponse GetSharedAlertDetails(int alertId, int userId);

        /// <summary>
        /// Gets the alert details for document open.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns Document open alert information response
        /// </returns>
        DocumentOpenAlertInformationResponse GetAlertDetailsForDocumentOpen(int alertId);

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="isEdit">The is edit.</param>
        /// <returns>
        /// Returns Alert information response in edit mode
        /// </returns>
        AlertInformationResponse GetAlertInformation(int userId, int alertId, bool isEdit);

        /// <summary>
        /// Gets the awareness list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Awareness list response
        /// </returns>
        AwarenessListResponse GetAwarenessList(AwarenessListRequest request);

        /// <summary>
        /// Authenticates the alert replay.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns AuthenticateAlertReplay response</returns>
        AuthenticateAlertReplayResponse AuthenticateAlertReplay(AuthenticateAlertReplayRequest requestData);

        /// <summary>
        /// Gets the alert search profile details.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>returns alert search profile details</returns>
        SearchProfileDetail GetAlertSearchProfileDetails(int alertId, int userId);

        /// <summary>
        /// Gets the alert names.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns list of alert names for specific user</returns>
        ICollection<string> GetAlertNames(string searchText, int userId);

        /// <summary>
        /// Sets the alert details.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <param name="alertSearchInformation">The alert search information.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        IDictionary<string, ICollection<string>> SetAlertDetails(string searchType, IDictionary<string, ICollection<string>> alertSearchInformation, string uiCultureCode);

        #endregion
    }
}
