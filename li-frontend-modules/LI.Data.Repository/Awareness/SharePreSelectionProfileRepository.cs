using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Share pre election profiles repository class
    /// </summary>
    public class SharePreSelectionProfileRepository : RepositoryBase, ISharePreSelectionProfileRepository
    {

        #region Methods

        /// <summary>
        /// Changes the alert owner on delete.
        /// </summary>
        /// <param name="newOwnerId">The new owner identifier.</param>
        /// <param name="preSelectionProfileIds">The pre selection profile ids.</param>
        public void ChangeAlertOwnerOnDelete(int newOwnerId, ICollection<int> preSelectionProfileIds)
        {
            if (preSelectionProfileIds != null && preSelectionProfileIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var sharePreSelectionProfileDetails = ctx.SharePreSelectionProfiles.Where(x => x.UserID == newOwnerId && preSelectionProfileIds.Contains(x.PreSelectionProfileID)).ToList();
                    if (sharePreSelectionProfileDetails.Count > 0)
                    {
                        ctx.SharePreSelectionProfiles.RemoveRange(sharePreSelectionProfileDetails);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Gets the shared users with write access.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns>
        /// Returns details of shared users with write access.
        /// </returns>
        public IDictionary<int, string> GetSharedUsersWithWriteAccessForIndividual(int customFilterId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SharePreSelectionProfiles.Join(ctx.AppUsers, p => p.UserID, a => a.UserID, (p, a) => new { p, a }).Where(item => item.a.UserID == item.p.UserID && item.p.PreSelectionProfileID == customFilterId && item.p.IsAccess && item.a.MarkDeleted.Equals("N") && item.p.AccessRights == SharingAccessType.Write && !item.a.Status.Equals(UserStatusCode.Deactivated) && !item.a.Status.Equals(UserStatusCode.Unconfirmed) && (item.a.StartDate <= DateTime.Now || item.a.StartDate == null) && (item.a.EndDate >= DateTime.Now || item.a.EndDate == null)).ToDictionary(item => item.a.UserID, item => item.a.FullName);
            }
        }

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void Delete(int customFilterId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var shareCustomFilter = ctx.SharePreSelectionProfiles.FirstOrDefault(x => x.UserID == userId && x.PreSelectionProfileID == customFilterId);
                if (shareCustomFilter != null)
                {
                    ctx.SharePreSelectionProfiles.Remove(shareCustomFilter);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Adds the specified identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void Add(int customFilterId, int userId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var shareCustomFilter = new SharePreSelectionProfile
                {
                    PreSelectionProfileID = customFilterId,
                    UserID = userId,
                    IsAccess = true,
                    AccessRights = SharingAccessType.Write
                };
                ctx.SharePreSelectionProfiles.Add(shareCustomFilter);
                ctx.SaveChanges();
            }
        }

        /// <summary>
        /// Gets the shared users with write access for company level.
        /// </summary>
        /// <param name="customFilterId">
        /// The custom filter identifier.
        /// </param>
        /// <returns>
        /// Returns details of shared users with write access.
        /// </returns>
        public DataSet GetSharedUsersWithWriteAccessForCompany(int customFilterId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT AU.UserID, AU.FullName FROM AppUser AS AU");
            sqlQuery.Append(" INNER JOIN AppUser AS AUC ON AU.CompID = AUC.CompID ");
            sqlQuery.Append(" INNER JOIN PreSelectionProfiles AS PSP ON AUC.UserID = PSP.UserID ");
            sqlQuery.Append(" WHERE AU.UserID NOT IN (SELECT UserID FROM SharePreSelectionProfiles WHERE IsAccess = 0 AND PreSelectionProfileID = @CustomFilterId) ");
            sqlQuery.Append(" AND PSP.ID = @CustomFilterId AND PSP.CompanyAccessRights = @WriteAccess AND PSP.SharingType = @SharingType AND AU.UserID <> PSP.UserID ");
            sqlQuery.Append(" AND (AU.StartDate IS NULL OR AU.StartDate <= GETDATE()) AND (AU.EndDate >= GETDATE() OR AU.EndDate IS NULL) AND AU.MarkDeleted = 'N' AND AU.Status <> @UserStatusCodeForDeactivation AND AU.Status <> @UserStatusCodeForUnconfirmed ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CustomFilterId", customFilterId);
                objDb.AddParameter("@WriteAccess", SharingAccessType.Write, DbType.AnsiString);
                objDb.AddParameter("@UserStatusCodeForDeactivation", UserStatusCode.Deactivated, DbType.AnsiString);
                objDb.AddParameter("@UserStatusCodeForUnconfirmed", UserStatusCode.Unconfirmed, DbType.AnsiString);
                objDb.AddParameter("@SharingType", SharingTypes.Company);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes the share pre selection profiles.
        /// </summary>
        /// <param name="companyId">The companyId identifier.</param>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="removeDepartments">The remove department.</param>
        public void DeleteSharePreSelectionProfiles(int companyId, int profileId, ICollection<string> removeDepartments)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("DELETE FROM SharePreselectionProfiles WHERE IsAccess=0 ");
            sqlQuery.Append("AND UserId IN (Select UserId From AppUser WHERE department IN ({0}) AND CompId=@CompID) and preselectionprofileid=@PreSelectionProfileID ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CompID", companyId);
                objDb.AddParameter("@PreSelectionProfileID", profileId);
                var param = objDb.AddParameters("c", (List<string>)removeDepartments, DbType.AnsiString);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString(), param));
            }
        }

        /// <summary>
        /// Gets the shared users with write access for department level.
        /// </summary>
        /// <param name="customFilterId">
        /// The custom filter identifier.
        /// </param>
        /// <param name="companyId">
        /// The company identifier. 
        /// </param>
        /// <returns>
        /// Returns details of shared users with write access.
        /// </returns>
        public DataSet GetSharedUsersWithWriteAccessForDepartment(int customFilterId, int companyId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT AppUser.UserID, AppUser.FullName FROM AppUser ");
            sqlQuery.Append(" INNER JOIN SharePreSelectionProfileDept ON AppUser.Department = SharePreSelectionProfileDept.DepartmentName ");
            sqlQuery.Append(" INNER JOIN PreSelectionProfiles ON SharePreSelectionProfileDept.PreSelectionProfileID = PreSelectionProfiles.ID ");
            sqlQuery.Append(" WHERE PreSelectionProfileID=@CustomFilterId AND SharePreSelectionProfileDept.AccessRights=@WriteAccess AND PreSelectionProfiles.SharingType=@SharingType ");
            sqlQuery.Append(" AND AppUser.UserID NOT IN(SELECT UserID FROM SharePreSelectionProfiles WHERE IsAccess = 0 AND PreSelectionProfileID=@CustomFilterId) AND AppUser.UserID <> PreSelectionProfiles.UserID AND AppUser.CompID=@CompanyId ");
            sqlQuery.Append(" AND (AppUser.StartDate IS NULL OR AppUser.StartDate <= GETDATE()) AND (AppUser.EndDate >= GETDATE() OR AppUser.EndDate IS NULL) AND AppUser.MarkDeleted = 'N' AND AppUser.Status <> @UserStatusCodeForDeactivation AND AppUser.Status <> @UserStatusCodeForUnconfirmed ");
            sqlQuery.Append(" UNION ALL");
            sqlQuery.Append(" SELECT AppUser.UserID, AppUser.FullName FROM AppUser");
            sqlQuery.Append(" WHERE CompID = @CompanyId AND (AppUser.StartDate IS NULL OR AppUser.StartDate <= GETDATE()) AND (AppUser.EndDate >= GETDATE() OR AppUser.EndDate IS NULL) AND AppUser.Department IS NULL AND AppUser.MarkDeleted = 'N'");
            sqlQuery.Append(" AND AppUser.Status <> @UserStatusCodeForDeactivation AND AppUser.Status <> @UserStatusCodeForUnconfirmed");
            sqlQuery.Append(" AND(SELECT COUNT(*) FROM SharePreSelectionProfileDept WHERE PreSelectionProfileID = @CustomFilterId");
            sqlQuery.Append(" AND  DepartmentName = '" + DepartmentType.NoDepartmentv2 + "'  AND AccessRights = @WriteAccess) > 0");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CustomFilterId", customFilterId);
                objDb.AddParameter("@WriteAccess", SharingAccessType.Write, DbType.AnsiString);
                objDb.AddParameter("@UserStatusCodeForDeactivation", UserStatusCode.Deactivated, DbType.AnsiString);
                objDb.AddParameter("@UserStatusCodeForUnconfirmed", UserStatusCode.Unconfirmed, DbType.AnsiString);
                objDb.AddParameter("@SharingType", SharingTypes.Group);
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes the pre selection profile.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        public void DeletePreSelectionProfile(int profileId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var shareCustomFilter = ctx.SharePreSelectionProfiles.Where(x => x.PreSelectionProfileID == profileId).ToList();
                if (shareCustomFilter.Count > 0)
                {
                    ctx.SharePreSelectionProfiles.RemoveRange(shareCustomFilter);
                    ctx.SaveChanges();
                }
            }
        }

        #endregion
    }
}
