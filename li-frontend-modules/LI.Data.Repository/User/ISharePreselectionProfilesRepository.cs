using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the share preselection profile
    /// </summary>
    public interface ISharePreSelectionProfilesRepository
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
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void Delete(int userId);

        /// <summary>
        /// Changes the alert owner on delete.
        /// </summary>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="preSelectionProfileIds">The pre selection profile ids.</param>
        void ChangeAlertOwnerOnDelete(int newOwnerId, List<int> preSelectionProfileIds);

        /// <summary>
        /// Determines whether is custom filter shared with write access.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        ///  Returns true if custom filter is shared with write access otherwise false.
        /// </returns>
        bool IsCustomFilterSharedWithWriteAccess(int customFilterId);

        /// <summary>
        /// Deletes by custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        void DeleteByCustomFilterId(int customFilterId);

        /// <summary>
        /// Determines whether is shared user exist the specified custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        ///   <c>true</c> if is shared user exist the specified custom filter identifier; otherwise, <c>false</c>.
        /// </returns>
        bool IsSharedUserExist(long customFilterId);

        /// <summary>
        /// Adds the share custom filter data.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void AddExcludeSharingData(int customFilterId, int userId);

        /// <summary>
        /// Gets the custom filter shared user.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return custom filter shared user detail</returns>
        ICollection<SharePreSelectionProfileDTO> GetCustomFilterSharedUser(int customFilterId, int companyId);

        /// <summary>
        /// Deletes the by pre selection profile user.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        void DeleteByPreSelectionProfileUser(int profileId, int userId, int sharingType);

        /// <summary>
        /// Deletes the shared profile by profile identifier.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        void DeleteSharedProfileByProfileId(int profileId);

        /// <summary>
        /// Deletes the share pre selection profiles.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        void DeleteSharePreSelectionProfiles(int profileId);

        /// <summary>
        /// Saves the specified share pre selection profile.
        /// </summary>
        /// <param name="sharePreSelectionProfile">The share pre selection profile.</param>
        void Save(ICollection<SharePreSelectionProfile> sharePreSelectionProfile);

        #endregion
    }
}
