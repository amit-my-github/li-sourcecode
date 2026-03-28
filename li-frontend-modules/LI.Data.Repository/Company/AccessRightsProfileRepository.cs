using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;

namespace LI.Data.Repository.Company
{
    /// <summary>
    /// Access rights profile repository class
    /// </summary>
    public class AccessRightsProfileRepository : IAccessRightsProfileRepository
    {
        /// <summary>
        /// Gets the profiles by publisher.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns publisher profile
        /// </returns>
        public ICollection<AccessRightsProfile> GetProfilesByPublisher(int? id)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return id.HasValue && id.Value > 0 ? ctx.AccessRightsProfiles.Where(x => x.PublisherID == id.Value && x.ProfileType == AccessRightProfileType.CommercialSources).Select(x => x).ToList() : ctx.AccessRightsProfiles.Where(x => x.PublisherID == null && x.ProfileType == AccessRightProfileType.CommercialSources).Select(x => x).ToList();
            }
        }

        /// <summary>
        /// Save the access rights profile.
        /// </summary>
        /// <param name="accessRightsProfile">The access right profile.</param>
        /// <returns>
        /// Returns the profile id.
        /// </returns>
        public int Save(AccessRightsProfile accessRightsProfile)
        {
            if (accessRightsProfile != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var profileId = ctx.AccessRightsProfiles.Max(item => (int?)item.ID) ?? 0;
                    accessRightsProfile.ID = profileId + 1;
                    ctx.AccessRightsProfiles.Add(accessRightsProfile);
                    ctx.SaveChanges();
                    return accessRightsProfile.ID;
                }
            }
            return 0;
        }

        /// <summary>
        /// Delete the access rights profile.
        /// </summary>
        /// <param name="ids">The ids.</param>
        public void Delete(ICollection<int> ids)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var accessRightsProfileData = ctx.AccessRightsProfiles.Where(item => ids.Contains(item.ID)).ToList();
                if (!accessRightsProfileData.Any()) return;
                foreach (var accessRightsProfile in accessRightsProfileData)
                {
                    ctx.AccessRightsProfiles.Remove(accessRightsProfile);
                }
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Determines whether the specified profile name exists or not.
        /// </summary>
        /// <param name="profileName">Name of the profile.</param>
        /// <returns>Return true if exists else false.</returns>
        public bool IsProfileNameExist(string profileName)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessRightsProfiles.Count(item => item.ProfileName == profileName) > 0;
            }
        }

        /// <summary>
        /// Determines whether is valid profile ids.
        /// </summary>
        /// <param name="ids">The ids.</param>
        /// <param name="publisherId">The publisher identifier.</param>
        /// <returns>Return true if exists else false.</returns>
        public bool IsValidProfileIds(ICollection<int> ids, int? publisherId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessRightsProfiles.Count(item => item.PublisherID == publisherId && ids.Contains(item.ID)) == ids.Count;
            }
        }

        /// <summary>
        /// Gets the access rights profile for public sources.
        /// </summary>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns access rights profile for public sources.
        /// </returns>
        public ICollection<AccessRightsProfile> GetAccessRightsProfileForPublicSources(int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessRightsProfiles.Where(x => x.SiteID == subSiteId && x.ProfileType == AccessRightProfileType.PublicSources).OrderBy(o => o.ProfileName).Select(x => x).ToList();
            }
        }
    }
}