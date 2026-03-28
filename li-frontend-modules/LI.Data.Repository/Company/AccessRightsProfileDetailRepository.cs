using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Access rights profile detail repository class.
    /// </summary>
    public class AccessRightsProfileDetailRepository : RepositoryBase, IAccessRightsProfileDetailRepository
    {
        #region Methods

        /// <summary>
        /// Delete the specified identifier.
        /// </summary>
        /// <param name="profileIds">The profile ids.</param>
        public void Delete(ICollection<int> profileIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var accessRightsProfileDetailsData = ctx.AccessRightsProfileDetails.Where(item => profileIds.Contains(item.ProfileID.Value)).ToList();
                if (!accessRightsProfileDetailsData.Any()) return;
                foreach (var accessRightsProfileDetail in accessRightsProfileDetailsData)
                {
                    ctx.AccessRightsProfileDetails.Remove(accessRightsProfileDetail);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Saves the specified access rights profile details.
        /// </summary>
        /// <param name="accessRightsProfileDetails">The access rights profile details.</param>
        /// <param name="profileId">The profile identifier.</param>
        public void Save(ICollection<AccessRightsProfileDetail> accessRightsProfileDetails, int profileId)
        {
            if (accessRightsProfileDetails != null && accessRightsProfileDetails.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    foreach (var accessRightsProfileDetail in accessRightsProfileDetails)
                    {
                        accessRightsProfileDetail.ProfileID = profileId;
                        ctx.AccessRightsProfileDetails.Add(accessRightsProfileDetail);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the access right profile.
        /// </summary>
        /// <param name="profileIds">The identifier.</param>
        /// <returns>
        /// Returns profile details
        /// </returns>
        public ICollection<AccessRightsProfileDetail> AccessRightProfiles(ICollection<int> profileIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessRightsProfiles.Join(ctx.AccessRightsProfileDetails, p => p.ID, pD => pD.ProfileID, (profile, profileDetails) => new { Profile = profile, ProfileDetails = profileDetails }).Where(x => profileIds.Contains(x.Profile.ID)).Select(x => x.ProfileDetails).ToList();
            }
        }

        /// <summary>
        /// Gets the publication title ids by profile identifier.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <returns>
        /// Returns publication title ids by profileId
        /// </returns>
        public ICollection<int> GetPublicationTitleIdsByProfileId(int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessRightsProfileDetails.Where(a => a.AccessCode_PubTitle_ID.HasValue && a.ProfileID == profileId).Select(p => p.AccessCode_PubTitle_ID.Value).ToList();
            }
        }

        #endregion
    }
}
