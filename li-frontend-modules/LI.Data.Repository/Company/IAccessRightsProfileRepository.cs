using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Interface for the access rights profile repository.
    /// </summary>
    public interface IAccessRightsProfileRepository
    {
        /// <summary>
        /// Gets the profiles by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns publisher profile
        /// </returns>
        ICollection<AccessRightsProfile> GetProfilesByPublisher(int? id);

        /// <summary>
        /// Save the access rights profile.
        /// </summary>
        /// <param name="accessRightsProfile">The access right profile.</param>
        /// <returns>
        /// Returns the profile id.
        /// </returns>
        int Save(AccessRightsProfile accessRightsProfile);

        /// <summary>
        /// Delete the access rights profile.
        /// </summary>
        /// <param name="ids">The ids.</param>
        void Delete(ICollection<int> ids);

        /// <summary>
        /// Determines whether the specified profile name exists or not.
        /// </summary>
        /// <param name="profileName">Name of the profile.</param>
        /// <returns>Return true if exists else false.</returns>
        bool IsProfileNameExist(string profileName);

        /// <summary>
        /// Determines whether is valid profile ids.
        /// </summary>
        /// <param name="ids">The ids.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>Return true if exists else false.</returns>
        bool IsValidProfileIds(ICollection<int> ids, int? publisherId);

        /// <summary>
        /// Gets the access rights profile for public sources.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>Returns access rights profile for public sources.</returns>
        ICollection<AccessRightsProfile> GetAccessRightsProfileForPublicSources(int subSiteId);
    }
}