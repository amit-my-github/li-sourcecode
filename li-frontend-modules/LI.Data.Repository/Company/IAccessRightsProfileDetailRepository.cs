using LI.Data.Entity;
using System.Collections.Generic;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Access rights profile detail repository class. 
    /// </summary>
    public interface IAccessRightsProfileDetailRepository
    {
        
        #region Methods

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="profileIds">The profile ids.</param>
        void Delete(ICollection<int> profileIds);

        /// <summary>
        /// Saves the specified access rights profile details.
        /// </summary>
        /// <param name="accessRightsProfileDetails">The access rights profile details.</param>
        /// <param name="profileId">The profile identifier.</param>
        void Save(ICollection<AccessRightsProfileDetail> accessRightsProfileDetails, int profileId);

        /// <summary>
        /// Gets the access right profile.
        /// </summary>
        /// <param name="profileIds">The identifier.</param>
        /// <returns>
        /// Returns profile details
        /// </returns>
        ICollection<AccessRightsProfileDetail> AccessRightProfiles(ICollection<int> profileIds);

        /// <summary>
        /// Gets the publication title ids by profile identifier.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>Returns publication title ids by profileId</returns>
        ICollection<int> GetPublicationTitleIdsByProfileId(int profileId);

        #endregion
    }
}
