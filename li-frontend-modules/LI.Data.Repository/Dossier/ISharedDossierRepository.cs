using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for shared dossier repository 
    /// </summary>
    public interface ISharedDossierRepository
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
        /// Adds the shared dossier item.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="addedFrom">The added from.</param>
        /// <param name="accessRights">The access rights.</param>
        void AddSharedDossierItem(ICollection<int> userId, long dossierId, string addedFrom, string accessRights);

        /// <summary>
        /// Gets the external dossier sharing detail.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns sharing detail
        /// </returns>
        SharedDossier GetExternalDossierSharingDetail(long dossierId, int userId);

        /// <summary>
        /// Sets the external dossier sharing status.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void SetExternalDossierSharingStatus(long dossierId, int userId);

        /// <summary>
        /// Deletes the specified user identifier.
        /// Employee is moved to another company
        /// Delete all previous company-dossier access 
        /// When user is moved to other company at that time all the shared dossiers will be deleted and dossiers will be assigned depenging upon the new company's dossiers
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns true if successfully deleted else false.</returns>
        bool Delete(int userId);

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        void Delete(int userId, long dossierId);

        /// <summary>
        /// Deletes the by department.
        /// Employee is moved to another department of the same company
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        void DeleteByDepartment(int userId, string department);

        /// <summary>
        /// Gets the dossier shared user email list.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Dossier shared user email list
        /// </returns>
        ICollection<string> GetDossierSharedUserEmailList(long dossierId);

        /// <summary>
        /// Deletes the shared dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        void DeleteSharedDossiers(int userId, ICollection<long> dossierIds);

        /// <summary>
        /// Adjusts the dossier access for new user.
        /// A new employee is created in a company
        /// Get all company/department dossiers of the company - to give access rights to new user 
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        void AdjustDossierAccessForNewUser(int companyId, int userId, string department);

        /// <summary>
        /// Adjusts the dossier access edit with move.
        /// Employee is moved to another company
        /// Add new access for all company-dossiers of new company where the user is now moving to
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void AdjustDossierAccessMoveToAnotherCompany(int companyId, int userId);

        /// <summary>
        /// Adjusts the dossier access edit with move.
        /// Employee is moved to another department of the same company
        /// Add new access for all department dossiers of new company where the user is now moving to
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="department">The department.</param>
        void AdjustDossierAccessMoveToAnotherDepartment(int companyId, int userId, string department);

        /// <summary>
        /// Determines whether is dossier belongs to company.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>true if dossier belongs to this company else false </returns>
        bool IsDossierBelongsToCompany(long dossierId, int companyId);

        /// <summary>
        /// Sets the external dossier approve status.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="approvalStatus">The approval status.</param>
        void SetExternalDossierApproveStatus(long dossierId, int userId, int loggedInUserId, string approvalStatus);

        /// <summary>
        /// Gets the external dossier sharing detail for grant access.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns external dossier sharing detail
        /// </returns>
        SharedDossierDTO GetExternalDossierSharingDetailForGrantAccess(long dossierId, int userId);

        /// <summary>
        /// Changes the dossier owner on delete.
        /// </summary>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        void ChangeDossierOwnerOnDelete(int newOwnerId, ICollection<long> dossierIds);

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Updates the approval status.
        /// </summary>
        /// <param name="externalDossierCriteria">The external dossier criteria.</param>
        /// <returns>
        /// Returns changed Id  
        /// </returns>
        int UpdateApprovalStatus(ExternalDossierReportCriteria externalDossierCriteria);

        /// <summary>
        /// Gets the approval notification detail.
        /// </summary>
        /// <param name="sharedId">The shared identifier.</param>
        /// <returns>
        /// Returns Shared dossier DTO
        /// </returns>
        SharedDossierDTO GetApprovalNotificationDetail(long sharedId);

        /// <summary>
        /// Determines whether the specified user has individual write access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified user has individual write access; otherwise, <c>false</c>.
        /// </returns>
        bool HasIndividualWriteAccess(int userId, long dossierId);

        /// <summary>
        /// Gets the user shared by department.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns data set with shared (Department level) users of dossier details and logged in user department</returns>
        DataSet GetUserSharedByDepartment(long dossierId, int companyId);

        /// <summary>
        /// Gets the shared users count having write access.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns the total number of users having write access</returns>
        int GetSharedUsersCountHavingWriteAccess(long dossierId);

        /// <summary>
        /// Deletes the external dossier sharing.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void DeleteExternalDossierSharing(long dossierId);

        /// <summary>
        /// Deletes the by comp identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDossierByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the shared dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns></returns>
        bool DeleteSharedDossier(int userId, long dossierId);

        /// <summary>
        /// Deletes the shared dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void DeleteSharedDossier(long dossierId);

        /// <summary>
        /// Deletes the by approval status changed user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByApprovalStatusChangedUserId(ICollection<int> userIds);

        /// <summary>
        /// Gets the external dossier shared users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns collection of external dossier shared users.
        /// </returns>
        ICollection<SharedDossierDTO> GetExternalDossierSharedUsers(long dossierId);

        /// <summary>
        /// Gets the shared dossier users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns the collection of shared dossier users
        /// </returns>
        ICollection<SharedDossierDTO> GetSharedDossierUsers(long dossierId, int companyId);

        /// <summary>
        /// Gets the users for change dossier owner.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns users for change dossier owner</returns>
        ICollection<AppUserDTO> GetUsersForChangeDossierOwner(long dossierId);

        /// <summary>
        /// Adds the dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        void AddSharedDossier(int userId, long dossierId);

        /// <summary>
        /// Gets the shared users count.
        /// </summary>
        /// <param name="dossierId">The dossier id.</param>
        /// <returns>Return shared dossier count</returns>
        int GetSharedUsersCount(long dossierId);

        /// <summary>
        /// Changes the type of the dossier share.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        void ChangeDossierShareType(Entity.Dossier dossier);

        /// <summary>
        /// Changes the share company to individual.
        /// </summary>
        /// <param name="userIdsWithPrivateNote">The user identifiers with private note.</param>
        /// <param name="dossier">The dossier.</param>
        void ChangeDossierShareWithCompanyToIndividual(ICollection<int> userIdsWithPrivateNote, Entity.Dossier dossier);

        /// <summary>
        /// Deletes the external company sharing information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void DeleteExternalCompanySharingInfo(long dossierId);

        /// <summary>
        /// Deletes the shared department.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void DeleteSharedDepartment(long dossierId);

        /// <summary>
        /// Gets the company users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Return shared dossier dto class
        /// </returns>
        ICollection<SharedDossierDTO> GetCompanyUsers(long dossierId);

        /// <summary>
        /// Gets the dossier shared user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Return data set for share user by dossier id and company id
        /// </returns>
        DataSet GetDossierSharedUser(int companyId, long dossierId);

        /// <summary>
        /// Gets the external company user information.
        /// </summary>
        /// <param name="userEmails">The user emails.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns external company user details
        /// </returns>
        DataSet GetExternalCompanyUserInfo(ICollection<string> userEmails, long dossierId);

        /// <summary>
        /// Gets the external shared users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns result set of external shared users
        /// </returns>
        DataSet GetExternalSharedUsers(long dossierId);

        /// <summary>
        /// Gets the shared dossier user email identifier list.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Return userid list who added as department or company sharing
        /// </returns>
        ICollection<int> GetSharedDossierUserEmailIdList(long dossierId);

        /// <summary>
        /// Gets the shared users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns shared user data set
        /// </returns>
        DataSet GetSharedUsers(long dossierId);

        /// <summary>
        /// Removes the dossier sharing.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void RemoveDossierSharing(long dossierId);

        /// <summary>
        /// Updates the and delete in shared dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="sharedDossierUserInformation">The shared dossier user information.</param>
        void UpdateAndDeleteInSharedDossier(long dossierId, ICollection<SharedDossier> sharedDossierUserInformation);

        /// <summary>
        /// Updates the dossier department access rights.
        /// </summary>
        /// <param name="sharedDossierData">The shared dossier data.</param>
        void UpdateDossierDepartmentAccessRights(ICollection<ShareDossierDept> sharedDossierData);

        /// <summary>
        /// Updates the dossier information for company.
        /// </summary>
        /// <param name="dossier">The dossier.</param>
        /// <param name="companyUserData">The company user data.</param>
        void UpdateDossierInformationForCompany(Entity.Dossier dossier, DataSet companyUserData);

        /// <summary>
        /// Updates the external company sharing information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="sharedDossierUserInformation">The shared dossier user information.</param>
        void UpdateExternalCompanySharingInfo(long dossierId, ICollection<SharedDossier> sharedDossierUserInformation);

        /// <summary>
        /// Deletes the department sharing.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDepartmentSharing(ICollection<int> userIds);

        #endregion
    }
}