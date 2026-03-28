using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// User level access repository class
    /// </summary>
    public class UserLevelAccessRepository : RepositoryBase, IUserLevelAccessRepository
    {
        #region Methods

        /// <summary>
        /// Gets the access codes by user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns access code mapped to user
        /// </returns>
        public DataSet GetAccessCodesByUser(int userId)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT A.AccessCodeID,UA.SiteID,A.AccessCode ");
            sqlQuery.Append("FROM AccessCodes A INNER JOIN UserLevelAccess UA ON A.AccessCodeID=UA.AccessCodeId ");
            sqlQuery.Append("WHERE UA.UserId=@UserId ORDER BY A.AccessCodeID ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes the access codes.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="accessCodeIds">The access code ids.</param>
        public void DeleteAccessCodes(int userId, ICollection<int> accessCodeIds)
        {
            if (accessCodeIds != null && accessCodeIds.Count > 0)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    var userLevelAccesses = ctx.UserLevelAccesses.Where(x => x.UserId.Equals(userId) && accessCodeIds.Contains(x.AccessCodeId)).ToList();
                    if (userLevelAccesses.Count > 0)
                    {
                        ctx.UserLevelAccesses.RemoveRange(userLevelAccesses);
                        ctx.SaveChanges();
                    }
                }
            }
        }

        /// <summary>
        /// Deletes the access code sub sites.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="accessCodeId">The access code identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        public void DeleteAccessCodeSubSites(int userId, int accessCodeId, int subSiteId)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userAccess = ctx.UserLevelAccesses.FirstOrDefault(x => x.UserId.Equals(userId) && x.AccessCodeId.Equals(accessCodeId) && x.SiteId.Equals(subSiteId));
                if (userAccess != null)
                {
                    ctx.UserLevelAccesses.Remove(userAccess);
                    ctx.SaveChanges();
                }

            }
        }

        /// <summary>
        /// Adds the access code sub sites.
        /// </summary>
        /// <param name="userLevelAccess">The user level access.</param>
        public void AddAccessCodeSubSites(UserLevelAccess userLevelAccess)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                var userAccess = ctx.UserLevelAccesses.FirstOrDefault(x => x.UserId.Equals(userLevelAccess.UserId) && x.AccessCodeId.Equals(userLevelAccess.AccessCodeId) && x.SiteId.Equals(userLevelAccess.SiteId));
                if (userAccess == null)
                {
                    ctx.UserLevelAccesses.Add(userLevelAccess);
                    ctx.SaveChanges();
                }

            }
        }

        /// <summary>
        /// Determines whether the specified user identifier has deviation for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        ///   <c>true</c> if the specified user identifier has deviation for user; otherwise, <c>false</c>.
        /// </returns>
        public bool HasDeviationForUser(int userId, int? subSiteId)
        {
            var sqlQuery = new StringBuilder();
            using (var db = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("SELECT Top 1 1 FROM UserLevelAccess WHERE UserId=@UserId");
                if (subSiteId.HasValue)
                {
                    sqlQuery.Append(" AND SiteId=@SiteId");
                    db.AddParameter("@SiteId", subSiteId.Value);
                }
                db.AddParameter("@UserId", userId);
                var data = db.ExecuteDataSet(sqlQuery.ToString());
                return data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0;
            }
        }

        /// <summary>
        /// Gets the access codes by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns access codes
        /// </returns>
        public DataSet GetAccessCodesByUserId(int userId, int? subSiteId)
        {
            var sqlQuery = new StringBuilder();
            using (var db = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("SELECT DISTINCT AccessCodes.AccessCode FROM UserLevelAccess ");
                sqlQuery.Append("INNER JOIN AccessCodes ON AccessCodes.AccessCodeID=UserLevelAccess.AccessCodeId ");
                sqlQuery.Append("WHERE UserLevelAccess.UserId=@UserId");
                if (subSiteId.HasValue)
                {
                    sqlQuery.Append(" AND UserLevelAccess.SiteId=@SiteId");
                    db.AddParameter("@SiteId", subSiteId.Value);
                }
                db.AddParameter("@UserId", userId);
                return db.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes the by company identifiers.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyIds(ICollection<int> companyIds)
        {
            if (companyIds != null && companyIds.Count > 0)
            {
                const string sqlQuery = "DELETE FROM UserLevelAccess WHERE UserId IN (select UserID from AppUser where CompID IN ({0}))";
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var param = db.AddParameters("c", companyIds);
                    db.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
                }
            }
        }

        /// <summary>
        /// Deletes by user identifiers.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        public void DeleteByUserIds(ICollection<int> userIds)
        {
            if (userIds != null && userIds.Count > 0)
            {
                const string sqlQuery = "DELETE FROM UserLevelAccess WHERE UserID IN ({0})";
                using (var db = new DatabaseHelper(ConnectionString))
                {
                    var param = db.AddParameters("c", userIds);
                    db.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
                }
            }
        }

        /// <summary>
        /// Determines whether the specified access code is exist.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns true if exists; otherwise false.
        /// </returns>
        public bool IsAccessCodeExist(int userId, ICollection<string> accessCodes)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.UserLevelAccesses.Join(ctx.AccessCodes, userLevelAccess => userLevelAccess.AccessCodeId, accessCode => accessCode.AccessCodeID, (userLevelAccess, accessCode) => new { UserLevelAccesses = userLevelAccess, AccessCodes = accessCode })
                    .Any(item => item.UserLevelAccesses.UserId == userId && accessCodes.Contains(item.AccessCodes.AccessCode1));
            }
        }

        /// <summary>
        /// Gets the recently added access codes.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="lastCheckDate">The last check date.</param>
        /// <returns>
        /// Returns recently added access codes
        /// </returns>
        public ICollection<string> GetRecentlyAddedAccessCodes(int userId, int subSiteId, DateTime lastCheckDate)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.AccessCodes.Join(ctx.UserLevelAccesses, access => access.AccessCodeID, user => user.AccessCodeId, (access, user) => new { accessCode = access, userAccess = user })
                    .Where(x => !x.accessCode.IsFree && x.userAccess.UserId.Equals(userId) && x.userAccess.DateAdded > lastCheckDate && x.userAccess.SiteId.Equals(subSiteId))
                    .Select(x => x.accessCode.AccessCode1).Distinct().ToList();
            }
        }

        #endregion
    }
}
