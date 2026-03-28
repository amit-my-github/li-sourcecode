using LI.Data.Entity;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the user level access repository.
    /// </summary>
    public interface IUserLevelAccessRepository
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
        /// Gets the access codes by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns access code mapped to user 
        /// </returns>
        DataSet GetAccessCodesByUser(int userId);

        /// <summary>
        /// Deletes the access codes.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="accessCodeIds">The access code ids.</param>
        void DeleteAccessCodes(int userId, ICollection<int> accessCodeIds);

        /// <summary>
        /// Deletes the access code sub sites.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="accessCodeId">The access code identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        void DeleteAccessCodeSubSites(int userId, int accessCodeId, int subSiteId);

        /// <summary>
        /// Adds the access code sub sites.
        /// </summary>
        /// <param name="userLevelAccess">The user level access.</param>
        void AddAccessCodeSubSites(UserLevelAccess userLevelAccess);

        /// <summary>
        /// Determines whether the specified user identifier has deviation for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier has deviation for user; otherwise, <c>false</c>.
        /// </returns>
        bool HasDeviationForUser(int userId, int? subSiteId);

        /// <summary>
        /// Gets the access codes by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns access codes
        /// </returns>
        DataSet GetAccessCodesByUserId(int userId, int? subSiteId);

        /// <summary>
        /// Deletes the by company identifiers.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyIds(ICollection<int> companyIds);

        /// <summary>
        /// Deletes by user identifiers.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserIds(ICollection<int> userIds);

        /// <summary>
        /// Determines whether the specified access code is exist.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns true if exists; otherwise false.
        /// </returns>
        bool IsAccessCodeExist(int userId, ICollection<string> accessCodes);

        /// <summary>
        /// Gets the recently added access codes.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="lastCheckDate">The last check date.</param>
        /// <returns>
        /// Returns recently added access codes
        /// </returns>
        ICollection<string> GetRecentlyAddedAccessCodes(int userId, int subSiteId, DateTime lastCheckDate);

        #endregion
    }
}
