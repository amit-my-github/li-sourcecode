using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Share pre-selection profiles repository interface
    /// </summary>
    public interface ISharePreSelectionProfileRepository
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
        /// Changes the alert owner on delete.
        /// </summary>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="preSelectionProfileIds">The pre selection profile ids.</param>
        void ChangeAlertOwnerOnDelete(int newOwnerId, ICollection<int> preSelectionProfileIds);

        /// <summary>
        /// Gets the shared users with write access.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>Returns details of shared users with write access.</returns>
        IDictionary<int, string> GetSharedUsersWithWriteAccessForIndividual(int customFilterId);

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void Delete(int customFilterId, int userId);

        /// <summary>
        /// Adds the specified identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void Add(int customFilterId, int userId);

        /// <summary>
        /// Gets the shared users with write access.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>Returns details of shared users with write access.</returns>
        DataSet GetSharedUsersWithWriteAccessForCompany(int customFilterId);

        /// <summary>
        /// Gets the shared users with write access.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns details of shared users with write access.</returns>
        DataSet GetSharedUsersWithWriteAccessForDepartment(int customFilterId, int companyId);

        /// <summary>
        /// Deletes the share pre selection profiles.
        /// </summary>
        /// <param name="companyId">The companyId identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="removeDepartments">The remove department.</param>
        void DeleteSharePreSelectionProfiles(int companyId, int profileId, ICollection<string> removeDepartments);

        /// <summary>
        /// Deletes the pre selection profile.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        void DeletePreSelectionProfile(int profileId);

        #endregion
    }
}