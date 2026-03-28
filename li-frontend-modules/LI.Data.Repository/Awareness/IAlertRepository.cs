using LI.Core.Common.Enums;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Interface for the alert repository.
    /// </summary>
    public interface IAlertRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the alert details.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Alert
        /// </returns>
        AlertDTO GetAlertDetails(int id);

        /// <summary>
        /// Gets the alert details.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <returns>Return alert details</returns>
        DataSet GetAlertDetails(int profileId, int userId, int sharingType);

        /// <summary>
        /// Gets the alert details.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>Return alert details</returns>
        DataSet GetAlertDetails(ICollection<int> alertIds);

        /// <summary>
        /// Updates the type of the awareness sharing.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="applyNewSharingType">Type of the apply new sharing.</param>
        /// <param name="privateSharingType">Type of the private sharing.</param>
        void UpdateAwarenessSharingType(int awarenessId, int applyNewSharingType, int privateSharingType);

        /// <summary>
        /// Gets the pre selection profile for alert.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetPreSelectionProfileForAlert(ICollection<int> alertIds);

        /// <summary>
        /// Deletes the alerts.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertIds">The alert ids.</param>
        void DeleteAlerts(int userId, ICollection<int> alertIds);

        /// <summary>
        /// Gets the used profile data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return used profile data.</returns>
        DataSet GetUsedProfileData(int userId, int companyId);

        /// <summary>
        /// Updates the alert data.
        /// </summary>
        /// <param name="pastPreSelectionProfileData">The past pre selection profile data.</param>
        /// <param name="isExternalPreSelectionProfileUsed">if set to <c>true</c> [is external pre selection profile used].</param>
        /// <param name="alertId">The alert identifier.</param>
        void UpdateAlertData(string pastPreSelectionProfileData, bool isExternalPreSelectionProfileUsed, int alertId);

        /// <summary>
        /// Deletes the alert pre selection profile mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="preSelectionProfileId">The pre selection profile identifier.</param>
        void DeleteAlertPreSelectionProfileMapping(int alertId, int preSelectionProfileId);

        /// <summary>
        /// Gets the alert overview report data.
        /// </summary>
        /// <param name="alertOverviewReportCriteria">The alert overview report criteria.</param>
        /// <returns>
        /// Returns alert overview data along with total count
        /// </returns>
        DataSet GetAlertOverviewReportData(AlertOverviewReportCriteria alertOverviewReportCriteria);

        /// <summary>
        /// Changes the alert owner on delete.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="alertIds">The alert ids.</param>
        void ChangeAlertOwnerOnDelete(int userId, int newOwnerId, ICollection<int> alertIds);

        /// <summary>
        /// The accessible alerts.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="alertAuthorizationMode">The alert authorization mode.</param>
        /// <returns>Returns the accessible alerts.</returns>
        DataSet GetAccessibleAlerts(int userId, ICollection<int> alertIds, AlertAuthorizationMode alertAuthorizationMode);

        /// <summary>
        /// Gets the accessible custom filter.
        /// </summary>
        /// <param name="preSelectionProfileData">The pre selection profile data.</param>
        /// <param name="customFilterAuthorizationMode">The custom filter authorization mode.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns the accessible custom filter.
        /// </returns>
        DataSet GetAccessibleCustomFilter(PreSelectionProfileDTO preSelectionProfileData, CustomFilterAuthorizationMode customFilterAuthorizationMode, int subSiteId);

        /// <summary>
        /// Gets the alerts.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetAlerts(ICollection<int> alertIds);

        /// <summary>
        /// Gets the alert detail with access data.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns alert detail with access data</returns>
        DataSet GetAlertDetailWithAccessData(int alertId, int userId);

        /// <summary>
        /// Gets the alert detail for replay.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>Returns alert detail</returns>
        DataSet GetAlertDetailForReplay(int alertId);

        /// <summary>
        /// Updates the last search date.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        void UpdateLastSearchDate(int alertId);

        /// <summary>
        ///Return all alert tag based on ownerId and alertId.
        ///</summary>
        ///<param name="ownerId">The Owner Id.</param>
        ///<param name="alertId">The alert Id.</param>
        IEnumerable<AlertTagMappingDTO> GetAllAlertTagsByOwnerId(int ownerId, int alertId);

        /// <summary>
        /// Gets the alert profile mapping data by custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns alert profile mapping data by custom filter identifier.
        /// </returns>
        DataSet GetAlertProfileMappingData(int customFilterId);

        /// <summary>
        /// Gets the sharing information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns></returns>
        AlertDTO GetSharingInformation(int alertId);

        /// <summary>
        /// Gets the awareness for homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns alert details
        /// </returns>
        DataSet GetAwarenessForHomepage(int userId, int siteId);

        /// <summary>
        /// Gets the awareness data for homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns awareness data for homepage
        /// </returns>
        DataSet GetAwarenessDataForHomepage(int userId, int siteId);

        /// <summary>
        /// Gets the alert details for execute.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns alert details.
        /// </returns>
        AlertDTO GetAlertDetailsForExecute(int id);

        /// <summary>
        /// Gets the alerts information.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alert information.
        /// </returns>
        DataSet GetAlertsInformation(ICollection<int> alertIds, int userId);

        /// <summary>
        /// Updates the alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        void UpdateAlert(int alertId);

        /// <summary>
        /// Gets the accessible custom filters from ids.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <param name="customFilterAuthorizationMode">The custom filter authorization mode.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetAccessibleCustomFilters(int userId, int companyId, ICollection<int> customFilterIds, CustomFilterAuthorizationMode customFilterAuthorizationMode, int subSiteId);

        /// <summary>
        /// Gets the alerts data.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="orderBy">The order by.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetAlertsData(int userId, int startOffset, int? pageSize, string searchText, string orderBy, int subSiteId);

        /// <summary>
        /// Gets the data of alerts.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns the data of alerts.
        /// </returns>
        ICollection<AlertDTO> GetAlertsData(ICollection<int> alertIds, int siteId);

        /// <summary>
        /// Gets the name of the alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns alert name.
        /// </returns>
        string GetAlertName(int alertId);

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="userId">The login user identifier.</param>
        /// <returns>Returns data set</returns>
        DataSet GetAlertsInformationForPreview(ICollection<int> alertIds, int userId);

        /// <summary>
        /// Gets the alert shared users.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>Returns alert count</returns>
        int GetAlertSharedUsersWithWriteAccess(int alertId);

        /// <summary>
        /// Gets the alerts by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns alerts for specific user.
        /// </returns>
        DataSet GetAlertsByUserId(int userId, int subSiteId);

        /// <summary>
        /// Determines whether is alert exist the specified alert name.
        /// </summary>
        /// <param name="alertName">Name of the alert.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// True if is alert exist the specified alert name otherwise, false.
        /// </returns>
        bool IsAlertExist(string alertName, int userId, int siteId);

        /// <summary>
        /// Determines whether is alert exist the specified alert name.
        /// </summary>
        /// <param name="alertName">Name of the alert.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// True if is alert exist the specified alert name otherwise, false.
        /// </returns>
        bool IsAlertExist(string alertName, int userId, int siteId, int alertId);

        /// <summary>
        /// Gets the alert owner information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns alert owner's information.
        /// </returns>
        AppUser GetAlertOwnerInformation(int alertId);

        /// <summary>
        /// Gets the alert name by identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns alert name.
        /// </returns>
        string GetAlertNameById(int alertId);

        /// <summary>
        /// Gets the count alerts by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alerts count
        /// </returns>
        int GetAlertsCountByUserId(int userId);

        /// <summary>
        /// Gets the shared alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// It returns the alert details.
        /// </returns>
        AlertDTO GetAlert(int alertId);

        /// <summary>
        /// Updates the no alert to owner.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isPrivateType">if set to <c>true</c> [is private type].</param>
        void UpdateNoAlertToOwner(int alertId, int userId, bool isPrivateType);

        /// <summary>
        /// Updates the is subscribed for email for shared user.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="isSubscribedForEmail">if set to <c>true</c> [is subscribed for email].</param>
        void UpdateIsSubscribedForEmailForSharedUser(int alertId, int userId, bool isSubscribedForEmail);

        /// <summary>
        /// Change alert is shared.
        /// </summary>
        /// <param name="alertId">The alert id.</param>
        bool CheckAlertIsShared(long alertId);

        /// <summary>
        /// Gets the type of the alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The alert identifier.</param>
        /// <param name="type">The alert identifier.</param>
        /// <returns>
        /// Returns alert type.
        /// </returns>
        int GetNewOwnerUserId(long alertId, int userId, string type);

        /// <summary>
        ///  Change Dossier OwnerInformation the specified dossier identifier.
        /// </summary>
        /// <param name="newOwnerUserId">The dossier identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        void ChangeOwnerInformation(int newOwnerUserId, long alertId);

        /// <summary>
        /// Gets the awareness data for homepage preview.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Returns awareness data for homepage preview
        /// </returns>
        DataSet GetAwarenessDataForHomepagePreview(int alertId, int userId, int siteId);

        /// <summary>
        /// Gets the email address of the user.
        /// </summary>
        /// <param name="userId">The userid identifier.</param>
        /// <returns>
        /// Returns user email address.
        /// </returns>
        string GetUserEmailAddressByUserId(int userId);

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="userId">The alert identifier.</param>
        /// <returns>
        /// Returns alert information
        /// </returns>
        ICollection<AlertDTO> GetAlertInformationByUserId(int userId);

        /// <summary>
        /// Deletes the alert.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteAlertByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the alert.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteAlertByUserId(ICollection<int> userIds);

        /// <summary>
        /// Get alert owner list.
        /// </summary>
        /// <param name="alertIds">The alertids.</param>
        ICollection<int> GetOwners(ICollection<int> alertIds);

        /// <summary>
        /// Get alert owner name.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        Dictionary<int, string> GetAlertsName(ICollection<int> alertIds);

        /// <summary>
        /// Gets the change alertOwner.
        /// </summary>
        /// <param name="alertId">The AlertId.</param>
        /// <param name="oldOwnerId">The OldOwnerId.</param>
        /// <param name="newOwnerId">The NewOwnerId.</param>
        /// <param name="isPreventShareAccessToOldOwner">set to <c>true</c> if it prevents share access to old owner.</param>
        void ChangeAlertOwner(int alertId, int oldOwnerId, int newOwnerId, bool isPreventShareAccessToOldOwner);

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
        /// Deletes the specified alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        void Delete(long alertId);

        /// <summary>
        /// Saves the library alert.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="isEdit">if set to <c>true</c> [is edit].</param>
        void SaveLibraryAlert(Alert requestData, bool isEdit);

        /// <summary>
        /// Saves the alert.
        /// </summary>
        /// <param name="alert">The request data.</param>
        /// <param name="isEdit">The is edit.</param>
        /// <returns>
        /// return alert id
        /// </returns>
        int SaveAlert(Alert alert, bool isEdit);

        /// <summary>
        /// Gets the alert identifier.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Alert id 
        /// </returns>
        int GetAlertId(string name, int userId, int siteId);

        /// <summary>
        /// Gets the alerts for eligibility.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns the alerts for eligibility.
        /// </returns>
        DataSet GetAlertsForEligibility(int alertId, int subSiteId);

        /// <summary>
        /// Gets the alerts data for eligibility.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the alerts data for eligibility.
        /// </returns>
        DataSet GetAlertsDataForEligibility(int alertId, int userId);

        /// <summary>
        /// Updates the awareness sent count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        void UpdateAwarenessSentCount(int userId, int alertId);

        /// <summary>
        /// Gets the library alert.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <param name="startRow">The start row.</param>
        /// <param name="endRow">The end row.</param>
        /// <param name="orderBy">The order by.</param>
        /// <returns>
        /// Return library alert
        /// </returns>
        DataSet GetLibraryAlert(int userId, string searchText, int startRow, int endRow, string orderBy);

        /// <summary>
        /// Removes the library alerts.
        /// </summary>
        /// <param name="alertIds">The alert ids.</param>
        /// <param name="userId">The user identifier.</param>
        void RemoveLibraryAlerts(ICollection<int> alertIds, int userId);


        /// <summary>
        /// Gets the library alert.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// return alert info
        /// </returns>
        AlertDTO GetEditAlertInformation(int userId, int alertId);

        /// <summary>
        /// Gets the alert information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>Returns Alert DTO</returns>
        AlertDTO GetAlertInformation(int alertId, int siteId);

        /// <summary>
        /// Removes the header mapping for unshared alerts.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        void RemoveHeaderMappingForUnsharedAlerts(int alertId);

        /// <summary>
        /// Gets the library alert count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return total number of count
        /// </returns>
        int GetLibraryAlertCount(int userId);

        /// <summary>
        /// Gets the alert count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns total no of alerts made by user
        /// </returns>
        int GetAlertCount(int userId);

        /// <summary>
        /// Gets the alert detail by alert identifier and user identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// return alert Information 
        /// </returns>
        AlertDTO GetAlertDetailByAlertIdAndUserId(int alertId, int userId);

        /// <summary>
        /// Updates the shared alert.
        /// </summary>
        /// <param name="alert">The alert.</param>
        void UpdateSharedAlert(Alert alert);

        /// <summary>
        /// Changes the alert to private.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        void ChangeAlertToPrivate(int alertId);

        /// <summary>
        /// Gets the alert listing.
        /// </summary>
        /// <param name="alertOverviewCriteria">The alert overview criteria.</param>
        /// <returns>
        /// Returns the alert listing.
        /// </returns>
        DataSet GetAlertListing(AlertOverviewCriteria alertOverviewCriteria);

        /// <summary>
        /// Gets the alert information for authenticate alert replay.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>Returns alert information</returns>
        DataSet GetAlertInformationForAuthenticateAlertReplay(int alertId);

        /// <summary>
        /// Gets the company identifier by alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>Returns companyID for specific alertId</returns>
        int GetCompanyIdByAlert(int alertId);

        /// <summary>
        /// Gets the alert search information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Alert search information with type
        /// </returns>
        AlertDTO GetAlertSearchProfileDetails(int alertId, int userId);

        /// <summary>
        /// Gets the alert names.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="currentSubSiteId">The current sub site identifier.</param>
        /// <returns>Returns list of alert names for specific user</returns>
        ICollection<string> GetAlertNames(string searchText, int userId, int currentSubSiteId);

        /// <summary>
        /// Gets the alert mapping detail.
        /// </summary>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Return alert detail</returns>
        ICollection<AlertDTO> GetAlertMappingDetails(int siteId, int profileId);

        /// <summary>
        /// Updates the past pre selection profile.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <param name="isExternal">if set to <c>true</c> [is external].</param>
        /// <param name="updatedPastProfileData">The updated past profile data.</param>
        void UpdatePastPreSelectionProfile(int alertId, int siteId, bool isExternal, string updatedPastProfileData);

        /// <summary>
        /// Gets the alert profile mapping.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sharingType">The sharingType identifier.</param>
        /// <returns>Return alert profile mapping data</returns>
        DataSet GetAlertProfileMapping(int profileId, int userId, int sharingType);

        /// <summary>
        /// Updates the past pre selection profile data.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="pastPreSelectionProfileData">The past pre selection profile data.</param>
        void UpdatePastPreSelectionProfileData(int alertId, string pastPreSelectionProfileData);

        /// <summary>
        /// Gets the alert preview information.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alert preview information
        /// </returns>
        DataSet GetAlertPreviewInformation(int alertId, int userId);

        /// <summary>
        /// Gets the alert owner identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>Returns owner's Id of alert</returns>
        int GetAlertOwnerId(int alertId);

        /// <summary>
        /// Sets the alert as private.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void SetAlertAsPrivate(int userId);

        #endregion
    }
}