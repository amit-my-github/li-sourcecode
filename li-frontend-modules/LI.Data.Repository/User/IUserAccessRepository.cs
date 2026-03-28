using LI.Data.Entity;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Interface for the user access repository.
    /// </summary>
    public interface IUserAccessRepository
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
        /// Deletes the user access by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        void DeleteUserAccessByUserId(int userId);

        /// <summary>
        /// Determines whether specified user has deviation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns true if deviation exist; otherwise false.
        /// </returns>
        bool HasDeviationForUser(int userId, int? subSiteId);

        /// <summary>
        /// Gets the access codes with contract.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="enableEnhancedInternalKnowhowAccess">if set to <c>true</c> enhanced internal knowhow access enabled.</param>
        /// <returns>
        /// Returns access codes
        /// </returns>
        DataSet GetAccessCodesWithContract(int companyId, int? userId, int? subSiteId, bool enableEnhancedInternalKnowhowAccess);

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Adds the user access deviation.
        /// </summary>
        /// <param name="userAccess">The user access.</param>
        void AddAccessCode(ICollection<UserAccess> userAccess);

        /// <summary>
        /// Gets the user access codes by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodesIds">The access codes ids.</param>
        /// <returns>
        /// Returns result set contain user access code details
        /// </returns>
        DataSet GetUserAccessCodesByUser(int id, int subSiteId, ICollection<int> accessCodesIds);

        /// <summary>
        /// Gets the user access codes by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns result set of user access
        /// </returns>
        DataSet GetUserAccessCodesByUser(int id);

        /// <summary>
        /// Deletes the access code.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodesIds">The access codes ids.</param>
        void DeleteAccessCode(int id, int subSiteId, ICollection<int> accessCodesIds);

        /// <summary>
        /// Deletes the access code.
        /// </summary>
        /// <param name="userAccess">The user access.</param>
        void DeleteAccessCode(ICollection<UserAccess> userAccess);

        /// <summary>
        /// Deletes the access code.
        /// </summary>
        /// <param name="accessCodeId">The access code identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        void DeleteAccessCode(int accessCodeId, int companyId, int siteId);

        /// <summary>
        /// Deletes the specified company accesses.
        /// </summary>
        /// <param name="companyAccesses">The company accesses.</param>
        void Delete(ICollection<CompanyAccess> companyAccesses);

        /// <summary>
        /// Removes the access code.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodeIds">The access code ids.</param>
        void RemoveAccessCodeByCompany(int id, int subSiteId, ICollection<int> accessCodeIds);

        #endregion
    }
}
