using LI.Data.Entity;
using LI.Data.Framework;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.User
{
    /// <summary>
    /// User access repository class
    /// </summary>
    public class UserAccessRepository : RepositoryBase, IUserAccessRepository
    {
        #region Methods

        /// <summary>
        /// Deletes the user access by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        public void DeleteUserAccessByUserId(int userId)
        {
            const string sqlQuery = "DELETE FROM UserAccess WHERE UserId=@UserId";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@UserId", userId);
                objDb.ExecuteNonQuery(sqlQuery);
            }
        }

        /// <summary>
        /// Determines whether specified user has deviation.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns true if deviation exist; otherwise false.
        /// </returns>
        public bool HasDeviationForUser(int userId, int? subSiteId)
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("SELECT Top 1 1 FROM UserAccess WHERE UserID=@UserId");
                if (subSiteId.HasValue)
                {
                    sqlQuery.Append(" AND SiteID=@SiteId");
                    objDb.AddParameter("@SiteId", subSiteId.Value);
                }
                objDb.AddParameter("@UserId", userId);
                var data = objDb.ExecuteDataSet(sqlQuery.ToString());
                return data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0;
            }
        }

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
        public DataSet GetAccessCodesWithContract(int companyId, int? userId, int? subSiteId, bool enableEnhancedInternalKnowhowAccess)
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("SELECT DISTINCT AccessCode FROM VW_AccessRightsWithContract WHERE CompID=@CompanyId");
                if (userId.HasValue)
                {
                    sqlQuery.Append(" AND UserID=@UserId");
                    objDb.AddParameter("@UserId", userId.Value);
                }
                else
                {
                    sqlQuery.Append(" AND UserID IS NULL AND IsAccessToAllUsers=1");
                }
                if (subSiteId.HasValue)
                {
                    sqlQuery.Append(" AND SiteID=@SiteId");
                    objDb.AddParameter("@SiteId", subSiteId.Value);
                }
                else
                {
                    sqlQuery.Append(" AND SiteID IN (SELECT SiteID FROM CompanySiteAccess WHERE CompID=@CompanyId)");
                }
                if (enableEnhancedInternalKnowhowAccess)
                {
                    sqlQuery.Append(" AND AccessCodeID NOT IN (Select AccessCodeID From AccessCodes Where CompID=@CompanyId)");
                }
                objDb.AddParameter("@CompanyId", companyId);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "DELETE FROM UserAccess WHERE UserID IN (SELECT UserID FROM AppUser WHERE CompID IN ({0}))";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds.ToList());
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Adds the user access deviation.
        /// </summary>
        /// <param name="userAccess">The user access.</param>
        public void AddAccessCode(ICollection<UserAccess> userAccess)
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("INSERT INTO UserAccess (UserID,AccessCodeID,IsAccess,SiteID) VALUES (@UserID,@AccessCodeID,@IsAccess,@SiteID)");
                foreach (var item in userAccess)
                {
                    objDb.AddParameter("@UserID", item.UserID);
                    objDb.AddParameter("@AccessCodeID", item.AccessCodeID);
                    objDb.AddParameter("@IsAccess", item.IsAccess);
                    objDb.AddParameter("@SiteID", item.SiteID);
                    objDb.ExecuteNonQuery(sqlQuery.ToString());
                }
            }
        }

        /// <summary>
        /// Gets the user access codes by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodesIds">The access codes ids.</param>
        /// <returns>
        /// Returns result set contain user access code details 
        /// </returns>
        public DataSet GetUserAccessCodesByUser(int id, int subSiteId, ICollection<int> accessCodesIds)
        {
            var query = new StringBuilder();
            query.Append("SELECT UserAccess.*,PublicationTitles.Name as PubTitleName,Publishers.Name as PublisherName FROM UserAccess LEFT JOIN PublicationTitles ON UserAccess.AccessCodeID=PublicationTitles.AccessCodeID LEFT JOIN Publishers on Publishers.ID=PublicationTitles.PublisherID   ");
            query.Append(" Where UserID=@UserId and SiteID=@SiteId ");
            if (accessCodesIds != null && accessCodesIds.Count > 0)
            {
                query.Append(" AND UserAccess.AccessCodeID IN (" + string.Join(",", accessCodesIds) + ") ");
            }
            using (var objDd = new DatabaseHelper(ConnectionString))
            {
                objDd.AddParameter("@UserId", id);
                objDd.AddParameter("@SiteId", subSiteId);
                return objDd.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Gets the user access codes by user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns result set of user access 
        /// </returns>
        public DataSet GetUserAccessCodesByUser(int id)
        {
            var query = new StringBuilder();
            query.Append("SELECT AccessCodeID,IsAccess,SiteID FROM UserAccess Where UserID=@UserId");
            using (var objDd = new DatabaseHelper(ConnectionString))
            {
                objDd.AddParameter("@UserId", id);
                return objDd.ExecuteDataSet(query.ToString());
            }
        }

        /// <summary>
        /// Deletes the access code.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodesIds">The access codes ids.</param>
        public void DeleteAccessCode(int id, int subSiteId, ICollection<int> accessCodesIds)
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("DELETE FROM UserAccess WHERE UserID=@UserID AND SiteID=@SiteID AND  UserAccess.AccessCodeID IN (" + string.Join(",", accessCodesIds) + ")");
                objDb.AddParameter("@UserID", id);
                objDb.AddParameter("@SiteID", subSiteId);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes the access code.
        /// </summary>
        /// <param name="accessCodeId">The access code identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        public void DeleteAccessCode(int accessCodeId, int companyId, int siteId)
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("Delete From UserAccess Where AccessCodeID=@AccessCodeID AND UserID IN (Select UserID From AppUser Where CompID=@CompID ) AND SiteID=@SiteID");
                objDb.AddParameter("@AccessCodeID", accessCodeId);
                objDb.AddParameter("@CompID", companyId);
                objDb.AddParameter("@SiteID", siteId);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes the access code.
        /// </summary>
        /// <param name="userAccess">The user access.</param>
        public void DeleteAccessCode(ICollection<UserAccess> userAccess)
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("DELETE FROM UserAccess WHERE UserID=@UserID AND SiteID=@SiteID AND AccessCodeID=@AccessCodeID");
                foreach (var item in userAccess)
                {
                    objDb.AddParameter("@UserID", item.UserID);
                    objDb.AddParameter("@AccessCodeID", item.AccessCodeID);
                    objDb.AddParameter("@SiteID", item.SiteID);
                    objDb.ExecuteNonQuery(sqlQuery.ToString());
                }
            }
        }

        /// <summary>
        /// Deletes the specified company accesses.
        /// </summary>
        /// <param name="companyAccesses">The company accesses.</param>
        public void Delete(ICollection<CompanyAccess> companyAccesses)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("Delete From UserAccess Where AccessCodeID=@AccessCodeId And SiteID=@SubSiteId");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                foreach (var companyAccess in companyAccesses)
                {
                    objDb.AddParameter("@AccessCodeId", companyAccess.AccessCodeID);
                    objDb.AddParameter("@SubSiteId", companyAccess.SiteID);
                    objDb.ExecuteNonQuery(sqlQuery.ToString());
                }
            }
        }

        /// <summary>
        /// Removes the access code.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="accessCodeIds">The access code ids.</param>
        public void RemoveAccessCodeByCompany(int id, int subSiteId, ICollection<int> accessCodeIds)
        {
            var sqlQuery = new StringBuilder();
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                sqlQuery.Append("DELETE FROM UserAccess WHERE SiteID = @SiteID AND UserID IN (SELECT UserID FROM AppUser WHERE CompId = @CompID) ");
                if (accessCodeIds != null && accessCodeIds.Count > 0)
                {
                    sqlQuery.Append(" AND UserAccess.AccessCodeID IN (" + string.Join(",", accessCodeIds) + ") ");
                }
                objDb.AddParameter("@CompID", id);
                objDb.AddParameter("@SiteID", subSiteId);
                objDb.ExecuteNonQuery(sqlQuery.ToString());
            }
        }

        #endregion
    }
}
