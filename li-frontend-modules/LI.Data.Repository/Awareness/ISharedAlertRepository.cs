using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Interface for shared alert repository class
    /// </summary>
    public interface ISharedAlertRepository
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
        /// Adds the awareness on shared alert.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="addedFrom">The added from.</param>
        /// <param name="accessRights">The access rights.</param>
        void AddAwarenessOnSharedAlert(ICollection<int> userIds, int awarenessId, string addedFrom, string accessRights);

        /// <summary>
        /// Adds the custom filter on share pre-selection profiles.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        void AddCustomFilterOnSharePreSelectionProfiles(ICollection<int> userIds, int customFilterId);

        /// <summary>
        /// Changes the alert owner on delete.
        /// </summary>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="alertIds">The alert ids.</param>
        void ChangeAlertOwnerOnDelete(int newOwnerId, ICollection<int> alertIds);


        /// <summary>
        /// Adjusts the alert access new user.
        /// A new employee is created in a company
        /// Get all company/department alert of the company - to give access rights to new user
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        void AdjustAlertAccessForNewUser(int companyId, int userId, string department);

        /// <summary>
        /// Adjusts the alert access edit with move.
        /// Employee is moved to another company
        /// Add new access for all company-alert of new company where the user is now moving to
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void AdjustAlertAccessMoveToAnotherCompany(int companyId, int userId);

        /// <summary>
        /// Adjusts the dossier access edit with move.
        /// Employee is moved to another company
        /// Add new access for all company-alert of new company where the user is now moving to
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        void AdjustAlertAccessMoveToAnotherDepartment(int companyId, int userId, string department);

        /// <summary>
        /// Deletes the shared alert.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns true if successfully deleted data else false.</returns>
        bool Delete(int userId);

        /// <summary>
        /// Deletes the shared alert.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void Delete(ICollection<int> userIds);

        /// <summary>
        /// Deletes the by department.
        /// Employee is moved to another dept. of the same company
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        void DeleteByDepartment(int userId, string department);

        /// <summary>
        /// Removes the header mapping for deleted users.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void RemoveHeaderMappingForDeletedUsers(int userId);

        /// <summary>
        /// Updates the last search date.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void UpdateLastSearchDate(int alertId, int userId);

        /// <summary>
        /// Deletes from shared alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void DeleteFromSharedAlert(int alertId, int userId);

        /// <summary>
        /// Removes the header mapping for unshared alerts.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        void RemoveHeaderMappingForUnsharedAlerts(int alertId);

        /// <summary>
        /// Determines whether the specified user has individual write access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified user has individual write access; otherwise, <c>false</c>.
        /// </returns>
        bool HasIndividualWriteAccess(int userId, int alertId);

        /// <summary>
        /// Gets the alert shared user emails.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns emails of shared alert users.
        /// </returns>
        ICollection<string> GetAlertSharedUserEmails(int alertId);

        /// <summary>
        /// Gets the subscribed shared alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>It returns the alert  email subscription status.</returns>
        bool GetSubscribedSharedAlert(int alertId, int userId);

        /// <summary>
        /// Gets the subscribed shared users.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns the subscribed shared users.
        /// </returns>
        ICollection<int> GetSubscribedSharedUsers(int alertId);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Updates the awareness sent count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        void UpdateAwarenessSentCount(int userId, int alertId);

        /// <summary>
        /// Gets the shared alert users.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the shared alert users.
        /// </returns>
        ICollection<SharedAlertDTO> GetSharedAlertUsers(int alertId, int companyId);

        /// <summary>
        /// Gets the shared alert departments.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the shared alert departments.
        /// </returns>
        DataSet GetSharedAlertDepartments(int alertId, int companyId);

        /// <summary>
        /// Deletes the by alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        void DeleteByAlertId(int alertId);

        /// <summary>
        /// Gets the shared alert user ids.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns the shared alert user ids.
        /// </returns>
        ICollection<int> GetSharedAlertUserIds(int alertId);

        /// <summary>
        /// Gets the shared alerts by alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns the shared alerts by alert identifier.
        /// </returns>
        ICollection<SharedAlert> GetSharedAlertsByAlertId(int alertId);

        /// <summary>
        /// Adds the specified shared alerts.
        /// </summary>
        /// <param name="sharedAlerts">The shared alerts.</param>
        void Add(ICollection<SharedAlert> sharedAlerts);

        /// <summary>
        /// Gets the alert shared users.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns the alert shared users.
        /// </returns>
        ICollection<SharedAlertDTO> GetAlertSharedUsers(int alertId);

        /// <summary>
        /// Deletes the individual user sharing from alert.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        void DeleteIndividualUserSharingFromAlert(ICollection<string> departments, int companyId, int alertId);

        /// <summary>
        /// Checks the is shared user subscribed for email.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns true if IsSubscribedForEmail is set to True, else False </returns>
        bool CheckIsSharedUserSubscribedForEmail(int alertId, int userId);

        /// <summary>
        /// Determines whether user has rights to change owner.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns true when they have an access type other than "I"(Individual), otherwise false
        /// </returns>
        bool HasRightToChangeOwnerAccess(int alertId);

        #endregion
    }
}
