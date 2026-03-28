using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the content API whitelisted ip address repository.
    /// </summary>
    public interface IContentApiWhitelistedIpAddressRepository
    {
        #region Methods

        /// <summary>
        /// Gets the ip address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return content api whitelisted ipAddress assigned to specific company. 
        /// </returns>
        ICollection<string> GetIpAddress(int companyId);

        /// <summary>
        /// Determines, duplicate ip address in database.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        /// <returns>
        /// Returns true if ip address exist for other company.
        /// </returns>
        bool DuplicateApiIpAccessCheck(int companyId, string ipAddress);

        /// <summary>
        /// Deletes the ip address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        void DeleteIpAddress(int companyId);

        /// <summary>
        /// Saves the ip address.
        /// </summary>
        /// <param name="contentApiIpAccess">The content API ip access.</param>
        void SaveIpAddress(ICollection<ContentApiWhitelistedIpAddress> contentApiIpAccess);

        /// <summary>
        /// Determines whether the specified ip address for user identifier is whitelisted.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="ipAddress">The ip address.</param>
        /// <returns>
        /// <c>true</c> if the specified ip address for user identifier is whitelisted; otherwise, <c>false</c>.
        /// </returns>
        bool IsWhitelisted(int userId, string ipAddress);

        /// <summary>
        /// Cleanups the content API ip access.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void CleanupContentApiIpAccess(ICollection<int> companyIds);

        #endregion
    }
}
