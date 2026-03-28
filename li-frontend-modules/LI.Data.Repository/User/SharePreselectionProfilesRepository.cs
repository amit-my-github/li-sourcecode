using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// Share pre selection profiles repository class
    /// </summary>
    public class SharePreSelectionProfilesRepository : RepositoryBase, ISharePreSelectionProfilesRepository
    {
        #region Methods

        /// <summary>
        /// Deletes the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void Delete(int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("DELETE FROM SharePreselectionProfiles WHERE PreselectionProfileID IN (SELECT ID FROM PreSelectionProfiles WHERE UserID=@UserID)");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserID", userId);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Changes the alert owner on delete.
        /// </summary>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="preSelectionProfileIds">The pre selection profile ids.</param>
        public void ChangeAlertOwnerOnDelete(int newOwnerId, List<int> preSelectionProfileIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sharePreSelectionProfileDetails = ctx.SharePreSelectionProfiles.Where(x => x.UserID == newOwnerId && preSelectionProfileIds.Contains(x.PreSelectionProfileID));
                if (sharePreSelectionProfileDetails.Any())
                {
                    foreach (var sharePreSelectionProfileDetail in sharePreSelectionProfileDetails)
                    {
                        ctx.SharePreSelectionProfiles.Remove(sharePreSelectionProfileDetail);
                    }
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Determines whether is custom filter shared with write access.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns true if custom filter is shared with write access otherwise false.
        /// </returns>
        public bool IsCustomFilterSharedWithWriteAccess(int customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharePreSelectionProfiles.Count(x => x.PreSelectionProfileID == customFilterId && x.AccessRights == SharingAccessType.Write) > 0
                       || ctx.SharePreSelectionProfileDepts.Count(x => x.PreSelectionProfileID == customFilterId && x.AccessRights == SharingAccessType.Write) > 0
                       || ctx.PreSelectionProfiles.Count(x => x.ID == customFilterId && x.CompanyAccessRights == SharingAccessType.Write && x.SharingType == SharingTypes.Company) > 0;
            }
        }

        /// <summary>
        /// Deletes by custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        public void DeleteByCustomFilterId(int customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sharePreSelectionProfile = ctx.SharePreSelectionProfiles.FirstOrDefault(c => c.PreSelectionProfileID == customFilterId);
                if (sharePreSelectionProfile != null)
                {
                    ctx.SharePreSelectionProfiles.Remove(sharePreSelectionProfile);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Determines whether is shared user exist the specified custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        ///   <c>true</c> if is shared user exist the specified custom filter identifier; otherwise, <c>false</c>.
        /// </returns>
        public bool IsSharedUserExist(long customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharePreSelectionProfiles.Join(ctx.AppUsers, sharePreSelectionProfiles => sharePreSelectionProfiles.UserID, appUser => appUser.UserID, (sharePreSelectionProfiles, appUser) => new { SharePreSelectionProfiles = sharePreSelectionProfiles, AppUser = appUser }).Any(x => x.AppUser.MarkDeleted == "N" && x.SharePreSelectionProfiles.PreSelectionProfileID == customFilterId && x.SharePreSelectionProfiles.IsAccess);
            }
        }

        /// <summary>
        /// Adds the specified custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void AddExcludeSharingData(int customFilterId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var shareCustomFilter = new SharePreSelectionProfile
                {
                    PreSelectionProfileID = customFilterId,
                    UserID = userId,
                    IsAccess = false
                };
                ctx.SharePreSelectionProfiles.Add(shareCustomFilter);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the custom filter shared user.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return custom filter shared user detail</returns>
        public ICollection<SharePreSelectionProfileDTO> GetCustomFilterSharedUser(int customFilterId, int companyId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharePreSelectionProfiles.Join(ctx.AppUsers, preSelectionProfiles => preSelectionProfiles.UserID, appUsers => appUsers.UserID, (preSelectionProfiles, appUsers) => new { PreSelectionProfiles = preSelectionProfiles, AppUser = appUsers })
                    .Where(x => x.AppUser.MarkDeleted == "N" && x.AppUser.CompID == companyId && x.PreSelectionProfiles.UserID == x.AppUser.UserID && x.PreSelectionProfiles.PreSelectionProfileID == customFilterId && x.PreSelectionProfiles.IsAccess)
                    .Select(x => new SharePreSelectionProfileDTO
                    {
                        UserID = x.PreSelectionProfiles.UserID,
                        UserFullName = x.AppUser.FullName,
                        Email = x.AppUser.Email,
                        AccessRights = x.PreSelectionProfiles.AccessRights
                    }).OrderBy(x => x.UserFullName).ToList();
            }
        }

        /// <summary>
        /// Deletes the by pre selection profile user.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        public void DeleteByPreSelectionProfileUser(int profileId, int userId, int sharingType)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sharePreSelectionProfile = ctx.SharePreSelectionProfiles.FirstOrDefault(c => c.PreSelectionProfileID == profileId && sharingType == SharingTypes.Private ? c.UserID != userId : c.UserID == userId);
                if (sharePreSelectionProfile != null)
                {
                    ctx.SharePreSelectionProfiles.Remove(sharePreSelectionProfile);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the shared profile by profile identifier.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        public void DeleteSharedProfileByProfileId(int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sharePreSelectionProfile = ctx.SharePreSelectionProfiles.FirstOrDefault(c => c.PreSelectionProfileID == profileId && c.IsAccess);
                if (sharePreSelectionProfile != null)
                {
                    ctx.SharePreSelectionProfiles.Remove(sharePreSelectionProfile);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Deletes the share pre selection profiles.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        public void DeleteSharePreSelectionProfiles(int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var sharePreSelectionProfile = ctx.SharePreSelectionProfiles.Where(c => c.PreSelectionProfileID == profileId).ToList();
                if (sharePreSelectionProfile.Count > 0)
                {
                    ctx.SharePreSelectionProfiles.RemoveRange(sharePreSelectionProfile);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Saves the specified share pre selection profile.
        /// </summary>
        /// <param name="sharePreSelectionProfile">The share pre selection profile.</param>
        public void Save(ICollection<SharePreSelectionProfile> sharePreSelectionProfile)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                if (sharePreSelectionProfile != null && sharePreSelectionProfile.Count > 0)
                {
                    ctx.SharePreSelectionProfiles.AddRange(sharePreSelectionProfile);
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}